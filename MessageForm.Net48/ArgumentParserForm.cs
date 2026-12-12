/**
 * This is open-source software licensed under the terms of the MIT License.
 *
 * Copyright (c) 2020-2024 Petr Červinka - FortSoft <cervinka@fortsoft.eu>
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

using FortSoft.Controls;
using FortSoft.Tools;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace MessageForm {

    /// <summary>
    /// Displays the parsed command-line options and lets users quote an argument for reuse.
    /// </summary>
    public partial class ArgumentParserForm : Form {

        /// <summary>
        /// Stores the parser that evaluates the command line entered in the form.
        /// </summary>
        private readonly ArgumentParser argumentParser;

        /// <summary>
        /// Stores and restores the parser test window's placement.
        /// </summary>
        private readonly PersistWindowState persistWindowState;

        /// <summary>
        /// Updates parser-test status messages and keyboard-state indicators.
        /// </summary>
        private readonly StatusStripHandler statusHandler;

        /// <summary>
        /// Initializes the parser test form and its status and input controls.
        /// </summary>
        public ArgumentParserForm() : this(false) { }

        /// <summary>
        /// Enables applying the parsed options when the tester is opened from the main window.
        /// </summary>
        internal ArgumentParserForm(bool canApply) {
            Icon = Program.ApplicationIcon;
            argumentParser = new ArgumentParser();
            InitializeComponent();
            components = new Container();
            Localization.Attach(this);
            panel.BorderStyle = Application.RenderWithVisualStyles ? BorderStyle.None : BorderStyle.Fixed3D;
            buttonApply.Visible = canApply;
            if (canApply) {
                buttonApply.Left = textBoxOutput.Right - buttonApply.Width;
                AcceptButton = buttonApply;
            } else {
                int height = ClientSize.Height - buttonApply.Height - buttonApply.Margin.Vertical;
                ClientSize = new Size(ClientSize.Width, height);
                panel.Dock = DockStyle.Fill;
            }
            Text = new StringBuilder()
                .Append(Program.GetTitle())
                .Append(Constants.Space)
                .Append(Constants.EnDash)
                .Append(Constants.Space)
                .Append(Text)
                .ToString();
            statusHandler = new StatusStripHandler(statusStrip, statusLabel, true,
                Localization.GetText("MenuItemCopy"), Localization.GetText("ButtonOK"));
            components.Add(statusHandler);
            statusHandler.Error += new EventHandler<ThreadExceptionEventArgs>(OnStatusCopyError);
            statusHandler.RegisterKeyIndicator(Keys.CapsLock, labelCaps,
                Localization.GetText("CaptionCapsLock"));
            statusHandler.RegisterKeyIndicator(Keys.NumLock, labelNum,
                Localization.GetText("CaptionNumLock"));
            statusHandler.RegisterKeyIndicator(Keys.Insert, labelInsert,
                Localization.GetText("CaptionOverWrite"),
                Localization.GetText("CaptionInsert"));
            statusHandler.RegisterKeyIndicator(Keys.Scroll, labelScrl,
                Localization.GetText("CaptionScrollLock"));
            SubscribeEvents();
            StringBuilder stringBuilder = new StringBuilder()
                .Append(Constants.CommandLineSwitchWC)
                .Append(Constants.Space)
                .Append(StaticMethods.EscapeArgument(Constants.ExampleCaption))
                .Append(Constants.Space)
                .Append(Constants.CommandLineSwitchWT)
                .Append(Constants.Space)
                .Append(StaticMethods.EscapeArgument(Constants.ExampleText))
                .Append(Constants.Space)
                .Append(Constants.CommandLineSwitchWB)
                .Append(Constants.Space)
                .Append(Constants.Seven)
                .Append(Constants.Space)
                .Append(Constants.CommandLineSwitchWI)
                .Append(Constants.Space)
                .Append(Constants.Eight)
                .Append(Constants.Space)
                .Append(Constants.CommandLineSwitchWD)
                .Append(Constants.Space)
                .Append(Constants.Two)
                .Append(Constants.Space)
                .Append(Constants.CommandLineSwitchWE)
                .Append(Constants.Space)
                .Append(Constants.CommandLineSwitchWM)
                .Append(Constants.Space)
                .Append(Constants.Zero)
                .Append(Constants.Space)
                .Append(Constants.CommandLineSwitchWW)
                .Append(Constants.Space)
                .Append(Constants.CommandLineSwitchWS)
                .Append(Constants.Space)
                .Append(Constants.CommandLineSwitchWO)
                .Append(Constants.Space)
                .Append(StaticMethods.EscapeArgument(Constants.ExampleOutputFilePath));
            textBox1.Text = stringBuilder.ToString();
            textBoxInput.Text = Constants.ExampleOutputFilePath;
            persistWindowState = new PersistWindowState();
            persistWindowState.Parent = this;
            Disposed += new EventHandler(OnStatusDisposed);
        }

        /// <summary>
        /// Gets the options shown by the tester after a successful parse.
        /// </summary>
        internal ArgumentParser ParsedArguments {
            get {
                return argumentParser;
            }
        }

        /// <summary>
        /// Creates the context menu that copies a label or checkbox caption.
        /// </summary>
        /// <returns>A new context menu for the caption.</returns>
        private static System.Windows.Forms.ContextMenu BuildLabelAndCheckBoxContextMenu() {
            System.Windows.Forms.ContextMenu contextMenu = new System.Windows.Forms.ContextMenu();
            contextMenu.MenuItems.Add(new MenuItem(Localization.GetText("MenuItemCopy"),
                new EventHandler((sender, e) => {
                    try {
                        Clipboard.SetText(((MenuItem)sender).GetContextMenu().SourceControl.Text);
                    } catch (Exception exception) {
                        Debug.WriteLine(exception);
                        ErrorLog.WriteLine(exception);
                    }
                })));
            return contextMenu;
        }

        /// <summary>
        /// Displays the quoted form of the argument entered in the escape box.
        /// </summary>
        private void EscapeArgument() => textBoxOutput.Text = StaticMethods.EscapeArgument(textBoxInput.Text);

        /// <summary>
        /// Updates the keyboard lock and overwrite indicators while the form is open.
        /// </summary>
        private void OnApplicationIdle(object sender, EventArgs e) {
            statusHandler.UpdateKeyIndicators();
        }

        /// <summary>
        /// Records a failure to copy the current status message.
        /// </summary>
        private void OnStatusCopyError(object sender, ThreadExceptionEventArgs e) {
            ErrorLog.WriteLine(e.Exception);
        }

        /// <summary>
        /// Parses the edited command line and updates the controls and status.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnArgumentStringChanged(object sender, EventArgs e) {
            try {
                argumentParser.ArgumentString = ((System.Windows.Forms.TextBox)sender).Text;
                statusHandler.SetMessage(StatusStripHandler.StatusMessageType.PersistentA,
                    Localization.GetText("ButtonOK"));
            } catch (Exception exception) {
                Debug.WriteLine(exception);
                string errorMessage = new StringBuilder()
                    .Append(Localization.GetText("CaptionError"))
                    .Append(Constants.Colon)
                    .Append(Constants.Space)
                    .Append(exception.Message)
                    .ToString();
                statusHandler.SetMessage(StatusStripHandler.StatusMessageType.PersistentA, errorMessage);
            } finally {
                SetValues();
                buttonApply.Enabled = argumentParser.HasArguments
                    && !argumentParser.IsHelp
                    && !argumentParser.IsThisTest
                    && Enum.IsDefined(typeof(FortSoft.Tools.MessageForm.Buttons), argumentParser.Buttons)
                    && Enum.IsDefined(typeof(FortSoft.Tools.MessageForm.BoxIcon), argumentParser.BoxIcon)
                    && Enum.IsDefined(typeof(FortSoft.Tools.MessageForm.DefaultButton),
                        argumentParser.DefaultButton);
            }
        }

        /// <summary>
        /// Restores the checkboxes to the parsed switch values.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnCheckedChanged(object sender, EventArgs e) => SetCheckBoxes();

        /// <summary>
        /// Releases window-state tracking and the application's idle subscription when the form is disposed.
        /// </summary>
        private void OnStatusDisposed(object sender, EventArgs e) {
            Application.Idle -= new EventHandler(OnApplicationIdle);
            persistWindowState.Dispose();
        }

        /// <summary>
        /// Subscribes to idle notifications for the status indicators.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnFormLoad(object sender, EventArgs e)
            => Application.Idle += new EventHandler(OnApplicationIdle);

        /// <summary>
        /// Updates the quoted argument when its input changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnInputStringChanged(object sender, EventArgs e) => EscapeArgument();

        /// <summary>
        /// Closes the argument parser when Escape is pressed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The key and modifier state.</param>
        private void OnKeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode.Equals(Keys.Escape)) {
                Close();
            }
        }

        /// <summary>
        /// Opens the local reference for the command-line switches.
        /// </summary>
        private void OpenHelp(object sender, HelpEventArgs hlpevent) {
            hlpevent.Handled = true;
            Program.ShowCommandLineHelp(this);
        }

        /// <summary>
        /// Displays the parsed switches without treating the update as user input.
        /// </summary>
        private void SetCheckBoxes() {
            foreach (Control control in panel.Controls) {
                if (control is CheckBox) {
                    ((CheckBox)control).CheckedChanged -= new EventHandler(OnCheckedChanged);
                }
            }
            checkBox1.Checked = argumentParser.DisplayHelpButton;
            checkBox2.Checked = argumentParser.NoWrap;
            checkBox3.Checked = argumentParser.BasicTheme;
            checkBox4.Checked = argumentParser.IsHelp;
            checkBox5.Checked = argumentParser.IsThisTest;
            checkBox6.Checked = argumentParser.HasArguments;
            foreach (Control control in panel.Controls) {
                if (control is CheckBox) {
                    ((CheckBox)control).CheckedChanged += new EventHandler(OnCheckedChanged);
                }
            }
        }

        /// <summary>
        /// Displays the parsed text, caption, argument list, and other option values.
        /// </summary>
        private void SetTextBoxes() {
            textBox2.Text = argumentParser.Caption;
            textBox3.Text = argumentParser.Text;
            textBox4.Text = argumentParser.HasArguments
                ? string.Join(Constants.Period.ToString(),
                    new string[] {
                        typeof(FortSoft.Tools.MessageForm.Buttons).Namespace,
                        typeof(FortSoft.Tools.MessageForm.Buttons).Name,
                        argumentParser.Buttons.ToString()
                    })
                : string.Empty;
            textBox5.Text = argumentParser.HasArguments
                ? string.Join(Constants.Period.ToString(),
                    new string[] {
                        typeof(FortSoft.Tools.MessageForm.BoxIcon).Namespace,
                        typeof(FortSoft.Tools.MessageForm.BoxIcon).Name,
                        argumentParser.BoxIcon.ToString()
                    })
                : string.Empty;
            textBox6.Text = argumentParser.HasArguments
                ? string.Join(Constants.Period.ToString(),
                    new string[] {
                        typeof(FortSoft.Tools.MessageForm.DefaultButton).Namespace,
                        typeof(FortSoft.Tools.MessageForm.DefaultButton).Name,
                        argumentParser.DefaultButton.ToString()
                    })
                : string.Empty;
            textBox7.Text = argumentParser.HasArguments
                ? argumentParser.MaximumWidth.ToString()
                : string.Empty;
            textBox8.Text = argumentParser.OutputFilePath;
            textBox4.BackColor = string.Equals(argumentParser.Buttons.ToString(),
                ((int)argumentParser.Buttons).ToString(), StringComparison.Ordinal)
                ? Color.FromArgb(255, 128, 128)
                : SystemColors.Control;
            textBox5.BackColor = string.Equals(argumentParser.BoxIcon.ToString(),
                ((int)argumentParser.BoxIcon).ToString(), StringComparison.Ordinal)
                ? Color.FromArgb(255, 128, 128)
                : SystemColors.Control;
            textBox6.BackColor = string.Equals(argumentParser.DefaultButton.ToString(),
                ((int)argumentParser.DefaultButton).ToString(), StringComparison.Ordinal)
                ? Color.FromArgb(255, 128, 128)
                : SystemColors.Control;
        }

        /// <summary>
        /// Updates all controls that display the parsed command-line options.
        /// </summary>
        private void SetValues() {
            SetTextBoxes();
            SetCheckBoxes();
        }

        /// <summary>
        /// Connects the form controls to their context menus and input handlers.
        /// </summary>
        private void SubscribeEvents() {
            foreach (Control control in panel.Controls) {
                if (control is Label) {
                    control.ContextMenu = BuildLabelAndCheckBoxContextMenu();
                } else if (control is System.Windows.Forms.TextBox) {
                    System.Windows.Forms.TextBox textBox = (System.Windows.Forms.TextBox)control;
                    new FortSoft.Controls.ContextMenu(textBox, components,
                        captionProvider: Localization.GetMenuText);
                    textBox.KeyDown += new KeyEventHandler(OnKeyDown);
                } else if (control is CheckBox) {
                    CheckBox checkBox = (CheckBox)control;
                    checkBox.ContextMenu = BuildLabelAndCheckBoxContextMenu();
                    checkBox.CheckedChanged += new EventHandler(OnCheckedChanged);
                }
            }
            textBox1.TextChanged += new EventHandler(OnArgumentStringChanged);
            textBoxInput.TextChanged += new EventHandler(OnInputStringChanged);
        }
    }
}
