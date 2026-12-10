# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · [Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) ·
[Magyar](README.hu-HU.md) · [Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) ·
[Română](README.ro-RO.md) · [Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) ·
[Hrvatski](README.hr-HR.md) · [Slovenščina](README.sl-SI.md) · **Crnogorski** ·
[Беларуская](README.be-BY.md) · [Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) ·
[Српски](README.sr-Cyrl-RS.md) · [Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm je primjer Windows aplikacije za dijaloški prozor `FortSoft.Tools.MessageForm`. Rješenje sadrži
četiri x86 cilja: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0 Client Profile i
.NET Framework 4.8. `MessageForm.Net48` je podrazumijevani projekat i sadrži zajedničke izvorne datoteke.
Ostali ciljevi koriste iste datoteke preko MSBuild referenci; ne koriste se veze sistema datoteka.

Otvorite `MessageForm.sln` u programu Visual Studio 2026. Izgradite s podešavanjima `Configuration=Release` i
`Platform=x86`. Projekti koriste C# 7.3 i klasični MSBuild format. Instalirajte potrebne referentne sklopove
za .NET Framework; NuGet obezbjeđuje paket referentnih sklopova za cilj .NET Framework 4.0. Izlaz svakog
projekta nalazi se u `bin/Release`. Resursi se obrađuju preko lokalne keš memorije izgradnje, pa se rješenje
može izgraditi i s mrežnog dijeljenja.

Aplikacija se distribuira kao jedna datoteka `MessageForm.exe`. Prevodi, ikone i x86 WebP biblioteka ugrađeni
su u izvršnu datoteku. Nijesu potrebne jezičke fascikle ni satelitske DLL biblioteke resursa. WebP se
raspakuje tek pri prvoj upotrebi, u keš pod `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Sva četiri cilja
ponovo koriste istu nativnu biblioteku kada je njen sadržaj jednak.

`Resources/Resources.dll` je ulaz izgradnje, a ne zavisnost pri izvršavanju. Pripremna skripta čita svih deset
ikona, uključujući sve veličine slika, i ugrađuje ih u izvršnu datoteku. Indeksi od nule su 0–6 za prilagođene
ikone poruka, 7 za Warning, 8 za Find i 9 za ikonu aplikacije. OK Blue slijedi iza OK u spisku ikona;
postojeća brojčana vrijednost 18 zadržana je za argumente komandne linije i sačuvana podešavanja.

Aplikacija podržava 36 jezika, uključujući američki, britanski i australijski engleski. Jezik Windows
interfejsa određuje početni izbor. Drugi jezik odaberite u Opcije > Jezik; interfejs se odmah mijenja, a izbor
se čuva. Pri sljedećim pokretanjima sačuvani izbor ima prednost. Ne postoji posebna opcija za jezik sistema.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` i `UpdateCheckForm` dijele jednu implementaciju u prostoru
imena `FortSoft.Tools`. Svaki obrazac sadrži svih 36 prevoda u vlastitoj jezički neutralnoj `.resx` datoteci.
`ComponentResourceManager` primjenjuje ključeve resursa s jezičkim prefiksom; ti ključevi mogu opisivati i
svojstva rasporeda. Komponente ne zavise od konstanti, metoda ili resursa specifičnih za aplikaciju.

`Language` ažurira postojeću komponentu. `DefaultLanguage` određuje jezik novih instanci, a podrazumijevana
vrijednost je `en-US`. `GetSupportedLanguages` vraća kodove jezika, a `GetLanguageName` njihove nazive na
odgovarajućim jezicima. Promjena jezika komponente ne mijenja Windows podešavanja ni kulturu interfejsa
pozivajuće niti. Iste komponente zato se mogu koristiti u aplikacijama koje zadržavaju interfejs na engleskom.

`MessageForm.IconProvider` omogućava aplikaciji domaćinu da daje ikone iz svojih ugrađenih resursa. Komponenta
pretvara vraćene ikone u bitmap slike kojima sama upravlja, a zatim oslobađa ikone. `IconLibraryPath` ostaje
dostupan aplikaciji koja izričito daje nativnu biblioteku ikona. MessageForm se može kompajlirati iz njegovih
datoteka `.cs`, `.Designer.cs` i `.resx` bez pomoćnih klasa specifičnih za aplikaciju.

Grupa Kontekstni meni u primjeru bira Izvorni meni, `ContextMenu` ili `ContextMenuStrip` za dijaloške prozore
poruka, preglede, izvoze i generisani kôd. Izbor se čuva i onemogućen je kada je odabrano Prikaži
`MessageBox`. MessageForm prikazuje poruku u kontroli `Label`, koja nema ugrađen kontekstni meni. `AboutForm`
i `HelpForm` prihvataju i `useCustomMenu: false` radi zadržavanja izvornog menija za uređivanje;
podrazumijevano koriste `ContextMenuStrip`.

Cilj .NET Framework 4.8 uključuje zajednički sistem za štampanje teksta. Raniji ciljevi ne uključuju taj
sistem. Pretraga regularnim izrazima dostupna je u svim ciljevima; ugrađeno vremensko ograničenje uključeno je
samo u cilju 4.8. U podešavanjima štampanja margine štampača koriste njegovu površinu za štampanje, dok
margine stranice koriste podešene margine stranice. Pokrenite `MessageForm.exe /h` ili `MessageForm.exe /?` za
pomoć komandne linije.
