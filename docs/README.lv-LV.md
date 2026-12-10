# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · [Lietuvių](README.lt-LT.md) · **Latviešu** · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm ir Windows programmas piemērs dialoglodziņa `FortSoft.Tools.MessageForm` demonstrēšanai.
Risinājumā ir četri x86 mērķi: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0
Client Profile un .NET Framework 4.8. `MessageForm.Net48` ir noklusējuma projekts, un tajā ir koplietotie
pirmkoda faili. Citi mērķi atsaucas uz tiem pašiem failiem, izmantojot MSBuild; failu sistēmas saites netiek
izmantotas.

Atveriet `MessageForm.sln` programmā Visual Studio 2026. Kompilējiet ar `Configuration=Release` un
`Platform=x86`. Projektos tiek izmantota C# 7.3 un klasiskais MSBuild formāts. Instalējiet nepieciešamos .NET
Framework atsauču komplektus; .NET Framework 4.0 mērķa atsauču komplektu pakotni nodrošina NuGet. Katra
projekta izvade ir mapē `bin/Release`. Resursi tiek apstrādāti vietējā kompilēšanas kešatmiņā, tāpēc
risinājumu var kompilēt arī no tīkla koplietojuma.

Lietotni izplata kā vienu `MessageForm.exe` failu. Tulkojumi, ikonas un x86 WebP bibliotēka ir iegulti
izpildāmajā failā. Nav vajadzīgas valodu mapes vai satelīta resursu DLL bibliotēkas. WebP tiek izpakota tikai
pirmajā lietošanas reizē kešatmiņā zem `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Visi četri mērķi
atkārtoti izmanto vienu un to pašu natīvo bibliotēku, ja tās saturs sakrīt.

`Resources/Resources.dll` ir kompilēšanas ievade, nevis izpildlaika atkarība. Sagatavošanas skripts nolasa
visas desmit ikonas, ieskaitot visus attēlu izmērus, un iegulda tās izpildāmajā failā. Indeksi sākas no
nulles: 0–6 pielāgotajām ziņojumu ikonām, 7 ikonai Warning, 8 ikonai Find un 9 lietotnes ikonai. Ikonu
sarakstā OK Blue seko pēc OK; esošā skaitliskā vērtība 18 tiek saglabāta komandrindas argumentiem un
saglabātajiem iestatījumiem.

Lietotne atbalsta 36 valodas, tostarp ASV, Lielbritānijas un Austrālijas angļu valodu. Sākotnējo izvēli nosaka
Windows saskarnes valoda. Izvēlieties citu valodu sadaļā Opcijas > Valoda; saskarne mainās uzreiz, un izvēle
tiek saglabāta. Nākamajās palaišanas reizēs saglabātajai izvēlei ir priekšroka. Atsevišķas sistēmas valodas
opcijas nav.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` un `UpdateCheckForm` izmanto vienu kopīgu realizāciju
nosaukumvietā `FortSoft.Tools`. Katrā formā visi 36 tulkojumi ir tās pašas valodneitrālajā `.resx` failā.
`ComponentResourceManager` lieto resursu atslēgas ar valodas prefiksu; šīs atslēgas var aprakstīt arī
izkārtojuma īpašības. Komponenti nav atkarīgi no konkrētas lietotnes konstantēm, metodēm vai resursiem.

`Language` atjaunina esošu komponentu. `DefaultLanguage` izvēlas jauno instanču valodu, un tā noklusējuma
vērtība ir `en-US`. `GetSupportedLanguages` atgriež valodu kodus, bet `GetLanguageName` — valodu nosaukumus
attiecīgajā valodā. Komponenta valodas maiņa nemaina Windows iestatījumus vai izsaucošā pavediena saskarnes
kultūru. Tāpēc tos pašus komponentus var izmantot lietotnēs, kuru saskarne paliek angļu valodā.

`MessageForm.IconProvider` ļauj saimnieklietotnei nodrošināt ikonas no iegultajiem resursiem. Komponents
pārvērš atgrieztās ikonas savā pārvaldībā esošos bitkaršu attēlos un pēc tam atbrīvo ikonas. `IconLibraryPath`
joprojām ir pieejams lietotnei, kas tieši nodrošina natīvu ikonu bibliotēku. MessageForm var kompilēt no tā
`.cs`, `.Designer.cs` un `.resx` failiem bez konkrētās lietotnes palīgklasēm.

Piemēra grupa Konteksta izvēlne izvēlas sistēmas izvēlni, `ContextMenu` vai `ContextMenuStrip` ziņojumu
dialoglodziņiem, priekšskatījumiem, eksportiem un ģenerētajam kodam. Izvēle tiek saglabāta un ir atspējota, ja
atlasīts Rādīt `MessageBox`. MessageForm rāda ziņojumu `Label` vadīklā, kurai nav iebūvētas konteksta
izvēlnes. `AboutForm` un `HelpForm` pieņem arī `useCustomMenu: false`, lai saglabātu natīvo rediģēšanas
izvēlni; noklusējums izmanto `ContextMenuStrip`.

.NET Framework 4.8 mērķis ietver kopīgo teksta drukāšanas sistēmu. Iepriekšējie mērķi to neietver. Meklēšana
ar regulārajām izteiksmēm ir pieejama visos mērķos; iebūvētais meklēšanas taimauts ir iespējots tikai 4.8
mērķī. Drukāšanas iestatījumos printera apmales izmanto tā drukājamo apgabalu, bet lappuses apmales —
konfigurētās lappuses apmales. Komandrindas palīdzībai palaidiet `MessageForm.exe /h` vai `MessageForm.exe
/?`.
