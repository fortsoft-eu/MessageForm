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
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace FortSoft.Tools {

    /// <summary>
    /// Encodes images with Windows Imaging Component when its native codecs are available.
    /// </summary>
    internal static class ImageEncoder {

        /// <summary>
        /// Identifies unavailable native components that allow the caller's legacy encoder to be used.
        /// </summary>
        private const int ClassNotRegistered = unchecked((int)0x80040154);
        private const int ComponentNotFound = unchecked((int)0x88982F50);
        private const int NotImplemented = unchecked((int)0x80004001);
        private const int UnsupportedPixelFormat = unchecked((int)0x88982F80);
        private const int UnsupportedOperation = unchecked((int)0x88982F81);

        /// <summary>
        /// Selects write access, uncached encoding, and error diffusion in the native interfaces.
        /// </summary>
        private const uint WriteAccess = 0x40000000;
        private const uint EncoderNoCache = 2, ErrorDiffusion = 8;

        /// <summary>
        /// Identifies the original WIC factory supported by older Windows versions with WIC installed.
        /// </summary>
        private static readonly Guid FactoryClass = new Guid("CACAF262-9370-4615-A13B-9F5539DA4C0A");
        private static readonly Guid FactoryInterface = new Guid("EC5EC8A9-C395-4314-9C77-54D7A935FF70");

        /// <summary>
        /// Identifies the indexed, opaque RGB, and alpha-preserving native pixel formats.
        /// </summary>
        private static readonly Guid Indexed8 = new Guid("6FDDC324-4E03-4BFE-B185-3D77768DC904");
        private static readonly Guid Bgr24 = new Guid("6FDDC324-4E03-4BFE-B185-3D77768DC90C");
        private static readonly Guid Bgra32 = new Guid("6FDDC324-4E03-4BFE-B185-3D77768DC90F");
        private static readonly Guid Rgba32 = new Guid("F5C7AD2D-6A8D-43DD-A7A8-A29935261AE9");

        /// <summary>
        /// Holds the scalar PROPVARIANT values used by GIF transparency metadata on either architecture.
        /// </summary>
        [StructLayout(LayoutKind.Explicit, Size = 24)]
        private struct NativeVariant {

            /// <summary>
            /// Identifies the scalar VARIANT type stored in the union.
            /// </summary>
            [FieldOffset(0)]
            internal ushort Type;

            /// <summary>
            /// Stores the Boolean or palette index at the native union offset.
            /// </summary>
            [FieldOffset(8)]
            internal long Value;
        }

        /// <summary>
        /// Creates an encoder for a container format.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeCreateEncoder(IntPtr self, ref Guid format, IntPtr vendor,
            out IntPtr encoder);

        /// <summary>
        /// Creates one native interface owned by the caller.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeCreateObject(IntPtr self, out IntPtr value);

        /// <summary>
        /// Copies a BGRA pixel buffer into a native bitmap.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeCreateBitmap(IntPtr self, uint width, uint height, ref Guid format,
            uint stride, uint length, IntPtr pixels, out IntPtr bitmap);

        /// <summary>
        /// Opens a native image stream for the requested file.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private delegate int NativeOpenFile(IntPtr self, string path, uint access);

        /// <summary>
        /// Initializes the encoder on its output stream.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeInitializeEncoder(IntPtr self, IntPtr stream, uint cache);

        /// <summary>
        /// Creates one frame and its encoder properties.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeCreateFrame(IntPtr self, out IntPtr frame, out IntPtr properties);

        /// <summary>
        /// Supplies a native object to a frame operation.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeSetObject(IntPtr self, IntPtr value);

        /// <summary>
        /// Sets the frame dimensions.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeSetSize(IntPtr self, uint width, uint height);

        /// <summary>
        /// Sets the frame resolution.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeSetResolution(IntPtr self, double horizontal, double vertical);

        /// <summary>
        /// Negotiates the pixel format accepted by the selected encoder.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeSetPixelFormat(IntPtr self, ref Guid format);

        /// <summary>
        /// Initializes a palette with the image's exact colors.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeSetPalette(IntPtr self, [In] uint[] colors, uint count);

        /// <summary>
        /// Builds an optimized palette for an image with more than 256 colors.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeBuildPalette(IntPtr self, IntPtr bitmap, uint count,
            [MarshalAs(UnmanagedType.Bool)] bool transparent);

        /// <summary>
        /// Reads the actual palette entries and their alpha values.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeGetColors(IntPtr self, uint capacity, [Out] uint[] colors,
            out uint count);

        /// <summary>
        /// Writes one scalar metadata value for the encoded frame.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        private delegate int NativeSetMetadata(IntPtr self, string name, ref NativeVariant value);

        /// <summary>
        /// Converts pixels to the encoder's format with an optional GIF palette and dithering.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeConvert(IntPtr self, IntPtr bitmap, ref Guid format, uint dither,
            IntPtr palette, double alphaThreshold, uint paletteType);

        /// <summary>
        /// Writes all converted pixels to the frame.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeWriteSource(IntPtr self, IntPtr bitmap, IntPtr rectangle);

        /// <summary>
        /// Writes exact indexed scanlines without another color conversion.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeWritePixels(IntPtr self, uint rows, uint stride, uint length,
            [In] byte[] pixels);

        /// <summary>
        /// Commits a native frame or encoder.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int NativeCommit(IntPtr self);

        /// <summary>
        /// Saves with WIC, or returns false when the required native component is unavailable.
        /// </summary>
        /// <param name="bitmap">The image whose colors and dimensions are encoded.</param>
        /// <param name="path">The output file chosen by the caller.</param>
        /// <param name="format">The requested BMP, GIF, JPEG, PNG, or TIFF format.</param>
        /// <returns>True after WIC saves the image; false when legacy encoding is required.</returns>
        internal static bool TrySave(Bitmap bitmap, string path, ImageFormat format) {
            object instance = null;
            IntPtr factory = IntPtr.Zero;
            try {
                instance = Activator.CreateInstance(Type.GetTypeFromCLSID(FactoryClass));
                IntPtr unknown = Marshal.GetIUnknownForObject(instance);
                try {
                    Guid identifier = FactoryInterface;
                    Check(Marshal.QueryInterface(unknown, ref identifier, out factory));
                } finally {
                    Marshal.Release(unknown);
                }
                return Save(factory, bitmap, path, format);
            } catch (COMException exception) {
                if (exception.ErrorCode != ClassNotRegistered
                        && exception.ErrorCode != ComponentNotFound
                        && exception.ErrorCode != NotImplemented
                        && exception.ErrorCode != UnsupportedPixelFormat
                        && exception.ErrorCode != UnsupportedOperation) {
                    throw;
                }
                Trace.TraceInformation("WIC image encoder unavailable; using GDI+: {0}", exception);
                return false;
            } finally {
                Release(ref factory);
                if (instance != null) {
                    Marshal.ReleaseComObject(instance);
                }
            }
        }

        /// <summary>
        /// Uses the native container identifiers shared with the C++ image writer.
        /// </summary>
        private static Guid GetContainer(ImageFormat format) {
            if (format.Guid == ImageFormat.Bmp.Guid) {
                return new Guid("0AF1D87E-FCFE-4188-BDEB-A7906471CBE3");
            }
            if (format.Guid == ImageFormat.Gif.Guid) {
                return new Guid("1F8A5601-7D4D-4CBD-9C82-1BC8D4EEB9A5");
            }
            if (format.Guid == ImageFormat.Jpeg.Guid) {
                return new Guid("19E4A5AA-5662-4FC5-A0C0-1758028E1057");
            }
            if (format.Guid == ImageFormat.Tiff.Guid) {
                return new Guid("163BCC30-E2E9-4F0B-961D-A3E9FDB788A3");
            }
            if (format.Guid == ImageFormat.Png.Guid) {
                return new Guid("1B7CFAF4-713F-473C-BBCD-6137425FAEAF");
            }
            throw new ArgumentException("Unsupported WIC image format.", "format");
        }

        /// <summary>
        /// Writes one frame using native defaults, RGB or BGRA pixels, and the selected GIF palette.
        /// </summary>
        private static bool Save(IntPtr factory, Bitmap bitmap, string path, ImageFormat format) {
            IntPtr encoder = IntPtr.Zero, frame = IntPtr.Zero, properties = IntPtr.Zero;
            IntPtr stream = IntPtr.Zero, source = IntPtr.Zero, converter = IntPtr.Zero, palette = IntPtr.Zero;
            BitmapData pixels = null;
            try {
                Guid container = GetContainer(format);
                Check(Method<NativeCreateEncoder>(factory, 8)(factory, ref container, IntPtr.Zero,
                    out encoder));
                pixels = bitmap.LockBits(new Rectangle(Point.Empty, bitmap.Size), ImageLockMode.ReadOnly,
                    PixelFormat.Format32bppArgb);
                if (pixels.Stride <= 0) {
                    Trace.TraceInformation("WIC export requires top-down pixels; using GDI+.");
                    return false;
                }
                Check(Method<NativeCreateObject>(factory, 14)(factory, out stream));
                Check(Method<NativeOpenFile>(stream, 15)(stream, path, WriteAccess));
                Check(Method<NativeInitializeEncoder>(encoder, 3)(encoder, stream, EncoderNoCache));
                Check(Method<NativeCreateFrame>(encoder, 10)(encoder, out frame, out properties));
                Check(Method<NativeSetObject>(frame, 3)(frame, properties));
                Check(Method<NativeSetSize>(frame, 4)(frame, (uint)bitmap.Width, (uint)bitmap.Height));
                bool gif = format.Guid == ImageFormat.Gif.Guid;
                bool alpha = Image.IsAlphaPixelFormat(bitmap.PixelFormat)
                    && HasTransparency(pixels, bitmap.Width, bitmap.Height);
                bool preserveAlpha = alpha
                    && (format.Guid == ImageFormat.Png.Guid || format.Guid == ImageFormat.Tiff.Guid);
                Guid pixelFormat;
                Dictionary<uint, byte> indices = null;
                uint dither = 0;
                if (gif) {
                    pixelFormat = Indexed8;
                    Check(Method<NativeCreateObject>(factory, 9)(factory, out palette));
                    uint[] colors = GetExactColors(pixels, bitmap.Width, bitmap.Height, out indices);
                    if (colors != null) {
                        Check(Method<NativeSetPalette>(palette, 4)(palette, colors, (uint)colors.Length));
                    } else {
                        source = CreateBitmap(factory, pixels, bitmap.Width, bitmap.Height);
                        Check(Method<NativeBuildPalette>(palette, 5)(palette, source, 256, alpha));
                        dither = ErrorDiffusion;
                    }
                } else {
                    Check(Method<NativeSetResolution>(frame, 5)(frame, 96, 96));
                    pixelFormat = preserveAlpha ? Bgra32 : Bgr24;
                    source = CreateBitmap(factory, pixels, bitmap.Width, bitmap.Height);
                }
                Check(Method<NativeSetPixelFormat>(frame, 6)(frame, ref pixelFormat));
                if (gif && pixelFormat != Indexed8) {
                    Check(UnsupportedPixelFormat);
                }
                if (preserveAlpha && pixelFormat != Bgra32 && pixelFormat != Rgba32) {
                    Check(UnsupportedPixelFormat);
                }
                if (gif) {
                    Check(Method<NativeSetObject>(frame, 8)(frame, palette));
                    if (alpha) {
                        SetGifTransparency(frame, palette);
                    }
                }
                if (gif && indices != null) {
                    WriteIndexedPixels(frame, pixels, bitmap.Width, bitmap.Height, indices);
                } else {
                    Check(Method<NativeCreateObject>(factory, 10)(factory, out converter));
                    Check(Method<NativeConvert>(converter, 8)(converter, source, ref pixelFormat, dither,
                        palette, gif ? 50 : 0, 0));
                    Check(Method<NativeWriteSource>(frame, 11)(frame, converter, IntPtr.Zero));
                }
                Check(Method<NativeCommit>(frame, 12)(frame));
                Check(Method<NativeCommit>(encoder, 11)(encoder));
                return true;
            } finally {
                Release(ref converter);
                Release(ref palette);
                Release(ref source);
                Release(ref properties);
                Release(ref frame);
                Release(ref encoder);
                Release(ref stream);
                if (pixels != null) {
                    bitmap.UnlockBits(pixels);
                }
            }
        }

        /// <summary>
        /// Copies the locked BGRA pixels into a native source for conversion or palette optimization.
        /// </summary>
        private static IntPtr CreateBitmap(IntPtr factory, BitmapData pixels, int width, int height) {
            Guid format = Bgra32;
            IntPtr source;
            Check(Method<NativeCreateBitmap>(factory, 20)(factory, (uint)width, (uint)height, ref format,
                (uint)pixels.Stride, checked((uint)(pixels.Stride * height)), pixels.Scan0, out source));
            return source;
        }

        /// <summary>
        /// Declares the transparent GIF palette entry in the frame's graphics control extension.
        /// </summary>
        private static void SetGifTransparency(IntPtr frame, IntPtr palette) {
            uint[] colors = new uint[256];
            uint count;
            Check(Method<NativeGetColors>(palette, 9)(palette, (uint)colors.Length, colors, out count));
            for (int index = 0; index < count; index++) {
                if ((colors[index] & 0xFF000000) != 0) {
                    continue;
                }
                IntPtr metadata;
                Check(Method<NativeCreateObject>(frame, 13)(frame, out metadata));
                try {
                    NativeVariant enabled = new NativeVariant { Type = 11, Value = -1 };
                    Check(Method<NativeSetMetadata>(metadata, 7)(metadata,
                        "/grctlext/TransparencyFlag", ref enabled));
                    NativeVariant transparent = new NativeVariant { Type = 17, Value = index };
                    Check(Method<NativeSetMetadata>(metadata, 7)(metadata,
                        "/grctlext/TransparentColorIndex", ref transparent));
                } finally {
                    Release(ref metadata);
                }
                return;
            }
        }

        /// <summary>
        /// Preserves exact opaque colors and binary transparency when the image fits in a GIF palette.
        /// </summary>
        /// <returns>The exact palette, or null when an optimized palette is needed.</returns>
        private static uint[] GetExactColors(BitmapData pixels, int width, int height,
                out Dictionary<uint, byte> indices) {
            indices = new Dictionary<uint, byte>();
            List<uint> colors = new List<uint>();
            int[] row = new int[width];
            for (int y = 0; y < height; y++) {
                Marshal.Copy(new IntPtr(pixels.Scan0.ToInt64() + (long)y * pixels.Stride), row, 0, width);
                for (int x = 0; x < width; x++) {
                    uint color = GetGifColor(row[x]);
                    if (!indices.ContainsKey(color)) {
                        if (colors.Count == 256) {
                            indices = null;
                            return null;
                        }
                        indices.Add(color, (byte)colors.Count);
                        colors.Add(color);
                    }
                }
            }
            return colors.ToArray();
        }

        /// <summary>
        /// Writes exact palette indexes in the common writer's bounded scanline batches.
        /// </summary>
        private static void WriteIndexedPixels(IntPtr frame, BitmapData pixels, int width, int height,
                Dictionary<uint, byte> indices) {
            int batchHeight = Math.Min(height, Math.Max(1, 65536 / width));
            byte[] output = new byte[checked(width * batchHeight)];
            int[] row = new int[width];
            NativeWritePixels write = Method<NativeWritePixels>(frame, 10);
            for (int y = 0; y < height;) {
                int rows = Math.Min(batchHeight, height - y);
                for (int offset = 0; offset < rows; offset++) {
                    IntPtr scanline = new IntPtr(pixels.Scan0.ToInt64() + (long)(y + offset) * pixels.Stride);
                    Marshal.Copy(scanline, row, 0, width);
                    for (int x = 0; x < width; x++) {
                        output[offset * width + x] = indices[GetGifColor(row[x])];
                    }
                }
                Check(write(frame, (uint)rows, (uint)width, (uint)(rows * width), output));
                y += rows;
            }
        }

        /// <summary>
        /// Maps source alpha to GIF's binary transparency while retaining every opaque RGB value.
        /// </summary>
        private static uint GetGifColor(int pixel) {
            uint color = unchecked((uint)pixel);
            return color < 0x80000000 ? 0 : color | 0xFF000000;
        }

        /// <summary>
        /// Detects meaningful alpha before selecting the RGB or alpha-preserving output format.
        /// </summary>
        private static bool HasTransparency(BitmapData pixels, int width, int height) {
            int[] row = new int[width];
            for (int y = 0; y < height; y++) {
                Marshal.Copy(new IntPtr(pixels.Scan0.ToInt64() + (long)y * pixels.Stride), row, 0, width);
                for (int x = 0; x < width; x++) {
                    if ((unchecked((uint)row[x]) & 0xFF000000) != 0xFF000000) {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Binds the declared delegate to a method in a native interface's vtable.
        /// </summary>
        private static T Method<T>(IntPtr pointer, int slot) where T : class {
            IntPtr table = Marshal.ReadIntPtr(pointer);
            IntPtr method = Marshal.ReadIntPtr(table, slot * IntPtr.Size);
            return (T)(object)Marshal.GetDelegateForFunctionPointer(method, typeof(T));
        }

        /// <summary>
        /// Reports a failed native encoder operation with its original HRESULT.
        /// </summary>
        private static void Check(int result) {
            if (result < 0) {
                Marshal.ThrowExceptionForHR(result);
            }
        }

        /// <summary>
        /// Releases an owned native interface and clears its pointer.
        /// </summary>
        private static void Release(ref IntPtr pointer) {
            if (pointer != IntPtr.Zero) {
                Marshal.Release(pointer);
                pointer = IntPtr.Zero;
            }
        }
    }
}
