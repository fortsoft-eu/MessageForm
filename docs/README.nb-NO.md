# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · **Norsk (bokmål)** · [Svenska](README.sv-SE.md) ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm er et eksempelprogram for Windows som demonstrerer dialogen `FortSoft.Tools.MessageForm`.
Løsningen inneholder fire x86-mål: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0
Client Profile og .NET Framework 4.8. `MessageForm.Net48` er standardprosjektet og inneholder de felles
kildefilene. De andre målene refererer til de samme filene gjennom MSBuild; det brukes ingen filsystemlenker.

Åpne `MessageForm.sln` i Visual Studio 2026. Bygg med `Configuration=Release` og `Platform=x86`. Prosjektene
bruker C# 7.3 og det klassiske MSBuild-formatet. Installer de nødvendige .NET Framework-referansesamlingene;
NuGet leverer pakken med referansesamlinger for målet .NET Framework 4.0. Resultatet fra hvert prosjekt ligger
i `bin/Release`. Ressurser behandles gjennom en lokal byggbuffer, slik at løsningen også kan bygges fra en
nettverksressurs.

Programmet distribueres som én `MessageForm.exe`. Oversettelser, ikoner og x86-WebP-biblioteket er innebygd i
den kjørbare filen. Språkmapper og satellitt-DLL-er med ressurser er ikke nødvendige. WebP pakkes bare ut når
det brukes første gang, til en buffer under `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Alle fire mål
gjenbruker det samme native biblioteket når innholdet er identisk.

`Resources/Resources.dll` er inndata til byggingen, ikke en avhengighet ved kjøring. Klargjøringsskriptet
leser alle ti ikonene, med alle bildestørrelsene, og bygger dem inn i den kjørbare filen. Indeksene starter på
null: 0–6 er egendefinerte meldingsikoner, 7 er Warning, 8 er Find og 9 er programikonet. OK Blue følger etter
OK i ikonlisten; den eksisterende tallverdien 18 beholdes for kommandolinjeargumenter og lagrede
innstillinger.

Programmet støtter 36 språk, inkludert amerikansk, britisk og australsk engelsk. Språket i
Windows-grensesnittet bestemmer det første valget. Velg et annet språk under Alternativer > Språk;
grensesnittet endres umiddelbart, og valget lagres. Ved senere oppstarter har det lagrede valget forrang. Det
finnes ikke et eget valg for systemspråket.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` og `UpdateCheckForm` deler én implementasjon i navnerommet
`FortSoft.Tools`. Hvert skjema inneholder alle 36 oversettelsene i sin egen språknøytrale `.resx`-fil.
`ComponentResourceManager` bruker ressursnøkler med språkprefiks; nøklene kan også beskrive oppsettegenskaper.
Komponentene er ikke avhengige av programspesifikke konstanter, metoder eller ressurser.

`Language` oppdaterer en eksisterende komponent. `DefaultLanguage` velger språket for nye instanser og er som
standard `en-US`. `GetSupportedLanguages` returnerer språkkodene, og `GetLanguageName` returnerer navnene på
de enkelte språkene. Endring av en komponents språk endrer verken Windows-innstillinger eller
grensesnittkulturen til den kallende tråden. De samme komponentene kan derfor brukes i programmer som beholder
et engelsk grensesnitt.

`MessageForm.IconProvider` lar vertsprogrammet levere ikoner fra de innebygde ressursene. Komponenten
konverterer de returnerte ikonene til punktgrafikkbilder som den selv eier, og frigir deretter ikonene.
`IconLibraryPath` er fortsatt tilgjengelig for et vertsprogram som uttrykkelig leverer et native
ikonbibliotek. MessageForm kan kompileres fra `.cs`-, `.Designer.cs`- og `.resx`-filene uten programspesifikke
hjelpeklasser.

Gruppen Hurtigmeny i eksemplet velger Innebygd meny, `ContextMenu` eller `ContextMenuStrip` for
meldingsdialoger, forhåndsvisninger, eksporter og generert kode. Valget lagres og er deaktivert når Vis
`MessageBox` er valgt. MessageForm viser meldingen i en `Label`, som ikke har en innebygd hurtigmeny.
`AboutForm` og `HelpForm` godtar også `useCustomMenu: false` for å beholde den native redigeringsmenyen;
standardinnstillingen bruker `ContextMenuStrip`.

Målet .NET Framework 4.8 inneholder det felles systemet for tekstutskrift. Tidligere mål inneholder ikke dette
systemet. Søk med regulære uttrykk er tilgjengelig i alle mål; den innebygde tidsgrensen er bare aktivert i
målet 4.8. I utskriftsinnstillingene bruker skrivermarger skriverens utskriftsområde, mens sidemarger bruker
de konfigurerte sidemargene. Kjør `MessageForm.exe /h` eller `MessageForm.exe /?` for å få hjelp til
kommandolinjen.
