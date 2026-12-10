# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · **Dansk** · [Suomi](README.fi-FI.md) ·
[Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) · [Svenska](README.sv-SE.md) ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm er et Windows-eksempelprogram, der demonstrerer dialogen `FortSoft.Tools.MessageForm`. Løsningen
indeholder fire x86-mål: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0 Client
Profile og .NET Framework 4.8. `MessageForm.Net48` er standardprojektet og indeholder de fælles kildefiler. De
øvrige mål henviser til de samme filer gennem MSBuild; der bruges ingen filsystemlinks.

Åbn `MessageForm.sln` i Visual Studio 2026. Byg med `Configuration=Release` og `Platform=x86`. Projekterne
bruger C# 7.3 og det klassiske MSBuild-format. Installer de nødvendige .NET Framework-referenceassemblies;
NuGet leverer pakken med referenceassemblies til målet .NET Framework 4.0. Hvert projekts output findes i
`bin/Release`. Ressourcer behandles gennem en lokal buildcache, så løsningen også kan bygges fra en
netværksdeling.

Programmet distribueres som én `MessageForm.exe`. Oversættelser, ikoner og x86-WebP-biblioteket er indlejret i
den eksekverbare fil. Sprogmapper og satellit-DLL'er med ressourcer er ikke nødvendige. WebP pakkes først ud,
når det skal bruges, i en cache under `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Alle fire mål genbruger
det samme native bibliotek, når indholdet er identisk.

`Resources/Resources.dll` er input til bygningen, ikke en afhængighed ved kørsel. Forberedelsesscriptet læser
alle ti ikoner med samtlige billedstørrelser og indlejrer dem i den eksekverbare fil. Indekserne begynder ved
nul: 0–6 er brugerdefinerede meddelelsesikoner, 7 er Warning, 8 er Find, og 9 er programikonet. OK Blue følger
efter OK i eksemplets ikonliste; den eksisterende talværdi 18 bevares til kommandolinjeargumenter og gemte
indstillinger.

Programmet understøtter 36 sprog, herunder amerikansk, britisk og australsk engelsk. Windows' grænsefladesprog
bestemmer det første valg. Vælg et andet sprog under Indstillinger > Sprog; grænsefladen ændres straks, og
valget gemmes. Ved senere starter har det gemte valg forrang. Der findes ingen særskilt indstilling til
systemsproget.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` og `UpdateCheckForm` deler én implementering i navneområdet
`FortSoft.Tools`. Hver formular indeholder alle 36 oversættelser i sin egen kulturneutrale `.resx`-fil.
`ComponentResourceManager` anvender ressourcenøgler med et sprogpræfiks; nøglerne kan også beskrive
layoutegenskaber. Komponenterne afhænger ikke af programspecifikke konstanter, metoder eller ressourcer.

`Language` opdaterer en eksisterende komponent. `DefaultLanguage` vælger sproget for nye instanser og er som
standard `en-US`. `GetSupportedLanguages` returnerer sprogkoderne, og `GetLanguageName` returnerer navnene på
de enkelte sprog. Ændring af en komponents sprog ændrer hverken Windows-indstillinger eller
grænsefladekulturen for den kaldende tråd. De samme komponenter kan derfor bruges i programmer, der beholder
en engelsk grænseflade.

`MessageForm.IconProvider` lader værtsprogrammet levere ikoner fra sine indlejrede ressourcer. Komponenten
konverterer de returnerede ikoner til bitmaps, som den selv ejer, og frigiver derefter ikonerne.
`IconLibraryPath` er fortsat tilgængelig for et værtsprogram, der udtrykkeligt leverer et native
ikonbibliotek. MessageForm kan kompileres fra sine `.cs`-, `.Designer.cs`- og `.resx`-filer uden
programspecifikke hjælpeklasser.

Eksemplets gruppe Genvejsmenu vælger Oprindelig menu, `ContextMenu` eller `ContextMenuStrip` til
meddelelsesdialoger, eksempler, eksporter og genereret kode. Valget gemmes og er deaktiveret, når Vis
`MessageBox` er valgt. MessageForm viser meddelelsen i en `Label`, som ikke har en indbygget genvejsmenu.
`AboutForm` og `HelpForm` accepterer også `useCustomMenu: false` for at bevare den native redigeringsmenu;
standarden bruger `ContextMenuStrip`.

Målet .NET Framework 4.8 indeholder det fælles system til tekstudskrivning. Tidligere mål udelader systemet.
Søgning med regulære udtryk er tilgængelig i alle mål; den indbyggede tidsgrænse er kun aktiveret i målet 4.8.
I udskriftsindstillingerne bruger printermargener printerens udskriftsområde, mens sidemargener bruger de
indstillede sidemargener. Kør `MessageForm.exe /h` eller `MessageForm.exe /?` for at få kommandolinjehjælp.
