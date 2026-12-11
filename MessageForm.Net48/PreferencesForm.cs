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
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MessageForm {

    /// <summary>
    /// Edits the demo's appearance, language, window behavior, and update preferences.
    /// </summary>
    public partial class PreferencesForm : Form {

        /// <summary>
        /// Represents the four edges of a rectangle passed to Windows.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRectangle {

            /// <summary>
            /// Stores the left, top, right and bottom values.
            /// </summary>
            public int Left, Top, Right, Bottom;
        }

        /// <summary>
        /// Represents the native combo box information returned by Windows.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct ComboInfo {

            /// <summary>
            /// Stores the size for the combo info.
            /// </summary>
            public int Size;

            /// <summary>
            /// Stores the item and button values.
            /// </summary>
            public NativeRectangle Item, Button;

            /// <summary>
            /// Stores the state for the combo info.
            /// </summary>
            public int State;

            /// <summary>
            /// Stores the combo, edit and list values.
            /// </summary>
            public IntPtr Combo, Edit, List;
        }

        /// <summary>
        /// Holds the language codes in the order shown in the selector.
        /// </summary>
        private readonly string[] languages = FortSoft.Tools.MessageForm.GetSupportedLanguages();

        /// <summary>
        /// Stores the application settings edited by the preferences dialog.
        /// </summary>
        private Settings settings;

        /// <summary>
        /// Stores the initial theme and main-window placement choices used for change detection.
        /// </summary>
        private bool disableThemes, mainFormCenterScreen;

        /// <summary>
        /// Retrieves the native text and button rectangles for a combo box.
        /// </summary>
        [DllImport("user32.dll")]
        private static extern bool GetComboBoxInfo(IntPtr window, ref ComboInfo info);

        /// <summary>
        /// Initializes the controls for editing demo preferences.
        /// </summary>
        public PreferencesForm() {
            InitializeComponent();
            using (Icon sized = new Icon(Program.WarningIcon, pictureBox.ClientSize)) {
                pictureBox.Image = sized.ToBitmap();
            }
            Disposed += new EventHandler(OnDisposed);
            Localization.Attach(this);
            foreach (string code in languages) {
                comboBoxLanguage.Items.Add(FortSoft.Tools.MessageForm.GetLanguageName(code));
            }
        }

        /// <summary>
        /// Releases the warning image owned by the preferences dialog.
        /// </summary>
        private void OnDisposed(object sender, EventArgs e) {
            pictureBox.Image?.Dispose();
        }

        /// <summary>
        /// Keeps the labels aligned with the native combo box text after layout changes.
        /// </summary>
        protected override void OnLayout(LayoutEventArgs e) {
            base.OnLayout(e);
            AlignChoiceLabels(this, EventArgs.Empty);
        }

        /// <summary>
        /// Refreshes the text alignment after theme and DPI changes.
        /// </summary>
        protected override void WndProc(ref Message message) {
            base.WndProc(ref message);
            if (message.Msg == 0x031A || message.Msg == 0x02E0 || message.Msg == 0x02E3) {
                AlignChoiceLabels(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Updates label alignment when the selectors create their native handles.
        /// </summary>
        private void AlignChoiceLabels(object sender, EventArgs e) {
            AlignChoiceLabel(labelLanguage, comboBoxLanguage);
        }

        /// <summary>
        /// Aligns the label with the combo box's native text rectangle.
        /// </summary>
        private static void AlignChoiceLabel(Label label, ComboBox comboBox) {
            if (label == null || comboBox == null || !comboBox.IsHandleCreated) {
                return;
            }
            ComboInfo info = new ComboInfo { Size = Marshal.SizeOf(typeof(ComboInfo)) };
            if (!GetComboBoxInfo(comboBox.Handle, ref info)) {
                throw new InvalidOperationException("Reading the combo box text rectangle failed.");
            }
            label.Top = comboBox.Top + info.Item.Top
                + (info.Item.Bottom - info.Item.Top - label.PreferredHeight) / 2;
        }

        /// <summary>
        /// Gets or sets whether saving the preferences requires an application restart.
        /// </summary>
        public bool RestartRequired { get; set; }

        /// <summary>
        /// Gets or sets the settings displayed in the preferences dialog.
        /// </summary>
        public Settings Settings {
            get {
                return settings;
            }
            set {
                settings = value;
                comboBoxLanguage.SelectedIndex = Array.IndexOf(languages, settings.Language);
                checkBox6.Checked = settings.MainFormCenterScreen;
                checkBox5.Checked = settings.EscapeFunction.Equals(1);
                checkBox1.Checked = settings.EscapeFunction.Equals(2);
                checkBox2.Checked = settings.DisableThemes;
                checkBox2.Visible = settings.DisableThemes || settings.RenderWithVisualStyles;
                checkBox3.Checked = settings.CheckForUpdates;
                checkBox4.Checked = settings.StatusBarNotifOnly;
                checkBox4.Enabled = checkBox3.Checked;
                disableThemes = settings.DisableThemes;
                mainFormCenterScreen = settings.MainFormCenterScreen;
                SetWarning();
            }
        }

        /// <summary>
        /// Enables the status-only update option when automatic checks are enabled.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnAutoUpdatesCheckedChanged(object sender, EventArgs e)
            => checkBox4.Enabled = checkBox3.Checked;

        /// <summary>
        /// Clears minimize-on-Escape when exit-on-Escape is selected.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnExitOnEscCheckedChanged(object sender, EventArgs e) {
            if (checkBox5.Checked) {
                checkBox1.Checked = false;
            }
        }

        /// <summary>
        /// Clears exit-on-Escape when minimize-on-Escape is selected.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnMinimizeOnEscCheckedChanged(object sender, EventArgs e) {
            if (checkBox1.Checked) {
                checkBox5.Checked = false;
            }
        }

        /// <summary>
        /// Copies the selected preferences to the settings object and closes the dialog.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Save(object sender, EventArgs e) {
            settings.Language = languages[comboBoxLanguage.SelectedIndex];
            settings.MainFormCenterScreen = checkBox6.Checked;
            settings.EscapeFunction = checkBox1.Checked ? 2 : checkBox5.Checked ? 1 : 0;
            settings.DisableThemes = checkBox2.Checked;
            settings.CheckForUpdates = checkBox3.Checked;
            settings.StatusBarNotifOnly = checkBox4.Checked;
            settings.Save();
            RestartRequired = !settings.DisableThemes.Equals(disableThemes)
                || !settings.MainFormCenterScreen.Equals(mainFormCenterScreen)
                    && settings.MainFormCenterScreen;
            DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// Updates the restart warning for the current theme and window placement choices.
        /// </summary>
        private void SetWarning() {
            if ((settings.DisableThemes || settings.RenderWithVisualStyles)
                        && (checkBox2.Checked && Application.RenderWithVisualStyles
                            || !checkBox2.Checked && !Application.RenderWithVisualStyles)
                    || !checkBox6.Checked.Equals(settings.MainFormCenterScreen) && checkBox6.Checked) {

                pictureBox.Visible = true;
                label.Visible = true;
            } else {
                pictureBox.Visible = false;
                label.Visible = false;
            }
        }

        /// <summary>
        /// Updates the restart warning for the current theme and window placement choices.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void SetWarning(object sender, EventArgs e) => SetWarning();
    }
}
