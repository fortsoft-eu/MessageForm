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
 * Last modified for version 1.1.1.1
 */

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace MessageForm {

    /// <summary>
    /// Loads the x86 WebP library embedded in the MessageForm executable.
    /// </summary>
    internal static class PackedResource {

        /// <summary>
        /// Names the DLL that the WebP wrapper imports.
        /// </summary>
        private const string LibraryFileName = "libwebp.dll";

        /// <summary>
        /// Names the compressed manifest resource that contains the WebP DLL.
        /// </summary>
        private const string PackedResourceName = "IDR_LIBRARY_WEBP";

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
        /// Loads the embedded library once, when an export first needs it.
        /// </summary>
        internal static void Load() {
            lock (loadSync) {
                if (loaded) {
                    return;
                }
                LoadEmbeddedLibrary();
                loaded = true;
            }
        }

        /// <summary>
        /// Extracts the embedded bytes under the module name used by the shared WebP wrapper.
        /// </summary>
        private static void LoadEmbeddedLibrary() {
            byte[] bytes;
            using (Stream input = typeof(PackedResource).Assembly.GetManifestResourceStream(
                    PackedResourceName)) {
                if (input == null) {
                    throw new InvalidOperationException("The embedded libwebp resource could not be found.");
                }
                bytes = UnpackLibraryBytes(input);
            }
            string hash;
            using (SHA256 algorithm = SHA256.Create()) {
                hash = BitConverter.ToString(algorithm.ComputeHash(bytes)).Replace("-", string.Empty);
            }
            string directory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            directory = Path.Combine(Path.Combine(directory, "FortSoft"), "MessageForm");
            directory = Path.Combine(directory, "Native");
            directory = Path.Combine(directory, hash);
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, LibraryFileName);
            if (!File.Exists(path)) {
                Extract(bytes, path, directory);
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
        /// Writes the embedded library to a temporary file before publishing it at the cache path.
        /// </summary>
        /// <param name="bytes">The embedded library contents to write.</param>
        /// <param name="path">The final path of the extracted DLL.</param>
        /// <param name="directory">The directory used for extraction.</param>
        private static void Extract(byte[] bytes, string path, string directory) {
            string temporary = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
            try {
                File.WriteAllBytes(temporary, bytes);
                try {
                    File.Move(temporary, path);
                } catch (IOException exception) {
                    if (!File.Exists(path)) {
                        throw;
                    }
                    Trace.TraceInformation("Another process extracted libwebp: {0}", exception);
                }
            } finally {
                if (File.Exists(temporary)) {
                    File.Delete(temporary);
                }
            }
        }
    }
}
