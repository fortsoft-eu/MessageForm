# MessageForm

**Čeština** · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · [Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) ·
[Magyar](README.hu-HU.md) · [Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) ·
[Română](README.ro-RO.md) · [Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) ·
[Hrvatski](README.hr-HR.md) · [Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) ·
[Беларуская](README.be-BY.md) · [Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) ·
[Српски](README.sr-Cyrl-RS.md) · [Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm je ukázková aplikace pro Windows, která předvádí dialog `FortSoft.Tools.MessageForm`. Řešení
obsahuje čtyři cílení x86: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0 Client
Profile a .NET Framework 4.8. Výchozím projektem je `MessageForm.Net48`, který obsahuje společné zdrojové
soubory. Ostatní cílení odkazují na stejné soubory prostřednictvím MSBuild; nepoužívají se odkazy souborového
systému.

Otevřete `MessageForm.sln` ve Visual Studiu 2026. Sestavujte s nastavením `Configuration=Release` a
`Platform=x86`. Projekty používají C# 7.3 a klasický formát MSBuild. Nainstalujte potřebná referenční
sestavení .NET Framework; pro cílení na .NET Framework 4.0 je dodává balíček NuGet. Výstup každého projektu je
ve složce `bin/Release`. Prostředky se zpracovávají v místní mezipaměti sestavení, takže lze řešení sestavit i
ze síťového sdílení.

Aplikace se distribuuje jako jediný soubor `MessageForm.exe`. Překlady, ikony a knihovna WebP pro x86 jsou
vloženy přímo do spustitelného souboru. Nejsou potřeba jazykové podsložky ani satelitní knihovny prostředků
DLL. WebP se rozbalí až při prvním použití do mezipaměti v `%LOCALAPPDATA%/FortSoft/MessageForm/Native`.
Všechna čtyři cílení používají tutéž nativní knihovnu, pokud je její obsah shodný.

`Resources/Resources.dll` je vstupem sestavení, nikoli závislostí pro běh aplikace. Přípravný skript přečte
všech deset ikon včetně všech velikostí obrázků a vloží je do EXE. Pořadové indexy od nuly jsou 0–6 pro
vlastní ikony zpráv, 7 pro Warning, 8 pro Find a 9 pro aplikační ikonu. V seznamu ikon ukázkové aplikace
následuje OK Blue za OK; kvůli kompatibilitě zůstává pro argumenty příkazového řádku a uložená nastavení jeho
číselná hodnota 18.

Aplikace podporuje 36 jazyků včetně americké, britské a australské angličtiny. Počáteční volba vychází z
jazyka uživatelského rozhraní Windows. Jiný jazyk vyberete v nabídce Možnosti > Jazyk; rozhraní se ihned změní
a volba se uloží. Při dalším spuštění má uložená volba přednost. Samostatná volba jazyka podle systému v
nabídce není.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` a `UpdateCheckForm` mají jednu společnou implementaci ve
jmenném prostoru `FortSoft.Tools`. Každý formulář obsahuje všech 36 překladů ve vlastním jazykově neutrálním
souboru `.resx`. `ComponentResourceManager` používá klíče s předponou jazyka; tyto klíče mohou popisovat i
vlastnosti rozložení. Komponenty nejsou závislé na konstantách, metodách ani prostředcích konkrétní aplikace.

`Language` mění jazyk existující komponenty. `DefaultLanguage` určuje jazyk nových instancí a má výchozí
hodnotu `en-US`. `GetSupportedLanguages` vrací kódy jazyků a `GetLanguageName` jejich názvy v příslušném
jazyce. Změna jazyka komponenty nemění nastavení Windows ani jazyk uživatelského rozhraní volajícího vlákna.
Stejné komponenty proto mohou používat i aplikace, jejichž rozhraní zůstává anglické.

`MessageForm.IconProvider` umožňuje aplikaci dodávat ikony z vložených prostředků. Komponenta převede vrácené
ikony na bitmapy, které sama vlastní, a následně ikony uvolní. `IconLibraryPath` zůstává k dispozici aplikaci,
která výslovně dodává nativní knihovnu ikon. Samotný MessageForm lze zkompilovat z jeho souborů `.cs`,
`.Designer.cs` a `.resx` bez pomocných tříd konkrétní aplikace.

Skupina Kontextová nabídka v ukázkové aplikaci vybírá nativní nabídku, `ContextMenu` nebo `ContextMenuStrip`
pro dialogy zpráv, náhledy, exporty i generovaný kód. Volba se ukládá a při zapnutí Zobrazit `MessageBox` není
dostupná. MessageForm zobrazuje zprávu v ovládacím prvku `Label`, který nemá vestavěnou kontextovou nabídku.
`AboutForm` a `HelpForm` přijímají také `useCustomMenu: false` pro zachování nativní nabídky textového pole;
ve výchozím stavu používají `ContextMenuStrip`.

Cílení na .NET Framework 4.8 obsahuje společný systém tisku textu. Starší cílení tento systém neobsahují.
Hledání pomocí regulárních výrazů funguje ve všech cíleních; vestavěný časový limit hledání je zapnutý pouze u
cílení 4.8. V předvolbách tisku používají okraje tiskárny její tisknutelnou oblast, zatímco okraje stránky
používají nastavené okraje stránky. Nápovědu příkazového řádku zobrazíte spuštěním `MessageForm.exe /h` nebo
`MessageForm.exe /?`.
