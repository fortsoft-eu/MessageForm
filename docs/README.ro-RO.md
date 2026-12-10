# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · [Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) ·
[Magyar](README.hu-HU.md) · [Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · **Română** ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm este o aplicație demonstrativă pentru Windows care prezintă caseta de dialog
`FortSoft.Tools.MessageForm`. Soluția conține patru ținte x86: .NET Framework 2.0, .NET Framework 3.5 Client
Profile, .NET Framework 4.0 Client Profile și .NET Framework 4.8. `MessageForm.Net48` este proiectul implicit
și conține sursele comune. Celelalte ținte referă aceleași fișiere prin MSBuild; nu se folosesc legături ale
sistemului de fișiere.

Deschideți `MessageForm.sln` în Visual Studio 2026. Compilați cu `Configuration=Release` și `Platform=x86`.
Proiectele utilizează C# 7.3 și formatul clasic MSBuild. Instalați ansamblurile de referință .NET Framework
necesare; NuGet furnizează pachetul de ansambluri de referință pentru ținta .NET Framework 4.0. Rezultatul
fiecărui proiect se află în `bin/Release`. Resursele sunt procesate printr-o memorie cache locală de
compilare, astfel încât soluția poate fi compilată și de pe o partajare de rețea.

Aplicația este distribuită ca un singur fișier `MessageForm.exe`. Traducerile, pictogramele și biblioteca WebP
x86 sunt încorporate în executabil. Nu sunt necesare directoare de limbă sau DLL-uri satelit de resurse. WebP
este extrasă numai la prima utilizare, într-un cache sub `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Toate
cele patru ținte reutilizează aceeași bibliotecă nativă atunci când conținutul ei coincide.

`Resources/Resources.dll` este un fișier de intrare pentru compilare, nu o dependență la rulare. Scriptul de
pregătire citește toate cele zece pictograme, inclusiv toate dimensiunile imaginilor, și le încorporează în
executabil. Indicii care încep de la zero sunt 0–6 pentru pictogramele particularizate ale mesajelor, 7 pentru
Warning, 8 pentru Find și 9 pentru pictograma aplicației. OK Blue urmează după OK în lista de pictograme;
valoarea numerică existentă 18 este păstrată pentru argumentele liniei de comandă și setările salvate.

Aplicația acceptă 36 de limbi, inclusiv engleza americană, britanică și australiană. Limba interfeței Windows
determină alegerea inițială. Alegeți altă limbă din Opțiuni > Limbă; interfața se schimbă imediat, iar
alegerea este salvată. La pornirile următoare, alegerea salvată are prioritate. Nu există o opțiune separată
pentru limba sistemului.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` și `UpdateCheckForm` folosesc o implementare comună în
spațiul de nume `FortSoft.Tools`. Fiecare formular conține toate cele 36 de traduceri în propriul fișier
`.resx` neutru. `ComponentResourceManager` aplică chei de resurse cu prefix de limbă; aceste chei pot descrie
și proprietăți de aranjare. Componentele nu depind de constante, metode sau resurse specifice aplicației.

`Language` actualizează o componentă existentă. `DefaultLanguage` selectează limba instanțelor noi și are
valoarea implicită `en-US`. `GetSupportedLanguages` returnează codurile limbilor, iar `GetLanguageName` numele
acestora în limbile respective. Schimbarea limbii unei componente nu modifică setările Windows sau cultura
interfeței firului apelant. Prin urmare, aceleași componente pot fi folosite în aplicații care păstrează o
interfață în engleză.

`MessageForm.IconProvider` permite aplicației gazdă să furnizeze pictograme din resursele sale încorporate.
Componenta convertește pictogramele returnate în imagini bitmap pe care le deține, apoi eliberează
pictogramele. `IconLibraryPath` rămâne disponibilă pentru o gazdă care furnizează explicit o bibliotecă nativă
de pictograme. MessageForm poate fi compilat din fișierele `.cs`, `.Designer.cs` și `.resx` fără clase
auxiliare specifice aplicației.

Grupul Meniu contextual al exemplului selectează Meniu nativ, `ContextMenu` sau `ContextMenuStrip` pentru
casetele de mesaje, previzualizări, exporturi și codul generat. Alegerea este salvată și este dezactivată când
este selectată Afișare `MessageBox`. MessageForm afișează mesajul într-un `Label`, care nu are meniu
contextual încorporat. `AboutForm` și `HelpForm` acceptă și `useCustomMenu: false` pentru a păstra meniul de
editare nativ; opțiunea implicită folosește `ContextMenuStrip`.

Ținta .NET Framework 4.8 include sistemul comun de imprimare a textului. Țintele anterioare nu includ acest
sistem. Căutarea cu expresii regulate este disponibilă în toate țintele; limita de timp încorporată este
activată numai pentru ținta 4.8. În preferințele de imprimare, marginile imprimantei folosesc zona imprimabilă
a acesteia, iar marginile paginii folosesc marginile configurate. Rulați `MessageForm.exe /h` sau
`MessageForm.exe /?` pentru ajutorul liniei de comandă.
