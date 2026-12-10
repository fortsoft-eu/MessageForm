# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · **Lietuvių** · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm yra pavyzdinė Windows programa, demonstruojanti dialogo langą `FortSoft.Tools.MessageForm`.
Sprendinyje yra keturi x86 variantai: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework
4.0 Client Profile ir .NET Framework 4.8. `MessageForm.Net48` yra numatytasis projektas, kuriame saugomi
bendri pirminiai failai. Kiti variantai per MSBuild nurodo tuos pačius failus; failų sistemos nuorodos
nenaudojamos.

Atverkite `MessageForm.sln` programoje Visual Studio 2026. Kompiliuokite su `Configuration=Release` ir
`Platform=x86`. Projektuose naudojama C# 7.3 ir klasikinis MSBuild formatas. Įdiekite reikiamus .NET Framework
nuorodų rinkinius; .NET Framework 4.0 varianto nuorodų rinkinių paketą pateikia NuGet. Kiekvieno projekto
rezultatas yra aplanke `bin/Release`. Ištekliai apdorojami naudojant vietinį kompiliavimo podėlį, todėl
sprendinį galima kompiliuoti ir iš bendrinamo tinklo aplanko.

Programa platinama kaip vienas `MessageForm.exe` failas. Vertimai, piktogramos ir x86 WebP biblioteka įterpti
į vykdomąjį failą. Kalbų aplankų ar papildomų kalbinių išteklių DLL failų nereikia. WebP išskleidžiama tik
pirmą kartą prireikus į podėlį po `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Visi keturi variantai
pakartotinai naudoja tą pačią savąją biblioteką, jei jos turinys sutampa.

`Resources/Resources.dll` yra kompiliavimo įvesties failas, o ne vykdymo priklausomybė. Parengimo scenarijus
perskaito visas dešimt piktogramų, įskaitant visus vaizdų dydžius, ir įterpia jas į vykdomąjį failą. Nuo nulio
skaičiuojami indeksai yra 0–6 tinkintoms pranešimų piktogramoms, 7 piktogramai Warning, 8 piktogramai Find ir
9 programos piktogramai. Piktogramų sąraše OK Blue eina po OK; esama skaitinė reikšmė 18 išsaugoma komandų
eilutės argumentams ir įrašytoms nuostatoms.

Programa palaiko 36 kalbas, įskaitant JAV, Jungtinės Karalystės ir Australijos anglų kalbą. Pradinis
pasirinkimas nustatomas pagal Windows sąsajos kalbą. Pasirinkite kitą kalbą meniu Parinktys > Kalba; sąsaja
pasikeičia iš karto, o pasirinkimas išsaugomas. Vėliau paleidžiant pirmenybė teikiama išsaugotam pasirinkimui.
Atskiros sistemos kalbos parinkties nėra.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` ir `UpdateCheckForm` naudoja vieną bendrą realizaciją vardų
srityje `FortSoft.Tools`. Kiekviena forma turi visus 36 vertimus savo kalbai neutraliame `.resx` faile.
`ComponentResourceManager` taiko išteklių raktus su kalbos priešdėliu; šie raktai taip pat gali aprašyti
išdėstymo savybes. Komponentai nepriklauso nuo konkrečios programos konstantų, metodų ar išteklių.

`Language` atnaujina esamą komponentą. `DefaultLanguage` parenka naujų egzempliorių kalbą; numatytoji reikšmė
yra `en-US`. `GetSupportedLanguages` grąžina kalbų kodus, o `GetLanguageName` — jų pavadinimus atitinkamomis
kalbomis. Komponento kalbos keitimas nekeičia Windows nuostatų ar kviečiančios gijos sąsajos kultūros. Todėl
tuos pačius komponentus galima naudoti programose, kurios išlaiko anglišką sąsają.

`MessageForm.IconProvider` leidžia pagrindinei programai pateikti piktogramas iš įterptųjų išteklių.
Komponentas gautas piktogramas paverčia savo valdomais taškiniais vaizdais ir tada piktogramas atlaisvina.
`IconLibraryPath` lieka prieinamas programai, kuri aiškiai pateikia savąją piktogramų biblioteką. MessageForm
galima sukompiliuoti iš jo `.cs`, `.Designer.cs` ir `.resx` failų be konkrečios programos pagalbinių klasių.

Pavyzdžio grupėje Kontekstinis meniu parenkamas sisteminis meniu, `ContextMenu` arba `ContextMenuStrip`
pranešimų dialogams, peržiūroms, eksportavimui ir generuojamam kodui. Pasirinkimas įrašomas ir išjungiamas,
kai pažymėta Rodyti `MessageBox`. MessageForm rodo pranešimą `Label` valdiklyje, kuriame nėra įtaisyto
kontekstinio meniu. `AboutForm` ir `HelpForm` taip pat priima `useCustomMenu: false`, kad išlaikytų savąjį
redagavimo meniu; pagal numatytąją nuostatą naudojamas `ContextMenuStrip`.

.NET Framework 4.8 variantas turi bendrą teksto spausdinimo sistemą. Ankstesniuose variantuose jos nėra.
Paieška naudojant reguliariąsias išraiškas veikia visuose variantuose; įtaisyta paieškos trukmės riba įjungta
tik 4.8 variante. Spausdinimo nuostatose spausdintuvo paraštės naudoja jo spausdinamą sritį, o puslapio
paraštės — nustatytas puslapio paraštes. Komandų eilutės žinyną atversite paleidę `MessageForm.exe /h` arba
`MessageForm.exe /?`.
