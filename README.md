# MessageForm

[Čeština](docs/README.cs-CZ.md) · **English (US)** · [English (UK)](docs/README.en-GB.md) ·
[English (Australia)](docs/README.en-AU.md) · [Deutsch](docs/README.de-DE.md) ·
[Français](docs/README.fr-FR.md) · [Español](docs/README.es-ES.md) · [Italiano](docs/README.it-IT.md) ·
[Português](docs/README.pt-PT.md) · [Polski](docs/README.pl-PL.md) · [Slovenčina](docs/README.sk-SK.md) ·
[Dansk](docs/README.da-DK.md) · [Suomi](docs/README.fi-FI.md) · [Íslenska](docs/README.is-IS.md) ·
[Norsk (bokmål)](docs/README.nb-NO.md) · [Svenska](docs/README.sv-SE.md) · [Türkçe](docs/README.tr-TR.md) ·
[Eesti](docs/README.et-EE.md) · [Gaeilge](docs/README.ga-IE.md) · [Lietuvių](docs/README.lt-LT.md) ·
[Latviešu](docs/README.lv-LV.md) · [Magyar](docs/README.hu-HU.md) · [Malti](docs/README.mt-MT.md) ·
[Nederlands](docs/README.nl-NL.md) · [Română](docs/README.ro-RO.md) · [Ελληνικά](docs/README.el-GR.md) ·
[Bosanski](docs/README.bs-Latn-BA.md) · [Hrvatski](docs/README.hr-HR.md) ·
[Slovenščina](docs/README.sl-SI.md) · [Crnogorski](docs/README.cnr-Latn-ME.md) ·
[Беларуская](docs/README.be-BY.md) · [Български](docs/README.bg-BG.md) · [Македонски](docs/README.mk-MK.md) ·
[Српски](docs/README.sr-Cyrl-RS.md) · [Українська](docs/README.uk-UA.md) · [Русский](docs/README.ru-RU.md)

MessageForm is a Windows sample application for the `FortSoft.Tools.MessageForm` dialog. The solution contains
four x86 targets: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0 Client Profile,
and .NET Framework 4.8. `MessageForm.Net48` is the default project and holds the shared sources. The other
targets reference the same source files through MSBuild; no filesystem links are used.

Open `MessageForm.sln` in Visual Studio 2015. Select `Configuration=Release` and `Platform=x86`. All four
projects use C# 6 and the installed .NET Framework targeting assemblies, including the Client Profiles.
Each project's output is in `bin/Release`. Resource files are processed through a local build cache, so
the solution can also be built from a network share.

The application is distributed as a single `MessageForm.exe`. Translations, icons, and the x86 WebP library
are embedded in the executable. No culture folders or satellite resource DLLs are required. WebP is extracted
only when first needed, directly into `%LOCALAPPDATA%/FortSoft/MessageForm` as `libwebp.dll`. All targets reuse
the same native library when its contents match.

`Resources/Resources.dll` is a build input, not a runtime dependency. The prepare script reads all ten icons,
including every image size, and embeds them in the executable. The zero-based indexes are 0–6 for custom
message icons, 7 for Warning, 8 for Find, and 9 for the application icon. OK Blue follows OK in the sample's
icon list; its existing numeric value 18 is retained for command-line arguments and saved settings.

The application supports 36 languages, including US, UK, and Australian English. The Windows UI language
determines the initial preference. Choose another language in Options > `Language`; the interface changes
immediately and the selection is saved. The saved choice takes precedence on subsequent runs. There is no
separate system-language option.

MessageForm, `AboutForm`, `HelpForm`, `FindForm`, and `UpdateCheckForm` share one implementation in the
`FortSoft.Tools` namespace. Each form contains all 36 translations in its own neutral `.resx` file.
`ComponentResourceManager` applies language-prefixed resource keys; these keys can also describe layout
properties. The components do not depend on application-specific constants, methods, or resources.

`Language` updates an existing component. `DefaultLanguage` selects the language for new instances and
defaults to `en-US`. `GetSupportedLanguages` returns the language codes, and `GetLanguageName` returns their
native display names. Changing a component's language does not alter Windows settings or the calling thread's
UI culture. The same components can therefore be used in applications that keep an English interface.

`MessageForm.IconProvider` lets the host supply icons from its embedded resources. The component converts
returned icons to owned bitmaps and then disposes the icons. `IconLibraryPath` remains available for a host
that explicitly supplies a native icon library. MessageForm itself can be compiled from its `.cs`,
`.Designer.cs`, and `.resx` files without application-specific helpers.

The sample's Context menu group selects Native menu, `ContextMenu`, or `ContextMenuStrip` for message dialogs,
previews, exports, and generated code. The selection is saved and is disabled when Show `MessageBox` is
selected. MessageForm displays its message in a `Label`, which has no built-in context menu. `AboutForm` and
`HelpForm` also accept `useCustomMenu: false` to retain the native edit menu; their default uses
`ContextMenuStrip`.

The .NET Framework 4.8 target uses the shared print component with the Windows 11 print panel and
classic printing on earlier Windows. Legacy framework targets use classic printing. All four targets
restore the main window's page setup after restart. Page setup, Print preview and Print remain in that
order. The print profile is stored as XML in the current-user application registry key, under
Printing.MainForm. The Windows modern print panel controls its printer selection. Print.cs can be reused
independently; add PrintSettings.cs to enable persistent print profiles.
Regular-expression searching is available in all targets; the built-in match timeout is enabled only in the
4.8 target. In print preferences, printer margins use the printer's printable area, while page margins use the
configured page margins. Run `MessageForm.exe /h` or `MessageForm.exe /?` for command-line help.
