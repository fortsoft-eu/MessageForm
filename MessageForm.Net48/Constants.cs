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

namespace MessageForm {

    /// <summary>
    /// Constants used in many places in the application.
    /// </summary>
    public static class Constants {

        /// <summary>
        /// Over shoot of the BackgroundForm for capturing the window area of the
        /// MessageForm.
        /// </summary>
        public const int BackgroundFormOverShoot = 25;

        /// <summary>
        /// The default width of the old AboutForm.
        /// </summary>
        public const int DefaultAboutFormWidth = 420;

        /// <summary>
        /// The number of spaces used for indentation.
        /// </summary>
        public const int Indentation = 4;

        /// <summary>
        /// The time delay in milliseconds after which the window area will be
        /// captured.
        /// </summary>
        public const int ScreenFormCaptureDelay = 500;

        /// <summary>
        /// The time in seconds to display a temporary status message.
        /// </summary>
        public const int StatusLblInterval = 30;

        /// <summary>
        /// Requests that a window close through its system menu.
        /// </summary>
        public const int SC_CLOSE = 0xF060;

        /// <summary>
        /// Selects the system command that changes monitor power state.
        /// </summary>
        public const int SC_MONITORPOWER = 0xF170;

        /// <summary>
        /// Selects the system command that starts the screen saver.
        /// </summary>
        public const int SC_SCREENSAVE = 0xF140;

        /// <summary>
        /// Selects the system command that opens the Windows task list.
        /// </summary>
        public const int SC_TASKLIST = 0xF130;

        /// <summary>
        /// Clears the current selection in an edit control.
        /// </summary>
        public const int WM_CLEAR = 0x0303;

        /// <summary>
        /// Copies the current selection in an edit control.
        /// </summary>
        public const int WM_COPY = 0x0301;

        /// <summary>
        /// Cuts the current selection from an edit control.
        /// </summary>
        public const int WM_CUT = 0x0300;

        /// <summary>
        /// Reports horizontal scrolling for a window or scroll bar.
        /// </summary>
        public const int WM_HSCROLL = 0x114;

        /// <summary>
        /// Pastes clipboard contents into an edit control.
        /// </summary>
        public const int WM_PASTE = 0x0302;

        /// <summary>
        /// Delivers a system menu command to a window.
        /// </summary>
        public const int WM_SYSCOMMAND = 0x112;

        /// <summary>
        /// Backslash character used to decode and escape quoted command-line text.
        /// </summary>
        public const char BackSlash = '\\';

        /// <summary>
        /// Carriage-return character used in multiline text.
        /// </summary>
        public const char CarriageReturn = '\r';

        /// <summary>
        /// Closes a parenthesized expression in generated source.
        /// </summary>
        public const char ClosingParenthesis = ')';

        /// <summary>
        /// Colon character used in formatting and argument examples.
        /// </summary>
        public const char Colon = ':';

        /// <summary>
        /// Separates arguments in generated calls.
        /// </summary>
        public const char Comma = ',';

        /// <summary>
        /// Digit eight used by the demo input shortcuts.
        /// </summary>
        public const char Eight = '8';

        /// <summary>
        /// Separates the application title from a window-specific title.
        /// </summary>
        public const char EnDash = '–';

        /// <summary>
        /// Equal sign used in generated text and examples.
        /// </summary>
        public const char EqualSign = '=';

        /// <summary>
        /// Hyphen character used when formatting text.
        /// </summary>
        public const char Hyphen = '-';

        /// <summary>
        /// Line-feed character used to split multiline text.
        /// </summary>
        public const char LineFeed = '\n';

        /// <summary>
        /// Lowercase t used when generating escaped text.
        /// </summary>
        public const char LowerCaseT = 't';

        /// <summary>
        /// Opens a parenthesized expression in generated source.
        /// </summary>
        public const char OpeningParenthesis = '(';

        /// <summary>
        /// Period character used when formatting captions and status text.
        /// </summary>
        public const char Period = '.';

        /// <summary>
        /// Question mark used in the help switch and formatted text.
        /// </summary>
        public const char QuestionMark = '?';

        /// <summary>
        /// Quotes command-line arguments and generated string literals.
        /// </summary>
        public const char QuotationMark = '"';

        /// <summary>
        /// Terminates an emitted C# statement.
        /// </summary>
        public const char Semicolon = ';';

        /// <summary>
        /// Digit seven used by the demo input shortcuts.
        /// </summary>
        public const char Seven = '7';

        /// <summary>
        /// Forward slash used when joining or trimming URL components.
        /// </summary>
        public const char Slash = '/';

        /// <summary>
        /// Separates unquoted command-line arguments and generated text.
        /// </summary>
        public const char Space = ' ';

        /// <summary>
        /// Digit two used by the demo input shortcuts.
        /// </summary>
        public const char Two = '2';

        /// <summary>
        /// Separates names and wildcard patterns in a file dialog filter.
        /// </summary>
        public const char VerticalBar = '|';

        /// <summary>
        /// Tab character used by the application text helpers.
        /// </summary>
        public const char VerticalTab = '\t';

        /// <summary>
        /// Digit zero used by the demo input shortcuts.
        /// </summary>
        public const char Zero = '0';

        /// <summary>
        /// Source fragment for calling the standard Windows message box.
        /// </summary>
        public const string CodeGeneratorMsgBoxInst = "MessageBox.Show";

        /// <summary>
        /// Source fragment that declares and constructs the custom message dialog.
        /// </summary>
        public const string CodeGeneratorMsgFormInst = "FortSoft.Tools.MessageForm messageForm = new "
            + "FortSoft.Tools.MessageForm";

        /// <summary>
        /// Source fragment that starts the modal dialog call.
        /// </summary>
        public const string CodeGeneratorMsgFormShowDlg = "messageForm.ShowDialog";

        /// <summary>
        /// Null literal used in generated C#.
        /// </summary>
        public const string CodeGeneratorNull = "null";

        /// <summary>
        /// Empty string expression used in generated C#.
        /// </summary>
        public const string CodeGeneratorStringEmpty = "string.Empty";

        /// <summary>
        /// Current-instance expression used as the owner in an example.
        /// </summary>
        public const string CodeGeneratorThis = "this";

        /// <summary>
        /// Hyphen switch that selects the button combination.
        /// </summary>
        public const string CommandLineSwitchUB = "-b";

        /// <summary>
        /// Hyphen switch that sets the title.
        /// </summary>
        public const string CommandLineSwitchUC = "-c";

        /// <summary>
        /// Hyphen switch that chooses the default action button.
        /// </summary>
        public const string CommandLineSwitchUD = "-d";

        /// <summary>
        /// Hyphen switch that enables the dialog Help button.
        /// </summary>
        public const string CommandLineSwitchUE = "-e";

        /// <summary>
        /// Hyphen switch that opens command-line help.
        /// </summary>
        public const string CommandLineSwitchUH = "-h";

        /// <summary>
        /// Hyphen switch that selects the dialog icon.
        /// </summary>
        public const string CommandLineSwitchUI = "-i";

        /// <summary>
        /// Hyphen switch that sets the maximum dialog width.
        /// </summary>
        public const string CommandLineSwitchUM = "-m";

        /// <summary>
        /// Hyphen switch that sets the image output path.
        /// </summary>
        public const string CommandLineSwitchUO = "-o";

        /// <summary>
        /// Hyphen switch that opens command-line help.
        /// </summary>
        public const string CommandLineSwitchUQ = "-?";

        /// <summary>
        /// Hyphen switch that uses the basic theme.
        /// </summary>
        public const string CommandLineSwitchUS = "-s";

        /// <summary>
        /// Hyphen switch that sets the message text.
        /// </summary>
        public const string CommandLineSwitchUT = "-t";

        /// <summary>
        /// Hyphen switch that opens the argument parser test.
        /// </summary>
        public const string CommandLineSwitchUU = "-T";

        /// <summary>
        /// Hyphen switch that disables wrapping.
        /// </summary>
        public const string CommandLineSwitchUW = "-w";

        /// <summary>
        /// Slash switch that selects the button combination.
        /// </summary>
        public const string CommandLineSwitchWB = "/b";

        /// <summary>
        /// Slash switch that sets the title.
        /// </summary>
        public const string CommandLineSwitchWC = "/c";

        /// <summary>
        /// Slash switch that chooses the default action button.
        /// </summary>
        public const string CommandLineSwitchWD = "/d";

        /// <summary>
        /// Slash switch that enables the dialog Help button.
        /// </summary>
        public const string CommandLineSwitchWE = "/e";

        /// <summary>
        /// Slash switch that opens command-line help.
        /// </summary>
        public const string CommandLineSwitchWH = "/h";

        /// <summary>
        /// Slash switch that selects the dialog icon.
        /// </summary>
        public const string CommandLineSwitchWI = "/i";

        /// <summary>
        /// Slash switch that sets the maximum dialog width.
        /// </summary>
        public const string CommandLineSwitchWM = "/m";

        /// <summary>
        /// Slash switch that sets the image output path.
        /// </summary>
        public const string CommandLineSwitchWO = "/o";

        /// <summary>
        /// Slash switch that opens command-line help.
        /// </summary>
        public const string CommandLineSwitchWQ = "/?";

        /// <summary>
        /// Slash switch that uses the basic theme.
        /// </summary>
        public const string CommandLineSwitchWS = "/s";

        /// <summary>
        /// Slash switch that sets the message text.
        /// </summary>
        public const string CommandLineSwitchWT = "/t";

        /// <summary>
        /// Slash switch that opens the argument parser test.
        /// </summary>
        public const string CommandLineSwitchWU = "/T";

        /// <summary>
        /// Slash switch that disables wrapping.
        /// </summary>
        public const string CommandLineSwitchWW = "/w";

        /// <summary>
        /// Sample caption containing embedded quotation marks.
        /// </summary>
        public const string ExampleCaption = "\"Example \"\"Quotes\"\" Caption\"";

        /// <summary>
        /// Sample image output path containing spaces.
        /// </summary>
        public const string ExampleOutputFilePath = "C:\\Program Files\\Example Application\\example.png";

        /// <summary>
        /// Sample message containing quotation marks and whitespace.
        /// </summary>
        public const string ExampleText = "\"Embedded \"\"Quotes\"\" White Space\"";

        /// <summary>
        /// Extension used for Windows bitmap export.
        /// </summary>
        public const string ExtensionBmp = ".bmp";

        /// <summary>
        /// Extension used for GIF export.
        /// </summary>
        public const string ExtensionGif = ".gif";

        /// <summary>
        /// Extension used for JPEG export.
        /// </summary>
        public const string ExtensionJpg = ".jpg";

        /// <summary>
        /// Extension used for PNG export.
        /// </summary>
        public const string ExtensionPng = ".png";

        /// <summary>
        /// Extension used for TIFF export.
        /// </summary>
        public const string ExtensionTif = ".tif";

        /// <summary>
        /// Extension used for WebP export.
        /// </summary>
        public const string ExtensionWebP = ".webp";

        /// <summary>
        /// Font family used for the generated source view.
        /// </summary>
        public const string MonospaceFontName = "Courier New";

        /// <summary>
        /// Names the internal edit field accessed for width input.
        /// </summary>
        public const string NumericUpDownEdit = "upDownEdit";

        /// <summary>
        /// File name of the product web API script.
        /// </summary>
        public const string RemoteApiScriptName = "api.php";

        /// <summary>
        /// Subdomain used to construct the update service URL.
        /// </summary>
        public const string RemoteApiSubdomain = "api";

        /// <summary>
        /// Service field name for application configuration.
        /// </summary>
        public const string RemoteApplicationConfig = "ApplicationConfig";

        /// <summary>
        /// Service field name for the client address.
        /// </summary>
        public const string RemoteClientRemoteAddress = "ClientRemoteAddress";

        /// <summary>
        /// Service field name for the latest product version.
        /// </summary>
        public const string RemoteProductLatestVersion = "ProductLatestVersion";

        /// <summary>
        /// Query parameter name for a read operation.
        /// </summary>
        public const string RemoteVariableNameGet = "get";

        /// <summary>
        /// Query parameter name for a write operation.
        /// </summary>
        public const string RemoteVariableNameSet = "set";

        /// <summary>
        /// HTTP scheme used when constructing the update URL.
        /// </summary>
        public const string SchemeHttp = "http";

        /// <summary>
        /// Ellipsis suffix preserved in status messages.
        /// </summary>
        public const string ThreeDots = "...";

        /// <summary>
        /// Pattern used to recognize the expected version string format.
        /// </summary>
        public const string VersionRegexPattern = "^\\d+\\.\\d+\\.\\d+\\.\\d$";

        /// <summary>
        /// Path suffix for requesting version information.
        /// </summary>
        public const string VersionUrlAppend = "version";

        /// <summary>
        /// Registry value suffix for the generated source wrapping preference.
        /// </summary>
        public const string WordWrap = "WordWrap";

        /// <summary>
        /// XML element name that identifies the version value.
        /// </summary>
        public const string XmlElementVersion = "Version";
    }
}
