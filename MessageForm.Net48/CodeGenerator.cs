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
using System.Text;
using System.Windows.Forms;

namespace MessageForm {

    /// <summary>
    /// Generates a C# example for the selected Windows or custom message dialog.
    /// </summary>
    public class CodeGenerator {

        /// <summary>
        /// Tracks the most recently created dialog while showing generated code.
        /// </summary>
        private Form dialog;

        /// <summary>
        /// Occurs when the generated-code window is ready to be shown.
        /// </summary>
        public event EventHandler<CodeGeneratorEventArgs> DialogCreated;

        /// <summary>
        /// Occurs when the generated-code window requests help.
        /// </summary>
        public event HelpEventHandler HelpRequested;

        /// <summary>
        /// Gets or sets whether to center the custom dialog on the screen.
        /// </summary>
        public bool CenterScreen { get; set; }

        /// <summary>
        /// Gets or sets whether to suppress wrapping in the custom dialog.
        /// </summary>
        public bool NoWrap { get; set; }

        /// <summary>
        /// Gets or sets whether the example enables a custom context menu.
        /// </summary>
        public bool UseCustomMenu { get; set; } = true;

        /// <summary>
        /// Gets or sets whether the custom menu uses a context menu strip.
        /// </summary>
        public bool UseContextMenuStrip { get; set; } = true;

        /// <summary>
        /// Gets or sets whether the generated dialog call supplies an owner.
        /// </summary>
        public bool SetParent { get; set; }

        /// <summary>
        /// Gets or sets whether the example includes a Help button.
        /// </summary>
        public bool ShowHelpButton { get; set; }

        /// <summary>
        /// Gets or sets whether to generate a call to the Windows message box.
        /// </summary>
        public bool ShowMessageBox { get; set; }

        /// <summary>
        /// Gets or sets the owner used when displaying generated source.
        /// </summary>
        public Form Parent { get; set; }

        /// <summary>
        /// Gets or sets the custom dialog's requested width limit.
        /// </summary>
        public int MaximumWidth { get; set; }

        /// <summary>
        /// Gets or sets the button set for the Windows message box example.
        /// </summary>
        public MessageBoxButtons BoxButtons { get; set; }

        /// <summary>
        /// Gets or sets the default button for the Windows message box example.
        /// </summary>
        public MessageBoxDefaultButton BoxDefaultButton { get; set; }

        /// <summary>
        /// Gets or sets the icon for the Windows message box example.
        /// </summary>
        public MessageBoxIcon BoxIcon { get; set; }

        /// <summary>
        /// Gets or sets the icon for the custom dialog example.
        /// </summary>
        public FortSoft.Tools.MessageForm.BoxIcon FormBoxIcon { get; set; }

        /// <summary>
        /// Gets or sets the button set for the custom dialog example.
        /// </summary>
        public FortSoft.Tools.MessageForm.Buttons FormButtons { get; set; }

        /// <summary>
        /// Gets or sets the default button for the custom dialog example.
        /// </summary>
        public FortSoft.Tools.MessageForm.DefaultButton FormDefaultButton { get; set; }

        /// <summary>
        /// Gets or sets the caption to include in the generated source.
        /// </summary>
        public string Caption { get; set; }

        /// <summary>
        /// Gets or sets the message text to include in the generated source.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Builds source for constructing and showing the dialog with the selected options.
        /// </summary>
        /// <returns>The C# source for the selected dialog.</returns>
        private string GenerateCode() {
            StringBuilder stringBuilder = new StringBuilder();
            if (ShowMessageBox) {
                stringBuilder.Append(Constants.CodeGeneratorMsgBoxInst).Append(Constants.OpeningParenthesis);
                if (SetParent) {
                    stringBuilder.Append(Constants.CodeGeneratorThis)
                        .Append(Constants.Comma)
                        .Append(Constants.Space);
                }
                if (string.IsNullOrEmpty(Text)) {
                    stringBuilder.Append(Constants.CodeGeneratorStringEmpty);
                } else {
                    stringBuilder.Append(StaticMethods.EscapeArgument(Text));
                }
                if (!string.IsNullOrEmpty(Caption) || BoxButtons > 0 || BoxIcon > 0 || BoxDefaultButton > 0) {
                    stringBuilder.Append(Constants.Comma).Append(Constants.Space);
                    if (string.IsNullOrEmpty(Caption)) {
                        stringBuilder.Append(Constants.CodeGeneratorNull);
                    } else {
                        stringBuilder.Append(StaticMethods.EscapeArgument(Caption));
                    }
                }
                if (BoxButtons > 0 || BoxIcon > 0 || FormDefaultButton > 0) {
                    stringBuilder.Append(Constants.Comma)
                        .Append(Constants.Space)
                        .Append(string.Join(Constants.Period.ToString(), new string[] {
                            typeof(MessageBoxButtons).Name,
                            BoxButtons.ToString()
                        }));
                }
                if (BoxIcon > 0 || FormDefaultButton > 0) {
                    stringBuilder.Append(Constants.Comma)
                        .Append(Constants.Space)
                        .Append(string.Join(Constants.Period.ToString(), new string[] {
                            typeof(MessageBoxIcon).Name,
                            BoxIcon.ToString()
                        }));
                }
                if (BoxDefaultButton > 0) {
                    stringBuilder.Append(Constants.Comma)
                        .Append(Constants.Space)
                        .Append(string.Join(Constants.Period.ToString(), new string[] {
                            typeof(MessageBoxDefaultButton).Name,
                            BoxDefaultButton.ToString()
                        }));
                }
                stringBuilder.Append(Constants.ClosingParenthesis).Append(Constants.Semicolon);
            } else {
                bool menuOptions = !UseContextMenuStrip || !UseCustomMenu;
                stringBuilder.Append(Constants.CodeGeneratorMsgFormInst).Append(Constants.OpeningParenthesis);
                if (SetParent) {
                    stringBuilder.Append(Constants.CodeGeneratorThis)
                        .Append(Constants.Comma)
                        .Append(Constants.Space);
                }
                if (string.IsNullOrEmpty(Text)) {
                    stringBuilder.Append(Constants.CodeGeneratorStringEmpty);
                } else {
                    stringBuilder.Append(StaticMethods.EscapeArgument(Text));
                }
                if (!string.IsNullOrEmpty(Caption)
                        || FormButtons > 0
                        || FormBoxIcon > 0
                        || FormDefaultButton > 0
                        || CenterScreen
                        || ShowHelpButton
                        || MaximumWidth > 0 && !MaximumWidth.Equals(FortSoft.Tools.MessageForm.defaultWidth)
                        || NoWrap
                        || menuOptions) {

                    stringBuilder.Append(Constants.Comma).Append(Constants.Space);
                    if (string.IsNullOrEmpty(Caption)) {
                        stringBuilder.Append(Constants.CodeGeneratorNull);
                    } else {
                        stringBuilder.Append(StaticMethods.EscapeArgument(Caption));
                    }
                }
                if (FormButtons > 0
                        || FormBoxIcon > 0
                        || FormDefaultButton > 0
                        || CenterScreen
                        || ShowHelpButton
                        || MaximumWidth > 0 && !MaximumWidth.Equals(FortSoft.Tools.MessageForm.defaultWidth)
                        || NoWrap
                        || menuOptions) {

                    stringBuilder.Append(Constants.Comma)
                        .Append(Constants.Space)
                        .Append(string.Join(Constants.Period.ToString(), new string[] {
                            typeof(FortSoft.Tools.MessageForm.Buttons).DeclaringType.FullName,
                            typeof(FortSoft.Tools.MessageForm.Buttons).Name,
                            FormButtons.ToString()
                        }));
                }
                if (FormBoxIcon > 0
                        || FormDefaultButton > 0
                        || CenterScreen
                        || ShowHelpButton
                        || MaximumWidth > 0 && !MaximumWidth.Equals(FortSoft.Tools.MessageForm.defaultWidth)
                        || NoWrap
                        || menuOptions) {

                    stringBuilder.Append(Constants.Comma)
                        .Append(Constants.Space)
                        .Append(string.Join(Constants.Period.ToString(), new string[] {
                            typeof(FortSoft.Tools.MessageForm.BoxIcon).DeclaringType.FullName,
                            typeof(FortSoft.Tools.MessageForm.BoxIcon).Name,
                            FormBoxIcon.ToString()
                        }));
                }
                if (FormDefaultButton > 0
                        || CenterScreen
                        || ShowHelpButton
                        || MaximumWidth > 0 && !MaximumWidth.Equals(FortSoft.Tools.MessageForm.defaultWidth)
                        || NoWrap
                        || menuOptions) {

                    stringBuilder.Append(Constants.Comma)
                        .Append(Constants.Space)
                        .Append(string.Join(Constants.Period.ToString(), new string[] {
                            typeof(FortSoft.Tools.MessageForm.DefaultButton).DeclaringType.FullName,
                            typeof(FortSoft.Tools.MessageForm.DefaultButton).Name,
                            FormDefaultButton.ToString()
                        }));
                }
                if (CenterScreen
                        || ShowHelpButton
                        || MaximumWidth > 0 && !MaximumWidth.Equals(FortSoft.Tools.MessageForm.defaultWidth)
                        || NoWrap
                        || menuOptions) {
                    stringBuilder.Append(Constants.Comma)
                        .Append(Constants.Space)
                        .Append(CenterScreen.ToString().ToLowerInvariant());
                }
                if (ShowHelpButton
                        || MaximumWidth > 0 && !MaximumWidth.Equals(FortSoft.Tools.MessageForm.defaultWidth)
                        || NoWrap
                        || menuOptions) {
                    stringBuilder.Append(Constants.Comma)
                        .Append(Constants.Space)
                        .Append(ShowHelpButton.ToString().ToLowerInvariant());
                }
                if (MaximumWidth > 0 && !MaximumWidth.Equals(FortSoft.Tools.MessageForm.defaultWidth)
                        || NoWrap
                        || menuOptions) {
                    stringBuilder.Append(Constants.Comma).Append(Constants.Space);
                    if (MaximumWidth > 0 && !MaximumWidth.Equals(FortSoft.Tools.MessageForm.defaultWidth)) {
                        stringBuilder.Append(MaximumWidth);
                    } else {
                        stringBuilder.Append(0);
                    }
                }
                if (NoWrap
                        || menuOptions) {
                    stringBuilder.Append(Constants.Comma)
                        .Append(Constants.Space)
                        .Append(NoWrap.ToString().ToLowerInvariant());
                }
                if (!UseContextMenuStrip || !UseCustomMenu) {
                    stringBuilder.Append(", useContextMenuStrip: ")
                        .Append(UseContextMenuStrip.ToString().ToLowerInvariant());
                }
                if (!UseCustomMenu) {
                    stringBuilder.Append(", useCustomMenu: false");
                }
                stringBuilder.Append(Constants.ClosingParenthesis)
                    .Append(Constants.Semicolon)
                    .AppendLine()
                    .Append(Constants.CodeGeneratorMsgFormShowDlg)
                    .Append(Constants.OpeningParenthesis);
                if (SetParent) {
                    stringBuilder.Append(Constants.CodeGeneratorThis);
                }
                stringBuilder.Append(Constants.ClosingParenthesis).Append(Constants.Semicolon);
            }
            return stringBuilder.ToString();
        }

        /// <summary>
        /// Forwards a help request from the generated-code window to its host.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="hlpevent">The help request data.</param>
        private void OnHelpRequested(object sender, HelpEventArgs hlpevent)
            => HelpRequested?.Invoke(sender, hlpevent);

        /// <summary>
        /// Shows the generated example in a modal code window.
        /// </summary>
        public void ShowCode() {
            if (dialog == null || !dialog.Visible) {
                using (CodeForm codeForm = new CodeForm(GenerateCode())) {
                    codeForm.HelpRequested += new HelpEventHandler(OnHelpRequested);
                    dialog = codeForm;
                    DialogCreated?.Invoke(this, new CodeGeneratorEventArgs(codeForm));
                    codeForm.ShowDialog(Parent);
                }
            }
        }
    }

    /// <summary>
    /// Carries the dialog created by the code generator.
    /// </summary>
    public class CodeGeneratorEventArgs : EventArgs {

        /// <summary>
        /// Gets the form that displays the generated source.
        /// </summary>
        public Form Dialog { get; private set; }

        /// <summary>
        /// Initializes the event data for a generated-code window.
        /// </summary>
        /// <param name="dialog">The created form that displays the C# example.</param>
        public CodeGeneratorEventArgs(Form dialog) {
            Dialog = dialog;
        }
    }
}
