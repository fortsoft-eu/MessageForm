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

using FortSoft.Tools;
using System;
using System.Collections;
using System.Text;

namespace MessageForm {

    /// <summary>
    /// Stores the demo options and loads or saves their registry representation.
    /// </summary>
    public sealed class Settings : IDisposable {

        /// <summary>
        /// Reads and writes the application&apos;s packed values and individual registry settings.
        /// </summary>
        private PersistentSettings persistentSettings;

        /// <summary>
        /// Occurs after the current application settings have been written successfully.
        /// </summary>
        public event EventHandler Saved;

        /// <summary>
        /// Creates the settings provider and optionally loads the saved demo preferences.
        /// </summary>
        /// <param name="load">Whether to load saved values instead of retaining the initial defaults.</param>
        public Settings(bool load = true) {
            persistentSettings = new PersistentSettings();
            if (load) {
                Load();
            }
        }

        /// <summary>
        /// Gets or sets whether the sample dialog is centered on the screen.
        /// </summary>
        public bool BoxCenterScreen { get; set; }

        /// <summary>
        /// Gets or sets whether the application automatically checks for available updates.
        /// </summary>
        public bool CheckForUpdates { get; set; } = true;

        /// <summary>
        /// Gets or sets whether the application disables WinForms visual styles at startup.
        /// </summary>
        public bool DisableThemes { get; set; }

        /// <summary>
        /// Gets or sets whether the sample dialog includes its Help button.
        /// </summary>
        public bool DisplayHelpButton { get; set; }

        /// <summary>
        /// Gets or sets whether the main window starts centered instead of restoring its saved position.
        /// </summary>
        public bool MainFormCenterScreen { get; set; }

        /// <summary>
        /// Gets or sets the system or local appearance used by dialog previews and exported images.
        /// </summary>
        internal DialogFrame.Mode DialogAppearance { get; set; }

        /// <summary>
        /// Gets or sets whether the sample dialog uses the configured maximum text width.
        /// </summary>
        public bool SetMaximumWidth { get; set; }

        /// <summary>
        /// Gets or sets whether the sample dialog disables message-text wrapping.
        /// </summary>
        public bool SetNoWrap { get; set; }

        /// <summary>
        /// Gets or sets whether the main window is supplied as the sample dialog&apos;s owner.
        /// </summary>
        public bool SetParentForm { get; set; } = true;

        /// <summary>
        /// Gets or sets whether the demo displays the standard Windows MessageBox.
        /// </summary>
        public bool ShowMessageBox { get; set; }

        /// <summary>
        /// Gets or sets whether update notifications appear only in the status bar.
        /// </summary>
        public bool StatusBarNotifOnly { get; set; }

        /// <summary>
        /// Gets or sets whether the sample message text uses the application&apos;s custom context menu.
        /// </summary>
        public bool UseCustomMenu { get; set; } = true;

        /// <summary>
        /// Gets or sets whether the custom context menu uses ContextMenuStrip rather than ContextMenu.
        /// </summary>
        public bool UseContextMenuStrip { get; set; } = true;

        /// <summary>
        /// Gets or sets the selected message-dialog button arrangement.
        /// </summary>
        public int ButtonsIndex { get; set; }

        /// <summary>
        /// Gets or sets the selected default button in the sample dialog.
        /// </summary>
        public int DefaultButtonIndex { get; set; }

        /// <summary>
        /// Gets or sets the main-window Escape action: 0 does nothing, 1 closes, and 2 minimizes.
        /// </summary>
        public int EscapeFunction { get; set; } = 1;

        /// <summary>
        /// Gets or sets the last selected image-format filter in the export dialog.
        /// </summary>
        public int ExtensionFilterIndex { get; set; } = 4;

        /// <summary>
        /// Gets or sets the selected icon for the sample message dialog.
        /// </summary>
        public int IconIndex { get; set; }

        /// <summary>
        /// Gets or sets the maximum message-text width used when the width option is enabled.
        /// </summary>
        public int MaximumWidth { get; set; }

        /// <summary>
        /// Gets or sets the caption displayed by the sample dialog.
        /// </summary>
        public string Caption { get; set; } = Localization.GetText("DummyCaption");

        /// <summary>
        /// Gets or sets the saved application language, initially selected from the system language.
        /// </summary>
        public string Language { get; set; } = Localization.GetSystemLanguage();

        /// <summary>
        /// Gets or sets the last directory used to save an exported dialog image.
        /// </summary>
        public string LastExportDirectory { get; set; }

        /// <summary>
        /// Gets or sets the message text displayed by the sample dialog.
        /// </summary>
        public string Text { get; set; } = Localization.GetText("DummyText");

        /// <summary>
        /// Restores packed flags, selected options, language, and text from the application registry
        /// settings.
        /// </summary>
        private void Load() {
            IntToBitSettings(persistentSettings.Load("BitSettings", BitSettingsToInt()));
            IntToByteSettings(persistentSettings.Load("ByteSettings", ByteSettingsToInt()));
            IntToWordSettings(persistentSettings.Load("WordSettings", WordSettingsToInt()));
            UseCustomMenu = persistentSettings.Load("UseCustomMenu", UseCustomMenu);
            UseContextMenuStrip = persistentSettings.Load("UseContextMenuStrip", UseContextMenuStrip);
            Language = persistentSettings.Load("Language", Language);
            int appearance = persistentSettings.Load("DialogAppearance", (int)DialogAppearance);
            if (appearance >= (int)DialogFrame.Mode.System
                    && appearance <= (int)DialogFrame.Mode.WindowsClassic) {
                DialogAppearance = (DialogFrame.Mode)appearance;
            }
            Caption = persistentSettings.Load("Caption", Caption);
            LastExportDirectory = persistentSettings.Load("LastExportDir", LastExportDirectory);
            Text = persistentSettings.Load("Text", Text);
        }

        /// <summary>
        /// Writes the current demo options to the registry and raises the Saved event.
        /// </summary>
        public void Save() {
            persistentSettings.Save("BitSettings", BitSettingsToInt());
            persistentSettings.Save("ByteSettings", ByteSettingsToInt());
            persistentSettings.Save("WordSettings", WordSettingsToInt());
            persistentSettings.Save("UseCustomMenu", UseCustomMenu);
            persistentSettings.Save("UseContextMenuStrip", UseContextMenuStrip);
            persistentSettings.Save("Language", Language);
            persistentSettings.Save("DialogAppearance", (int)DialogAppearance);
            persistentSettings.Save("Caption", Caption);
            persistentSettings.Save("LastExportDir", LastExportDirectory);
            persistentSettings.Save("Text", Text);
            Saved?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Restores the Boolean demo, theme, startup, and update options from their packed integer.
        /// </summary>
        private void IntToBitSettings(int i) {
            BitArray bitArray = new BitArray(new int[] { i });
            bool[] bitSettings = new bool[bitArray.Count];
            bitArray.CopyTo(bitSettings, 0);
            i = bitSettings.Length - 21;
            ShowMessageBox = bitSettings[--i];
            SetParentForm = bitSettings[--i];
            SetNoWrap = bitSettings[--i];
            SetMaximumWidth = bitSettings[--i];
            DisplayHelpButton = bitSettings[--i];
            BoxCenterScreen = bitSettings[--i];
            MainFormCenterScreen = bitSettings[--i];
            DisableThemes = bitSettings[--i];
            StatusBarNotifOnly = bitSettings[1];
            CheckForUpdates = bitSettings[0];
        }

        /// <summary>
        /// Packs the Boolean demo, theme, startup, and update options into their registry integer.
        /// </summary>
        private int BitSettingsToInt() {
            StringBuilder stringBuilder = new StringBuilder(string.Empty.PadRight(21, Constants.Zero))
                .Append(ShowMessageBox ? 1 : 0)
                .Append(SetParentForm ? 1 : 0)
                .Append(SetNoWrap ? 1 : 0)
                .Append(SetMaximumWidth ? 1 : 0)
                .Append(DisplayHelpButton ? 1 : 0)
                .Append(BoxCenterScreen ? 1 : 0)
                .Append(MainFormCenterScreen ? 1 : 0)
                .Append(DisableThemes ? 1 : 0)
                .Append(Constants.Zero)
                .Append(StatusBarNotifOnly ? 1 : 0)
                .Append(CheckForUpdates ? 1 : 0);
            return Convert.ToInt32(stringBuilder.ToString(), 2);
        }

        /// <summary>
        /// Restores icon, button, default-button, and Escape selections from four packed bytes.
        /// </summary>
        private void IntToByteSettings(int i) {
            byte[] bytes = IntToByteArray(i);
            IconIndex = bytes[0];
            ButtonsIndex = bytes[1];
            DefaultButtonIndex = bytes[2];
            EscapeFunction = bytes[3];
        }

        /// <summary>
        /// Packs icon, button, default-button, and Escape selections into one registry integer.
        /// </summary>
        private int ByteSettingsToInt() {
            byte[] bytes = new byte[] {
                (byte)IconIndex,
                (byte)ButtonsIndex,
                (byte)DefaultButtonIndex,
                (byte)EscapeFunction
            };
            return ByteArrayToInt(bytes);
        }

        /// <summary>
        /// Restores the export-format filter and maximum message width from two packed unsigned values.
        /// </summary>
        private void IntToWordSettings(int i) {
            ushort[] values = IntToUShortArray(i);
            ExtensionFilterIndex = values[0];
            MaximumWidth = values[1];
        }

        /// <summary>
        /// Packs the export-format filter and maximum message width into one registry integer.
        /// </summary>
        private int WordSettingsToInt() {
            ushort[] values = new ushort[] {
                (ushort)ExtensionFilterIndex,
                (ushort)MaximumWidth
            };
            return UShortArrayToInt(values);
        }

        /// <summary>
        /// Records whether visual styles are active in the current process; this value is not persisted.
        /// </summary>
        public bool RenderWithVisualStyles { get; set; }

        /// <summary>
        /// Deletes the application&apos;s saved registry settings.
        /// </summary>
        public void Clear() => persistentSettings.Clear();

        /// <summary>
        /// Releases the registry-settings provider.
        /// </summary>
        public void Dispose() => persistentSettings.Dispose();

        /// <summary>
        /// Converts four saved bytes to their packed integer while accounting for the machine&apos;s byte
        /// order.
        /// </summary>
        /// <param name="bytes">Byte array.</param>
        /// <returns>An integer value to store in the Windows registry.</returns>
        public static int ByteArrayToInt(byte[] bytes) {
            if (!BitConverter.IsLittleEndian) {
                Array.Reverse(bytes);
            }
            return BitConverter.ToInt32(bytes, 0);
        }

        /// <summary>
        /// Returns the four saved bytes represented by the packed integer.
        /// </summary>
        /// <param name="val">An integer value stored in the registry.</param>
        public static byte[] IntToByteArray(int val) {
            byte[] bytes = BitConverter.GetBytes(val);
            if (!BitConverter.IsLittleEndian) {
                Array.Reverse(bytes);
            }
            return bytes;
        }

        /// <summary>
        /// Packs two unsigned 16-bit settings into one integer using the established registry layout.
        /// </summary>
        /// <param name="values">An array of ushort values.</param>
        /// <returns>An integer value to store in the Windows registry.</returns>
        public static int UShortArrayToInt(ushort[] values) {
            byte[] bytes = new byte[4];
            Array.Copy(BitConverter.GetBytes(values[0]), 0, bytes, BitConverter.IsLittleEndian ? 0 : 2, 2);
            Array.Copy(BitConverter.GetBytes(values[1]), 0, bytes, BitConverter.IsLittleEndian ? 2 : 0, 2);
            return BitConverter.ToInt32(bytes, 0);
        }

        /// <summary>
        /// Restores two unsigned 16-bit settings from the established packed registry layout.
        /// </summary>
        /// <param name="val">An integer value stored in the registry.</param>
        public static ushort[] IntToUShortArray(int val) {
            byte[] bytes = BitConverter.GetBytes(val);
            return new ushort[] {
                BitConverter.ToUInt16(bytes, BitConverter.IsLittleEndian ? 0 : 2),
                BitConverter.ToUInt16(bytes, BitConverter.IsLittleEndian ? 2 : 0)
            };
        }
    }
}
