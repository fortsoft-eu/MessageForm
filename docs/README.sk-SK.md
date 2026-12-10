# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · **Slovenčina** · [Dansk](README.da-DK.md) · [Suomi](README.fi-FI.md) ·
[Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) · [Svenska](README.sv-SE.md) ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm je ukážková aplikácia pre Windows, ktorá predvádza dialóg `FortSoft.Tools.MessageForm`. Riešenie
obsahuje štyri cieľové zostavenia x86: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework
4.0 Client Profile a .NET Framework 4.8. Predvoleným projektom je `MessageForm.Net48`, ktorý obsahuje spoločné
zdrojové súbory. Ostatné zostavenia odkazujú na rovnaké súbory prostredníctvom MSBuild; nepoužívajú sa
prepojenia súborového systému.

Otvorte `MessageForm.sln` vo Visual Studiu 2026. Zostavujte s nastaveniami `Configuration=Release` a
`Platform=x86`. Projekty používajú C# 7.3 a klasický formát MSBuild. Nainštalujte potrebné referenčné zostavy
.NET Framework; pre cieľ .NET Framework 4.0 ich poskytuje balík NuGet. Výstup každého projektu je v priečinku
`bin/Release`. Prostriedky sa spracúvajú v miestnej vyrovnávacej pamäti zostavenia, takže riešenie možno
zostaviť aj zo sieťového zdieľania.

Aplikácia sa distribuuje ako jediný súbor `MessageForm.exe`. Preklady, ikony a knižnica WebP pre x86 sú
vložené priamo do spustiteľného súboru. Jazykové podpriečinky ani satelitné knižnice prostriedkov DLL nie sú
potrebné. WebP sa rozbalí až pri prvom použití do vyrovnávacej pamäte v
`%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Všetky štyri zostavenia používajú tú istú natívnu knižnicu, ak
je jej obsah zhodný.

`Resources/Resources.dll` je vstupom zostavenia, nie závislosťou pri behu aplikácie. Prípravný skript prečíta
všetkých desať ikon vrátane všetkých veľkostí obrázkov a vloží ich do EXE. Poradové indexy od nuly sú 0–6 pre
vlastné ikony správ, 7 pre Warning, 8 pre Find a 9 pre ikonu aplikácie. V zozname ikon nasleduje OK Blue za
OK; kvôli kompatibilite zostáva pre argumenty príkazového riadka a uložené nastavenia jeho číselná hodnota 18.

Aplikácia podporuje 36 jazykov vrátane americkej, britskej a austrálskej angličtiny. Počiatočný výber vychádza
z jazyka používateľského rozhrania Windows. Iný jazyk vyberiete v ponuke Možnosti > Jazyk; rozhranie sa ihneď
zmení a voľba sa uloží. Pri ďalšom spustení má uložená voľba prednosť. Samostatná voľba jazyka podľa systému v
ponuke nie je.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` a `UpdateCheckForm` majú jednu spoločnú implementáciu v
mennom priestore `FortSoft.Tools`. Každý formulár obsahuje všetkých 36 prekladov vo vlastnom jazykovo
neutrálnom súbore `.resx`. `ComponentResourceManager` používa kľúče s predponou jazyka; tieto kľúče môžu
opisovať aj vlastnosti rozloženia. Komponenty nezávisia od konštánt, metód ani prostriedkov konkrétnej
aplikácie.

`Language` mení jazyk existujúceho komponentu. `DefaultLanguage` určuje jazyk nových inštancií a má predvolenú
hodnotu `en-US`. `GetSupportedLanguages` vracia kódy jazykov a `GetLanguageName` ich názvy v príslušnom
jazyku. Zmena jazyka komponentu nemení nastavenia Windows ani jazyk rozhrania volajúceho vlákna. Rovnaké
komponenty preto môžu používať aj aplikácie, ktorých rozhranie zostáva anglické.

`MessageForm.IconProvider` umožňuje aplikácii dodávať ikony z vložených prostriedkov. Komponent prevedie
vrátené ikony na bitmapy, ktoré sám vlastní, a následne ikony uvoľní. `IconLibraryPath` zostáva k dispozícii
aplikácii, ktorá výslovne dodáva natívnu knižnicu ikon. Samotný MessageForm možno skompilovať z jeho súborov
`.cs`, `.Designer.cs` a `.resx` bez pomocných tried konkrétnej aplikácie.

Skupina Kontextová ponuka v ukážkovej aplikácii vyberá natívnu ponuku, `ContextMenu` alebo `ContextMenuStrip`
pre dialógy správ, náhľady, exporty aj generovaný kód. Voľba sa ukladá a pri zapnutí Zobraziť `MessageBox` nie
je dostupná. MessageForm zobrazuje správu v ovládacom prvku `Label`, ktorý nemá vstavanú kontextovú ponuku.
`AboutForm` a `HelpForm` prijímajú aj `useCustomMenu: false` na zachovanie natívnej ponuky textového poľa; v
predvolenom stave používajú `ContextMenuStrip`.

Zostavenie pre .NET Framework 4.8 obsahuje spoločný systém tlače textu. Staršie zostavenia tento systém
neobsahujú. Hľadanie pomocou regulárnych výrazov funguje vo všetkých zostaveniach; vstavaný časový limit
hľadania je zapnutý iba pri cieli 4.8. V predvoľbách tlače používajú okraje tlačiarne jej tlačiteľnú oblasť,
zatiaľ čo okraje strany používajú nastavené okraje strany. Pomocníka príkazového riadka zobrazíte spustením
`MessageForm.exe /h` alebo `MessageForm.exe /?`.
