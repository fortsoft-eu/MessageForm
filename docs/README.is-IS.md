# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · **Íslenska** · [Norsk (bokmål)](README.nb-NO.md) · [Svenska](README.sv-SE.md) ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm er sýniforrit fyrir Windows sem sýnir notkun svargluggans `FortSoft.Tools.MessageForm`. Lausnin
inniheldur fjögur x86-markverkefni: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0
Client Profile og .NET Framework 4.8. `MessageForm.Net48` er sjálfgefna verkefnið og geymir sameiginlegan
frumkóða. Hin markverkefnin vísa í sömu skrár með MSBuild; engir tenglar í skráakerfi eru notaðir.

Opnaðu `MessageForm.sln` í Visual Studio 2026. Byggðu með `Configuration=Release` og `Platform=x86`. Verkefnin
nota C# 7.3 og hefðbundið MSBuild-snið. Settu upp nauðsynlegar .NET Framework-viðmiðunarsamstæður; NuGet
útvegar viðmiðunarpakkann fyrir .NET Framework 4.0. Úttak hvers verkefnis er í `bin/Release`. Tilföng eru
unnin í staðbundnu byggingarflýtiminni, svo einnig er hægt að byggja lausnina af netsameign.

Forritinu er dreift sem einni `MessageForm.exe`-skrá. Þýðingar, tákn og x86-WebP-safnið eru felld inn í
keyrsluskrána. Hvorki þarf tungumálamöppur né sérstakar tungumála-DLL-skrár með tilföngum. WebP er aðeins
afþjappað þegar þess er fyrst þörf, í flýtiminni undir `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Öll
fjögur markverkefnin endurnota sama kerfissafnið þegar innihaldið er eins.

`Resources/Resources.dll` er inntak byggingarinnar, ekki keyrsluhæði. Undirbúningsskriftan les öll tíu táknin,
í öllum myndstærðum, og fellir þau inn í keyrsluskrána. Vísarnir byrja á núlli: 0–6 eru sérsniðin
skilaboðatákn, 7 er Warning, 8 er Find og 9 er forritstáknið. OK Blue kemur á eftir OK í táknalistanum;
núverandi tölugildi 18 er varðveitt fyrir skipanalínubreytur og vistaðar stillingar.

Forritið styður 36 tungumál, þar á meðal bandaríska, breska og ástralska ensku. Tungumál Windows-viðmótsins
ræður upphafsvalinu. Veldu annað tungumál í Valkostir > Tungumál; viðmótið breytist strax og valið er vistað.
Við síðari ræsingar hefur vistaða valið forgang. Enginn sérstakur valkostur er fyrir tungumál kerfisins.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` og `UpdateCheckForm` deila einni útfærslu í nafnarýminu
`FortSoft.Tools`. Hver gluggi geymir allar 36 þýðingarnar í eigin tungumálahlutlausri `.resx`-skrá.
`ComponentResourceManager` beitir tilfangalyklum með tungumálaforskeyti; lyklarnir geta einnig lýst
eiginleikum uppsetningar. Íhlutirnir eru ekki háðir föstum, aðferðum eða tilföngum tiltekins forrits.

`Language` uppfærir fyrirliggjandi íhlut. `DefaultLanguage` velur tungumál nýrra tilvika og er sjálfgefið
`en-US`. `GetSupportedLanguages` skilar tungumálakóðunum og `GetLanguageName` heitum tungumálanna á þeim
sjálfum. Breyting á tungumáli íhlutar breytir hvorki Windows-stillingum né viðmótsmenningu þráðarins sem
kallar á hann. Því má nota sömu íhluti í forritum sem halda ensku viðmóti.

`MessageForm.IconProvider` gerir hýsilforritinu kleift að útvega tákn úr innfelldum tilföngum. Íhluturinn
breytir táknunum sem skilað er í bitamyndir í sinni eigu og losar síðan táknin. `IconLibraryPath` er áfram
tiltækt fyrir hýsil sem útvegar sérstaklega kerfissafn með táknum. Hægt er að þýða MessageForm úr `.cs`-,
`.Designer.cs`- og `.resx`-skránum án hjálparklasa sem tilheyra tilteknu forriti.

Hópurinn Samhengisvalmynd í sýniforritinu velur innbyggða valmynd, `ContextMenu` eða `ContextMenuStrip` fyrir
skilaboðaglugga, forskoðun, útflutning og myndaðan kóða. Valið er vistað og óvirkt þegar Sýna `MessageBox` er
valið. MessageForm sýnir skilaboðin í `Label`, sem hefur enga innbyggða samhengisvalmynd. `AboutForm` og
`HelpForm` taka einnig við `useCustomMenu: false` til að halda innbyggðu breytingavalmyndinni; sjálfgefna
stillingin notar `ContextMenuStrip`.

Markverkefnið fyrir .NET Framework 4.8 inniheldur sameiginlega textaprentkerfið. Eldri markverkefni innihalda
það ekki. Leit með reglulegum segðum er í boði í öllum markverkefnum; innbyggð tímamörk leitar eru aðeins virk
í 4.8-markverkefninu. Í prentstillingum nota spássíur prentarans prentanlegt svæði hans, en spássíur síðunnar
nota þær spássíur sem hafa verið stilltar. Keyrðu `MessageForm.exe /h` eða `MessageForm.exe /?` til að fá
skipanalínuhjálp.
