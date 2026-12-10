/**
 * This is open-source software licensed under the terms of the MIT License.
 *
 * Copyright (c) 2009-2026 Petr Červinka - FortSoft <cervinka@fortsoft.eu>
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

using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security;
using System.Windows.Forms;

namespace FortSoft.Tools {

    /// <summary>
    /// Stores settings in the application's Windows registry key.
    /// Supports Boolean, Char, signed and unsigned integers, Single, Double, Decimal, String,
    /// DateTime, TimeSpan, Color, and the registry's native byte and string arrays.
    /// </summary>
    public sealed class PersistentSettings : Component {

        /// <summary>
        /// Registry subtree used for persistence.
        /// </summary>
        private string registryPath;

        /// <summary>
        /// Indicates that the component's owned resources have been released.
        /// </summary>
        private bool disposed;

        /// <summary>
        /// Occurs when a settings operation encounters a registry or value conversion error.
        /// </summary>
        public event EventHandler<PersistentSettingsEventArgs> Error;

        /// <summary>
        /// Occurs after a value is read from the application key.
        /// </summary>
        public event EventHandler<PersistentSettingsEventArgs> Loaded;

        /// <summary>
        /// Occurs after a value is written to the application key.
        /// </summary>
        public event EventHandler<PersistentSettingsEventArgs> Saved;

        /// <summary>
        /// Initializes storage under the current user's company and product key.
        /// </summary>
        public PersistentSettings() {
            string companyPath = Path.Combine("Software", Application.CompanyName);
            registryPath = Path.Combine(companyPath, Application.ProductName);
        }

        /// <summary>
        /// Gets the current user's registry path used to store the application settings.
        /// </summary>
        public string RegistryPath {
            get {
                return registryPath;
            }
        }

        /// <summary>
        /// Removes settings stored under the application key.
        /// </summary>
        public void Clear() {
            if (disposed) {
                return;
            }
            try {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryPath)) {
                    if (key == null) {
                        return;
                    }
                }
                Registry.CurrentUser.DeleteSubKeyTree(registryPath);
            } catch (Exception exception) when (IsRegistryError(exception)) {
                ReportError(null, exception);
            }
        }

        /// <summary>
        /// Marks the settings component as disposed.
        /// </summary>
        protected override void Dispose(bool disposing) {
            if (disposing) {
                disposed = true;
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Reads a stored value or returns the default for its type.
        /// </summary>
        public T Load<T>(string valueName) {
            return Load(valueName, default(T));
        }

        /// <summary>
        /// Reads a stored value and returns the supplied default if it is missing or invalid.
        /// </summary>
        public T Load<T>(string valueName, T defaultValue) {
            if (disposed) {
                return defaultValue;
            }
            RegistryKey key = null;
            try {
                key = Registry.CurrentUser.OpenSubKey(registryPath);
                if (key == null) {
                    return defaultValue;
                }
                object value = key.GetValue(valueName);
                T result = value == null ? defaultValue : ReadValue<T>(value);
                Loaded?.Invoke(this, new PersistentSettingsEventArgs(key));
                return result;
            } catch (Exception exception) when (IsRegistryError(exception)
                    || exception is InvalidCastException
                    || exception is FormatException
                    || exception is OverflowException) {
                ReportError(key, exception);
                return defaultValue;
            } finally {
                key?.Close();
            }
        }

        /// <summary>
        /// Saves a value using the registry representation for its type.
        /// </summary>
        public void Save(string valueName, object value) {
            if (disposed) {
                return;
            }
            RegistryKey key = null;
            try {
                if (value == null) {
                    throw new ArgumentNullException(nameof(value));
                }
                key = Registry.CurrentUser.CreateSubKey(registryPath);
                if (key == null) {
                    throw new IOException("The settings registry key could not be opened for writing.");
                }
                WriteValue(key, valueName, value);
                Saved?.Invoke(this, new PersistentSettingsEventArgs(key));
            } catch (Exception exception) when (IsRegistryError(exception)) {
                ReportError(key, exception);
            } finally {
                key?.Close();
            }
        }

        /// <summary>
        /// Converts native registry data to the requested settings type.
        /// </summary>
        private static T ReadValue<T>(object value) {
            if (value is T) {
                return (T)value;
            }
            Type type = typeof(T);
            if (type == typeof(bool)) {
                return (T)(object)((int)value > 0);
            }
            if (type == typeof(Color)) {
                return (T)(object)Color.FromArgb((int)value);
            }
            if (type == typeof(DateTime)) {
                return (T)(object)DateTime.FromBinary((long)value);
            }
            if (type == typeof(double)) {
                return (T)(object)BitConverter.Int64BitsToDouble((long)value);
            }
            if (type == typeof(float)) {
                return (T)(object)BitConverter.ToSingle(BitConverter.GetBytes((int)value), 0);
            }
            if (type == typeof(TimeSpan)) {
                return (T)(object)TimeSpan.FromTicks((long)value);
            }
            if (type == typeof(uint)) {
                return (T)(object)unchecked((uint)(int)value);
            }
            if (type == typeof(ulong)) {
                return (T)(object)unchecked((ulong)(long)value);
            }
            return (T)Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Writes the supplied value using the matching registry representation.
        /// </summary>
        private static void WriteValue(RegistryKey key, string valueName, object value) {
            Type type = value.GetType();
            if (type == typeof(bool)) {
                key.SetValue(valueName, (bool)value ? 1 : 0, RegistryValueKind.DWord);
            } else if (type == typeof(Color)) {
                key.SetValue(valueName, ((Color)value).ToArgb(), RegistryValueKind.DWord);
            } else if (type == typeof(DateTime)) {
                key.SetValue(valueName, ((DateTime)value).ToBinary(), RegistryValueKind.QWord);
            } else if (type == typeof(decimal)) {
                string number = ((decimal)value).ToString(CultureInfo.InvariantCulture);
                key.SetValue(valueName, number, RegistryValueKind.String);
            } else if (type == typeof(double)) {
                long bits = BitConverter.DoubleToInt64Bits((double)value);
                key.SetValue(valueName, bits, RegistryValueKind.QWord);
            } else if (type == typeof(float)) {
                int bits = BitConverter.ToInt32(BitConverter.GetBytes((float)value), 0);
                key.SetValue(valueName, bits, RegistryValueKind.DWord);
            } else if (type == typeof(long)) {
                key.SetValue(valueName, (long)value, RegistryValueKind.QWord);
            } else if (type == typeof(TimeSpan)) {
                key.SetValue(valueName, ((TimeSpan)value).Ticks, RegistryValueKind.QWord);
            } else if (type == typeof(uint)) {
                key.SetValue(valueName, unchecked((int)(uint)value), RegistryValueKind.DWord);
            } else if (type == typeof(ulong)) {
                key.SetValue(valueName, unchecked((long)(ulong)value), RegistryValueKind.QWord);
            } else if (type == typeof(sbyte)
                    || type == typeof(byte)
                    || type == typeof(short)
                    || type == typeof(ushort)
                    || type == typeof(char)) {
                int number = Convert.ToInt32(value, CultureInfo.InvariantCulture);
                key.SetValue(valueName, number, RegistryValueKind.DWord);
            } else {
                key.SetValue(valueName, value);
            }
        }

        /// <summary>
        /// Identifies registry access and I/O failures handled by the component.
        /// </summary>
        private static bool IsRegistryError(Exception exception) {
            return exception is IOException
                || exception is SecurityException
                || exception is UnauthorizedAccessException
                || exception is ArgumentException;
        }

        /// <summary>
        /// Traces the failure and raises the settings error event.
        /// </summary>
        private void ReportError(RegistryKey key, Exception exception) {
            Debug.WriteLine(exception);
            Error?.Invoke(this, new PersistentSettingsEventArgs(key, exception));
        }
    }

    /// <summary>
    /// Provides the registry key for the event callback and any associated error.
    /// </summary>
    public sealed class PersistentSettingsEventArgs : EventArgs {

        /// <summary>
        /// Gets the exception reported by a failed settings operation.
        /// </summary>
        public Exception Exception { get; private set; }

        /// <summary>
        /// Gets the open settings key available during the event callback, if any.
        /// </summary>
        public RegistryKey RegistryKey { get; private set; }

        /// <summary>
        /// Creates event data with the active key and any settings failure.
        /// </summary>
        public PersistentSettingsEventArgs(RegistryKey registryKey, Exception exception = null) {
            Exception = exception;
            RegistryKey = registryKey;
        }
    }
}
