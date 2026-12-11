/**
 * This is open-source software licensed under the terms of the MIT License.
 *
 * Copyright (c) 2026 Petr Červinka - FortSoft <cervinka@fortsoft.eu>
 *
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 *
 * The above copyright notice and this permission notice shall be included in all
 * copies or substantial portions of the Software.
 *
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
 * SOFTWARE.
 **
 * Last modified for version 2.0.0.0
 */

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;

namespace MessageForm {

    /// <summary>
    /// Loads the x86 WebP library embedded in the MessageForm executable.
    /// </summary>
    internal static class PackedResource {

        /// <summary>
        /// Names the compressed manifest resource that contains the WebP DLL.
        /// </summary>
        private const string PackedResourceName = "IDR_LIBRARY_WEBP";

        /// <summary>
        /// Replaces the fixed DLL path only after the complete temporary file has been written.
        /// </summary>
        private const int ReplaceExisting = 0x0001, WriteThrough = 0x0008;

        /// <summary>
        /// Identifies the shared packed resource format and bounds its uncompressed size.
        /// </summary>
        private const uint PackedSignature = 0x4D494450;

        /// <summary>
        /// Limits the uncompressed native library size accepted by the resource reader.
        /// </summary>
        private const int MaximumLibrarySize = 128 * 1024 * 1024;

        /// <summary>
        /// Serializes attempts to load the embedded library in the current process.
        /// </summary>
        private static readonly object loadSync = new object();

        /// <summary>
        /// Records whether the embedded library has been loaded successfully.
        /// </summary>
        private static bool loaded;

        /// <summary>
        /// Loads the native library from its extracted path.
        /// </summary>
        /// <param name="path">The full path to the extracted WebP library.</param>
        /// <returns>The native module handle, or a zero handle on failure.</returns>
        [DllImport("kernel32.dll", EntryPoint = "LoadLibraryW", CharSet = CharSet.Unicode,
            SetLastError = true)]
        private static extern IntPtr LoadLibrary(string path);

        /// <summary>
        /// Publishes a complete temporary DLL at the destination selected by the application.
        /// </summary>
        /// <param name="source">The temporary file containing the complete DLL.</param>
        /// <param name="destination">The fixed path of the extracted DLL.</param>
        /// <param name="flags">The native replacement and write-through options.</param>
        /// <returns>True if the file is moved successfully.</returns>
        [DllImport("kernel32.dll", EntryPoint = "MoveFileExW", CharSet = CharSet.Unicode,
            SetLastError = true)]
        private static extern bool MoveFile(string source, string destination, int flags);

        /// <summary>
        /// Loads the embedded library once, when an export first needs it.
        /// </summary>
        /// <param name="path">The complete native-library path selected by the application.</param>
        internal static void Load(string path) {
            lock (loadSync) {
                if (loaded) {
                    return;
                }
                LoadEmbeddedLibrary(path);
                loaded = true;
            }
        }

        /// <summary>
        /// Extracts and loads the embedded bytes at the path supplied by the application.
        /// </summary>
        /// <param name="path">The complete native-library path selected by the application.</param>
        private static void LoadEmbeddedLibrary(string path) {
            byte[] bytes;
            using (Stream input = typeof(PackedResource).Assembly.GetManifestResourceStream(
                    PackedResourceName)) {
                if (input == null) {
                    throw new InvalidOperationException("The embedded libwebp resource could not be found.");
                }
                bytes = UnpackLibraryBytes(input);
            }
            uint checksum = ComputeCrc32(bytes);
            string directory = Path.GetDirectoryName(path);
            Directory.CreateDirectory(directory);
            if (!LibraryMatches(path, bytes.Length, checksum)) {
                Extract(bytes, path, directory, checksum);
            }
            if (LoadLibrary(path) == IntPtr.Zero) {
                throw new Win32Exception(Marshal.GetLastWin32Error(),
                    "Loading embedded libwebp failed: " + path);
            }
        }

        /// <summary>
        /// Decompresses the shared resource format and checks the resulting DLL length and CRC32.
        /// </summary>
        private static byte[] UnpackLibraryBytes(Stream input) {
            using (BinaryReader header = new BinaryReader(input)) {
                uint signature = header.ReadUInt32();
                int size = header.ReadInt32();
                uint checksum = header.ReadUInt32();
                if (signature != PackedSignature || size <= 0 || size > MaximumLibrarySize) {
                    throw new InvalidDataException("Invalid packed libwebp resource header.");
                }
                byte[] bytes = new byte[size];
                using (DeflateStream stream = new DeflateStream(input, CompressionMode.Decompress, true)) {
                    int offset = 0;
                    while (offset < bytes.Length) {
                        int count = stream.Read(bytes, offset, bytes.Length - offset);
                        if (count == 0) {
                            throw new InvalidDataException("Incomplete compressed libwebp resource.");
                        }
                        offset += count;
                    }
                    if (stream.ReadByte() != -1 || ComputeCrc32(bytes) != checksum) {
                        throw new InvalidDataException("The packed libwebp resource failed validation.");
                    }
                }
                return bytes;
            }
        }

        /// <summary>
        /// Computes the CRC32 used by the shared resource packer.
        /// </summary>
        private static uint ComputeCrc32(byte[] bytes) {
            uint crc = 0xFFFFFFFF;
            foreach (byte value in bytes) {
                crc ^= value;
                for (int bit = 0; bit < 8; bit++) {
                    crc = crc >> 1 ^ ((crc & 1) != 0 ? 0xEDB88320 : 0);
                }
            }
            return crc ^ 0xFFFFFFFF;
        }

        /// <summary>
        /// Checks whether the extracted DLL has the embedded library's length and CRC32.
        /// </summary>
        /// <param name="path">The fixed path of the extracted DLL.</param>
        /// <param name="size">The expected uncompressed length.</param>
        /// <param name="checksum">The expected CRC32 of the DLL.</param>
        /// <returns>True if the existing file matches the embedded library.</returns>
        private static bool LibraryMatches(string path, int size, uint checksum) {
            if (!File.Exists(path)) {
                return false;
            }
            using (FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read,
                    FileShare.Read | FileShare.Delete)) {
                if (input.Length != size) {
                    return false;
                }
                using (BinaryReader reader = new BinaryReader(input)) {
                    byte[] bytes = reader.ReadBytes(size);
                    return bytes.Length == size && ComputeCrc32(bytes) == checksum;
                }
            }
        }

        /// <summary>
        /// Writes the embedded library to a temporary file before publishing it at the fixed path.
        /// </summary>
        /// <param name="bytes">The embedded library contents to write.</param>
        /// <param name="path">The final path of the extracted DLL.</param>
        /// <param name="directory">The directory used for extraction.</param>
        /// <param name="checksum">The expected CRC32 of the DLL.</param>
        private static void Extract(byte[] bytes, string path, string directory, uint checksum) {
            string temporary = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
            try {
                File.WriteAllBytes(temporary, bytes);
                if (!MoveFile(temporary, path, ReplaceExisting | WriteThrough)) {
                    int error = Marshal.GetLastWin32Error();
                    if (!LibraryMatches(path, bytes.Length, checksum)) {
                        throw new Win32Exception(error, "Publishing embedded libwebp failed: " + path);
                    }
                    Trace.TraceInformation("Another process extracted libwebp; move returned error {0}.",
                        error);
                }
            } finally {
                if (File.Exists(temporary)) {
                    File.Delete(temporary);
                }
            }
        }
    }
}
