# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) · **Svenska** ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm är ett exempelprogram för Windows som demonstrerar dialogrutan `FortSoft.Tools.MessageForm`.
Lösningen innehåller fyra x86-mål: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0
Client Profile och .NET Framework 4.8. `MessageForm.Net48` är standardprojektet och innehåller de gemensamma
källfilerna. De andra målen refererar till samma filer via MSBuild; inga filsystemslänkar används.

Öppna `MessageForm.sln` i Visual Studio 2026. Bygg med `Configuration=Release` och `Platform=x86`. Projekten
använder C# 7.3 och det klassiska MSBuild-formatet. Installera de .NET Framework-referenssammansättningar som
behövs; NuGet tillhandahåller paketet med referenssammansättningar för .NET Framework 4.0-målet. Resultatet
för varje projekt finns i `bin/Release`. Resurser behandlas via en lokal byggcache, så lösningen kan även
byggas från en nätverksresurs.

Programmet distribueras som en enda `MessageForm.exe`. Översättningar, ikoner och x86-WebP-biblioteket är
inbäddade i den körbara filen. Språkmappar och satellit-DLL-filer med resurser behövs inte. WebP packas upp
först när det behövs, till en cache under `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Alla fyra mål
återanvänder samma nativa bibliotek när innehållet är identiskt.

`Resources/Resources.dll` är indata vid byggandet och inget beroende vid körning. Förberedelseskriptet läser
alla tio ikoner, med samtliga bildstorlekar, och bäddar in dem i den körbara filen. De nollbaserade indexen är
0–6 för anpassade meddelandeikoner, 7 för Warning, 8 för Find och 9 för programikonen. OK Blue följer efter OK
i ikonlistan; det befintliga numeriska värdet 18 behålls för kommandoradsargument och sparade inställningar.

Programmet stöder 36 språk, däribland amerikansk, brittisk och australisk engelska. Språket i
Windows-gränssnittet avgör det första valet. Välj ett annat språk under Alternativ > Språk; gränssnittet
ändras direkt och valet sparas. Vid senare starter har det sparade valet företräde. Det finns inget separat
alternativ för systemets språk.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` och `UpdateCheckForm` delar en implementering i namnrymden
`FortSoft.Tools`. Varje formulär innehåller alla 36 översättningarna i en egen språkneutral `.resx`-fil.
`ComponentResourceManager` använder resursnycklar med språkprefix; nycklarna kan även beskriva
layoutegenskaper. Komponenterna är inte beroende av programspecifika konstanter, metoder eller resurser.

`Language` uppdaterar en befintlig komponent. `DefaultLanguage` väljer språket för nya instanser och har
standardvärdet `en-US`. `GetSupportedLanguages` returnerar språkkoderna och `GetLanguageName` deras namn på
respektive språk. Att byta språk för en komponent ändrar varken Windows-inställningar eller den anropande
trådens gränssnittskultur. Samma komponenter kan därför användas i program som behåller ett engelskt
gränssnitt.

`MessageForm.IconProvider` låter värdprogrammet tillhandahålla ikoner från sina inbäddade resurser.
Komponenten omvandlar de returnerade ikonerna till bitmappsbilder som den själv äger och frigör sedan
ikonerna. `IconLibraryPath` finns kvar för ett värdprogram som uttryckligen tillhandahåller ett nativt
ikonbibliotek. MessageForm kan kompileras från filerna `.cs`, `.Designer.cs` och `.resx` utan programspecifika
hjälpklasser.

Exemplets grupp Snabbmeny väljer Inbyggd meny, `ContextMenu` eller `ContextMenuStrip` för meddelandedialoger,
förhandsgranskningar, exporter och genererad kod. Valet sparas och är inaktiverat när Visa `MessageBox` är
markerat. MessageForm visar meddelandet i en `Label`, som inte har någon inbyggd snabbmeny. `AboutForm` och
`HelpForm` accepterar även `useCustomMenu: false` för att behålla den inbyggda redigeringsmenyn;
standardinställningen använder `ContextMenuStrip`.

Målet .NET Framework 4.8 innehåller det gemensamma systemet för textutskrift. Tidigare mål innehåller inte det
systemet. Sökning med reguljära uttryck finns i alla mål; den inbyggda tidsgränsen är bara aktiverad i målet
4.8. I utskriftsinställningarna använder skrivarmarginaler skrivarens utskrivbara område, medan sidmarginaler
använder de inställda sidmarginalerna. Kör `MessageForm.exe /h` eller `MessageForm.exe /?` för
kommandoradshjälp.
