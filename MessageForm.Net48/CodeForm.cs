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

using FortSoft.Tools;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace MessageForm {

    /// <summary>
    /// Displays generated C# source in a read-only Rich Edit control.
    /// </summary>
    public partial class CodeForm : Form {

        /// <summary>
        /// Manages the code window&apos;s saved position, size, and window state.
        /// </summary>
        private readonly PersistWindowState persistWindowState;

        /// <summary>
        /// Owns the font used to display the generated C# source.
        /// </summary>
        private readonly Font codeFont;

        /// <summary>
        /// Records whether the generated source wraps at the right edge of the editor.
        /// </summary>
        private bool wordWrap = true;

        /// <summary>
        /// Initializes the code window with the generated source and saved view preferences.
        /// </summary>
        /// <param name="code">The generated C# source to display.</param>
        public CodeForm(string code) {
            InitializeComponent();

            Icon = Program.ApplicationIcon;
            Text = Localization.GetText("CaptionCodeForm");
            codeFont = new Font(Constants.MonospaceFontName, 10, FontStyle.Regular, GraphicsUnit.Point, 238);
            richTextBox.Font = codeFont;
            richTextBox.Text = code;
            richTextBox.HandleCreated += new EventHandler(OnRichTextBoxHandleCreated);
            components = new Container();
            FortSoft.Tools.FindForm.Attach(this, richTextBox);
#if NET48
            Print.Attach(this, richTextBox);
            Print.SetSettings(richTextBox, Program.PrintSettings);
#endif
            InitializeMenu();
            Localization.Attach(this);

            persistWindowState = new PersistWindowState();
            persistWindowState.Parent = this;
            persistWindowState.Loaded += new EventHandler<PersistWindowStateEventArgs>(OnWindowStateLoaded);
            persistWindowState.Saved += new EventHandler<PersistWindowStateEventArgs>(OnWindowStateSaved);
            Disposed += new EventHandler(OnDisposed);
        }

        /// <summary>
        /// Releases the resources owned by the code view.
        /// </summary>
        private void OnDisposed(object sender, EventArgs e) {
            persistWindowState.Dispose();
            codeFont.Dispose();
        }

        /// <summary>
        /// Closes the modal code window when Escape is pressed.
        /// </summary>
        protected override bool ProcessDialogKey(Keys keyData) {
            if (keyData == Keys.Escape) {
                DialogResult = DialogResult.Cancel;
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        /// <summary>
        /// Shows the native form resize grip in the normal window state.
        /// </summary>
        private void GripStyle(object sender, EventArgs e) {
            SizeGripStyle = WindowState == FormWindowState.Normal ? SizeGripStyle.Show : SizeGripStyle.Hide;
        }

        /// <summary>
        /// Adds viewer commands below the standard edit commands.
        /// </summary>
        private void InitializeMenu() {
            FortSoft.Controls.ContextMenu menu = new FortSoft.Controls.ContextMenu(richTextBox, components,
                captionProvider: Localization.GetMenuText);
            menu.AddSeparator();
            menu.AddCommand("MenuItemFind", "&Find...",
                new EventHandler((sender, e) => FortSoft.Tools.FindForm.ShowFor(richTextBox)),
                Shortcut.CtrlF);
            menu.AddCommand("MenuItemFindNext", "Find &next",
                new EventHandler((sender, e) => FortSoft.Tools.FindForm.FindNextFor(richTextBox, false)),
                Shortcut.F3,
                () => richTextBox.TextLength > 0);
            menu.AddCommand("MenuItemFindPrevious", "Find &previous",
                new EventHandler((sender, e) => FortSoft.Tools.FindForm.FindNextFor(richTextBox, true)),
                Shortcut.ShiftF3, () => richTextBox.TextLength > 0);
            menu.AddSeparator();
            menu.AddCommand("MenuItemPrint", "&Print...", new EventHandler(PrintCode), Shortcut.CtrlP,
                () => richTextBox.TextLength > 0);
            menu.AddSeparator();
            menu.AddCommand("MenuItemWordWrap", "&Word wrap", new EventHandler(ToggleWordWrap),
                Shortcut.CtrlW, isChecked: () => wordWrap);
        }

        /// <summary>
        /// Prints the selected code or the complete document using the shared print component.
        /// </summary>
        private void PrintCode(object sender, EventArgs e) {
#if NET48
            Print.Show(richTextBox);
#else
            string source = richTextBox.SelectionLength > 0 ? richTextBox.SelectedText : richTextBox.Text;
            Print.Show(this, source, richTextBox.Font, Text);
#endif
        }

        /// <summary>
        /// Toggles wrapping of the generated source without changing the source text.
        /// </summary>
        private void ToggleWordWrap(object sender, EventArgs e) {
            SetWordWrap(!wordWrap);
        }

        /// <summary>
        /// Applies wrapping to the native Rich Edit without recreating its window.
        /// </summary>
        private void SetWordWrap(bool wrap) {
            wordWrap = wrap;
            if (richTextBox.IsHandleCreated) {
                richTextBox.SetNativeWordWrap(wrap);
            }
        }

        /// <summary>
        /// Reapplies the selected native wrapping when Rich Edit creates a replacement handle.
        /// </summary>
        private void OnRichTextBoxHandleCreated(object sender, EventArgs e) {
            if (!wordWrap) {
                richTextBox.BeginInvoke(new MethodInvoker(() => {
                    if (richTextBox.IsHandleCreated) {
                        richTextBox.SetNativeWordWrap(wordWrap);
                    }
                }));
            }
        }

        /// <summary>
        /// Restores the saved word-wrap preference alongside the window geometry.
        /// </summary>
        private void OnWindowStateLoaded(object sender, PersistWindowStateEventArgs e) {
            try {
                if (e.RegistryKey != null) {
                    SetWordWrap(Convert.ToBoolean((int)e.RegistryKey.GetValue(Name + Constants.WordWrap, 1)));
                }
            } catch (Exception exception) {
                Debug.WriteLine(exception);
                ErrorLog.WriteLine(exception);
            }
        }

        /// <summary>
        /// Stores the word-wrap preference with the window geometry.
        /// </summary>
        private void OnWindowStateSaved(object sender, PersistWindowStateEventArgs e) {
            try {
                if (e.RegistryKey != null) {
                    e.RegistryKey.SetValue(Name + Constants.WordWrap, wordWrap ? 1 : 0);
                }
            } catch (Exception exception) {
                Debug.WriteLine(exception);
                ErrorLog.WriteLine(exception);
                MessageBox.Show(exception.Message);
            }
        }
    }
}
