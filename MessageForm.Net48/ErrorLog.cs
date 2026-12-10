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
 * Last modified for version 1.1.1.1
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FortSoft.Tools {

    /// <summary>
    /// Simple error logging class.
    /// </summary>
    public static class ErrorLog {
        /// <summary>
        /// Standard filename used when no explicit log path is supplied.
        /// </summary>
        public const string FileName = "Error.log";
        /// <summary>
        /// Timestamp format shared by log entries.
        /// </summary>
        public const string TimeFormat = "yyyy-MM-dd HH:mm:ss.fff";
        /// <summary>
        /// Text used for a null error message.
        /// </summary>
        public const string NullText = "[null]";
        /// <summary>
        /// Text used for an empty error message.
        /// </summary>
        public const string EmptyText = "[Empty String]";
        /// <summary>
        /// Text used for an error message containing only whitespace.
        /// </summary>
        public const string WhiteSpaceText = "[White Space]";
        /// <summary>
        /// Label identifying a plain-text error entry.
        /// </summary>
        public const string ErrorMessage = "ERROR MESSAGE";
        /// <summary>
        /// Separates the fields of a log entry.
        /// </summary>
        private const char Separator = '\v';

        /// <summary>
        /// Gets or sets an explicit log path; an empty value uses the standard application data directory.
        /// </summary>
        public static string FilePath { get; set; }

        /// <summary>
        /// Resolves the log destination without requiring application configuration classes.
        /// </summary>
        private static string GetFilePath() {
            return string.IsNullOrEmpty(FilePath)
                ? Path.Combine(Application.LocalUserAppDataPath, FileName)
                : FilePath;
        }

        /// <summary>
        /// Determines whether every character in a nonempty message is whitespace.
        /// </summary>
        private static bool IsWhiteSpace(string text) {
            foreach (char character in text) {
                if (!char.IsWhiteSpace(character)) {
                    return false;
                }
            }
            return true;
        }


        /// <summary>
        /// A method to split the stack trace into an array of strings.
        /// </summary>
        /// <param name="stackTrace">Input string.</param>
        /// <returns>Array of strings.</returns>
        private static string[] SplitStackTrace(string stackTrace) {
            if (string.IsNullOrEmpty(stackTrace)) {
                return new string[0];
            }
            List<string> lines = new List<string>();
            using (StringReader stringReader = new StringReader(stackTrace)) {
                for (string line; (line = stringReader.ReadLine()) != null;) {
                    lines.Add(line);
                }
            }
            return lines.ToArray();
        }

        /// <summary>
        /// A method to log an exception.
        /// </summary>
        /// <param name="exception">An instance of the Exception class.</param>
        public static void WriteLine(Exception exception) {
            try {
                string filePath = GetFilePath();
                using (StreamWriter streamWriter = File.AppendText(filePath)) {
                    StringBuilder stringBuilder = new StringBuilder()
                        .Append(DateTime.Now.ToString(TimeFormat))
                        .Append(Separator)
                        .Append(exception.TargetSite == null ? string.Empty : exception.TargetSite.Name)
                        .Append(Separator)
                        .Append(exception.GetType().FullName)
                        .Append(Separator)
                        .Append(exception.Message);
                    string[] stackTrace = SplitStackTrace(exception.StackTrace);
                    if (stackTrace.Length > 0) {
                        stringBuilder.Append(Separator);
                        stringBuilder.Append(stackTrace[stackTrace.Length - 1]);
                    }
                    streamWriter.WriteLine(stringBuilder.ToString());
                }
            } catch (Exception e) {
                Trace.TraceError("ErrorLog could not append an entry: {0}", e);
            }
        }

        /// <summary>
        /// A method to log an error message.
        /// </summary>
        /// <param name="errorMessage">Error message.</param>
        public static void WriteLine(string errorMessage) {
            try {
                string filePath = GetFilePath();
                using (StreamWriter streamWriter = File.AppendText(filePath)) {
                    StringBuilder stringBuilder = new StringBuilder()
                        .Append(DateTime.Now.ToString(TimeFormat))
                        .Append(Separator)
                        .Append(ErrorMessage)
                        .Append(':')
                        .Append(Separator);
                    if (errorMessage == null) {
                        stringBuilder.Append(NullText);
                    } else if (errorMessage.Equals(string.Empty)) {
                        stringBuilder.Append(EmptyText);
                    } else if (IsWhiteSpace(errorMessage)) {
                        stringBuilder.Append(WhiteSpaceText);
                    } else {
                        stringBuilder.Append(errorMessage);
                    }
                    streamWriter.WriteLine(stringBuilder.ToString());
                }
            } catch (Exception e) {
                Trace.TraceError("ErrorLog could not append an entry: {0}", e);
            }
        }
    }
}
