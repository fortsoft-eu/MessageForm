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
[Hrvatski](README.hr-HR.md) · **Slovenščina** · [Crnogorski](README.cnr-Latn-ME.md) ·
[Беларуская](README.be-BY.md) · [Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) ·
[Српски](README.sr-Cyrl-RS.md) · [Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm je vzorčna aplikacija za Windows, ki prikazuje uporabo pogovornega okna
`FortSoft.Tools.MessageForm`. Rešitev vsebuje štiri cilje x86: .NET Framework 2.0, .NET Framework 3.5 Client
Profile, .NET Framework 4.0 Client Profile in .NET Framework 4.8. `MessageForm.Net48` je privzeti projekt in
vsebuje skupne izvorne datoteke. Drugi cilji se prek MSBuild sklicujejo na iste datoteke; povezave datotečnega
sistema se ne uporabljajo.

Odprite `MessageForm.sln` v Visual Studio 2026. Gradite z nastavitvama `Configuration=Release` in
`Platform=x86`. Projekti uporabljajo C# 7.3 in klasično obliko MSBuild. Namestite potrebne referenčne sklope
.NET Framework; NuGet zagotavlja paket referenčnih sklopov za cilj .NET Framework 4.0. Izhod vsakega projekta
je v `bin/Release`. Viri se obdelujejo prek lokalnega predpomnilnika gradnje, zato je mogoče rešitev zgraditi
tudi iz omrežne mape v skupni rabi.

Aplikacija se distribuira kot ena datoteka `MessageForm.exe`. Prevodi, ikone in knjižnica WebP x86 so vdelani
v izvršljivo datoteko. Jezikovne mape ali satelitske knjižnice DLL z viri niso potrebne. WebP se razširi šele
ob prvi uporabi v predpomnilnik pod `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Vsi štirje cilji ponovno
uporabljajo isto nativno knjižnico, če je njena vsebina enaka.

`Resources/Resources.dll` je vhod gradnje in ne odvisnost med izvajanjem. Pripravljalni skript prebere vseh
deset ikon z vsemi velikostmi slik in jih vdela v izvršljivo datoteko. Indeksi od nič so 0–6 za prilagojene
ikone sporočil, 7 za Warning, 8 za Find in 9 za ikono aplikacije. OK Blue sledi OK na seznamu ikon; obstoječa
številska vrednost 18 se ohrani za argumente ukazne vrstice in shranjene nastavitve.

Aplikacija podpira 36 jezikov, vključno z ameriško, britansko in avstralsko angleščino. Jezik uporabniškega
vmesnika Windows določi začetno izbiro. Drug jezik izberite v Možnosti > Jezik; vmesnik se takoj spremeni,
izbira pa se shrani. Ob naslednjih zagonih ima shranjena izbira prednost. Ločene možnosti za jezik sistema ni.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` in `UpdateCheckForm` uporabljajo skupno izvedbo v imenskem
prostoru `FortSoft.Tools`. Vsak obrazec vsebuje vseh 36 prevodov v lastni jezikovno nevtralni datoteki
`.resx`. `ComponentResourceManager` uporabi ključe virov z jezikovno predpono; ti ključi lahko opisujejo tudi
lastnosti postavitve. Komponente niso odvisne od konstant, metod ali virov posamezne aplikacije.

`Language` posodobi obstoječo komponento. `DefaultLanguage` določi jezik novih primerkov in ima privzeto
vrednost `en-US`. `GetSupportedLanguages` vrne jezikovne kode, `GetLanguageName` pa njihova imena v ustreznih
jezikih. Spreminjanje jezika komponente ne spremeni nastavitev Windows ali kulture vmesnika klicne niti. Iste
komponente je zato mogoče uporabljati v aplikacijah, ki ohranijo angleški vmesnik.

`MessageForm.IconProvider` omogoča gostiteljski aplikaciji, da zagotovi ikone iz vdelanih virov. Komponenta
vrnjene ikone pretvori v bitne slike, ki jih upravlja sama, in nato sprosti ikone. `IconLibraryPath` ostaja na
voljo gostitelju, ki izrecno zagotovi nativno knjižnico ikon. MessageForm je mogoče prevesti iz datotek `.cs`,
`.Designer.cs` in `.resx` brez pomožnih razredov posamezne aplikacije.

Skupina Kontekstni meni v primeru izbere izvirni meni, `ContextMenu` ali `ContextMenuStrip` za pogovorna okna
sporočil, predoglede, izvoze in ustvarjeno kodo. Izbira se shrani in je onemogočena, ko je izbrano Prikaži
`MessageBox`. MessageForm prikazuje sporočilo v kontrolniku `Label`, ki nima vgrajenega kontekstnega menija.
`AboutForm` in `HelpForm` sprejemata tudi `useCustomMenu: false` za ohranitev izvirnega menija za urejanje;
privzeta nastavitev uporablja `ContextMenuStrip`.

Cilj .NET Framework 4.8 vsebuje skupni sistem za tiskanje besedila. Prejšnji cilji ga ne vsebujejo. Iskanje z
regularnimi izrazi je na voljo v vseh ciljih; vgrajena časovna omejitev je omogočena samo v cilju 4.8. V
nastavitvah tiskanja robovi tiskalnika uporabljajo njegovo območje za tiskanje, robovi strani pa nastavljene
robove strani. Za pomoč ukazne vrstice zaženite `MessageForm.exe /h` ali `MessageForm.exe /?`.
