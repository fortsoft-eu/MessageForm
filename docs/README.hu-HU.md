# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · [Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · **Magyar** ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

A MessageForm egy Windows-mintaalkalmazás a `FortSoft.Tools.MessageForm` párbeszédablak bemutatására. A
megoldás négy x86-célverziót tartalmaz: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework
4.0 Client Profile és .NET Framework 4.8. Az alapértelmezett projekt a `MessageForm.Net48`, amely a közös
forrásfájlokat tárolja. A többi célverzió MSBuild-hivatkozásokkal használja ugyanazokat a fájlokat;
fájlrendszerbeli hivatkozások nincsenek.

Nyissa meg a `MessageForm.sln` fájlt a Visual Studio 2026 alkalmazásban. A fordításhoz használja a
`Configuration=Release` és `Platform=x86` beállítást. A projektek C# 7.3-at és a klasszikus MSBuild-formátumot
használják. Telepítse a szükséges .NET Framework-referenciaszerelvényeket; a .NET Framework 4.0 célverzió
referenciacsomagját a NuGet biztosítja. Az egyes projektek kimenete a `bin/Release` mappában található. Az
erőforrások feldolgozása helyi fordítási gyorsítótáron keresztül történik, ezért a megoldás hálózati
megosztásról is fordítható.

Az alkalmazás egyetlen `MessageForm.exe` fájlként terjeszthető. A fordítások, az ikonok és az x86-os
WebP-könyvtár a futtatható fájlba vannak ágyazva. Nincs szükség nyelvi mappákra vagy külön erőforrás-DLL-ekre.
A WebP csak az első használatkor csomagolódik ki a `%LOCALAPPDATA%/FortSoft/MessageForm/Native` alatti
gyorsítótárba. Mind a négy célverzió ugyanazt a natív könyvtárat használja újra, ha annak tartalma azonos.

A `Resources/Resources.dll` fordítási bemenet, nem futásidejű függőség. Az előkészítő szkript mind a tíz ikont
beolvassa az összes képmérettel együtt, és beágyazza őket a futtatható fájlba. A nullától induló indexek: 0–6
az egyéni üzenetikonokhoz, 7 a Warning, 8 a Find és 9 az alkalmazás ikonjához. Az ikonlistában az OK Blue az
OK után következik; a meglévő 18-as számérték megmarad a parancssori argumentumokhoz és a mentett
beállításokhoz.

Az alkalmazás 36 nyelvet támogat, köztük az amerikai, brit és ausztrál angolt. A kezdeti választást a Windows
felületének nyelve határozza meg. Válasszon másik nyelvet a Beállítások > Nyelv menüben; a felület azonnal
átvált, és a választás mentésre kerül. A későbbi indításokkor a mentett választás élvez elsőbbséget. Nincs
külön rendszernyelvi lehetőség.

A MessageForm, `AboutForm`, `HelpForm`, `FindForm` és `UpdateCheckForm` közös megvalósítást használ a
`FortSoft.Tools` névtérben. Minden űrlap a saját, kultúrafüggetlen `.resx` fájljában tartalmazza mind a 36
fordítást. A `ComponentResourceManager` nyelvi előtaggal ellátott erőforráskulcsokat alkalmaz; ezek a kulcsok
elrendezési tulajdonságokat is leírhatnak. A komponensek nem függnek alkalmazásspecifikus konstansoktól,
metódusoktól vagy erőforrásoktól.

A `Language` egy már létező komponenst frissít. A `DefaultLanguage` az új példányok nyelvét választja ki,
alapértelmezett értéke `en-US`. A `GetSupportedLanguages` a nyelvkódokat, a `GetLanguageName` pedig a nyelvek
saját nyelvű megjelenítési neveit adja vissza. A komponens nyelvének módosítása nem változtatja meg a Windows
beállításait vagy a hívó szál felületi kultúráját. Így ugyanazok a komponensek angol felületet megtartó
alkalmazásokban is használhatók.

A `MessageForm.IconProvider` lehetővé teszi, hogy a gazdaalkalmazás beágyazott erőforrásaiból biztosítson
ikonokat. A komponens a visszaadott ikonokat saját kezelésű bitképekké alakítja, majd felszabadítja az
ikonokat. Az `IconLibraryPath` továbbra is rendelkezésre áll, ha a gazda kifejezetten natív ikonkönyvtárat ad
meg. A MessageForm az alkalmazásspecifikus segédosztályok nélkül is lefordítható a `.cs`, `.Designer.cs` és
`.resx` fájljaiból.

A példa Helyi menü csoportja Natív menü, `ContextMenu` vagy `ContextMenuStrip` használatát választja az
üzenetablakokhoz, előnézetekhez, exportáláshoz és a generált kódhoz. A választás mentésre kerül, és a
`MessageBox` megjelenítése bejelölésekor nem módosítható. A MessageForm egy `Label` vezérlőben jeleníti meg az
üzenetet, amelynek nincs beépített helyi menüje. Az `AboutForm` és `HelpForm` a `useCustomMenu: false`
beállítást is elfogadja a natív szerkesztési menü megtartásához; az alapértelmezés `ContextMenuStrip`.

A .NET Framework 4.8 célverzió tartalmazza a közös szövegnyomtatási rendszert. A korábbi célverziók ezt nem
tartalmazzák. A reguláris kifejezésekkel végzett keresés minden célverzióban elérhető; a beépített időkorlát
csak a 4.8-as célverzióban aktív. A nyomtatási beállításokban a nyomtató margói annak nyomtatható területét,
az oldal margói pedig a beállított oldalmargókat használják. A parancssori súgóhoz futtassa a `MessageForm.exe
/h` vagy `MessageForm.exe /?` parancsot.
