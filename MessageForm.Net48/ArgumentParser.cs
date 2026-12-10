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
using System.Text;

namespace MessageForm {

    /// <summary>
    /// Parses the demo's command line and exposes the resulting message dialog options.
    /// </summary>
    public class ArgumentParser {

        /// <summary>
        /// Tracks whether the basic theme switch has already been read.
        /// </summary>
        private bool basicThemeSet;

        /// <summary>
        /// Tracks whether an icon option has already been read.
        /// </summary>
        private bool boxIconSet;

        /// <summary>
        /// Tracks whether a button set has already been read.
        /// </summary>
        private bool buttonsSet;

        /// <summary>
        /// Tracks whether a caption has already been read.
        /// </summary>
        private bool captionSet;

        /// <summary>
        /// Tracks whether a default button option has already been read.
        /// </summary>
        private bool defaultButtonSet;

        /// <summary>
        /// Marks the next argument as the icon value.
        /// </summary>
        private bool expectingBoxIcon;

        /// <summary>
        /// Marks the next argument as the button set.
        /// </summary>
        private bool expectingButtons;

        /// <summary>
        /// Marks the next argument as the dialog caption.
        /// </summary>
        private bool expectingCaption;

        /// <summary>
        /// Marks the next argument as the default button value.
        /// </summary>
        private bool expectingDefaultButton;

        /// <summary>
        /// Marks the next argument as the width limit.
        /// </summary>
        private bool expectingMaximumWidth;

        /// <summary>
        /// Marks the next argument as the image output path.
        /// </summary>
        private bool expectingOutputFilePath;

        /// <summary>
        /// Marks the next argument as the message text.
        /// </summary>
        private bool expectingText;

        /// <summary>
        /// Records whether the command line contains arguments beyond the executable.
        /// </summary>
        private bool hasArguments;

        /// <summary>
        /// Tracks whether the help button switch has already been read.
        /// </summary>
        private bool helpButtonSet;

        /// <summary>
        /// Tracks whether the command requested syntax help.
        /// </summary>
        private bool helpSet;

        /// <summary>
        /// Tracks whether a width limit has already been read.
        /// </summary>
        private bool maximumWidthSet;

        /// <summary>
        /// Tracks whether the no-wrap switch has already been read.
        /// </summary>
        private bool noWrapSet;

        /// <summary>
        /// Tracks whether an image output path has already been read.
        /// </summary>
        private bool outputFilePathSet;

        /// <summary>
        /// Tracks whether the message text has already been read.
        /// </summary>
        private bool textSet;

        /// <summary>
        /// Tracks whether the command requested the argument parser test.
        /// </summary>
        private bool thisTestSet;

        /// <summary>
        /// Stores the parsed width limit.
        /// </summary>
        private int maximumWidth;

        /// <summary>
        /// Stores the split command-line arguments.
        /// </summary>
        private List<string> arguments;

        /// <summary>
        /// Stores the parsed message icon.
        /// </summary>
        private FortSoft.Tools.MessageForm.BoxIcon boxIcon;

        /// <summary>
        /// Stores the parsed button combination.
        /// </summary>
        private FortSoft.Tools.MessageForm.Buttons buttons;

        /// <summary>
        /// Stores the parsed default button.
        /// </summary>
        private FortSoft.Tools.MessageForm.DefaultButton defaultButton;

        /// <summary>
        /// Stores the command line supplied for evaluation.
        /// </summary>
        private string argumentString;

        /// <summary>
        /// Stores the caption extracted from the command line.
        /// </summary>
        private string caption;

        /// <summary>
        /// Stores the path supplied for image export.
        /// </summary>
        private string outputFilePath;

        /// <summary>
        /// Stores the message text extracted from the command line.
        /// </summary>
        private string text;

        /// <summary>
        /// Initializes the parser with the default command-line options.
        /// </summary>
        public ArgumentParser() {
            Reset();
        }

        /// <summary>
        /// Gets whether the command requested the basic theme.
        /// </summary>
        public bool BasicTheme => basicThemeSet;

        /// <summary>
        /// Gets whether the message dialog should display a Help button.
        /// </summary>
        public bool DisplayHelpButton => helpButtonSet;

        /// <summary>
        /// Gets whether any command-line arguments were supplied.
        /// </summary>
        public bool HasArguments => hasArguments;

        /// <summary>
        /// Gets whether the command requested syntax help.
        /// </summary>
        public bool IsHelp => helpSet;

        /// <summary>
        /// Gets whether the command requested the argument parser test.
        /// </summary>
        public bool IsThisTest => thisTestSet;

        /// <summary>
        /// Gets whether wrapping is disabled for the message.
        /// </summary>
        public bool NoWrap => noWrapSet;

        /// <summary>
        /// Gets the requested maximum width of the message dialog.
        /// </summary>
        public int MaximumWidth => maximumWidth;

        /// <summary>
        /// Gets the icon selected for the message dialog.
        /// </summary>
        public FortSoft.Tools.MessageForm.BoxIcon BoxIcon {
            get {
                return boxIcon;
            }
        }

        /// <summary>
        /// Gets the configured action buttons.
        /// </summary>
        public FortSoft.Tools.MessageForm.Buttons Buttons {
            get {
                return buttons;
            }
        }

        /// <summary>
        /// Gets the configured default action button.
        /// </summary>
        public FortSoft.Tools.MessageForm.DefaultButton DefaultButton {
            get {
                return defaultButton;
            }
        }

        /// <summary>
        /// Gets or sets the input command line and evaluates it when it changes.
        /// </summary>
        public string ArgumentString {
            get {
                if (string.IsNullOrEmpty(argumentString) && arguments.Count > 0) {
                    return string.Join(Constants.Space.ToString(), arguments.ToArray());
                }
                return argumentString;
            }
            set {
                Reset();
                argumentString = value ?? string.Empty;
                try {
                    arguments = Parse(argumentString);
                    if (arguments.Count > 0) {
                        string executable = Path.GetFileName(arguments[0]);
                        StringComparer comparer = StringComparer.OrdinalIgnoreCase;
                        if (comparer.Equals(executable, "MessageForm.exe")
                                || comparer.Equals(executable, "MessageForm")) {
                            arguments.RemoveAt(0);
                        }
                    }
                    Evaluate();
                } catch {
                    Reset();
                    throw;
                }
            }
        }

        /// <summary>
        /// Gets the dialog caption read from the command line.
        /// </summary>
        public string Caption => caption;

        /// <summary>
        /// Gets the path supplied for image export.
        /// </summary>
        public string OutputFilePath => outputFilePath;

        /// <summary>
        /// Gets the message text read from the command line.
        /// </summary>
        public string Text => text;

        /// <summary>
        /// Gets the parsed argument list.
        /// </summary>
        public string[] Arguments {
            get {
                return arguments.ToArray();
            }
            set {
                Reset();
                argumentString = string.Empty;
                arguments = new List<string>(value.Length);
                arguments.AddRange(value);
                try {
                    Evaluate();
                } catch {
                    Reset();
                    throw;
                }
            }
        }

        /// <summary>
        /// Processes switches and their values to populate the dialog options.
        /// </summary>
        private void Evaluate() {
            foreach (string arg in arguments) {
                string argument = arg;
                hasArguments = true;
                if (argument.Equals(Constants.CommandLineSwitchUC)
                        || argument.Equals(Constants.CommandLineSwitchWC)) {
                    if (captionSet || expectingCaption) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageC"));
                    }
                    if (expectingText
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingDefaultButton
                            || expectingMaximumWidth
                            || helpSet
                            || thisTestSet) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    expectingCaption = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUT)
                        || argument.Equals(Constants.CommandLineSwitchWT)) {
                    if (textSet || expectingText) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageT"));
                    }
                    if (expectingCaption
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingDefaultButton
                            || expectingMaximumWidth
                            || helpSet
                            || thisTestSet) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    expectingText = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUO)
                        || argument.Equals(Constants.CommandLineSwitchWO)) {
                    if (outputFilePathSet || expectingOutputFilePath) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageO"));
                    }
                    if (expectingCaption
                            || expectingText
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingDefaultButton
                            || expectingMaximumWidth
                            || helpSet
                            || thisTestSet) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    expectingOutputFilePath = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUB)
                        || argument.Equals(Constants.CommandLineSwitchWB)) {
                    if (buttonsSet || expectingButtons) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageB"));
                    }
                    if (expectingCaption
                            || expectingText
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingDefaultButton
                            || expectingMaximumWidth
                            || helpSet
                            || thisTestSet) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    expectingButtons = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUI)
                        || argument.Equals(Constants.CommandLineSwitchWI)) {
                    if (boxIconSet || expectingBoxIcon) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageI"));
                    }
                    if (expectingCaption
                            || expectingText
                            || expectingOutputFilePath
                            || expectingButtons
                            || expectingDefaultButton
                            || expectingMaximumWidth
                            || helpSet
                            || thisTestSet) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    expectingBoxIcon = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUD)
                        || argument.Equals(Constants.CommandLineSwitchWD)) {
                    if (defaultButtonSet || expectingDefaultButton) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageD"));
                    }
                    if (expectingCaption
                            || expectingText
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingMaximumWidth
                            || helpSet
                            || thisTestSet) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    expectingDefaultButton = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUM)
                        || argument.Equals(Constants.CommandLineSwitchWM)) {
                    if (maximumWidthSet || expectingMaximumWidth) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageW"));
                    }
                    if (expectingCaption
                            || expectingText
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingDefaultButton
                            || helpSet
                            || thisTestSet) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    expectingMaximumWidth = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUE)
                        || argument.Equals(Constants.CommandLineSwitchWE)) {
                    if (helpSet
                            || thisTestSet
                            || expectingCaption
                            || expectingText
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingDefaultButton
                            || expectingMaximumWidth) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    helpButtonSet = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUW)
                        || argument.Equals(Constants.CommandLineSwitchWW)) {
                    if (helpSet
                            || thisTestSet
                            || expectingCaption
                            || expectingText
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingDefaultButton
                            || expectingMaximumWidth) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    noWrapSet = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUS)
                        || argument.Equals(Constants.CommandLineSwitchWS)) {
                    if (helpSet
                            || thisTestSet
                            || expectingCaption
                            || expectingText
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingDefaultButton
                            || expectingMaximumWidth) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    basicThemeSet = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUH)
                        || argument.Equals(Constants.CommandLineSwitchWH)
                        || argument.Equals(Constants.CommandLineSwitchUQ)
                        || argument.Equals(Constants.CommandLineSwitchWQ)) {
                    if (captionSet
                            || textSet
                            || outputFilePathSet
                            || boxIconSet
                            || buttonsSet
                            || defaultButtonSet
                            || maximumWidthSet
                            || helpSet
                            || thisTestSet
                            || helpButtonSet
                            || noWrapSet
                            || expectingCaption
                            || expectingText
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingDefaultButton
                            || expectingMaximumWidth
                            || basicThemeSet) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    helpSet = true;
                } else if (argument.Equals(Constants.CommandLineSwitchUU)
                        || argument.Equals(Constants.CommandLineSwitchWU)) {
                    if (captionSet
                            || textSet
                            || outputFilePathSet
                            || boxIconSet
                            || buttonsSet
                            || defaultButtonSet
                            || maximumWidthSet
                            || helpSet
                            || thisTestSet
                            || helpButtonSet
                            || noWrapSet
                            || expectingCaption
                            || expectingText
                            || expectingOutputFilePath
                            || expectingBoxIcon
                            || expectingButtons
                            || expectingDefaultButton
                            || expectingMaximumWidth
                            || basicThemeSet) {
                        throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                    }
                    thisTestSet = true;
                } else if (expectingCaption) {
                    caption = argument;
                    expectingCaption = false;
                    captionSet = true;
                } else if (expectingText) {
                    text = argument;
                    expectingText = false;
                    textSet = true;
                } else if (expectingOutputFilePath) {
                    outputFilePath = argument;
                    expectingOutputFilePath = false;
                    outputFilePathSet = true;
                } else if (expectingButtons) {
                    buttons = (FortSoft.Tools.MessageForm.Buttons)int.Parse(argument);
                    expectingButtons = false;
                    buttonsSet = true;
                } else if (expectingBoxIcon) {
                    boxIcon = (FortSoft.Tools.MessageForm.BoxIcon)int.Parse(argument);
                    expectingBoxIcon = false;
                    boxIconSet = true;
                } else if (expectingDefaultButton) {
                    defaultButton = (FortSoft.Tools.MessageForm.DefaultButton)int.Parse(argument);
                    expectingDefaultButton = false;
                    defaultButtonSet = true;
                } else if (expectingMaximumWidth) {
                    maximumWidth = int.Parse(argument);
                    expectingMaximumWidth = false;
                    maximumWidthSet = true;
                } else if (argument.StartsWith(Constants.Hyphen.ToString())
                        || argument.StartsWith(Constants.Slash.ToString())) {
                    throw new ApplicationException(Localization.GetText("ExceptionMessageU"));
                } else {
                    throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
                }
            }
            if (expectingCaption
                    || expectingText
                    || expectingOutputFilePath
                    || expectingBoxIcon
                    || expectingButtons
                    || expectingDefaultButton
                    || expectingMaximumWidth) {
                throw new ApplicationException(Localization.GetText("ExceptionMessageM"));
            }
            if (hasArguments && !textSet && !helpSet && !thisTestSet) {
                throw new ApplicationException(Localization.GetText("ExceptionMessageS"));
            }
        }

        /// <summary>
        /// Clears the previous parse and restores the default dialog options.
        /// </summary>
        private void Reset() {
            basicThemeSet = false;
            boxIcon = 0;
            boxIconSet = false;
            buttons = 0;
            buttonsSet = false;
            caption = string.Empty;
            captionSet = false;
            defaultButton = 0;
            defaultButtonSet = false;
            expectingBoxIcon = false;
            expectingButtons = false;
            expectingCaption = false;
            expectingDefaultButton = false;
            expectingMaximumWidth = false;
            expectingOutputFilePath = false;
            expectingText = false;
            hasArguments = false;
            helpButtonSet = false;
            helpSet = false;
            maximumWidth = 0;
            maximumWidthSet = false;
            noWrapSet = false;
            outputFilePath = string.Empty;
            outputFilePathSet = false;
            text = string.Empty;
            textSet = false;
            thisTestSet = false;
        }

        /// <summary>
        /// Splits a command-line string into arguments, honoring quotes and escaped quotation marks.
        /// </summary>
        /// <param name="str">The command-line string to split.</param>
        /// <returns>The unquoted arguments in command-line order.</returns>
        private static List<string> Parse(string str) {
            char[] c = str.ToCharArray();
            List<string> arguments = new List<string>();
            StringBuilder stringBuilder = new StringBuilder();
            bool e = false, d = false, s = false;
            for (int i = 0; i < c.Length; i++) {
                if (!s) {
                    if (char.IsWhiteSpace(c[i])) {
                        continue;
                    }
                    d = c[i].Equals(Constants.QuotationMark);
                    s = true;
                    e = false;
                    if (d) {
                        continue;
                    }
                }
                if (d) {
                    if (c[i].Equals(Constants.BackSlash)) {
                        if (i + 1 < c.Length && c[i + 1].Equals(Constants.QuotationMark)) {
                            stringBuilder.Append(c[++i]);
                        } else {
                            stringBuilder.Append(c[i]);
                        }
                    } else if (c[i].Equals(Constants.QuotationMark)) {
                        if (i + 1 < c.Length && c[i + 1].Equals(Constants.QuotationMark)) {
                            stringBuilder.Append(c[++i]);
                        } else {
                            d = false;
                            e = true;
                        }
                    } else {
                        stringBuilder.Append(c[i]);
                    }
                } else if (s) {
                    if (char.IsWhiteSpace(c[i])) {
                        s = false;
                        arguments.Add(e
                            ? stringBuilder.ToString()
                            : stringBuilder.ToString().TrimEnd(Constants.Space));
                        stringBuilder = new StringBuilder();
                    } else if (!e) {
                        stringBuilder.Append(c[i]);
                    }
                }
            }
            if (s) {
                arguments.Add(stringBuilder.ToString());
            }
            return arguments;
        }
    }
}
