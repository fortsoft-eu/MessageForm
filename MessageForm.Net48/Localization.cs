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
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MessageForm {

    /// <summary>
    /// Applies the selected language to application resources, forms, and menus.
    /// </summary>
    internal static class Localization {

        /// <summary>
        /// Provides the invariant resource set that contains each supported language.
        /// </summary>
        private static readonly ComponentResourceManager resources =
            new ComponentResourceManager(typeof(Localization));

        /// <summary>
        /// Tracks open localized forms and their optional title resource keys.
        /// </summary>
        private static readonly Dictionary<Form, string> forms = new Dictionary<Form, string>();

        /// <summary>
        /// Stores the language currently selected for the application.
        /// </summary>
        private static string language = GetSystemLanguage();

        /// <summary>
        /// Occurs after the application language changes.
        /// </summary>
        internal static event EventHandler LanguageChanged;

        /// <summary>
        /// Gets the language code currently used by the application.
        /// </summary>
        internal static string Language {
            get {
                return language;
            }
        }

        /// <summary>
        /// Gets the Windows user interface language identifier.
        /// </summary>
        /// <returns>The Windows user interface language identifier.</returns>
        [DllImport("kernel32.dll")]
        private static extern ushort GetUserDefaultUILanguage();

        /// <summary>
        /// Maps the current Windows user interface language to a supported code.
        /// </summary>
        /// <returns>A language code supported by the demo.</returns>
        internal static string GetSystemLanguage() {
            return LanguageFromId(GetUserDefaultUILanguage());
        }

        /// <summary>
        /// Resolves a Windows language identifier to a supported application language.
        /// </summary>
        /// <param name="identifier">The Windows user interface language identifier.</param>
        /// <returns>The matching supported language code or the default fallback.</returns>
        internal static string LanguageFromId(ushort identifier) {
            int primary = identifier & 0x03FF;
            int sublanguage = identifier >> 10;
            if (primary == 0x09) {
                if (sublanguage == 2) {
                    return "en-GB";
                } else if (sublanguage == 3) {
                    return "en-AU";
                }
                return "en-US";
            }
            if (primary == 0x1A) {
                switch (sublanguage) {
                    case 5:
                    case 8:
                        return "bs-Latn-BA";
                    case 11:
                    case 12:
                        return "sr-Latn-ME";
                    case 2:
                    case 3:
                    case 6:
                    case 7:
                    case 9:
                    case 10:
                        return "sr-Cyrl-RS";
                    default:
                        return "hr-HR";
                }
            }
            switch (primary) {
                case 0x05:
                    return "cs-CZ";
                case 0x07:
                    return "de-DE";
                case 0x0C:
                    return "fr-FR";
                case 0x0A:
                    return "es-ES";
                case 0x10:
                    return "it-IT";
                case 0x16:
                    return "pt-PT";
                case 0x15:
                    return "pl-PL";
                case 0x1B:
                    return "sk-SK";
                case 0x06:
                    return "da-DK";
                case 0x0B:
                    return "fi-FI";
                case 0x0F:
                    return "is-IS";
                case 0x14:
                    return "nb-NO";
                case 0x1D:
                    return "sv-SE";
                case 0x1F:
                    return "tr-TR";
                case 0x25:
                    return "et-EE";
                case 0x3C:
                    return "ga-IE";
                case 0x27:
                    return "lt-LT";
                case 0x26:
                    return "lv-LV";
                case 0x0E:
                    return "hu-HU";
                case 0x3A:
                    return "mt-MT";
                case 0x13:
                    return "nl-NL";
                case 0x18:
                    return "ro-RO";
                case 0x08:
                    return "el-GR";
                case 0x24:
                    return "sl-SI";
                case 0x23:
                    return "be-BY";
                case 0x02:
                    return "bg-BG";
                case 0x2F:
                    return "mk-MK";
                case 0x22:
                    return "uk-UA";
                case 0x19:
                    return "ru-RU";
                default:
                    return "en-US";
            }
        }

        /// <summary>
        /// Looks up an application string in the current language.
        /// </summary>
        /// <param name="name">The locale-independent key of the application resource.</param>
        /// <returns>The localized string for the supplied resource key.</returns>
        internal static string GetText(string name) {
            string value = resources.GetString(language + ".Resources." + name, CultureInfo.InvariantCulture);
            if (value == null) {
                throw new InvalidOperationException("Missing localized application text: "
                    + language + "." + name);
            }
            if (name.StartsWith("MenuItem", StringComparison.Ordinal) && value.IndexOf('&') < 0) {
                value = "&" + value;
            }
            return value;
        }

        /// <summary>
        /// Resolves the text of a shared menu command in the application's language.
        /// </summary>
        internal static string GetMenuText(string name, string defaultCaption) => GetText(name);

        /// <summary>
        /// Validates the language code and updates the registered forms and component defaults.
        /// </summary>
        /// <param name="code">The supported application language code.</param>
        internal static void SetLanguage(string code) {
            if (Array.IndexOf(FortSoft.Tools.MessageForm.GetSupportedLanguages(), code) < 0) {
                throw new ArgumentException("Unsupported application language.", nameof(code));
            }
            language = code;
            FortSoft.Tools.MessageForm.DefaultLanguage = code;
            AboutForm.DefaultLanguage = code;
            HelpForm.DefaultLanguage = code;
            FindForm.DefaultLanguage = code;
            UpdateCheckForm.DefaultLanguage = code;
            Form[] current;
            lock (forms) {
                current = new Form[forms.Count];
                forms.Keys.CopyTo(current, 0);
            }
            foreach (Form form in current) {
                if (form.IsDisposed) {
                    continue;
                }
                if (form.InvokeRequired) {
                    form.BeginInvoke(new MethodInvoker(() => Apply(form)));
                } else {
                    Apply(form);
                }
            }
            LanguageChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Registers a form and applies the current language to it.
        /// </summary>
        /// <param name="form">The window to localize.</param>
        /// <param name="titleKey">The optional resource key used for the window title.</param>
        internal static void Attach(Form form, string titleKey = null) {
            lock (forms) {
                if (!forms.ContainsKey(form)) {
                    form.FormClosed += new FormClosedEventHandler(OnFormClosed);
                }
                forms[form] = titleKey;
            }
            BindMenus(form);
            Apply(form);
        }

        /// <summary>
        /// Removes the closed form from the localization registry.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data for the closed form.</param>
        private static void OnFormClosed(object sender, FormClosedEventArgs e) {
            lock (forms) {
                forms.Remove((Form)sender);
            }
        }

        /// <summary>
        /// Applies the current language to the form, its title, and its menus.
        /// </summary>
        /// <param name="form">The window to localize.</param>
        private static void Apply(Form form) {
            PropertyDescriptor componentLanguage = TypeDescriptor.GetProperties(form)["Language"];
            if (componentLanguage != null && componentLanguage.PropertyType == typeof(string)) {
                componentLanguage.SetValue(form, language);
            }
            ApplyControls(form, form, form.GetType().Name);
            string title;
            lock (forms) {
                forms.TryGetValue(form, out title);
            }
            if (title != null) {
                form.Text = Program.GetTitle(GetText(title));
            }
            HelpForm help = form as HelpForm;
            if (help != null) {
                help.HelpText = Program.GetHelpText();
            }
            form.PerformLayout();
        }

        /// <summary>
        /// Applies localized resources to a control and its descendants.
        /// </summary>
        /// <param name="form">The window to localize.</param>
        /// <param name="control">The control whose properties or contents are processed.</param>
        /// <param name="formName">The form name used to look up resources.</param>
        private static void ApplyControls(Form form, Control control, string formName) {
            string name = control == form ? "$this" : control.Name;
            resources.ApplyResources(control, language + "." + formName + "." + name,
                CultureInfo.InvariantCulture);
            if (control.ContextMenu != null) {
                ApplyMenu(control.ContextMenu.MenuItems);
            }
            foreach (Control child in control.Controls) {
                ApplyControls(form, child, formName);
            }
            if (control == form && form.Menu != null) {
                ApplyMenu(form.Menu.MenuItems);
            }
        }

        /// <summary>
        /// Finds classic context menus on the control and its descendants.
        /// </summary>
        /// <param name="control">The control whose properties or contents are processed.</param>
        private static void BindMenus(Control control) {
            if (control.ContextMenu != null) {
                BindMenu(control.ContextMenu.MenuItems);
            }
            Form form = control as Form;
            if (form != null && form.Menu != null) {
                BindMenu(form.Menu.MenuItems);
            }
            foreach (Control child in control.Controls) {
                BindMenus(child);
            }
        }

        /// <summary>
        /// Associates classic menu items with their resource keys.
        /// </summary>
        /// <param name="items">The menu items to process, including any nested items.</param>
        internal static void BindMenu(Menu.MenuItemCollection items) {
            foreach (MenuItem item in items) {
                if (string.IsNullOrEmpty(item.Name)) {
                    foreach (DictionaryEntry entry in resources.GetResourceSet(CultureInfo.InvariantCulture,
                            true, false)) {
                        string key = (string)entry.Key;
                        string prefix = language + ".Resources.MenuItem";
                        if (key.StartsWith(prefix, StringComparison.Ordinal)
                                && ((string)entry.Value).Replace("&", string.Empty)
                                    == item.Text.Replace("&", string.Empty)) {
                            item.Name = key.Substring(language.Length + 11);
                            break;
                        }
                    }
                }
                BindMenu(item.MenuItems);
            }
        }

        /// <summary>
        /// Updates a classic menu tree using the resource keys already assigned to its items.
        /// </summary>
        /// <param name="items">The menu items to process, including any nested items.</param>
        private static void ApplyMenu(Menu.MenuItemCollection items) {
            foreach (MenuItem item in items) {
                if (item.Name.StartsWith("MenuItem", StringComparison.Ordinal)) {
                    item.Text = GetText(item.Name);
                }
                ApplyMenu(item.MenuItems);
            }
        }
    }
}
