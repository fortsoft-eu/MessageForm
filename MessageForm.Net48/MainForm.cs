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
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace MessageForm {

    /// <summary>
    /// Provides the MessageForm demo for configuring, previewing, exporting, and printing dialogs.
    /// </summary>
    public partial class MainForm : Form {

        /// <summary>
        /// Identifies the target platform shown in the About window.
        /// </summary>
        private const string TargetFramework =
#if NET48
            ".NET Framework 4.8 (x86)";
#elif NET35_CLIENT
            ".NET Framework 3.5 Client (x86)";
#elif NET20
            ".NET Framework 2.0 (x86)";
#else
            ".NET Framework 4.0 Client (x86)";
#endif

        /// <summary>
        /// Tracks readiness for layout updates, restart requests, and whether to skip saving.
        /// </summary>
        private bool layoutInitialized, restart, suppressSaveData;

        /// <summary>
        /// Builds C# examples for the options selected in the demo.
        /// </summary>
        private CodeGenerator codeGenerator;

        /// <summary>
        /// Tracks supported image formats and the selected export filter.
        /// </summary>
        private FileExtensionFilter fileExtensionFilter;

        /// <summary>
        /// Tracks the active owned dialog for focus and close handling.
        /// </summary>
        private Form dialog;

        /// <summary>
        /// Tracks and persists the main window's placement.
        /// </summary>
        private PersistWindowState persistWindowState;

        /// <summary>
        /// Stores whether the current bitmap is being printed or previewed.
        /// </summary>
        private PrintAction printAction;

#if !NET48
        /// <summary>
        /// Stores the current page setup for the printed dialog image on legacy targets.
        /// </summary>
        private PageSettings pageSettings = new PageSettings { Margins = new Margins(50, 50, 50, 50) };
#endif

        /// <summary>
        /// Prompts for the output path and image format.
        /// </summary>
        private SaveFileDialog saveFileDialog;

        /// <summary>
        /// Stores the queued output file name for an image-export request.
        /// </summary>
        private string pendingExportFileName;

        /// <summary>
        /// Stores preferences and the last-used demo options.
        /// </summary>
        private Settings settings;

        /// <summary>
        /// Handles status messages, copy actions, and keyboard indicators.
        /// </summary>
        private StatusStripHandler statusHandler;

        /// <summary>
        /// Stores the radio buttons that select the sample dialog&apos;s appearance.
        /// </summary>
        private readonly RadioButton[] appearanceButtons;

        /// <summary>
        /// Refreshes keyboard-state indicators while the application is inactive.
        /// </summary>
        private System.Windows.Forms.Timer inactiveStatusTimer;

        /// <summary>
        /// Initializes the demo controls and restores their saved configuration.
        /// </summary>
        /// <param name="settings">The saved preferences and demo settings.</param>
        public MainForm(Settings settings) {
            this.settings = settings;
            Icon = Program.ApplicationIcon;
            Text = Program.GetTitle();
            fileExtensionFilter = new FileExtensionFilter(settings.ExtensionFilterIndex);
            saveFileDialog = new SaveFileDialog() {
                AddExtension = true,
                CheckPathExists = true,
                InitialDirectory = string.IsNullOrEmpty(settings.LastExportDirectory)
                    ? Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
                    : settings.LastExportDirectory,
                OverwritePrompt = true,
                Title = Localization.GetText("CaptionExport"),
                ValidateNames = true
            };
            saveFileDialog.HelpRequest += new EventHandler(OpenHelp);
            InitializeComponent();
#if !NET48
            PrinterSettings printer = pageSettings.PrinterSettings;
            int[] modernOptions;
            PrintSettings.Load("MainForm", ref printer, ref pageSettings, out modernOptions);
#endif
            appearanceButtons = new RadioButton[] {
                radioSystemAppearance,
                radioWindowsBasic,
                radioWindowsStandard,
                radioWindowsClassic
            };
            appearanceButtons[(int)settings.DialogAppearance].Checked = true;
            foreach (RadioButton button in appearanceButtons) {
                button.CheckedChanged += new EventHandler(OnAppearanceChanged);
            }
            BuildMainMenu();
            InitializeStatus();
            new FortSoft.Controls.ContextMenu(textBox1, components,
                captionProvider: Localization.GetMenuText);
            new FortSoft.Controls.ContextMenu(textBox2, components,
                captionProvider: Localization.GetMenuText);
            foreach (Control child in numericUpDown.Controls) {
                TextBoxBase edit = child as TextBoxBase;
                if (edit != null) {
                    new FortSoft.Controls.ContextMenu(edit, components,
                        captionProvider: Localization.GetMenuText);
                }
            }
            foreach (Control control in contentPanel.Controls) {
                if (control is GroupBox) {
                    foreach (RadioButton radioButton in ((GroupBox)control).Controls) {
                        radioButton.ContextMenu = BuildRadioButtonContextMenu();
                    }
                }
            }
            numericUpDown.Maximum = SystemInformation.VirtualScreen.Width;
            Shown += new EventHandler(OnUpdateCheckShown);
            codeGenerator = new CodeGenerator();
            codeGenerator.Parent = this;
            codeGenerator.DialogCreated += new EventHandler<CodeGeneratorEventArgs>(OnDialogCreated);
            codeGenerator.HelpRequested += new HelpEventHandler(OpenHelp);
            LoadSettings();
            numericUpDown.Select(0, numericUpDown.Text.Length);
            Localization.Attach(this);
            layoutInitialized = true;
            AdjustLocalizedLayout();
            persistWindowState = new PersistWindowState();
            persistWindowState.Parent = this;
            persistWindowState.DisableSavePosition = settings.MainFormCenterScreen;
            Localization.LanguageChanged += new EventHandler(OnLanguageChanged);
            Disposed += new EventHandler((sender, e) => {
                Localization.LanguageChanged -= new EventHandler(OnLanguageChanged);
                persistWindowState.Dispose();
            });
        }

        /// <summary>
        /// Connects the status strip and keeps its keyboard state up to date.
        /// </summary>
        private void InitializeStatus() {
            if (components == null) {
                components = new Container();
            }
            ApplyStatusLanguage();
            inactiveStatusTimer = new System.Windows.Forms.Timer(components) { Interval = 1000 };
            inactiveStatusTimer.Tick += new EventHandler(OnStatusRefresh);
            Activated += new EventHandler(OnStatusRefresh);
            Deactivate += new EventHandler(OnStatusRefresh);
            Shown += new EventHandler(OnStatusShown);
            Disposed += new EventHandler(OnStatusDisposed);
        }

        /// <summary>
        /// Applies translated captions to the message handler and keyboard indicators.
        /// </summary>
        private void ApplyStatusLanguage() {
            if (statusHandler != null) {
                statusHandler.Dispose();
            }
            statusLabel.Text = string.Empty;
            string ready = Localization.GetText("MessageReady");
            statusHandler = new StatusStripHandler(statusStrip, statusLabel, true,
                Localization.GetText("MenuItemCopy"), ready, Constants.StatusLblInterval * 1000);
            components.Add(statusHandler);
            statusHandler.Error += new EventHandler<ThreadExceptionEventArgs>(OnStatusCopyError);
            statusHandler.FallbackMessage = ready;
            statusHandler.SetMessage();
            statusHandler.RegisterKeyIndicator(Keys.CapsLock, labelCaps,
                Localization.GetText("CaptionCapsLock"));
            statusHandler.RegisterKeyIndicator(Keys.NumLock, labelNum,
                Localization.GetText("CaptionNumLock"));
            statusHandler.RegisterKeyIndicator(Keys.Insert, labelInsert,
                Localization.GetText("CaptionOverWrite"),
                Localization.GetText("CaptionInsert"));
            statusHandler.RegisterKeyIndicator(Keys.Scroll, labelScrl,
                Localization.GetText("CaptionScrollLock"));
        }

        /// <summary>
        /// Records a failure to copy the current status message.
        /// </summary>
        private void OnStatusCopyError(object sender, ThreadExceptionEventArgs e) {
            ErrorLog.WriteLine(e.Exception);
        }

        /// <summary>
        /// Starts refreshing keyboard indicators after the form has been displayed.
        /// </summary>
        private void OnStatusShown(object sender, EventArgs e) {
            Application.Idle += new EventHandler(OnStatusRefresh);
            OnStatusRefresh(sender, e);
        }

        /// <summary>
        /// Refreshes the key indicators and schedules background updates when needed.
        /// </summary>
        private void OnStatusRefresh(object sender, EventArgs e) {
            if (IsDisposed || Disposing) {
                return;
            }
            statusHandler.UpdateKeyIndicators();
            inactiveStatusTimer.Enabled = ActiveForm == null;
        }

        /// <summary>
        /// Releases the application's idle subscription when the form is disposed.
        /// </summary>
        private void OnStatusDisposed(object sender, EventArgs e) {
            Application.Idle -= new EventHandler(OnStatusRefresh);
        }

        /// <summary>
        /// Asks for confirmation, resets application settings, and restarts the demo.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ApplicationReset(object sender, EventArgs e) {
            StringBuilder message = new StringBuilder()
                .Append(Localization.GetText("MessageResetWarningLine1"))
                .Append(Environment.NewLine)
                .Append(Localization.GetText("MessageResetWarningLine2"));
            dialog = new FortSoft.Tools.MessageForm(this, message.ToString(), null,
                FortSoft.Tools.MessageForm.Buttons.YesNo,
                FortSoft.Tools.MessageForm.BoxIcon.Warning);
            dialog.HelpRequested += new HelpEventHandler(OpenHelp);
            if (dialog.ShowDialog(this).Equals(DialogResult.Yes)) {
                FortSoft.Tools.FindForm.CloseModeless();
                HelpForm.CloseModeless();
                AboutForm.CloseModeless();
                settings.Clear();
                suppressSaveData = true;
                RestartApplication();
            }
        }

        /// <summary>
        /// Confirms and restores the main form's dialog inputs without resetting application preferences.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void MainFormReset(object sender, EventArgs e) {
            StringBuilder message = new StringBuilder()
                .Append(Localization.GetText("MessageMainFormResetWarningLine1"))
                .Append(Environment.NewLine)
                .Append(Localization.GetText("MessageMainFormResetWarningLine2"));
            DialogResult result;
            using (FortSoft.Tools.MessageForm confirmation = new FortSoft.Tools.MessageForm(this,
                    message.ToString(), null, FortSoft.Tools.MessageForm.Buttons.YesNo,
                    FortSoft.Tools.MessageForm.BoxIcon.Warning)) {
                dialog = confirmation;
                confirmation.HelpRequested += new HelpEventHandler(OpenHelp);
                result = confirmation.ShowDialog(this);
            }
            dialog = null;
            if (result != DialogResult.Yes) {
                return;
            }
            using (Settings defaults = new Settings(load: false)) {
                numericUpDown.Maximum = SystemInformation.VirtualScreen.Width;
                ApplyDialogSettings(defaults);
            }
            pendingExportFileName = null;
            statusHandler.SetMessage();
            SaveSettings();
        }

        /// <summary>
        /// Records the print action and updates the status for the current job.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The print operation and its current action.</param>
        private void BeginPrint(object sender, PrintEventArgs e) {
            printAction = e.PrintAction;
#if NET48
            if (printAction != PrintAction.PrintToPreview) {
                return;
            }
#endif
            if (e.PrintAction.Equals(PrintAction.PrintToPreview)) {
                SetStatusMessage(Localization.GetText("MessageGeneratingPreview"),
                    StatusStripHandler.StatusMessageType.PersistentA);
            } else {
                SetStatusMessage(Localization.GetText("MessagePrinting"),
                    StatusStripHandler.StatusMessageType.PersistentA);
            }
        }

        /// <summary>
        /// Creates localized commands for the demo, including language and output options.
        /// </summary>
        private void BuildMainMenu() {
            ToolStripMenuItem file = CreateMainMenuItem("MenuItemFile");
            ToolStripMenuItem view = CreateMainMenuItem("MenuItemView");
            ToolStripMenuItem options = CreateMainMenuItem("MenuItemOptions");
            ToolStripMenuItem tools = CreateMainMenuItem("MenuItemTools");
            ToolStripMenuItem help = CreateMainMenuItem("MenuItemHelp");
            file.DropDownItems.AddRange(new ToolStripItem[] {
                CreateMainMenuItem("MenuItemExport", new EventHandler(Export), Keys.Control | Keys.E),
                new ToolStripSeparator(),
                CreateMainMenuItem("MenuItemPageSetup", new EventHandler(ShowPageSetup)),
                CreateMainMenuItem("MenuItemPrintPreview", new EventHandler(PrintPreview)),
                CreateMainMenuItem("MenuItemPrint", new EventHandler(Print), Keys.Control | Keys.P),
                new ToolStripSeparator(),
                CreateMainMenuItem("MenuItemExit", new EventHandler(Close), Keys.Alt | Keys.F4)
            });
            view.DropDownItems.Add(CreateMainMenuItem("MenuItemShowDialog",
                new EventHandler(ShowDialog), Keys.F5));
            view.DropDownItems.Add(CreateMainMenuItem("MenuItemShowCode",
                new EventHandler(ShowCode), Keys.F7));
            tools.DropDownItems.Add(CreateMainMenuItem("MenuItemCommandLineTest",
                new EventHandler(ShowCommandLineTest)));
            if (settings.DisableThemes || settings.RenderWithVisualStyles) {
                string key = settings.DisableThemes ? "MenuItemEnableThemes" : "MenuItemDisableThemes";
                options.DropDownItems.Add(CreateMainMenuItem(key, new EventHandler(ToggleThemes),
                    Keys.Alt | Keys.F9));
            }
            options.DropDownItems.Add(CreateMainMenuItem("MenuItemMainFormReset",
                new EventHandler(MainFormReset)));
            options.DropDownItems.Add(CreateMainMenuItem("MenuItemApplicationReset",
                new EventHandler(ApplicationReset)));
            options.DropDownItems.Add(new ToolStripSeparator());
            ToolStripMenuItem languages = CreateMainMenuItem("MenuItemLanguage");
            foreach (string code in FortSoft.Tools.MessageForm.GetSupportedLanguages()) {
                ToolStripMenuItem item = new ToolStripMenuItem(
                    FortSoft.Tools.MessageForm.GetLanguageName(code), null,
                    new EventHandler(OnSelectLanguage)) {
                    Tag = code,
                    Checked = code == Localization.Language
                };
                languages.DropDownItems.Add(item);
            }
            options.DropDownItems.Add(languages);
            options.DropDownItems.Add(new ToolStripSeparator());
            options.DropDownItems.Add(CreateMainMenuItem("MenuItemPreferences",
                new EventHandler(ShowPreferences), Keys.Control | Keys.G));
            help.DropDownItems.Add(CreateMainMenuItem("MenuItemHelpContents",
                new EventHandler(OpenHelp), Keys.F1));
            help.DropDownItems.Add(CreateMainMenuItem("MenuItemCommandLineHelp",
                new EventHandler(ShowCommandLineHelp)));
            help.DropDownItems.Add(CreateMainMenuItem("MenuItemCheckForUpdates",
                new EventHandler(CheckUpdates)));
            help.DropDownItems.Add(new ToolStripSeparator());
            help.DropDownItems.Add(CreateMainMenuItem("MenuItemAbout", new EventHandler(ShowAbout)));
            ToolStripItem[] previous = new ToolStripItem[mainMenu.Items.Count];
            mainMenu.Items.CopyTo(previous, 0);
            mainMenu.SuspendLayout();
            mainMenu.Items.Clear();
            mainMenu.Items.AddRange(new ToolStripItem[] { file, view, options, tools, help });
            mainMenu.ResumeLayout();
            foreach (ToolStripItem item in previous) {
                item.Dispose();
            }
        }

        /// <summary>
        /// Saves the selected appearance for previews, exports, and printing.
        /// </summary>
        private void OnAppearanceChanged(object sender, EventArgs e) {
            RadioButton button = (RadioButton)sender;
            if (button.Checked) {
                int index = Array.IndexOf(appearanceButtons, button);
                settings.DialogAppearance = (DialogFrame.Mode)index;
                settings.Save();
            }
        }

        /// <summary>
        /// Creates a main menu command from a localized caption and its optional shortcut.
        /// </summary>
        private static ToolStripMenuItem CreateMainMenuItem(string name, EventHandler handler = null,
                Keys shortcut = Keys.None) {
            return new ToolStripMenuItem(Localization.GetText(name), null, handler) {
                Name = name,
                ShortcutKeys = shortcut
            };
        }

        /// <summary>
        /// Applies and saves the language selected from the menu.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnSelectLanguage(object sender, EventArgs e) {
            settings.Language = (string)((ToolStripMenuItem)sender).Tag;
            Localization.SetLanguage(settings.Language);
            settings.Save();
        }

        /// <summary>
        /// Rebuilds localized menus and adjusts the form to fit translated captions.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnLanguageChanged(object sender, EventArgs e) {
            BuildMainMenu();
            Localization.Attach(this);
            AdjustLocalizedLayout();
            ApplyStatusLanguage();
        }

        /// <summary>
        /// Recalculates the layout after the form's font changes.
        /// </summary>
        /// <param name="e">The event data.</param>
        protected override void OnFontChanged(EventArgs e) {
            base.OnFontChanged(e);
            if (layoutInitialized) {
                AdjustLocalizedLayout();
            }
        }

        /// <summary>
        /// Updates the layout after native DPI or theme notifications.
        /// </summary>
        /// <param name="message">The native window message to process.</param>
        protected override void WndProc(ref Message message) {
            base.WndProc(ref message);
            if (layoutInitialized && (message.Msg == 0x02E0 || message.Msg == 0x031A)) {
                AdjustLocalizedLayout();
            }
        }

        /// <summary>
        /// Adjusts the controls to fit the translated text and current font.
        /// </summary>
        private void AdjustLocalizedLayout() {
            SuspendLayout();
            try {
                int rightMargin = ClientSize.Width - textBox1.Right;
                int gap = checkBox3.Margin.Right + numericUpDown.Margin.Left;
                int requiredRight = checkBox3.Left + checkBox3.PreferredSize.Width + gap
                    + numericUpDown.Width + rightMargin;
                Control[] column = {
                    checkBox1,
                    checkBox2,
                    checkBox3,
                    checkBox4,
                    checkBox5,
                    checkBox6,
                    groupBoxMenu,
                    groupBoxAppearance
                };
                int[] positions = new int[column.Length];
                for (int index = 0; index < column.Length; index++) {
                    positions[index] = column[index].Left;
                    Control control = column[index];
                    int width = Math.Max(control.Width, control.PreferredSize.Width);
                    requiredRight = Math.Max(requiredRight, control.Left + width + rightMargin);
                }
                if (ClientSize.Width < requiredRight) {
                    ClientSize = new Size(requiredRight, ClientSize.Height);
                    for (int index = 0; index < column.Length; index++) {
                        column[index].Left = positions[index];
                    }
                }
                int contentRight = ClientSize.Width - rightMargin;
                int groupWidth = contentRight - groupBoxMenu.Left;
                groupBoxMenu.Width = groupWidth;
                groupBoxAppearance.Width = groupWidth;
                numericUpDown.Left = contentRight - numericUpDown.Width;
                int inputLeft = Math.Max(label1.Left + label1.PreferredSize.Width,
                    label2.Left + label2.PreferredSize.Width) + label1.Margin.Right + textBox1.Margin.Left;
                textBox1.SetBounds(inputLeft, textBox1.Top, ClientSize.Width - rightMargin - inputLeft,
                    textBox1.Height);
                textBox2.SetBounds(inputLeft, textBox2.Top, ClientSize.Width - rightMargin - inputLeft,
                    textBox2.Height);
            } finally {
                ResumeLayout(true);
            }
        }

        /// <summary>
        /// Creates the menu used to copy an option caption.
        /// </summary>
        /// <returns>A new context menu for the option.</returns>
        private static System.Windows.Forms.ContextMenu BuildRadioButtonContextMenu() {
            System.Windows.Forms.ContextMenu contextMenu = new System.Windows.Forms.ContextMenu();
            contextMenu.MenuItems.Add(new MenuItem(Localization.GetText("MenuItemCopy"),
                new EventHandler((sender, e) => {
                    try {
                        Clipboard.SetText(contextMenu.SourceControl.Text.Replace(Constants.Space.ToString(),
                            string.Empty));
                    } catch (Exception exception) {
                        Debug.WriteLine(exception);
                        ErrorLog.WriteLine(exception);
                    }
                })));
            return contextMenu;
        }

        /// <summary>
        /// Keeps each option group and the default button selection valid.
        /// </summary>
        private void CheckDefaultRadioButtons() {
            foreach (Control control in contentPanel.Controls) {
                if (control is GroupBox) {
                    GroupBox groupBox = (GroupBox)control;
                    RadioButton button = null;
                    foreach (RadioButton radioButton in groupBox.Controls) {
                        if (radioButton.Checked && radioButton.Enabled) {
                            button = radioButton;
                            break;
                        }
                    }
                    if (button == null) {
                        foreach (RadioButton radioButton in groupBox.Controls) {
                            if (radioButton.Enabled) {
                                button = radioButton;
                            }
                        }
                        if (button != null) {
                            button.Checked = true;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Starts the configured update check when the main window is shown.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnUpdateCheckShown(object sender, EventArgs e) {
            if (settings.CheckForUpdates) {
                StartUpdateCheck(settings.StatusBarNotifOnly
                    ? UpdateCheckForm.CheckType.Silent
                    : UpdateCheckForm.CheckType.Auto);
            }
        }

        /// <summary>
        /// Opens the update checker with the requested launch mode and reports its state.
        /// </summary>
        /// <param name="checkType">How the update check was initiated.</param>
        private void StartUpdateCheck(UpdateCheckForm.CheckType checkType) {
            UpdateCheckForm.Display(this, true, checkType, new UpdateCheckForm.FormFactory(() => {
                UpdateCheckForm form = Program.CreateUpdateCheckForm();
                form.StateChanged += new EventHandler<UpdateCheckForm.StateEventArgs>(
                    OnUpdateCheckStateChanged);
                form.HelpRequested += new HelpEventHandler(OpenHelp);
                Form previousDialog = null;
                form.Shown += new EventHandler((sender, e) => {
                    previousDialog = dialog;
                    dialog = form;
                });
                form.FormClosed += new FormClosedEventHandler((sender, e) => {
                    if (dialog == form) {
                        dialog = previousDialog;
                    }
                });
                return form;
            }));
        }

        /// <summary>
        /// Starts an update check requested from the menu.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void CheckUpdates(object sender, EventArgs e) {
            StartUpdateCheck(UpdateCheckForm.CheckType.User);
        }

        /// <summary>
        /// Closes the main window in response to the Exit command.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Close(object sender, EventArgs e) => Close();

        /// <summary>
        /// Reports completion of printing or preview generation in the status bar.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The print operation and its current action.</param>
        private void EndPrint(object sender, PrintEventArgs e) {
            statusHandler.SetMessage(StatusStripHandler.StatusMessageType.PersistentA);
            if (e.Cancel) {
                return;
            }
            if (e.PrintAction.Equals(PrintAction.PrintToPreview)) {
                SetStatusMessage(Localization.GetText("MessagePreviewGenerated"),
                    StatusStripHandler.StatusMessageType.Temporary);
            } else {
                SetStatusMessage(Localization.GetText("MessagePrintingFinished"),
                    StatusStripHandler.StatusMessageType.Temporary);
            }
        }

        /// <summary>
        /// Applies the availability rules for the current standard or custom dialog options.
        /// </summary>
        private void EnableControls() {
            groupBoxMenu.Enabled = !checkBox6.Checked;
            radioButton10.Enabled = !checkBox6.Checked;
            radioButton32.Enabled = !checkBox6.Checked;
            radioButton11.Enabled = !checkBox6.Checked;
            radioButton12.Enabled = !checkBox6.Checked;
            radioButton13.Enabled = !checkBox6.Checked;
            radioButton14.Enabled = !checkBox6.Checked;
            radioButton15.Enabled = !checkBox6.Checked;
            radioButton22.Enabled = !checkBox6.Checked;
            radioButton23.Enabled = !checkBox6.Checked;
            radioButton27.Enabled = !checkBox6.Checked;
            radioButton28.Enabled = !checkBox6.Checked;
            radioButton29.Enabled = !checkBox6.Checked;
            radioButton30.Enabled = !checkBox6.Checked;
            radioButton31.Enabled = !checkBox6.Checked;
            checkBox1.Enabled = !checkBox6.Checked;
            checkBox2.Enabled = !checkBox6.Checked;
            checkBox3.Enabled = !checkBox6.Checked;
            checkBox4.Enabled = !checkBox6.Checked;
            numericUpDown.Enabled = checkBox3.Checked && !checkBox6.Checked;
        }

        /// <summary>
        /// Offers a timestamped filename for exporting the rendered dialog in the selected image format.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Export(object sender, EventArgs e) {
            try {
                string timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
                saveFileDialog.FileName = "MessageBox-export-" + timestamp;
                if (!string.IsNullOrEmpty(pendingExportFileName)) {
                    string requested = pendingExportFileName;
                    pendingExportFileName = null;
                    string path = Path.GetFullPath(requested);
                    fileExtensionFilter.SetFilterForPath(path);
                    saveFileDialog.InitialDirectory = Path.GetDirectoryName(path);
                    saveFileDialog.FileName = Path.GetFileName(path);
                }
                saveFileDialog.Filter = fileExtensionFilter.GetFilter();
                saveFileDialog.FilterIndex = fileExtensionFilter.GetFilterIndex();
                if (saveFileDialog.ShowDialog(this).Equals(DialogResult.OK)) {
                    saveFileDialog.InitialDirectory = Path.GetDirectoryName(saveFileDialog.FileName);
                    settings.LastExportDirectory = saveFileDialog.InitialDirectory;
                    using (Bitmap image = GetMessageForm(settings.DialogAppearance)) {
                        StaticMethods.SaveBitmap(image, saveFileDialog.FileName);
                    }
                    SetStatusMessage(Localization.GetText("MessageExportFinished"),
                        StatusStripHandler.StatusMessageType.Temporary);
                } else {
                    SetStatusMessage(Localization.GetText("MessageExportCanceled"),
                        StatusStripHandler.StatusMessageType.Temporary);
                }
            } catch (Exception exception) {
                ShowException(exception, Localization.GetText("MessageExportFailed"));
            } finally {
                fileExtensionFilter.SetFilterIndex(saveFileDialog.FilterIndex);
                settings.ExtensionFilterIndex = fileExtensionFilter.GetFilterIndex();
            }
        }

        /// <summary>
        /// Constructs a custom message dialog using the selections on the main form.
        /// </summary>
        /// <returns>A custom message dialog configured with the current selections.</returns>
        private FortSoft.Tools.MessageForm CreateMessageForm() {
            return (FortSoft.Tools.MessageForm)CreateMessageFormFactory(settings.DialogAppearance)();
        }

        /// <summary>
        /// Captures the selected options before constructing a dialog on its capture thread.
        /// </summary>
        /// <param name="appearance">The system or local frame to apply to the created dialog.</param>
        /// <returns>
        /// A dialog factory that uses the captured options without reading the main form controls.
        /// </returns>
        private DialogFrame.FormFactory CreateMessageFormFactory(DialogFrame.Mode appearance) {
            Form parent = checkBox5.Checked ? this : null;
            string text = textBox2.Text;
            string caption = textBox1.Text;
            FortSoft.Tools.MessageForm.Buttons buttons = MessageFormButtons();
            FortSoft.Tools.MessageForm.BoxIcon icon = MessageFormBoxIcon();
            FortSoft.Tools.MessageForm.DefaultButton defaultButton = MessageFormDefaultButton();
            bool centerScreen = checkBox1.Checked;
            bool helpButton = checkBox2.Checked;
            int maximumWidth = checkBox3.Checked
                ? (int)numericUpDown.Value
                : FortSoft.Tools.MessageForm.defaultWidth;
            bool noWrap = checkBox4.Checked;
            bool useContextMenuStrip = radioContextMenuStrip.Checked;
            bool useCustomMenu = !radioNativeMenu.Checked;
            return new DialogFrame.FormFactory(() => {
                FortSoft.Tools.MessageForm form = new FortSoft.Tools.MessageForm(parent, text, caption,
                    buttons, icon, defaultButton, centerScreen, helpButton, maximumWidth, noWrap,
                    useContextMenuStrip, useCustomMenu);
                DialogFrame.Apply(form, appearance);
                return form;
            });
        }

        /// <summary>
        /// Captures the configured message dialog with its selected active appearance.
        /// </summary>
        /// <param name="appearance">The system or local frame selected for the dialog.</param>
        /// <returns>The rendered dialog bitmap. The caller owns it.</returns>
        private Bitmap GetMessageForm(DialogFrame.Mode appearance) {
            if (checkBox6.Checked) {
                return DialogFrame.RenderMessageBox(textBox2.Text, textBox1.Text,
                    MessageBoxButtons(), MessageBoxIcon(), MessageBoxDefaultButton(), appearance);
            }
            return DialogFrame.Render(CreateMessageFormFactory(appearance), (int)MessageFormDefaultButton(),
                appearance);
        }

        /// <summary>
        /// Applies saved dialog options and print settings to the demo controls.
        /// </summary>
        private void LoadSettings() {
            ApplyDialogSettings(settings);
            if (settings.MainFormCenterScreen) {
                StartPosition = FormStartPosition.CenterScreen;
            }
            fileExtensionFilter.SetFilterIndex(settings.ExtensionFilterIndex);
        }

        /// <summary>
        /// Applies saved or initial dialog values through the same main-form controls.
        /// </summary>
        /// <param name="source">The dialog values to display in the main form.</param>
        private void ApplyDialogSettings(Settings source) {
            textBox1.Text = source.Caption;
            textBox2.Text = source.Text;
            checkBox6.Checked = source.ShowMessageBox;
            if (!source.UseCustomMenu) {
                radioNativeMenu.Checked = true;
            } else if (source.UseContextMenuStrip) {
                radioContextMenuStrip.Checked = true;
            } else {
                radioContextMenu.Checked = true;
            }
            checkBox5.Checked = source.SetParentForm;
            checkBox4.Checked = source.SetNoWrap;
            checkBox3.Checked = source.SetMaximumWidth;
            checkBox2.Checked = source.DisplayHelpButton;
            checkBox1.Checked = source.BoxCenterScreen;
            SetMaximumWidthValue(source.MaximumWidth);
            SelectDialogOption(groupBox1, (FortSoft.Tools.MessageForm.BoxIcon)source.IconIndex);
            SelectDialogOption(groupBox2, (FortSoft.Tools.MessageForm.Buttons)source.ButtonsIndex);
            SelectDialogOption(groupBox3,
                (FortSoft.Tools.MessageForm.DefaultButton)source.DefaultButtonIndex);
            appearanceButtons[(int)source.DialogAppearance].Checked = true;
            EnableControls();
            CheckDefaultRadioButtons();
        }

        /// <summary>
        /// Shows the dialog width without truncating widths accepted by the command line.
        /// </summary>
        private void SetMaximumWidthValue(int maximumWidth) {
            int width = maximumWidth > 0 ? maximumWidth : FortSoft.Tools.MessageForm.defaultWidth;
            numericUpDown.Minimum = Math.Min(numericUpDown.Minimum, width);
            numericUpDown.Maximum = Math.Max(numericUpDown.Maximum, width);
            numericUpDown.Value = width;
        }

        /// <summary>
        /// Selects the radio button labeled with the specified dialog option.
        /// </summary>
        private static void SelectDialogOption(GroupBox group, Enum option) {
            string name = option.ToString();
            foreach (RadioButton button in group.Controls) {
                if (string.Equals(name, button.Text.Replace(" ", string.Empty), StringComparison.Ordinal)) {
                    button.Checked = true;
                    break;
                }
            }
        }

        /// <summary>
        /// Updates the width controls when the maximum-width option changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void MaximumCheckedChanged(object sender, EventArgs e) {
            CheckBox checkBox = (CheckBox)sender;
            numericUpDown.Enabled = checkBox.Checked;
            if (checkBox.Checked) {
                numericUpDown.Select(0, numericUpDown.Value.ToString().Length);
                numericUpDown.Focus();
            }
        }

        /// <summary>
        /// Maps the selected action buttons to the Windows message box values.
        /// </summary>
        /// <returns>The matching standard button set.</returns>
        private MessageBoxButtons MessageBoxButtons() {
            if (radioButton17.Checked) {
                return System.Windows.Forms.MessageBoxButtons.OKCancel;
            } else if (radioButton18.Checked) {
                return System.Windows.Forms.MessageBoxButtons.AbortRetryIgnore;
            } else if (radioButton19.Checked) {
                return System.Windows.Forms.MessageBoxButtons.YesNoCancel;
            } else if (radioButton20.Checked) {
                return System.Windows.Forms.MessageBoxButtons.YesNo;
            } else if (radioButton21.Checked) {
                return System.Windows.Forms.MessageBoxButtons.RetryCancel;
            } else {
                return System.Windows.Forms.MessageBoxButtons.OK;
            }
        }

        /// <summary>
        /// Maps the selected default button to the Windows message box value.
        /// </summary>
        /// <returns>The matching standard default button.</returns>
        private MessageBoxDefaultButton MessageBoxDefaultButton() {
            if (radioButton25.Checked) {
                return System.Windows.Forms.MessageBoxDefaultButton.Button2;
            } else if (radioButton26.Checked) {
                return System.Windows.Forms.MessageBoxDefaultButton.Button3;
            } else {
                return System.Windows.Forms.MessageBoxDefaultButton.Button1;
            }
        }

        /// <summary>
        /// Maps the selected icon to the Windows message box value.
        /// </summary>
        /// <returns>The matching standard message icon.</returns>
        private MessageBoxIcon MessageBoxIcon() {
            if (radioButton2.Checked) {
                return System.Windows.Forms.MessageBoxIcon.Hand;
            } else if (radioButton3.Checked) {
                return System.Windows.Forms.MessageBoxIcon.Stop;
            } else if (radioButton4.Checked) {
                return System.Windows.Forms.MessageBoxIcon.Error;
            } else if (radioButton5.Checked) {
                return System.Windows.Forms.MessageBoxIcon.Question;
            } else if (radioButton6.Checked) {
                return System.Windows.Forms.MessageBoxIcon.Exclamation;
            } else if (radioButton7.Checked) {
                return System.Windows.Forms.MessageBoxIcon.Warning;
            } else if (radioButton8.Checked) {
                return System.Windows.Forms.MessageBoxIcon.Asterisk;
            } else if (radioButton9.Checked) {
                return System.Windows.Forms.MessageBoxIcon.Information;
            } else {
                return System.Windows.Forms.MessageBoxIcon.None;
            }
        }

        /// <summary>
        /// Maps the selected icon to the custom message dialog value.
        /// </summary>
        /// <returns>The matching custom dialog icon.</returns>
        private FortSoft.Tools.MessageForm.BoxIcon MessageFormBoxIcon() {
            if (radioButton2.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Hand;
            } else if (radioButton3.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Stop;
            } else if (radioButton4.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Error;
            } else if (radioButton5.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Question;
            } else if (radioButton6.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Exclamation;
            } else if (radioButton7.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Warning;
            } else if (radioButton8.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Asterisk;
            } else if (radioButton9.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Information;
            } else if (radioButton10.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.OK;
            } else if (radioButton32.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.OKBlue;
            } else if (radioButton11.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Shield;
            } else if (radioButton12.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.ShieldError;
            } else if (radioButton13.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.ShieldQuestion;
            } else if (radioButton14.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.ShieldQuestionRed;
            } else if (radioButton15.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.ShieldWarning;
            } else if (radioButton28.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.ShieldOK;
            } else if (radioButton29.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.WinLogo;
            } else if (radioButton30.Checked) {
                return FortSoft.Tools.MessageForm.BoxIcon.Application;
            } else {
                return FortSoft.Tools.MessageForm.BoxIcon.None;
            }
        }

        /// <summary>
        /// Maps the selected action buttons to the custom message dialog set.
        /// </summary>
        /// <returns>The matching custom dialog button set.</returns>
        private FortSoft.Tools.MessageForm.Buttons MessageFormButtons() {
            if (radioButton17.Checked) {
                return FortSoft.Tools.MessageForm.Buttons.OKCancel;
            } else if (radioButton18.Checked) {
                return FortSoft.Tools.MessageForm.Buttons.AbortRetryIgnore;
            } else if (radioButton19.Checked) {
                return FortSoft.Tools.MessageForm.Buttons.YesNoCancel;
            } else if (radioButton20.Checked) {
                return FortSoft.Tools.MessageForm.Buttons.YesNo;
            } else if (radioButton21.Checked) {
                return FortSoft.Tools.MessageForm.Buttons.RetryCancel;
            } else if (radioButton22.Checked) {
                return FortSoft.Tools.MessageForm.Buttons.YesAllNoCancel;
            } else if (radioButton23.Checked) {
                return FortSoft.Tools.MessageForm.Buttons.DeleteAllSkipCancel;
            } else if (radioButton31.Checked) {
                return FortSoft.Tools.MessageForm.Buttons.YesAllNoAll;
            } else {
                return FortSoft.Tools.MessageForm.Buttons.OK;
            }
        }

        /// <summary>
        /// Maps the selected default button to the custom message dialog value.
        /// </summary>
        /// <returns>The matching custom dialog default button.</returns>
        private FortSoft.Tools.MessageForm.DefaultButton MessageFormDefaultButton() {
            if (radioButton25.Checked) {
                return FortSoft.Tools.MessageForm.DefaultButton.Button2;
            } else if (radioButton26.Checked) {
                return FortSoft.Tools.MessageForm.DefaultButton.Button3;
            } else if (radioButton27.Checked) {
                return FortSoft.Tools.MessageForm.DefaultButton.Button4;
            } else {
                return FortSoft.Tools.MessageForm.DefaultButton.Button1;
            }
        }

        /// <summary>
        /// Tracks the new child dialog while it is displayed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data containing the created dialog.</param>
        private void OnDialogCreated(object sender, CodeGeneratorEventArgs e) {
            if (dialog == null || !dialog.Visible) {
                dialog = e.Dialog;
            }
        }

        /// <summary>
        /// Reflects update-check progress in the status bar.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The update checker state and text.</param>
        private void OnUpdateCheckStateChanged(object sender, UpdateCheckForm.StateEventArgs e) {
            if (IsDisposed || Disposing) {
                return;
            }
            SetStatusMessage(e.Message, StatusStripHandler.StatusMessageType.Temporary);
        }

        /// <summary>
        /// Handles the configured Escape action and Select All in the numeric field.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The key and modifier state.</param>
        private void OnKeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode.Equals(Keys.Escape)) {
                switch (settings.EscapeFunction) {
                    case 1:
                        Close();
                        break;
                    case 2:
                        WindowState = FormWindowState.Minimized;
                        break;
                }
            } else if (e.Control && e.KeyCode.Equals(Keys.A) && sender is NumericUpDown) {
                e.SuppressKeyPress = true;
                NumericUpDown numericUpDown = (NumericUpDown)sender;
                numericUpDown.Select(0, numericUpDown.Text.Length);
            }
        }

        /// <summary>
        /// Applies overwrite behavior to the numeric field when Insert is active.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The input character and handled flag.</param>
        private void OnKeyPress(object sender, KeyPressEventArgs e) {
            if (sender is NumericUpDown) {
                NumericUpDown numericUpDown = (NumericUpDown)sender;
                if (IsKeyLocked(Keys.Insert) && char.IsDigit(e.KeyChar) && !numericUpDown.ReadOnly) {
                    FieldInfo fieldInfo = numericUpDown.GetType().GetField(Constants.NumericUpDownEdit,
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    System.Windows.Forms.TextBox textBox =
                        (System.Windows.Forms.TextBox)fieldInfo.GetValue(numericUpDown);
                    if (textBox.SelectionLength.Equals(0) && textBox.SelectionStart < textBox.TextLength) {
                        int selectionStart = textBox.SelectionStart;
                        StringBuilder stringBuilder = new StringBuilder(numericUpDown.Text);
                        stringBuilder[textBox.SelectionStart] = e.KeyChar;
                        e.Handled = true;
                        textBox.Text = stringBuilder.ToString();
                        textBox.SelectionStart = selectionStart + 1;
                    }
                }
            }
        }

        /// <summary>
        /// Reports that the test dialog's Help button was pressed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data, including the cancellation flag.</param>
        private void OnMessageFormHelpButtonClicked(object sender, CancelEventArgs e) {
            SetStatusMessage(Localization.GetText("MessageHelpButtonClicked"),
                StatusStripHandler.StatusMessageType.PersistentB);
        }

        /// <summary>
        /// Reports that the test dialog raised a help request.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="hlpevent">The help request data.</param>
        private void OnMessageFormHelpRequested(object sender, HelpEventArgs hlpevent) {
            SetStatusMessage(Localization.GetText("MessageHelpRequested"),
                StatusStripHandler.StatusMessageType.PersistentB);
        }

        /// <summary>
        /// Returns focus to the currently tracked child dialog.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OnFormActivated(object sender, EventArgs e) {
            if (dialog != null) {
                dialog.Activate();
            }
        }

        /// <summary>
        /// Checks whether a child dialog is open and saves settings when closing is allowed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The close request and its cancellation state.</param>
        private void OnFormClosing(object sender, FormClosingEventArgs e) {
            if (dialog != null && dialog.Visible) {
                e.Cancel = true;
                return;
            }
            if (suppressSaveData) {
                persistWindowState.SavingOptions = PersistWindowState.PersistWindowStateSavingOptions.None;
            } else {
                SaveSettings();
            }
            persistWindowState.DisableSavePosition = false;
            if (restart) {
                Application.Restart();
            }
        }

        /// <summary>
        /// Opens the localized Help window.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void OpenHelp(object sender, EventArgs e) {
            Program.ShowHelp();
        }

        /// <summary>
        /// Sets the paper, orientation, printer, and margins for subsequent print jobs.
        /// </summary>
        private void ShowPageSetup(object sender, EventArgs e) {
            try {
#if NET48
                Program.PrintSettings.ShowPageSetupDialog(this);
#else
                PageSettings selected = FortSoft.Tools.Print.SelectPageSettings(this, pageSettings);
                if (selected != null) {
                    pageSettings = selected;
                    PrintSettings.Save("MainForm", pageSettings.PrinterSettings, pageSettings, null);
                }
#endif
            } catch (Exception exception) {
                ShowException(exception, Localization.GetText("MessagePageSetupFailed"));
            }
        }

        /// <summary>
        /// Prints the configured message dialog.
        /// </summary>
        private void Print(object sender, EventArgs e) => PrintOutput(false);

        /// <summary>
        /// Previews the configured message dialog on the selected paper.
        /// </summary>
        private void PrintPreview(object sender, EventArgs e) => PrintOutput(true);

        /// <summary>
        /// Uses the same rendered dialog and page settings for printing and preview.
        /// </summary>
        private void PrintOutput(bool preview) {
            try {
                using (Bitmap image = GetMessageForm(settings.DialogAppearance)) {
                    string title = Program.GetTitle(Localization.GetText("CaptionPrintOutput"));
#if NET48
                    if (!preview) {
                        FortSoft.Tools.Print.Show(this, image, title, Program.PrintSettings);
                        return;
                    }
                    PrinterSettings printer;
                    PageSettings page;
                    bool configured;
                    Program.PrintSettings.GetSettings(out printer, out page, out configured);
#else
                    PrinterSettings printer = (PrinterSettings)pageSettings.PrinterSettings.Clone();
                    PageSettings page = (PageSettings)pageSettings.Clone();
#endif
                    using (PrintDocument document = new PrintDocument {
                        DocumentName = title,
                        PrinterSettings = printer,
                        DefaultPageSettings = page
                    }) {
                        document.DefaultPageSettings.PrinterSettings = document.PrinterSettings;
                        document.BeginPrint += new PrintEventHandler(BeginPrint);
                        document.PrintPage += new PrintPageEventHandler((sender, e) => PrintPage(image, e));
                        document.EndPrint += new PrintEventHandler(EndPrint);
#if !NET48
                        if (!preview) {
                            using (PrintDialog printDialog = new PrintDialog { Document = document }) {
                                if (printDialog.ShowDialog(this) == DialogResult.OK) {
                                    document.DefaultPageSettings.PrinterSettings = document.PrinterSettings;
                                    pageSettings = document.DefaultPageSettings;
                                    PrintSettings.Save("MainForm", document.PrinterSettings,
                                        pageSettings, null);
                                    document.Print();
                                }
                            }
                            return;
                        }
#endif
                        string caption = Localization.GetText("MenuItemPrintPreview");
                        caption = Program.GetTitle(caption.Replace("&", string.Empty));
#if NET48
                        MethodInvoker print = new MethodInvoker(() =>
                            FortSoft.Tools.Print.Show(this, image, title, Program.PrintSettings));
                        FortSoft.Tools.Print.ShowPreview(this, document, caption,
                            new HelpEventHandler(OpenHelp),
                            print);
#else
                        MethodInvoker print = new MethodInvoker(() => PrintOutput(false));
                        FortSoft.Tools.Print.ShowPreview(this, document, caption,
                            new HelpEventHandler(OpenHelp), print);
#endif
                    }
                }
            } catch (Exception exception) {
                ShowException(exception, Localization.GetText("MessagePrintingFailed"));
            }
        }

        /// <summary>
        /// Scales and draws the captured dialog within the printable part of the selected margins.
        /// </summary>
        private void PrintPage(Bitmap image, PrintPageEventArgs e) {
            FortSoft.Tools.Print.DrawImagePage(image, e, printAction == PrintAction.PrintToPreview);
        }

        /// <summary>
        /// Restarts the demo to apply changes that require recreating the application.
        /// </summary>
        private void RestartApplication() {
            if (Program.IsDebugging) {
                Close();
            } else {
                restart = true;
                Close();
            }
        }

        /// <summary>
        /// Saves the selected dialog options and print preferences.
        /// </summary>
        private void SaveSettings() {
            settings.Caption = textBox1.Text;
            settings.Text = textBox2.Text;
            settings.IconIndex = (int)MessageFormBoxIcon();
            settings.ButtonsIndex = (int)MessageFormButtons();
            settings.DefaultButtonIndex = (int)MessageFormDefaultButton();
            settings.BoxCenterScreen = checkBox1.Checked;
            settings.DisplayHelpButton = checkBox2.Checked;
            settings.SetMaximumWidth = checkBox3.Checked;
            settings.MaximumWidth = (int)numericUpDown.Value;
            settings.SetNoWrap = checkBox4.Checked;
            settings.SetParentForm = checkBox5.Checked;
            settings.ShowMessageBox = checkBox6.Checked;
            settings.UseCustomMenu = !radioNativeMenu.Checked;
            settings.UseContextMenuStrip = radioContextMenuStrip.Checked;
            settings.Save();
        }

        /// <summary>
        /// Displays a status message with its requested priority and lifetime.
        /// </summary>
        private void SetStatusMessage(string text, StatusStripHandler.StatusMessageType type) {
            if (!string.IsNullOrEmpty(text)
                    && !text.EndsWith(Constants.ThreeDots, StringComparison.Ordinal)) {
                text = text.Trim(Constants.Period);
            }
            statusHandler.SetMessage(type, text);
        }

        /// <summary>
        /// Opens the application information dialog.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ShowAbout(object sender, EventArgs e) {
            dialog = CreateAboutForm();
            dialog.HelpRequested += new HelpEventHandler(OpenHelp);
            dialog.ShowDialog();
        }

        /// <summary>
        /// Builds the About dialog with product, version, runtime, and website information.
        /// </summary>
        /// <returns>The configured About dialog.</returns>
        private static AboutForm CreateAboutForm() {
            Assembly assembly = typeof(MainForm).Assembly;
            StringBuilder information = new StringBuilder()
                .AppendLine(Program.GetTitle()).AppendLine(Localization.GetText("Description")).AppendLine()
                .Append(Localization.GetText("LabelVersion")).Append(' ')
                .AppendLine(assembly.GetName().Version.ToString())
                .AppendLine(((AssemblyCopyrightAttribute)assembly.GetCustomAttributes(
                    typeof(AssemblyCopyrightAttribute), false)[0]).Copyright)
                .Append(Localization.GetText("LabelTargetPlatform")).Append(' ').Append(TargetFramework);
            AboutForm form = new AboutForm(true, true, Localization.GetMenuText);
            try {
                Image image = Program.ApplicationIcon.ToBitmap();
                form.Disposed += new EventHandler((sender, e) => image.Dispose());
                form.Text = Localization.GetText("CaptionAbout") + " " + Program.GetTitle();
                form.Icon = Program.ApplicationIcon;
                form.ProductImage = image;
                form.ProductInformation = information.ToString();
                form.WebsiteLabel = Localization.GetText("LabelWebsite");
                form.WebsiteUrl = Localization.GetText("Website").TrimEnd('/') + "/messageform/";
                using (Stream stream = assembly.GetManifestResourceStream("MessageForm.License.txt"))
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8)) {
                    form.LicenseText = reader.ReadToEnd();
                }
#if NET48
                form.PrintSettings = Program.PrintSettings;
#endif
                Localization.Attach(form, "CaptionAbout");
                Program.RememberInformationWindow(form, false);
                return form;
            } catch {
                form.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Shows the C# example for the currently selected dialog options.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ShowCode(object sender, EventArgs e) {
            codeGenerator.BoxButtons = MessageBoxButtons();
            codeGenerator.BoxDefaultButton = MessageBoxDefaultButton();
            codeGenerator.BoxIcon = MessageBoxIcon();
            codeGenerator.Caption = textBox1.Text;
            codeGenerator.CenterScreen = checkBox1.Checked;
            codeGenerator.FormBoxIcon = MessageFormBoxIcon();
            codeGenerator.FormButtons = MessageFormButtons();
            codeGenerator.FormDefaultButton = MessageFormDefaultButton();
            codeGenerator.MaximumWidth = checkBox3.Checked
                ? (int)numericUpDown.Value
                : FortSoft.Tools.MessageForm.defaultWidth;
            codeGenerator.NoWrap = checkBox4.Checked;
            codeGenerator.UseCustomMenu = !radioNativeMenu.Checked;
            codeGenerator.UseContextMenuStrip = radioContextMenuStrip.Checked;
            codeGenerator.SetParent = checkBox5.Checked;
            codeGenerator.ShowHelpButton = checkBox2.Checked;
            codeGenerator.ShowMessageBox = checkBox6.Checked;
            codeGenerator.Text = textBox2.Text;
            codeGenerator.ShowCode();
        }

        /// <summary>
        /// Opens the same argument tester as /T and applies an explicitly accepted result.
        /// </summary>
        private void ShowCommandLineTest(object sender, EventArgs e) {
            using (ArgumentParserForm form = new ArgumentParserForm(true)) {
                if (form.ShowDialog(this) == DialogResult.OK) {
                    ApplyCommandLineOptions(form.ParsedArguments);
                }
            }
        }

        /// <summary>
        /// Updates the sample dialog and stages the output name for the normal Save dialog.
        /// </summary>
        private void ApplyCommandLineOptions(ArgumentParser arguments) {
            checkBox6.Checked = false;
            textBox1.Text = arguments.Caption;
            textBox2.Text = arguments.Text;
            SelectDialogOption(groupBox1, arguments.BoxIcon);
            SelectDialogOption(groupBox2, arguments.Buttons);
            SelectDialogOption(groupBox3, arguments.DefaultButton);
            checkBox2.Checked = arguments.DisplayHelpButton;
            checkBox3.Checked = arguments.MaximumWidth > 0;
            SetMaximumWidthValue(arguments.MaximumWidth);
            checkBox4.Checked = arguments.NoWrap;
            DialogFrame.Mode appearance = arguments.BasicTheme
                ? DialogFrame.Mode.WindowsBasic
                : DialogFrame.Mode.System;
            appearanceButtons[(int)appearance].Checked = true;
            pendingExportFileName = arguments.OutputFilePath;
        }

        /// <summary>
        /// Displays the local command-line reference.
        /// </summary>
        private void ShowCommandLineHelp(object sender, EventArgs e) {
            Program.ShowCommandLineHelp(this);
        }

        /// <summary>
        /// Shows the requested dialog and reports which action button the user selected.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ShowDialog(object sender, EventArgs e) {
            SaveSettings();
            StringBuilder stringBuilder = new StringBuilder(Localization.GetText("LabelDialogResult"));
            stringBuilder.Append(Constants.Space);
            if (checkBox6.Checked) {
                IWin32Window owner = checkBox5.Checked ? this : null;
                DialogResult dialogResult = DialogFrame.ShowMessageBox(owner, textBox2.Text,
                    textBox1.Text, MessageBoxButtons(), MessageBoxIcon(), MessageBoxDefaultButton(),
                    settings.DialogAppearance);
                stringBuilder.Append(dialogResult.ToString());
                SetStatusMessage(stringBuilder.ToString(), StatusStripHandler.StatusMessageType.PersistentB);
            } else {
                FortSoft.Tools.MessageForm messageForm;
                messageForm = CreateMessageForm();
                messageForm.HelpButtonClicked += new CancelEventHandler(OnMessageFormHelpButtonClicked);
                messageForm.HelpRequested += new HelpEventHandler(OnMessageFormHelpRequested);
                dialog = messageForm;
                stringBuilder.Append(messageForm.ShowDialog(messageForm.DialogParent).ToString())
                    .Append(CultureInfo.InvariantCulture.TextInfo.ListSeparator)
                    .Append(Constants.Space)
                    .Append(Localization.GetText("LabelClickedButton"))
                    .Append(Constants.Space)
                    .Append(messageForm.MessageBoxClickedButton.ToString());
                SetStatusMessage(stringBuilder.ToString(), StatusStripHandler.StatusMessageType.PersistentB);
            }
        }

        /// <summary>
        /// Records the error and presents it in the main window.
        /// </summary>
        /// <param name="exception">The exception to log and display.</param>
        private void ShowException(Exception exception) => ShowException(exception, null);

        /// <summary>
        /// Records the error and presents it in the main window.
        /// </summary>
        /// <param name="exception">The exception to log and display.</param>
        /// <param name="statusMessage">The optional status text to show with the error.</param>
        private void ShowException(Exception exception, string statusMessage) {
            Debug.WriteLine(exception);
            ErrorLog.WriteLine(exception);
            string statusText = string.IsNullOrEmpty(statusMessage) ? exception.Message : statusMessage;
            SetStatusMessage(statusText, StatusStripHandler.StatusMessageType.PersistentA);
            StringBuilder title = new StringBuilder()
                .Append(Program.GetTitle())
                .Append(Constants.Space)
                .Append(Constants.EnDash)
                .Append(Constants.Space)
                .Append(Localization.GetText("CaptionError"));
            dialog = new FortSoft.Tools.MessageForm(this, exception.Message, title.ToString(),
                FortSoft.Tools.MessageForm.Buttons.OK,
                FortSoft.Tools.MessageForm.BoxIcon.Error);
            dialog.HelpRequested += new HelpEventHandler(OpenHelp);
            try {
                dialog.ShowDialog(this);
            } finally {
                statusHandler.SetMessage(StatusStripHandler.StatusMessageType.PersistentA);
                SetStatusMessage(statusText, StatusStripHandler.StatusMessageType.Temporary);
            }
        }

        /// <summary>
        /// Updates available options and default selections for the chosen dialog type.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ShowMessageBoxCheckedChanged(object sender, EventArgs e) {
            EnableControls();
            CheckDefaultRadioButtons();
        }

        /// <summary>
        /// Edits the demo preferences and applies any changes that require a restart.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ShowPreferences(object sender, EventArgs e) {
            using (PreferencesForm preferencesForm = new PreferencesForm()) {
                preferencesForm.HelpButtonClicked += new CancelEventHandler(OpenHelp);
                preferencesForm.HelpRequested += new HelpEventHandler(OpenHelp);
                preferencesForm.Settings = settings;
                Program.RememberInformationWindow(preferencesForm, false);
                dialog = preferencesForm;
                try {
                    if (preferencesForm.ShowDialog(this) == DialogResult.OK) {
                        if (settings.Language != Localization.Language) {
                            Localization.SetLanguage(settings.Language);
                        } else {
                            BuildMainMenu();
                        }
                        SetStatusMessage(Localization.GetText("MessagePreferencesSaved"),
                            StatusStripHandler.StatusMessageType.Temporary);
                        if (preferencesForm.RestartRequired) {
                            RestartApplication();
                        }
                    }
                } finally {
                    dialog = null;
                }
            }
        }

        /// <summary>
        /// Switches the theme preference and restarts the demo to apply it.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void ToggleThemes(object sender, EventArgs e) {
            settings.DisableThemes = !settings.DisableThemes;
            RestartApplication();
        }
    }
}
