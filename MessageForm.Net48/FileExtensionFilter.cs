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
 * Last modified for version 1.1.1.1
 */

using System;
using System.Collections.Generic;
using System.IO;

namespace FortSoft.Tools {

    /// <summary>
    /// Builds image save filters independently of application settings and native codec locations.
    /// </summary>
    public class FileExtensionFilter {

        /// <summary>
        /// Stores the display filters for the supported image extensions.
        /// </summary>
        private Dictionary<string, string> filters;

        /// <summary>
        /// Stores the current file-dialog filter index.
        /// </summary>
        private int filterIndex;

        /// <summary>
        /// Stores the image format descriptions returned to the file dialog.
        /// </summary>
        private string[] imageTypeFilter;

        /// <summary>
        /// Creates the image filters with optional WebP support supplied by the caller.
        /// </summary>
        public FileExtensionFilter(int defaultFilterIndex, bool includeWebP = true) {
            filters = new Dictionary<string, string>(6);
            filters.Add(".bmp", "Windows Bitmap BMP (*.bmp)|*.bmp");
            filters.Add(".gif", "CompuServe GIF 89a (*.gif)|*.gif");
            filters.Add(".jpg", "JPEG File Interchange Format (*.jpg)|*.jpg");
            filters.Add(".png", "Portable Network Graphics PNG (*.png)|*.png");
            filters.Add(".tif", "Tagged Image File Format TIFF (*.tif)|*.tif");
            filters.Add(".webp", "Google WebP (*.webp)|*.webp");

            List<string> imageTypes = new List<string> {
                filters[".bmp"],
                filters[".gif"],
                filters[".jpg"],
                filters[".png"],
                filters[".tif"]
            };
            if (includeWebP) {
                imageTypes.Add(filters[".webp"]);
            }
            imageTypeFilter = imageTypes.ToArray();
            filterIndex = defaultFilterIndex;
        }

        /// <summary>
        /// Returns the complete filter string for the enabled image formats.
        /// </summary>
        public string GetFilter() {
            return string.Join("|", imageTypeFilter);
        }

        /// <summary>
        /// Returns the filter associated with an image extension.
        /// </summary>
        public string GetFilter(string extension) {
            return filters[extension];
        }

        /// <summary>
        /// Returns the current one-based filter selection.
        /// </summary>
        public int GetFilterIndex() {
            return filterIndex;
        }

        /// <summary>
        /// Changes the selection only when the index identifies an enabled image format.
        /// </summary>
        public void SetFilterIndex(int filterIndex) {
            if (filterIndex > 0 && filterIndex <= imageTypeFilter.Length) {
                this.filterIndex = filterIndex;
            }
        }

        /// <summary>
        /// Selects the format matching a supported output file extension.
        /// </summary>
        internal void SetFilterForPath(string path) {
            string extension = Path.GetExtension(path).ToLowerInvariant();
            string filter;
            if (filters.TryGetValue(extension, out filter)) {
                SetFilterIndex(Array.IndexOf(imageTypeFilter, filter) + 1);
            }
        }
    }
}
