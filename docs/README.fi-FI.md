# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) · **Suomi** ·
[Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) · [Svenska](README.sv-SE.md) ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm on Windows-esimerkkisovellus, joka esittelee `FortSoft.Tools.MessageForm`-valintaikkunan.
Ratkaisussa on neljä x86-kohdetta: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0
Client Profile ja .NET Framework 4.8. `MessageForm.Net48` on oletusprojekti ja sisältää yhteiset
lähdetiedostot. Muut kohteet viittaavat samoihin tiedostoihin MSBuildin kautta; tiedostojärjestelmän linkkejä
ei käytetä.

Avaa `MessageForm.sln` Visual Studio 2026:ssa. Koosta asetuksilla `Configuration=Release` ja `Platform=x86`.
Projektit käyttävät C# 7.3:a ja perinteistä MSBuild-muotoa. Asenna tarvittavat .NET Framework
-viitekokoonpanot; NuGet toimittaa .NET Framework 4.0 -kohteen viitekokoonpanopaketin. Kunkin projektin tulos
on kansiossa `bin/Release`. Resurssit käsitellään paikallisen koostevälimuistin kautta, joten ratkaisun voi
koostaa myös verkkojaosta.

Sovellus jaetaan yhtenä `MessageForm.exe`-tiedostona. Käännökset, kuvakkeet ja x86-WebP-kirjasto on upotettu
suoritettavaan tiedostoon. Kielikansioita tai resurssien satelliitti-DLL-tiedostoja ei tarvita. WebP puretaan
vasta ensimmäisellä käyttökerralla välimuistiin polun `%LOCALAPPDATA%/FortSoft/MessageForm/Native` alle.
Kaikki neljä kohdetta käyttävät samaa natiivikirjastoa, jos sen sisältö on sama.

`Resources/Resources.dll` on koostamisen lähtötiedosto, ei ajonaikainen riippuvuus. Valmisteluskripti lukee
kaikki kymmenen kuvaketta kaikkine kuvakokoineen ja upottaa ne suoritettavaan tiedostoon. Nollasta alkavat
indeksit ovat 0–6 mukautetuille viestikuvakkeille, 7 kuvakkeelle Warning, 8 kuvakkeelle Find ja 9 sovelluksen
kuvakkeelle. OK Blue seuraa kuvakeluettelossa OK-kuvaketta; aiempi numeroarvo 18 säilyy
komentoriviargumenteissa ja tallennetuissa asetuksissa.

Sovellus tukee 36:ta kieltä, mukaan lukien amerikan-, britti- ja australianenglanti. Windowsin käyttöliittymän
kieli määrää alkuvalinnan. Valitse toinen kieli valikosta Asetukset > Kieli; käyttöliittymä vaihtuu heti ja
valinta tallennetaan. Seuraavilla käynnistyskerroilla tallennettu valinta on etusijalla. Erillistä
järjestelmän kielen valintaa ei ole.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` ja `UpdateCheckForm` käyttävät samaa toteutusta
`FortSoft.Tools`-nimiavaruudessa. Jokainen lomake sisältää kaikki 36 käännöstä omassa kielineutraalissa
`.resx`-tiedostossaan. `ComponentResourceManager` käyttää kielietuliitteisiä resurssiavaimia; avaimet voivat
kuvata myös asettelun ominaisuuksia. Komponentit eivät riipu sovelluskohtaisista vakioista, menetelmistä tai
resursseista.

`Language` päivittää olemassa olevan komponentin. `DefaultLanguage` valitsee uusien ilmentymien kielen ja sen
oletusarvo on `en-US`. `GetSupportedLanguages` palauttaa kielikoodit ja `GetLanguageName` kielten omakieliset
nimet. Komponentin kielen vaihtaminen ei muuta Windowsin asetuksia eikä kutsuvan säikeen
käyttöliittymäkulttuuria. Samoja komponentteja voi siis käyttää sovelluksissa, joiden käyttöliittymä säilyy
englanninkielisenä.

`MessageForm.IconProvider` antaa isäntäsovelluksen toimittaa kuvakkeita upotetuista resursseistaan.
Komponentti muuntaa palautetut kuvakkeet omistamikseen bittikartoiksi ja vapauttaa sitten kuvakkeet.
`IconLibraryPath` on edelleen käytettävissä isännälle, joka toimittaa natiivin kuvakekirjaston erikseen.
MessageForm voidaan kääntää sen `.cs`-, `.Designer.cs`- ja `.resx`-tiedostoista ilman sovelluskohtaisia
apuluokkia.

Esimerkin Pikavalikko-ryhmä valitsee alkuperäisen valikon, `ContextMenu`- tai `ContextMenuStrip`-valikon
viestivalintaikkunoihin, esikatseluihin, vienteihin ja luotuun koodiin. Valinta tallennetaan, ja se poistetaan
käytöstä, kun Näytä `MessageBox` on valittu. MessageForm näyttää viestin `Label`-ohjausobjektissa, jossa ei
ole sisäistä pikavalikkoa. `AboutForm` ja `HelpForm` hyväksyvät myös asetuksen `useCustomMenu: false`, jolla
säilytetään natiivi muokkausvalikko; oletuksena on `ContextMenuStrip`.

.NET Framework 4.8 -kohde sisältää yhteisen tekstin tulostusjärjestelmän. Aiemmat kohteet eivät sisällä sitä.
Säännöllisiin lausekkeisiin perustuva haku on käytettävissä kaikissa kohteissa; sisäinen aikakatkaisu on
käytössä vain 4.8-kohteessa. Tulostusasetusten tulostinreunukset käyttävät tulostimen tulostusaluetta, kun
taas sivun reunukset käyttävät määritettyjä sivureunuksia. Komentorivin ohjeen saa komennolla `MessageForm.exe
/h` tai `MessageForm.exe /?`.
