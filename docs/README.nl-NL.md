# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · [Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) ·
[Magyar](README.hu-HU.md) · [Malti](README.mt-MT.md) · **Nederlands** · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm is een Windows-voorbeeldtoepassing voor het dialoogvenster `FortSoft.Tools.MessageForm`. De
oplossing bevat vier x86-doelen: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0
Client Profile en .NET Framework 4.8. `MessageForm.Net48` is het standaardproject en bevat de gedeelde
bronbestanden. De andere doelen verwijzen via MSBuild naar dezelfde bestanden; er worden geen
bestandssysteemkoppelingen gebruikt.

Open `MessageForm.sln` in Visual Studio 2026. Bouw met `Configuration=Release` en `Platform=x86`. De projecten
gebruiken C# 7.3 en de klassieke MSBuild-indeling. Installeer de benodigde .NET
Framework-referentieassembly's; NuGet levert het referentieassemblypakket voor het .NET Framework 4.0-doel. De
uitvoer van ieder project staat in `bin/Release`. Resources worden via een lokale bouwcache verwerkt, zodat de
oplossing ook vanaf een netwerkshare kan worden gebouwd.

De toepassing wordt verspreid als één `MessageForm.exe`. Vertalingen, pictogrammen en de x86-WebP-bibliotheek
zijn in het uitvoerbare bestand opgenomen. Taalmappen en satelliet-DLL's met resources zijn niet nodig. WebP
wordt pas bij het eerste gebruik uitgepakt naar een cache onder `%LOCALAPPDATA%/FortSoft/MessageForm/Native`.
Alle vier doelen hergebruiken dezelfde native bibliotheek wanneer de inhoud overeenkomt.

`Resources/Resources.dll` is een invoerbestand voor het bouwen, geen afhankelijkheid tijdens de uitvoering.
Het voorbereidingsscript leest alle tien pictogrammen, inclusief alle afbeeldingsformaten, en neemt ze op in
het uitvoerbare bestand. De nulgebaseerde indexen zijn 0–6 voor aangepaste berichtpictogrammen, 7 voor
Warning, 8 voor Find en 9 voor het toepassingspictogram. OK Blue volgt op OK in de pictogramlijst; de
bestaande numerieke waarde 18 blijft behouden voor opdrachtregelargumenten en opgeslagen instellingen.

De toepassing ondersteunt 36 talen, waaronder Amerikaans, Brits en Australisch Engels. De taal van de
Windows-interface bepaalt de eerste keuze. Kies een andere taal bij Opties > Taal; de interface verandert
direct en de keuze wordt opgeslagen. Bij volgende starts heeft de opgeslagen keuze voorrang. Er is geen
afzonderlijke optie voor de systeemtaal.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` en `UpdateCheckForm` delen één implementatie in de naamruimte
`FortSoft.Tools`. Elk formulier bevat alle 36 vertalingen in een eigen cultuurneutraal `.resx`-bestand.
`ComponentResourceManager` past resourcesleutels met een taalvoorvoegsel toe; deze sleutels kunnen ook
lay-outeigenschappen beschrijven. De componenten zijn niet afhankelijk van toepassingsspecifieke constanten,
methoden of resources.

`Language` werkt een bestaande component bij. `DefaultLanguage` kiest de taal voor nieuwe instanties en is
standaard `en-US`. `GetSupportedLanguages` retourneert de taalcodes en `GetLanguageName` de namen in de
bijbehorende talen. Het wijzigen van de componenttaal verandert geen Windows-instellingen en evenmin de
interfacecultuur van de aanroepende thread. Dezelfde componenten kunnen dus worden gebruikt in toepassingen
die een Engelse interface behouden.

`MessageForm.IconProvider` laat de hosttoepassing pictogrammen uit ingebedde resources leveren. De component
zet de geretourneerde pictogrammen om in bitmaps die hij zelf beheert en geeft de pictogrammen daarna vrij.
`IconLibraryPath` blijft beschikbaar voor een host die expliciet een native pictogrambibliotheek levert.
MessageForm kan uit zijn `.cs`-, `.Designer.cs`- en `.resx`-bestanden worden gecompileerd zonder
toepassingsspecifieke hulpklassen.

De groep Contextmenu in het voorbeeld kiest Ingebouwd menu, `ContextMenu` of `ContextMenuStrip` voor
berichtvensters, voorvertoningen, exports en gegenereerde code. De keuze wordt opgeslagen en is uitgeschakeld
wanneer `MessageBox` tonen is geselecteerd. MessageForm toont het bericht in een `Label`, dat geen ingebouwd
contextmenu heeft. `AboutForm` en `HelpForm` accepteren ook `useCustomMenu: false` om het native
bewerkingsmenu te behouden; standaard gebruiken ze `ContextMenuStrip`.

Het .NET Framework 4.8-doel bevat het gedeelde systeem voor tekstafdrukken. Oudere doelen bevatten dit systeem
niet. Zoeken met reguliere expressies is in alle doelen beschikbaar; de ingebouwde zoektijdlimiet is alleen in
het 4.8-doel ingeschakeld. Bij de afdrukvoorkeuren gebruiken printermarges het afdrukbare gebied van de
printer, terwijl paginamarges de ingestelde paginamarges gebruiken. Voer `MessageForm.exe /h` of
`MessageForm.exe /?` uit voor opdrachtregelhulp.
