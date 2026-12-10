# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · **Gaeilge** ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

Is feidhmchlár samplach Windows é MessageForm don dialóg `FortSoft.Tools.MessageForm`. Tá ceithre sprioc x86
sa réiteach: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0 Client Profile agus
.NET Framework 4.8. Is é `MessageForm.Net48` an tionscadal réamhshocraithe agus tá na comhaid fhoinseacha
chomhroinnte ann. Déanann na spriocanna eile tagairt do na comhaid chéanna trí MSBuild; ní úsáidtear naisc sa
chóras comhad.

Oscail `MessageForm.sln` in Visual Studio 2026. Tóg leis na socruithe `Configuration=Release` agus
`Platform=x86`. Úsáideann na tionscadail C# 7.3 agus an fhormáid chlasaiceach MSBuild. Suiteáil na tionóil
tagartha .NET Framework atá ag teastáil; cuireann NuGet an pacáiste tionól tagartha ar fáil don sprioc .NET
Framework 4.0. Tá aschur gach tionscadail in `bin/Release`. Próiseáiltear acmhainní trí thaisce tógála
áitiúil, mar sin is féidir an réiteach a thógáil ó chomhroinnt líonra freisin.

Dáiltear an feidhmchlár mar chomhad aonair `MessageForm.exe`. Tá na haistriúcháin, na deilbhíní agus an
leabharlann WebP x86 leabaithe sa chomhad inrite. Ní theastaíonn fillteáin teanga ná DLLanna satailíte
acmhainní. Ní bhaintear WebP amach go dtí go dteastaíonn sí den chéad uair, i dtaisce faoi
`%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Athúsáideann na ceithre sprioc an leabharlann dhúchasach chéanna
nuair atá an t-ábhar céanna iontu.

Is ionchur don tógáil é `Resources/Resources.dll`, ní spleáchas le linn rite. Léann an script ullmhúcháin na
deich ndeilbhín, agus gach méid íomhá san áireamh, agus leabaíonn sí sa chomhad inrite iad. Tosaíonn na
hinnéacsanna ag náid: 0–6 do dheilbhíní saincheaptha teachtaireachtaí, 7 do Warning, 8 do Find agus 9 do
dheilbhín an fheidhmchláir. Tagann OK Blue i ndiaidh OK sa liosta deilbhíní; coinnítear an luach uimhriúil
reatha 18 d’argóintí na líne ordaithe agus do shocruithe sábháilte.

Tacaíonn an feidhmchlár le 36 teanga, lena n-áirítear Béarla Mheiriceá, na Breataine agus na hAstráile.
Roghnaítear an teanga tosaigh de réir theanga chomhéadan Windows. Roghnaigh teanga eile faoi Roghanna >
Teanga; athraíonn an comhéadan láithreach agus sábháiltear an rogha. Ar thosaithe ina dhiaidh sin, tugtar tús
áite don rogha shábháilte. Níl rogha ar leith ann do theanga an chórais.

Tá cur i bhfeidhm comhroinnte ag MessageForm, `AboutForm`, `HelpForm`, `FindForm` agus `UpdateCheckForm` san
ainmspás `FortSoft.Tools`. Tá na 36 aistriúchán go léir i gcomhad `.resx` atá neodrach ó thaobh cultúir de i
ngach foirm. Cuireann `ComponentResourceManager` eochracha acmhainní le réimír teanga i bhfeidhm; is féidir
leis na heochracha airíonna leagain amach a shainiú freisin. Ní bhraitheann na comhpháirteanna ar thairisigh,
modhanna ná acmhainní a bhaineann go sonrach leis an bhfeidhmchlár.

Nuashonraíonn `Language` comhpháirt atá ann cheana. Roghnaíonn `DefaultLanguage` teanga na n-ásc nua agus is é
`en-US` an réamhshocrú. Tugann `GetSupportedLanguages` na cóid teanga ar ais, agus tugann `GetLanguageName`
ainmneacha na dteangacha ina dteangacha féin ar ais. Ní athraíonn athrú teanga comhpháirte socruithe Windows
ná cultúr comhéadain an tsnáithe a dhéanann an glao. Mar sin is féidir na comhpháirteanna céanna a úsáid i
bhfeidhmchláir a choinníonn comhéadan Béarla.

Ligeann `MessageForm.IconProvider` don fheidhmchlár óstach deilbhíní a sholáthar óna acmhainní leabaithe.
Tiontaíonn an chomhpháirt na deilbhíní a fhaightear ina mapaí giotán faoina húinéireacht féin agus scaoileann
sí na deilbhíní ansin. Tá `IconLibraryPath` fós ar fáil d’óstach a sholáthraíonn leabharlann dhúchasach
deilbhíní go sainráite. Is féidir MessageForm a thiomsú óna chomhaid `.cs`, `.Designer.cs` agus `.resx` gan
ranganna cúnta atá sonrach d’fheidhmchlár.

Roghnaíonn grúpa Roghchlár comhthéacs an tsampla roghchlár dúchasach, `ContextMenu` nó `ContextMenuStrip` do
dhialóga teachtaireachta, réamhamhairc, easpórtálacha agus cód ginte. Sábháiltear an rogha agus díchumasaítear
í nuair atá Taispeáin `MessageBox` roghnaithe. Taispeánann MessageForm an teachtaireacht i `Label`, nach
bhfuil roghchlár comhthéacs ionsuite aige. Glacann `AboutForm` agus `HelpForm` le `useCustomMenu: false`
freisin chun an roghchlár eagarthóireachta dúchasach a choinneáil; úsáideann an réamhshocrú
`ContextMenuStrip`.

Cuimsíonn an sprioc .NET Framework 4.8 an córas comhroinnte priontála téacs. Níl an córas sin sna spriocanna
níos sine. Tá cuardach le sloinn rialta ar fáil i ngach sprioc; ní chumasaítear an teorainn ama ionsuite ach
sa sprioc 4.8. Sna sainroghanna priontála, úsáideann corrlaigh an phrintéara a limistéar inphriontáilte, agus
úsáideann corrlaigh an leathanaigh na corrlaigh atá cumraithe. Rith `MessageForm.exe /h` nó `MessageForm.exe
/?` le cabhair na líne ordaithe a fheiceáil.
