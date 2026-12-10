# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · [Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) ·
[Magyar](README.hu-HU.md) · [Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) ·
[Română](README.ro-RO.md) · [Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · **Hrvatski** ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm je primjer Windows aplikacije za dijaloški okvir `FortSoft.Tools.MessageForm`. Rješenje sadrži
četiri x86 cilja: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0 Client Profile i
.NET Framework 4.8. `MessageForm.Net48` zadani je projekt i sadrži zajedničke izvorne datoteke. Ostali ciljevi
pozivaju se na iste datoteke putem MSBuilda; ne koriste se poveznice datotečnog sustava.

Otvorite `MessageForm.sln` u programu Visual Studio 2026. Sastavite uz `Configuration=Release` i
`Platform=x86`. Projekti koriste C# 7.3 i klasični MSBuild format. Instalirajte potrebne referentne sklopove
za .NET Framework; NuGet osigurava paket referentnih sklopova za cilj .NET Framework 4.0. Izlaz svakog
projekta nalazi se u `bin/Release`. Resursi se obrađuju kroz lokalnu predmemoriju sastavljanja, pa je rješenje
moguće sastaviti i s mrežnog zajedničkog mjesta.

Aplikacija se distribuira kao jedna datoteka `MessageForm.exe`. Prijevodi, ikone i biblioteka WebP x86
ugrađeni su u izvršnu datoteku. Nisu potrebne jezične mape ni satelitske DLL biblioteke resursa. WebP se
raspakira tek pri prvoj upotrebi, u predmemoriju pod `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Sva četiri
cilja ponovno koriste istu nativnu biblioteku kada je njezin sadržaj jednak.

`Resources/Resources.dll` ulaz je sastavljanja, a ne ovisnost pri izvođenju. Pripremna skripta čita svih deset
ikona, uključujući sve veličine slika, i ugrađuje ih u izvršnu datoteku. Indeksi od nule su 0–6 za prilagođene
ikone poruka, 7 za Warning, 8 za Find i 9 za ikonu aplikacije. OK Blue slijedi nakon OK u popisu ikona;
postojeća brojčana vrijednost 18 zadržava se za argumente naredbenog retka i spremljene postavke.

Aplikacija podržava 36 jezika, uključujući američki, britanski i australski engleski. Jezik sučelja sustava
Windows određuje početni izbor. Drugi jezik odaberite u Mogućnosti > Jezik; sučelje se odmah mijenja, a izbor
se sprema. Pri sljedećim pokretanjima spremljeni izbor ima prednost. Nema zasebne mogućnosti za jezik sustava.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` i `UpdateCheckForm` dijele jednu implementaciju u prostoru
naziva `FortSoft.Tools`. Svaki obrazac sadrži svih 36 prijevoda u vlastitoj jezično neutralnoj datoteci
`.resx`. `ComponentResourceManager` primjenjuje ključeve resursa s jezičnim prefiksom; ti ključevi mogu
opisivati i svojstva rasporeda. Komponente ne ovise o konstantama, metodama ni resursima specifičnima za
aplikaciju.

`Language` ažurira postojeću komponentu. `DefaultLanguage` određuje jezik novih instanci, a zadana je
vrijednost `en-US`. `GetSupportedLanguages` vraća jezične kodove, a `GetLanguageName` njihove nazive na
odgovarajućim jezicima. Promjena jezika komponente ne mijenja postavke sustava Windows ni kulturu sučelja
pozivajuće dretve. Iste se komponente zato mogu koristiti u aplikacijama koje zadržavaju englesko sučelje.

`MessageForm.IconProvider` omogućuje glavnoj aplikaciji da daje ikone iz svojih ugrađenih resursa. Komponenta
pretvara vraćene ikone u bitmape kojima sama upravlja i zatim oslobađa ikone. `IconLibraryPath` ostaje
dostupan aplikaciji koja izričito daje nativnu biblioteku ikona. MessageForm se može prevesti iz datoteka
`.cs`, `.Designer.cs` i `.resx` bez pomoćnih klasa specifičnih za aplikaciju.

Grupa Kontekstni izbornik u primjeru odabire Izvorni izbornik, `ContextMenu` ili `ContextMenuStrip` za
dijaloge poruka, pretpreglede, izvoze i generirani kôd. Izbor se sprema i onemogućen je kada je odabrano
Prikaži `MessageBox`. MessageForm prikazuje poruku u kontroli `Label`, koja nema ugrađen kontekstni izbornik.
`AboutForm` i `HelpForm` prihvaćaju i `useCustomMenu: false` radi zadržavanja izvornog izbornika za
uređivanje; zadana postavka koristi `ContextMenuStrip`.

Cilj .NET Framework 4.8 uključuje zajednički sustav za ispis teksta. Raniji ciljevi ne uključuju taj sustav.
Pretraživanje regularnim izrazima dostupno je u svim ciljevima; ugrađeno vremensko ograničenje uključeno je
samo u cilju 4.8. U postavkama ispisa margine pisača koriste njegovo ispisivo područje, dok margine stranice
koriste postavljene margine stranice. Pokrenite `MessageForm.exe /h` ili `MessageForm.exe /?` za pomoć
naredbenog retka.
