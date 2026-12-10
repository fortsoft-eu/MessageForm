# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · [Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) ·
[Magyar](README.hu-HU.md) · **Malti** · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm hija applikazzjoni ta’ eżempju għall-Windows li turi l-kaxxa tad-djalogu
`FortSoft.Tools.MessageForm`. Is-soluzzjoni fiha erba’ miri x86: .NET Framework 2.0, .NET Framework 3.5 Client
Profile, .NET Framework 4.0 Client Profile u .NET Framework 4.8. `MessageForm.Net48` huwa l-proġett predefinit
u jżomm il-fajls tas-sors kondiviżi. Il-miri l-oħra jirreferu għall-istess fajls permezz ta’ MSBuild; ma
jintużawx links tas-sistema tal-fajls.

Iftaħ `MessageForm.sln` f’Visual Studio 2026. Ibni bl-issettjar `Configuration=Release` u `Platform=x86`.
Il-proġetti jużaw C# 7.3 u l-format klassiku ta’ MSBuild. Installa l-assemblaġġi ta’ referenza ta’ .NET
Framework meħtieġa; NuGet jipprovdi l-pakkett tal-assemblaġġi ta’ referenza għall-mira .NET Framework 4.0.
Il-ħruġ ta’ kull proġett jinsab f’`bin/Release`. Ir-riżorsi jiġu pproċessati permezz ta’ cache lokali
tal-bini, għalhekk is-soluzzjoni tista’ tinbena wkoll minn qsim tan-network.

L-applikazzjoni titqassam bħala fajl wieħed `MessageForm.exe`. It-traduzzjonijiet, l-ikoni u l-librerija WebP
x86 huma inkorporati fil-fajl eżegwibbli. Mhumiex meħtieġa folders tal-lingwi jew DLL satelliti tar-riżorsi.
WebP tiġi estratta biss meta tintuża għall-ewwel darba, f’cache taħt
`%LOCALAPPDATA%/FortSoft/MessageForm/Native`. L-erba’ miri jerġgħu jużaw l-istess librerija nattiva meta
l-kontenut tagħha jkun identiku.

`Resources/Resources.dll` huwa input għall-bini, mhux dipendenza waqt it-tħaddim. L-iskript ta’ preparazzjoni
jaqra l-għaxar ikoni kollha, bid-daqsijiet kollha tal-immaġnijiet, u jinkorporahom fil-fajl eżegwibbli.
L-indiċijiet li jibdew minn żero huma 0–6 għall-ikoni personalizzati tal-messaġġi, 7 għal Warning, 8 għal Find
u 9 għall-ikona tal-applikazzjoni. OK Blue jiġi wara OK fil-lista tal-ikoni; il-valur numeriku eżistenti 18
jinżamm għall-argumenti tal-linja tal-kmand u għas-settings issejvjati.

L-applikazzjoni tappoġġja 36 lingwa, inklużi l-Ingliż Amerikan, Brittaniku u Awstraljan. Il-lingwa
tal-interfaċċa tal-Windows tiddetermina l-għażla inizjali. Agħżel lingwa oħra minn Għażliet > Lingwa;
l-interfaċċa tinbidel minnufih u l-għażla tiġi ssejvjata. Fit-tħaddim sussegwenti, l-għażla ssejvjata tieħu
preċedenza. Ma hemmx għażla separata għal-lingwa tas-sistema.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` u `UpdateCheckForm` jaqsmu implimentazzjoni waħda fl-ispazju
tal-ismijiet `FortSoft.Tools`. Kull formola fiha s-36 traduzzjoni kollha fil-fajl `.resx` newtrali tagħha
stess. `ComponentResourceManager` japplika ċwievet tar-riżorsi bi prefiss tal-lingwa; dawn iċ-ċwievet jistgħu
jiddeskrivu wkoll proprjetajiet tat-tqassim. Il-komponenti ma jiddependux fuq kostanti, metodi jew riżorsi
speċifiċi għall-applikazzjoni.

`Language` jaġġorna komponent eżistenti. `DefaultLanguage` jagħżel il-lingwa għal istanzi ġodda u għandu
l-valur predefinit `en-US`. `GetSupportedLanguages` jirritorna l-kodiċijiet tal-lingwi, u `GetLanguageName`
jirritorna l-ismijiet tagħhom fil-lingwi rispettivi. Tibdil tal-lingwa ta’ komponent ma jbiddilx is-settings
tal-Windows jew il-kultura tal-interfaċċa tat-thread li jsejjaħlu. Għalhekk l-istess komponenti jistgħu
jintużaw f’applikazzjonijiet li jżommu interfaċċa bl-Ingliż.

`MessageForm.IconProvider` jippermetti lill-applikazzjoni ospitanti tipprovdi ikoni mir-riżorsi inkorporati
tagħha. Il-komponent jikkonverti l-ikoni rritornati f’bitmaps li jamministra hu, u mbagħad jirrilaxxa l-ikoni.
`IconLibraryPath` jibqa’ disponibbli għal applikazzjoni li tipprovdi espliċitament librerija nattiva
tal-ikoni. MessageForm innifsu jista’ jiġi kkompilat mill-fajls `.cs`, `.Designer.cs` u `.resx` tiegħu
mingħajr klassijiet awżiljarji speċifiċi għall-applikazzjoni.

Il-grupp Menu tal-kuntest tal-eżempju jagħżel Menu nattiv, `ContextMenu` jew `ContextMenuStrip` għad-djalogi
tal-messaġġi, il-previżjonijiet, l-esportazzjonijiet u l-kodiċi ġġenerat. L-għażla tiġi ssejvjata u tkun
diżattivata meta jintgħażel Uri `MessageBox`. MessageForm juri l-messaġġ f’`Label`, li m’għandux menu
tal-kuntest inkorporat. `AboutForm` u `HelpForm` jaċċettaw ukoll `useCustomMenu: false` biex iżommu l-menu
nattiv tal-editjar; il-valur predefinit juża `ContextMenuStrip`.

Il-mira .NET Framework 4.8 tinkludi s-sistema kondiviża tal-istampar tat-test. Il-miri preċedenti ma jinkludux
din is-sistema. It-tfittxija b’espressjonijiet regolari hija disponibbli fil-miri kollha; il-limitu ta’ ħin
inkorporat huwa attiv biss fil-mira 4.8. Fil-preferenzi tal-istampar, il-marġini tal-istampatur jużaw iż-żona
li tista’ tiġi stampata, filwaqt li l-marġini tal-paġna jużaw il-marġini kkonfigurati. Ħaddem `MessageForm.exe
/h` jew `MessageForm.exe /?` għall-għajnuna tal-linja tal-kmand.
