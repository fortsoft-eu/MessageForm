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
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace MessageForm {

    /// <summary>
    /// Initializes the demo and creates the application dialogs and resources.
    /// </summary>
    public static class Program {

        /// <summary>
        /// Caches the application, confirmation, and warning icons.
        /// </summary>
        private static Icon applicationIcon, okIcon, warningIcon;

#if NET48
        /// <summary>
        /// Retains the page setup shared by the main window and information dialogs.
        /// </summary>
        internal static readonly Print PrintSettings = FortSoft.Tools.PrintSettings.Create("MainForm");
#endif

        /// <summary>
        /// Creates an icon from the corresponding embedded resource.
        /// </summary>
        /// <param name="index">The number used in the embedded icon resource name.</param>
        /// <returns>An independent icon that the caller can dispose.</returns>
        private static Icon LoadEmbeddedIcon(int index) {
            using (Stream stream = typeof(Program).Assembly.GetManifestResourceStream("MessageForm.Icons."
                    + index + ".ico")) {
                using (Icon icon = new Icon(stream)) {
                    return (Icon)icon.Clone();
                }
            }
        }

        /// <summary>
        /// Loads and scales an embedded icon for the message dialog.
        /// </summary>
        /// <param name="resource">The identifier of the dialog icon to load.</param>
        /// <param name="size">The requested output size.</param>
        /// <returns>A scaled icon owned by the caller.</returns>
        private static Icon LoadDialogIcon(FortSoft.Tools.MessageForm.IconResource resource, Size size) {
            using (Icon icon = LoadEmbeddedIcon((int)resource - 1)) {
                return new Icon(icon, size);
            }
        }

        /// <summary>
        /// Gets the application icon used by the demo windows.
        /// </summary>
        internal static Icon ApplicationIcon => applicationIcon ?? (applicationIcon = LoadEmbeddedIcon(9));

        /// <summary>
        /// Gets the confirmation icon used by the demo.
        /// </summary>
        internal static Icon OKIcon => okIcon ?? (okIcon = LoadEmbeddedIcon(0));

        /// <summary>
        /// Gets the warning icon used by the demo.
        /// </summary>
        internal static Icon WarningIcon => warningIcon ?? (warningIcon = LoadEmbeddedIcon(7));

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        private static void Run(string[] args) {
            if (!Environment.OSVersion.Platform.Equals(PlatformID.Win32NT)) {
                MessageBox.Show(Localization.GetText("MessageApplicationCannotRun"),
                    GetTitle(Localization.GetText("CaptionError")), MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            Settings settings = new Settings();
            Localization.SetLanguage(settings.Language);
            if (!settings.DisableThemes) {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                settings.RenderWithVisualStyles = Application.RenderWithVisualStyles;
            }
            ArgumentParser argumentParser = new ArgumentParser();
            try {
                argumentParser.Arguments = args;
            } catch (Exception exception) {
                Debug.WriteLine(exception);
                ErrorLog.WriteLine(exception);
                MessageBox.Show(exception.Message, GetTitle(Localization.GetText("CaptionError")),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (argumentParser.HasArguments) {
                if (argumentParser.IsHelp) {
                    ShowCommandLineHelp(null);
                } else if (argumentParser.IsThisTest) {
                    try {
                        Application.Run(new ArgumentParserForm());
                    } catch (Exception exception) {
                        Debug.WriteLine(exception);
                        ErrorLog.WriteLine(exception);
                        MessageBox.Show(exception.Message, GetTitle(Localization.GetText("CaptionError")),
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(Localization.GetText("MessageApplicationError"), GetTitle(),
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                } else {
                    try {
                        if (Directory.Exists(Path.GetDirectoryName(argumentParser.OutputFilePath))
                                && !StaticMethods.IsNullOrWhiteSpace(
                                    Path.GetFileNameWithoutExtension(argumentParser.OutputFilePath))) {
                            DialogFrame.Mode appearance = argumentParser.BasicTheme
                                ? DialogFrame.Mode.WindowsBasic
                                : DialogFrame.Mode.System;
                            DialogFrame.FormFactory createForm = new DialogFrame.FormFactory(() => {
                                FortSoft.Tools.MessageForm messageForm = new FortSoft.Tools.MessageForm(
                                    argumentParser.Text, argumentParser.Caption, argumentParser.Buttons,
                                    argumentParser.BoxIcon, argumentParser.DefaultButton, true,
                                    argumentParser.DisplayHelpButton, argumentParser.MaximumWidth,
                                    argumentParser.NoWrap);
                                DialogFrame.Apply(messageForm, appearance);
                                return messageForm;
                            });
                            using (Bitmap image = DialogFrame.Render(createForm,
                                    (int)argumentParser.DefaultButton, appearance)) {
                                StaticMethods.SaveBitmap(image, argumentParser.OutputFilePath);
                            }
                        }
                    } catch (Exception exception) {
                        Debug.WriteLine(exception);
                        ErrorLog.WriteLine(exception);
                    }
                }
            } else {
                try {
                    SingleInstance.Run(() => new MainForm(settings));
                } catch (Exception exception) {
                    Debug.WriteLine(exception);
                    ErrorLog.WriteLine(exception);
                    MessageBox.Show(exception.Message, GetTitle(Localization.GetText("CaptionError")),
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show(Localization.GetText("MessageApplicationError"), GetTitle(),
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// <summary>
        /// Builds the title from application metadata and an optional window title.
        /// </summary>
        /// <returns>The application title, with the supplied window title when applicable.</returns>
        public static string GetTitle() {
            object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(
                typeof(AssemblyTitleAttribute), false);
            string title = null;
            if (attributes.Length > 0) {
                AssemblyTitleAttribute assemblyTitleAttribute = (AssemblyTitleAttribute)attributes[0];
                title = assemblyTitleAttribute.Title;
            }
            if (string.IsNullOrEmpty(title)) {
                return Application.ProductName;
            }
            return title;
        }

        /// <summary>
        /// Builds the title from application metadata and an optional window title.
        /// </summary>
        /// <param name="title">The text to append after the application title.</param>
        /// <returns>The application title, with the supplied window title when applicable.</returns>
        public static string GetTitle(string title) {
            return new StringBuilder()
                .Append(GetTitle())
                .Append(Constants.Space)
                .Append(Constants.EnDash)
                .Append(Constants.Space)
                .Append(title)
                .ToString();
        }

        /// <summary>
        /// Gets whether the debug build marker is active.
        /// </summary>
        public static bool IsDebugging {
            get {
                bool isDebugging = false;
                Debugging(ref isDebugging);
                return isDebugging;
            }
        }

        /// <summary>
        /// Configures the update checker with the demo's version source and display settings.
        /// </summary>
        /// <returns>The configured update checker dialog.</returns>
        internal static UpdateCheckForm CreateUpdateCheckForm() {
            string website = Localization.GetText("Website").TrimEnd('/').ToLowerInvariant()
                + "/" + Application.ProductName.ToLowerInvariant() + "/";
            UriBuilder updateUri = new UriBuilder(website + "api.php?get=ProductLatestVersion");
            updateUri.Host = Constants.RemoteApiSubdomain + "." + updateUri.Host;
            updateUri.Scheme = Constants.SchemeHttp;
            updateUri.Port = 80;
            UpdateCheckForm form = new UpdateCheckForm() {
                Text = GetTitle(Localization.GetText("CaptionUpdateCheck")),
                Icon = ApplicationIcon,
                SuccessIcon = OKIcon,
                CurrentVersion = Application.ProductVersion,
                WebsiteUrl = website,
                UpdateUrl = updateUri.Uri.AbsoluteUri,
                StartPosition = FormStartPosition.CenterParent
            };
            form.Error += new System.Threading.ThreadExceptionEventHandler(
                (sender, e) => ErrorLog.WriteLine(e.Exception));
            Localization.Attach(form, "CaptionUpdateCheck");
            RememberInformationWindow(form, false);
            return form;
        }

        /// <summary>
        /// Sets the debug build marker when this conditional method is included.
        /// </summary>
        /// <param name="isDebugging">The flag set when the debug marker is compiled in.</param>
        [Conditional("DEBUG")]
        private static void Debugging(ref bool isDebugging) => isDebugging = true;

        /// <summary>
        /// Initializes the demo, processes launch arguments, and starts the requested entry point.
        /// </summary>
        /// <param name="args">The arguments passed after the executable name.</param>
        [STAThread]
        public static void Main(string[] args) {
            FortSoft.Tools.MessageForm.IconProvider =
                new FortSoft.Tools.MessageForm.IconLoader(LoadDialogIcon);
            FortSoft.Tools.MessageForm.DefaultCaption = GetTitle();
            FindForm.ModelessFactory = () => {
                FindForm form = new FindForm(Localization.GetMenuText) {
                    Text = GetTitle(Localization.GetText("CaptionFind")),
                    Icon = LoadEmbeddedIcon(8)
                };
                form.HelpRequested += new HelpEventHandler((sender, e) => {
                    ShowHelp();
                    e.Handled = true;
                });
                Localization.Attach(form, "CaptionFind");
                RememberInformationWindow(form, true);
                return form;
            };
            try {
                Run(args);
            } finally {
                FindForm.CloseModeless();
                HelpForm.CloseModeless();
                AboutForm.CloseModeless();
                applicationIcon?.Dispose();
                okIcon?.Dispose();
                warningIcon?.Dispose();
            }
        }

        /// <summary>
        /// Builds the help guide, command-line options, and numeric values from their shared sources.
        /// </summary>
        internal static string GetHelpText() {
            StringBuilder text = new StringBuilder(Localization.GetText("HelpGuide").TrimEnd())
                .AppendLine().AppendLine()
                .AppendLine(Localization.GetText("HelpSwitches"));
            text.Append(GetCommandLineHelp());
            AppendHelpValues(text, "HelpLine3", typeof(FortSoft.Tools.MessageForm.Buttons));
            AppendHelpValues(text, "HelpLine4", typeof(FortSoft.Tools.MessageForm.BoxIcon));
            AppendHelpValues(text, "HelpLine5", typeof(FortSoft.Tools.MessageForm.DefaultButton));
            return text.ToString();
        }

        /// <summary>
        /// Displays the same local switch reference for the application menu, the tester and /h.
        /// </summary>
        internal static void ShowCommandLineHelp(IWin32Window owner) {
            string title = Localization.GetText("MenuItemCommandLineHelp").Replace("&", string.Empty);
            MessageBox.Show(owner, GetCommandLineHelp(), GetTitle(title), MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Lists the switches for the concise command-line help.
        /// </summary>
        private static string GetCommandLineHelp() {
            StringBuilder text = new StringBuilder();
            for (int index = 1; index <= 12; index++) {
                text.AppendLine(Localization.GetText("HelpLine" + index).Replace("\\t", "    "));
            }
            return text.ToString();
        }

        /// <summary>
        /// Lists the numeric arguments accepted for one command-line option.
        /// </summary>
        private static void AppendHelpValues(StringBuilder text, string key, Type valueType) {
            text.AppendLine().AppendLine(Localization.GetText(key).Replace("\\t", "\t"));
            foreach (Enum value in Enum.GetValues(valueType)) {
                text.Append("  ").Append(Convert.ToInt32(value)).Append("  ").AppendLine(value.ToString());
            }
        }

        /// <summary>
        /// Shows the localized Help window alongside the application.
        /// </summary>
        internal static void ShowHelp() {
            HelpForm.Display(null, false, CreateHelpForm);
        }

        /// <summary>
        /// Prepares the same localized Help window for the application and the command line.
        /// </summary>
        private static HelpForm CreateHelpForm() {
            HelpForm form = new HelpForm(true, true, Localization.GetMenuText);
            try {
                form.Icon = ApplicationIcon;
#if NET48
                form.PrintSettings = PrintSettings;
#endif
                Localization.Attach(form, "CaptionHelp");
                RememberInformationWindow(form, false);
                return form;
            } catch {
                form.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Associates the supplied information window with its placement tracker.
        /// </summary>
        /// <param name="form">The initialized form whose placement is stored and restored.</param>
        /// <param name="fixedHeight">Whether the form retains its current height.</param>
        internal static void RememberInformationWindow(Form form, bool fixedHeight) {
            PersistWindowState placement = new PersistWindowState {
                DetectionOptions = PersistWindowState.WindowDetectionOptions.NoDetection,
                FixHeight = fixedHeight,
                AllowSaveTopMost = false
            };
            placement.Error += new EventHandler<PersistWindowStateEventArgs>(
                (sender, e) => ErrorLog.WriteLine(e.Exception));
            form.Disposed += new EventHandler((sender, e) => placement.Dispose());
            placement.Parent = form;
        }
    }
}
