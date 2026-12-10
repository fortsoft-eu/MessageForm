/**
 * This is open-source software licensed under the terms of the MIT License.
 *
 * Copyright (c) 2022-2026 Petr Červinka - FortSoft <cervinka@fortsoft.eu>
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
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;

namespace FortSoft.Tools {

    /// <summary>
    /// Reads, exports, and loads icon groups from executable and library resources.
    /// </summary>
    public static class IconLibrary {

        /// <summary>
        /// Receives a resource name during native resource enumeration.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="type">The resource type being enumerated.</param>
        /// <param name="name">The name pointer or integer identifier of the resource.</param>
        /// <param name="parameter">The caller-supplied enumeration data.</param>
        private delegate bool ResourceNameCallback(IntPtr module, IntPtr type, IntPtr name, IntPtr parameter);

        /// <summary>
        /// Enumerates resource names of the requested type in the module.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="type">The resource type to enumerate.</param>
        /// <param name="callback">The callback invoked for each matching resource.</param>
        /// <param name="parameter">The data forwarded to the enumeration callback.</param>
        [DllImport("kernel32.dll", EntryPoint = "EnumResourceNamesW", SetLastError = true)]
        private static extern bool EnumResourceNames(IntPtr module, IntPtr type,
            ResourceNameCallback callback, IntPtr parameter);

        /// <summary>
        /// Maps the specified file so its icon resources can be read.
        /// </summary>
        /// <param name="path">The path to the executable or native library.</param>
        /// <param name="file">The reserved file handle argument.</param>
        /// <param name="flags">The Win32 options used to map the file.</param>
        /// <returns>The native module handle, or a zero handle on failure.</returns>
        [DllImport("kernel32.dll", EntryPoint = "LoadLibraryExW", CharSet = CharSet.Unicode,
            SetLastError = true)]
        private static extern IntPtr LoadLibrary(string path, IntPtr file, uint flags);

        /// <summary>
        /// Releases the mapped module handle.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <returns>True if Windows released the module reference.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FreeLibrary(IntPtr module);

        /// <summary>
        /// Loads the requested resource as a native image with the given dimensions.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="resource">The icon resource name or integer identifier.</param>
        /// <param name="type">The Win32 image type requested.</param>
        /// <param name="width">The requested image width in pixels.</param>
        /// <param name="height">The requested image height in pixels.</param>
        /// <param name="flags">The Win32 flags that control image loading.</param>
        /// <returns>The native image handle, or a zero handle on failure.</returns>
        [DllImport("user32.dll", EntryPoint = "LoadImageW", SetLastError = true)]
        private static extern IntPtr LoadImage(IntPtr module, IntPtr resource, uint type, int width,
            int height, uint flags);

        /// <summary>
        /// Releases a native icon handle owned by the caller.
        /// </summary>
        /// <param name="icon">The native icon handle to release.</param>
        /// <returns>True if the icon handle was released.</returns>
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr icon);

        /// <summary>
        /// Locates a resource entry by its name or identifier and type.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="name">The resource name pointer or integer identifier.</param>
        /// <param name="type">The native identifier of the resource type.</param>
        [DllImport("kernel32.dll", EntryPoint = "FindResourceW", SetLastError = true)]
        private static extern IntPtr FindResource(IntPtr module, IntPtr name, IntPtr type);

        /// <summary>
        /// Obtains a handle to the resource data in the module.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="resource">The resource entry returned by the lookup.</param>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LoadResource(IntPtr module, IntPtr resource);

        /// <summary>
        /// Gets a pointer to the bytes of a loaded resource.
        /// </summary>
        /// <param name="resource">The handle to the loaded resource.</param>
        [DllImport("kernel32.dll")]
        private static extern IntPtr LockResource(IntPtr resource);

        /// <summary>
        /// Gets the length of a resource in bytes.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="resource">The resource entry whose size is requested.</param>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint SizeofResource(IntPtr module, IntPtr resource);

        /// <summary>
        /// Writes the numbered icon group to an ICO file.
        /// </summary>
        /// <param name="path">The path to the executable or native library.</param>
        /// <param name="resourceId">The numeric identifier of the resource.</param>
        /// <param name="outputPath">The path of the resulting ICO file.</param>
        public static void ExportIcon(string path, int resourceId, string outputPath) {
            if (resourceId < 1 || resourceId > ushort.MaxValue) {
                throw new ArgumentOutOfRangeException("resourceId");
            }
            IntPtr module = LoadLibrary(path, IntPtr.Zero, 0x22);
            if (module == IntPtr.Zero) {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Loading icon library failed: " + path);
            }
            try {
                byte[] output = ReadIcon(module, resourceId);
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath)));
                File.WriteAllBytes(outputPath, output);
            } finally {
                if (!FreeLibrary(module)) {
                    System.Diagnostics.Trace.TraceError("FreeLibrary for '{0}' failed: {1}", path,
                        new Win32Exception(Marshal.GetLastWin32Error()));
                }
            }
        }

        /// <summary>
        /// Builds ICO data from an icon group and its individual images.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="resourceId">The numeric identifier of the resource.</param>
        /// <returns>The assembled ICO file bytes.</returns>
        private static byte[] ReadIcon(IntPtr module, int resourceId) {
            return ReadIcon(module, new IntPtr(resourceId));
        }

        /// <summary>
        /// Builds ICO data from an icon group and its individual images.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="resourceName">The resource name pointer or integer resource identifier.</param>
        /// <returns>The assembled ICO file bytes.</returns>
        private static byte[] ReadIcon(IntPtr module, IntPtr resourceName) {
            byte[] group = ReadResource(module, resourceName, 14);
            if (group.Length < 6) {
                throw new InvalidDataException("Invalid icon group header: " + resourceName);
            }
            ushort count = BitConverter.ToUInt16(group, 4);
            if (group.Length < 6 + count * 14 || count == 0) {
                throw new InvalidDataException("Invalid icon group resource: " + resourceName);
            }
            byte[][] frames = new byte[count][];
            using (MemoryStream stream = new MemoryStream()) {
                using (BinaryWriter writer = new BinaryWriter(stream)) {
                    writer.Write(group, 0, 6);
                    int offset = 6 + count * 16;
                    for (int index = 0; index < count; index++) {
                        int entry = 6 + index * 14;
                        int frameId = BitConverter.ToUInt16(group, entry + 12);
                        frames[index] = ReadResource(module, frameId, 3);
                        writer.Write(group, entry, 8);
                        writer.Write(frames[index].Length);
                        writer.Write(offset);
                        offset = checked(offset + frames[index].Length);
                    }
                    foreach (byte[] frame in frames) {
                        writer.Write(frame);
                    }
                    return stream.ToArray();
                }
            }
        }

        /// <summary>
        /// Copies the requested resource bytes out of the module.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="resourceId">The numeric identifier of the resource.</param>
        /// <param name="type">The native identifier of the resource type.</param>
        /// <returns>A copy of the resource bytes.</returns>
        private static byte[] ReadResource(IntPtr module, int resourceId, int type) {
            return ReadResource(module, new IntPtr(resourceId), type);
        }

        /// <summary>
        /// Copies the requested resource bytes out of the module.
        /// </summary>
        /// <param name="module">The native module handle.</param>
        /// <param name="resourceName">The resource name pointer or integer resource identifier.</param>
        /// <param name="type">The native identifier of the resource type.</param>
        /// <returns>A copy of the resource bytes.</returns>
        private static byte[] ReadResource(IntPtr module, IntPtr resourceName, int type) {
            IntPtr resource = FindResource(module, resourceName, new IntPtr(type));
            uint size = resource == IntPtr.Zero ? 0 : SizeofResource(module, resource);
            if (size == 0) {
                throw new Win32Exception(Marshal.GetLastWin32Error(),
                    "Reading icon resource failed: " + resourceName);
            }
            IntPtr loaded = LoadResource(module, resource);
            IntPtr data = loaded == IntPtr.Zero ? IntPtr.Zero : LockResource(loaded);
            if (data == IntPtr.Zero) {
                throw new Win32Exception(Marshal.GetLastWin32Error(),
                    "Loading icon resource data failed: " + resourceName);
            }
            byte[] bytes = new byte[checked((int)size)];
            Marshal.Copy(data, bytes, 0, bytes.Length);
            return bytes;
        }

        /// <summary>
        /// Writes the icon group at the given enumeration index to an ICO file.
        /// </summary>
        /// <param name="path">The path to the executable or native library.</param>
        /// <param name="iconIndex">The zero-based index in the native icon group enumeration.</param>
        /// <param name="outputPath">The path of the resulting ICO file.</param>
        public static void ExportIconAtIndex(string path, int iconIndex, string outputPath) {
            byte[] output = ReadIconAtIndex(path, iconIndex);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath)));
            File.WriteAllBytes(outputPath, output);
        }

        /// <summary>
        /// Creates a managed icon from the group at the given enumeration index.
        /// </summary>
        /// <param name="path">The path to the executable or native library.</param>
        /// <param name="iconIndex">The zero-based index in the native icon group enumeration.</param>
        /// <returns>A managed icon that the caller can dispose.</returns>
        public static Icon LoadIconAtIndex(string path, int iconIndex) {
            using (MemoryStream stream = new MemoryStream(ReadIconAtIndex(path, iconIndex))) {
                return new Icon(stream);
            }
        }

        /// <summary>
        /// Enumerates group icons and reads the group at the requested index.
        /// </summary>
        /// <param name="path">The path to the executable or native library.</param>
        /// <param name="iconIndex">The zero-based index in the native icon group enumeration.</param>
        /// <returns>The ICO file bytes for the selected group.</returns>
        private static byte[] ReadIconAtIndex(string path, int iconIndex) {
            if (iconIndex < 0) {
                throw new ArgumentOutOfRangeException("iconIndex");
            }
            IntPtr module = LoadLibrary(path, IntPtr.Zero, 0x22);
            if (module == IntPtr.Zero) {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Loading icon library failed: " + path);
            }
            IntPtr allocatedName = IntPtr.Zero;
            try {
                int current = 0;
                bool found = false;
                IntPtr resourceId = IntPtr.Zero;
                string resourceName = null;
                ResourceNameCallback callback = (library, type, name, parameter) => {
                    if (current++ != iconIndex) {
                        return true;
                    }
                    found = true;
                    if ((name.ToInt64() & ~0xFFFFL) == 0) {
                        resourceId = name;
                    } else {
                        resourceName = Marshal.PtrToStringUni(name);
                    }
                    return false;
                };
                bool success = EnumResourceNames(module, new IntPtr(14), callback, IntPtr.Zero);
                if (!success && !found) {
                    throw new Win32Exception(Marshal.GetLastWin32Error(),
                        "Enumerating icons failed: " + path);
                }
                if (!found) {
                    throw new ArgumentOutOfRangeException("iconIndex");
                }
                if (resourceName != null) {
                    allocatedName = Marshal.StringToHGlobalUni(resourceName);
                    resourceId = allocatedName;
                }
                return ReadIcon(module, resourceId);
            } finally {
                if (allocatedName != IntPtr.Zero) {
                    Marshal.FreeHGlobal(allocatedName);
                }
                if (!FreeLibrary(module)) {
                    System.Diagnostics.Trace.TraceError("FreeLibrary for '{0}' failed: {1}", path,
                        new Win32Exception(Marshal.GetLastWin32Error()));
                }
            }
        }

        /// <summary>
        /// Creates a managed icon from the specified icon group.
        /// </summary>
        /// <param name="path">The path to the executable or native library.</param>
        /// <param name="resourceId">The numeric identifier of the resource.</param>
        /// <returns>A managed icon that the caller can dispose.</returns>
        public static Icon LoadIcon(string path, int resourceId) {
            if (resourceId < 1 || resourceId > ushort.MaxValue) {
                throw new ArgumentOutOfRangeException("resourceId");
            }
            IntPtr module = LoadLibrary(path, IntPtr.Zero, 0x22);
            if (module == IntPtr.Zero) {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Loading icon library failed: " + path);
            }
            try {
                using (MemoryStream stream = new MemoryStream(ReadIcon(module, resourceId))) {
                    return new Icon(stream);
                }
            } finally {
                if (!FreeLibrary(module)) {
                    System.Diagnostics.Trace.TraceError("FreeLibrary for '{0}' failed: {1}", path,
                        new Win32Exception(Marshal.GetLastWin32Error()));
                }
            }
        }

        /// <summary>
        /// Creates a managed icon from the specified icon group.
        /// </summary>
        /// <param name="path">The path to the executable or native library.</param>
        /// <param name="resourceId">The numeric identifier of the resource.</param>
        /// <param name="size">The requested output size.</param>
        /// <returns>A managed icon that the caller can dispose.</returns>
        public static Icon LoadIcon(string path, int resourceId, Size size) {
            if (path == null || path.Trim().Length == 0) {
                throw new ArgumentException("An icon library path is required.", "path");
            }
            if (resourceId < 1 || resourceId > ushort.MaxValue) {
                throw new ArgumentOutOfRangeException("resourceId");
            }
            if (size.Width < 1 || size.Height < 1) {
                throw new ArgumentOutOfRangeException("size");
            }
            IntPtr module = LoadLibrary(path, IntPtr.Zero, 0x22);
            if (module == IntPtr.Zero) {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Loading icon library failed: " + path);
            }
            try {
                IntPtr handle = LoadImage(module, new IntPtr(resourceId), 1, size.Width, size.Height, 0);
                if (handle == IntPtr.Zero) {
                    throw new Win32Exception(Marshal.GetLastWin32Error(),
                        "Loading icon resource " + resourceId + " failed: " + path);
                }
                try {
                    using (Icon borrowed = Icon.FromHandle(handle)) {
                        return (Icon)borrowed.Clone();
                    }
                } finally {
                    if (!DestroyIcon(handle)) {
                        System.Diagnostics.Trace.TraceError("DestroyIcon failed: {0}",
                            new Win32Exception(Marshal.GetLastWin32Error()));
                    }
                }
            } finally {
                if (!FreeLibrary(module)) {
                    System.Diagnostics.Trace.TraceError("FreeLibrary for '{0}' failed: {1}", path,
                        new Win32Exception(Marshal.GetLastWin32Error()));
                }
            }
        }
    }
}
