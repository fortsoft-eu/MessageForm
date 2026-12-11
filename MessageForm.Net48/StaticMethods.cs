/**
 * This is open-source software licensed under the terms of the MIT License.
 *
 * Copyright (c) 2020-2023 Petr Červinka - FortSoft <cervinka@fortsoft.eu>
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
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WebPWrapper;

namespace MessageForm {

    /// <summary>
    /// Provides compatibility, command-line quoting, and image helpers for the demo.
    /// </summary>
    public static class StaticMethods {

        /// <summary>
        /// Checks for a null string or a string that is empty after trimming.
        /// </summary>
        /// <returns>True if the supplied value is null, empty, or only whitespace.</returns>
        public static bool IsNullOrWhiteSpace(string value) {
            return value == null || value.Trim().Length == 0;
        }

        /// <summary>
        /// Appends one C# indentation level to the supplied builder.
        /// </summary>
        /// <param name="stringBuilder">The builder to extend with indentation.</param>
        /// <returns>The supplied builder after adding one indentation level.</returns>
        public static StringBuilder AppendIndent(StringBuilder stringBuilder) {
            for (int i = 0; i < Constants.Indentation; i++) {
                stringBuilder.Append(Constants.Space);
            }
            return stringBuilder;
        }

        /// <summary>
        /// Quotes an argument and escapes quotation marks and trailing backslashes.
        /// </summary>
        /// <param name="argument">The argument to quote for the command line.</param>
        /// <returns>The quoted text for use as one command-line argument.</returns>
        public static string EscapeArgument(string argument) {
            argument = Regex.Replace(argument, @"(\\*)" + Constants.QuotationMark, @"$1$1\"
                + Constants.QuotationMark);
            return Constants.QuotationMark + Regex.Replace(argument, @"(\\+)$", @"$1$1")
                + Constants.QuotationMark;
        }

        /// <summary>
        /// Renders a control to a bitmap and saves it in the requested image format.
        /// </summary>
        /// <param name="control">The control whose properties or contents are processed.</param>
        /// <param name="filePath">The path of the exported image.</param>
        public static void ExportAsImage(Control control, string filePath) {
            using (Bitmap bitmap = new Bitmap(control.Width, control.Height, PixelFormat.Format32bppArgb)) {
                control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                SaveBitmap(bitmap, filePath);
            }
        }

        /// <summary>
        /// Scales the graphic to fit the target canvas without enlarging it.
        /// </summary>
        /// <param name="graphicSize">The original graphic dimensions.</param>
        /// <param name="canvasSize">The available drawing area dimensions.</param>
        /// <returns>The dimensions to use when drawing the graphic.</returns>
        public static Size GetNewGraphicsSize(Size graphicSize, Size canvasSize) {
            bool rotate = IsGraphicsRotationNeeded(graphicSize, canvasSize);
            float ratio = 1f;
            float ratioWidth = graphicSize.Width / (float)(rotate ? canvasSize.Height : canvasSize.Width);
            float ratioHeight = graphicSize.Height / (float)(rotate ? canvasSize.Width : canvasSize.Height);
            float ratioMax = Math.Max(ratioWidth, ratioHeight);
            if (ratioMax > ratio) {
                ratio = ratioMax;
            }
            return new Size((int)Math.Floor(graphicSize.Width / ratio),
                (int)Math.Floor(graphicSize.Height / ratio));
        }

        /// <summary>
        /// Determines whether an oversized graphic should rotate to match the canvas orientation.
        /// </summary>
        /// <param name="graphicSize">The original graphic dimensions.</param>
        /// <param name="canvasSize">The available drawing area dimensions.</param>
        /// <returns>True if an oversized graphic needs to be rotated.</returns>
        public static bool IsGraphicsRotationNeeded(Size graphicSize, Size canvasSize) {
            if (graphicSize.Width <= 0
                    || graphicSize.Height <= 0
                    || canvasSize.Width <= 0
                    || canvasSize.Height <= 0) {
                return false;
            }
            if (graphicSize.Width / (float)graphicSize.Height == 1f
                    || canvasSize.Width / (float)canvasSize.Height == 1f) {
                return false;
            }
            if (graphicSize.Width < canvasSize.Width && graphicSize.Height < canvasSize.Height) {
                return false;
            }
            if (graphicSize.Width / (float)graphicSize.Height < 1f
                    && canvasSize.Width / (float)canvasSize.Height < 1f
                || graphicSize.Width / (float)graphicSize.Height > 1f
                    && canvasSize.Width / (float)canvasSize.Height > 1f) {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Encodes and saves the bitmap using the format selected by the file extension.
        /// </summary>
        /// <param name="bitmap">The bitmap to encode.</param>
        /// <param name="finePath">The output file name, including the desired format extension.</param>
        public static void SaveBitmap(Bitmap bitmap, string finePath) {
            ImageFormat format = ImageFormat.Png;
            switch (Path.GetExtension(finePath).ToLowerInvariant()) {
                case Constants.ExtensionBmp:
                    format = ImageFormat.Bmp;
                    break;
                case Constants.ExtensionGif:
                    format = ImageFormat.Gif;
                    break;
                case Constants.ExtensionJpg:
                    format = ImageFormat.Jpeg;
                    break;
                case Constants.ExtensionTif:
                    format = ImageFormat.Tiff;
                    break;
                case Constants.ExtensionWebP:
                    string directory = Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData);
                    directory = Path.Combine(Path.Combine(directory, Application.CompanyName),
                        Application.ProductName);
                    string libraryPath = Path.Combine(directory, "libwebp.dll");
                    PackedResource.Load(libraryPath);
                    File.WriteAllBytes(finePath, EncodeWebP(bitmap));
                    return;
            }
            if (!FortSoft.Tools.ImageEncoder.TrySave(bitmap, finePath, format)) {
                bitmap.Save(finePath, format);
            }
        }

        /// <summary>
        /// Adapts captured opaque 32-bit pixels to the formats accepted by the WebP wrapper.
        /// </summary>
        /// <param name="bitmap">The original captured image, which remains owned by the caller.</param>
        /// <returns>The losslessly encoded WebP bytes.</returns>
        private static byte[] EncodeWebP(Bitmap bitmap) {
            using (WebP webP = new WebP()) {
                if (bitmap.PixelFormat != PixelFormat.Format32bppRgb) {
                    return webP.EncodeLossless(bitmap);
                }
                using (Bitmap converted = new Bitmap(bitmap.Width, bitmap.Height,
                        PixelFormat.Format24bppRgb)) {
                    using (Graphics graphics = Graphics.FromImage(converted)) {
                        graphics.DrawImageUnscaled(bitmap, Point.Empty);
                    }
                    return webP.EncodeLossless(converted);
                }
            }
        }
    }
}
