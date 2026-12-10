# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · **Eesti** · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm on Windowsi näidisrakendus, mis tutvustab dialoogi `FortSoft.Tools.MessageForm`. Lahendus sisaldab
nelja x86-sihtvarianti: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0 Client
Profile ja .NET Framework 4.8. `MessageForm.Net48` on vaikeprojekt ja sisaldab ühiseid lähtefaile. Teised
sihtvariandid viitavad samadele failidele MSBuildi kaudu; failisüsteemi linke ei kasutata.

Ava `MessageForm.sln` programmis Visual Studio 2026. Koosta sätetega `Configuration=Release` ja
`Platform=x86`. Projektid kasutavad C# 7.3 ja klassikalist MSBuildi vormingut. Paigalda vajalikud .NET
Frameworki viitekoostud; .NET Framework 4.0 sihtvariandi viitekoostude paketi pakub NuGet. Iga projekti
väljund asub kaustas `bin/Release`. Ressursse töödeldakse kohaliku koostamisvahemälu kaudu, mistõttu saab
lahenduse koostada ka võrgujagamisest.

Rakendust levitatakse ühe `MessageForm.exe` failina. Tõlked, ikoonid ja x86 WebP teek on täitmisfaili
manustatud. Keelekaustu ega satelliitressursside DLL-faile pole vaja. WebP pakitakse lahti alles esimesel
kasutamisel vahemällu asukohas `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Kõik neli sihtvarianti kasutavad
sama omakooditeeki, kui selle sisu on sama.

`Resources/Resources.dll` on koostamise sisend, mitte käitusaegne sõltuvus. Ettevalmistusskript loeb kõik
kümme ikooni koos kõigi pildisuurustega ja manustab need täitmisfaili. Nullist algavad indeksid on 0–6
kohandatud sõnumiikoonidele, 7 ikoonile Warning, 8 ikoonile Find ning 9 rakenduse ikoonile. OK Blue järgneb
näite ikooniloendis ikoonile OK; olemasolev arvväärtus 18 säilitatakse käsureaargumentide ja salvestatud
sätete jaoks.

Rakendus toetab 36 keelt, sealhulgas Ameerika, Briti ja Austraalia inglise keelt. Esialgne valik määratakse
Windowsi kasutajaliidese keele järgi. Vali teine keel menüüst Valikud > Keel; kasutajaliides muutub kohe ja
valik salvestatakse. Järgmistel käivitustel on salvestatud valik esikohal. Eraldi süsteemikeele valikut ei
ole.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` ja `UpdateCheckForm` jagavad ühist teostust nimeruumis
`FortSoft.Tools`. Iga vorm sisaldab kõiki 36 tõlget oma kultuurineutraalses `.resx`-failis.
`ComponentResourceManager` rakendab keeleprefiksiga ressursivõtmeid; need võtmed võivad kirjeldada ka
paigutuse omadusi. Komponendid ei sõltu rakendusepõhistest konstantidest, meetoditest ega ressurssidest.

`Language` uuendab olemasolevat komponenti. `DefaultLanguage` määrab uute eksemplaride keele ja selle
vaikeväärtus on `en-US`. `GetSupportedLanguages` tagastab keelekoodid ning `GetLanguageName` keelte omakeelsed
nimed. Komponendi keele muutmine ei muuda Windowsi sätteid ega kutsuva lõime kasutajaliidese kultuuri.
Seetõttu saab samu komponente kasutada ka rakendustes, mille kasutajaliides jääb ingliskeelseks.

`MessageForm.IconProvider` võimaldab hostrakendusel pakkuda ikoone oma manustatud ressurssidest. Komponent
teisendab tagastatud ikoonid enda hallatavateks rasterpiltideks ning vabastab seejärel ikoonid.
`IconLibraryPath` jääb saadavale hostile, mis pakub selgesõnaliselt omakoodiga ikooniteeki. MessageFormi saab
kompileerida selle `.cs`-, `.Designer.cs`- ja `.resx`-failidest ilma rakendusepõhiste abiklassideta.

Näite rühm Kontekstimenüü valib sõnumidialoogide, eelvaadete, eksportide ja loodud koodi jaoks süsteemse
menüü, `ContextMenu` või `ContextMenuStrip`. Valik salvestatakse ja on keelatud, kui valitud on Näita
MessageBoxi. MessageForm kuvab sõnumi `Label`-juhtelemendis, millel puudub sisseehitatud kontekstimenüü.
`AboutForm` ja `HelpForm` toetavad ka valikut `useCustomMenu: false`, et säilitada süsteemne
redigeerimismenüü; vaikimisi kasutavad need ContextMenuStripi.

.NET Framework 4.8 sihtvariant sisaldab ühist teksti printimise süsteemi. Varasemad sihtvariandid seda ei
sisalda. Regulaaravaldistega otsing on saadaval kõigis sihtvariantides; sisseehitatud otsingu ajalimiit on
lubatud ainult 4.8 sihtvariandis. Printimise eelistustes kasutavad printeri veerised selle prinditavat ala,
lehe veerised aga määratud leheveeriseid. Käsureaabi vaatamiseks käivita `MessageForm.exe /h` või
`MessageForm.exe /?`.
