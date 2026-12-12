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
using System.Diagnostics;
using System.Drawing.Printing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml;

namespace FortSoft.Tools {
    public static class PrintSettings {

#if NET48
        /// <summary>
        /// Creates print settings with explicitly enabled persistence for the named application profile.
        /// </summary>
        /// <param name="name">The persistent profile name for this application window.</param>
        /// <returns>A print settings instance that restores and saves the selected profile.</returns>
        public static Print Create(string name) {
            Print settings = new Print();
            if (System.ComponentModel.LicenseManager.UsageMode
                    == System.ComponentModel.LicenseUsageMode.Designtime) {
                return settings;
            }
            PrinterSettings printer;
            PageSettings page;
            bool configured;
            int[] modernOptions;
            settings.GetSettings(out printer, out page, out configured);
            if (Load(name, ref printer, ref page, out modernOptions)) {
                settings.SetSettings(printer, page, modernOptions);
            }
            settings.SettingsChanged += new EventHandler((sender, e) => {
                Print current = (Print)sender;
                PrinterSettings selectedPrinter;
                PageSettings selectedPage;
                bool selectedConfigured;
                int[] selectedOptions;
                current.GetSettings(out selectedPrinter, out selectedPage, out selectedConfigured,
                    out selectedOptions);
                Save(name, selectedPrinter, selectedPage, selectedOptions);
            });
            return settings;
        }
#endif

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GlobalAlloc(uint flags, UIntPtr size);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GlobalLock(IntPtr memory);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GlobalUnlock(IntPtr memory);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern UIntPtr GlobalSize(IntPtr memory);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GlobalFree(IntPtr memory);

        public static bool Load(string name, ref PrinterSettings printer, ref PageSettings page,
                out int[] modernOptions) {
            modernOptions = null;
            if (string.IsNullOrEmpty(name)) {
                return false;
            }
            try {
                using (PersistentSettings storage = new PersistentSettings()) {
                    storage.Error += new EventHandler<PersistentSettingsEventArgs>(OnStorageError);
                    string xml = storage.Load("Printing." + name, string.Empty);
                    if (xml.Length == 0) {
                        return false;
                    }
                    PrinterSettings restoredPrinter;
                    PageSettings restoredPage;
                    Deserialize(xml, out restoredPrinter, out restoredPage, out modernOptions);
                    printer = restoredPrinter;
                    page = restoredPage;
                    return true;
                }
            } catch (Exception exception) {
                Trace.TraceError("Loading print settings {0} failed: {1}", name, exception);
                return false;
            }
        }

        public static void Save(string name, PrinterSettings printer, PageSettings page,
                int[] modernOptions) {
            if (string.IsNullOrEmpty(name)) {
                return;
            }
            try {
                string xml = Serialize(printer, page, modernOptions);
                using (PersistentSettings storage = new PersistentSettings()) {
                    storage.Error += new EventHandler<PersistentSettingsEventArgs>(OnStorageError);
                    storage.Save("Printing." + name, xml);
                }
            } catch (Exception exception) {
                Trace.TraceError("Saving print settings {0} failed: {1}", name, exception);
            }
        }

        private static void OnStorageError(object sender, PersistentSettingsEventArgs e) {
            Trace.TraceError("Accessing persistent print settings failed: {0}", e.Exception);
        }

        public static string Serialize(PrinterSettings printer, PageSettings page, int[] modernOptions) {
            XmlDocument document = new XmlDocument();
            XmlElement root = document.CreateElement("PrintSettings");
            document.AppendChild(root);
            root.SetAttribute("Printer", printer.PrinterName);
            root.SetAttribute("DeviceMode", Convert.ToBase64String(ReadDeviceMode(printer, page)));
            root.SetAttribute("Landscape", XmlConvert.ToString(page.Landscape));
            root.SetAttribute("Color", XmlConvert.ToString(page.Color));
            root.SetAttribute("PaperName", page.PaperSize.PaperName);
            SetInteger(root, "PaperKind", page.PaperSize.RawKind);
            SetInteger(root, "PaperWidth", page.PaperSize.Width);
            SetInteger(root, "PaperHeight", page.PaperSize.Height);
            root.SetAttribute("PaperSourceName", page.PaperSource.SourceName);
            SetInteger(root, "PaperSourceKind", page.PaperSource.RawKind);
            SetInteger(root, "ResolutionKind", (int)page.PrinterResolution.Kind);
            SetInteger(root, "ResolutionX", page.PrinterResolution.X);
            SetInteger(root, "ResolutionY", page.PrinterResolution.Y);
            SetInteger(root, "Copies", printer.Copies);
            SetInteger(root, "Duplex", (int)printer.Duplex);
            root.SetAttribute("Collate", XmlConvert.ToString(printer.Collate));
            SetInteger(root, "Left", page.Margins.Left);
            SetInteger(root, "Right", page.Margins.Right);
            SetInteger(root, "Top", page.Margins.Top);
            SetInteger(root, "Bottom", page.Margins.Bottom);
            SetInteger(root, "FromPage", printer.FromPage);
            SetInteger(root, "ToPage", printer.ToPage);
            SetInteger(root, "MinimumPage", printer.MinimumPage);
            SetInteger(root, "MaximumPage", printer.MaximumPage);
            SetInteger(root, "PrintRange", (int)printer.PrintRange);
            root.SetAttribute("PrintToFile", XmlConvert.ToString(printer.PrintToFile));
            root.SetAttribute("PrintFileName", printer.PrintFileName ?? string.Empty);
            if (modernOptions != null) {
                foreach (int value in modernOptions) {
                    XmlElement option = document.CreateElement("ModernOption");
                    option.InnerText = XmlConvert.ToString(value);
                    root.AppendChild(option);
                }
            }
            return document.OuterXml;
        }

        public static void Deserialize(string xml, out PrinterSettings printer, out PageSettings page,
                out int[] modernOptions) {
            XmlDocument document = new XmlDocument();
            document.XmlResolver = null;
            document.LoadXml(xml);
            XmlElement root = document.DocumentElement;
            if (root == null || root.Name != "PrintSettings") {
                throw new XmlException("Invalid print settings document.");
            }
            printer = new PrinterSettings();
            printer.PrinterName = root.GetAttribute("Printer");
            if (!printer.IsValid) {
                throw new InvalidPrinterException(printer);
            }
            page = new PageSettings(printer);
            RestoreDeviceMode(Convert.FromBase64String(root.GetAttribute("DeviceMode")), printer, page);
            page.Landscape = XmlConvert.ToBoolean(root.GetAttribute("Landscape"));
            page.Color = XmlConvert.ToBoolean(root.GetAttribute("Color"));
            page.PaperSize = new PaperSize(root.GetAttribute("PaperName"), GetInteger(root, "PaperWidth"),
                GetInteger(root, "PaperHeight")) { RawKind = GetInteger(root, "PaperKind") };
            page.PaperSource = new PaperSource {
                SourceName = root.GetAttribute("PaperSourceName"),
                RawKind = GetInteger(root, "PaperSourceKind")
            };
            page.PrinterResolution = new PrinterResolution {
                Kind = (PrinterResolutionKind)GetInteger(root, "ResolutionKind"),
                X = GetInteger(root, "ResolutionX"),
                Y = GetInteger(root, "ResolutionY")
            };
            printer.Copies = checked((short)GetInteger(root, "Copies"));
            printer.Duplex = (Duplex)GetInteger(root, "Duplex");
            printer.Collate = XmlConvert.ToBoolean(root.GetAttribute("Collate"));
            page.Margins = new Margins(GetInteger(root, "Left"), GetInteger(root, "Right"),
                GetInteger(root, "Top"), GetInteger(root, "Bottom"));
            printer.MinimumPage = GetInteger(root, "MinimumPage");
            printer.MaximumPage = GetInteger(root, "MaximumPage");
            printer.FromPage = GetInteger(root, "FromPage");
            printer.ToPage = GetInteger(root, "ToPage");
            printer.PrintRange = (PrintRange)GetInteger(root, "PrintRange");
            printer.PrintToFile = XmlConvert.ToBoolean(root.GetAttribute("PrintToFile"));
            string fileName = root.GetAttribute("PrintFileName");
            if (fileName.Length > 0) {
                printer.PrintFileName = fileName;
            }
            XmlNodeList options = root.SelectNodes("ModernOption");
            if (options.Count != 0 && options.Count != 11) {
                throw new XmlException("The saved modern print settings are incomplete.");
            }
            modernOptions = options.Count == 0 ? null : new int[options.Count];
            for (int index = 0; index < options.Count; index++) {
                modernOptions[index] = XmlConvert.ToInt32(options[index].InnerText);
            }
        }

        private static void SetInteger(XmlElement element, string name, int value) {
            element.SetAttribute(name, value.ToString(CultureInfo.InvariantCulture));
        }

        private static int GetInteger(XmlElement element, string name) {
            return XmlConvert.ToInt32(element.GetAttribute(name));
        }

        private static byte[] ReadDeviceMode(PrinterSettings printer, PageSettings page) {
            IntPtr mode = printer.GetHdevmode(page);
            try {
                int length = checked((int)GlobalSize(mode).ToUInt64());
                byte[] bytes = new byte[length];
                IntPtr pointer = GlobalLock(mode);
                if (pointer == IntPtr.Zero) {
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                }
                try {
                    Marshal.Copy(pointer, bytes, 0, bytes.Length);
                } finally {
                    GlobalUnlock(mode);
                }
                return bytes;
            } finally {
                GlobalFree(mode);
            }
        }

        private static void RestoreDeviceMode(byte[] bytes, PrinterSettings printer, PageSettings page) {
            if (bytes.Length < 220) {
                throw new XmlException("The saved printer device mode is incomplete.");
            }
            int size = BitConverter.ToUInt16(bytes, 68) + BitConverter.ToUInt16(bytes, 70);
            if (size > bytes.Length || BitConverter.ToUInt16(bytes, 68) < 220) {
                throw new XmlException("The saved printer device mode has an invalid size.");
            }
            IntPtr mode = GlobalAlloc(0x0042, new UIntPtr((uint)bytes.Length));
            if (mode == IntPtr.Zero) {
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
            }
            try {
                IntPtr pointer = GlobalLock(mode);
                if (pointer == IntPtr.Zero) {
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                }
                try {
                    Marshal.Copy(bytes, 0, pointer, bytes.Length);
                    printer.SetHdevmode(mode);
                    page.SetHdevmode(mode);
                } finally {
                    GlobalUnlock(mode);
                }
            } finally {
                GlobalFree(mode);
            }
        }
    }
}
