# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · **Deutsch** · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · [Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) ·
[Gaeilge](README.ga-IE.md) · [Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) ·
[Magyar](README.hu-HU.md) · [Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) ·
[Română](README.ro-RO.md) · [Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) ·
[Hrvatski](README.hr-HR.md) · [Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) ·
[Беларуская](README.be-BY.md) · [Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) ·
[Српски](README.sr-Cyrl-RS.md) · [Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm ist eine Windows-Beispielanwendung für den Dialog `FortSoft.Tools.MessageForm`. Die Projektmappe
enthält vier x86-Ziele: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0 Client
Profile und .NET Framework 4.8. `MessageForm.Net48` ist das Standardprojekt und enthält die gemeinsamen
Quelldateien. Die anderen Ziele verweisen über MSBuild auf dieselben Dateien; Dateisystemverknüpfungen werden
nicht verwendet.

Öffnen Sie `MessageForm.sln` in Visual Studio 2026. Erstellen Sie die Anwendung mit `Configuration=Release`
und `Platform=x86`. Die Projekte verwenden C# 7.3 und das klassische MSBuild-Format. Installieren Sie die
erforderlichen .NET-Framework-Referenzassemblys; NuGet stellt das Referenzassemblypaket für das Ziel .NET
Framework 4.0 bereit. Die Ausgabe jedes Projekts befindet sich unter `bin/Release`. Ressourcen werden über
einen lokalen Buildcache verarbeitet, sodass die Projektmappe auch von einer Netzwerkfreigabe erstellt werden
kann.

Die Anwendung wird als einzelne Datei `MessageForm.exe` weitergegeben. Übersetzungen, Symbole und die
x86-WebP-Bibliothek sind in die ausführbare Datei eingebettet. Sprachordner oder Satellitenassemblys für
Ressourcen sind nicht erforderlich. WebP wird erst bei der ersten Verwendung in einen Cache unter
`%LOCALAPPDATA%/FortSoft/MessageForm/Native` entpackt. Alle vier Ziele verwenden dieselbe native Bibliothek,
sofern deren Inhalt übereinstimmt.

`Resources/Resources.dll` ist eine Eingabedatei für den Build und keine Laufzeitabhängigkeit. Das
Vorbereitungsskript liest alle zehn Symbole einschließlich sämtlicher Bildgrößen und bettet sie in die
ausführbare Datei ein. Die bei null beginnenden Indizes sind 0–6 für benutzerdefinierte Meldungssymbole, 7 für
Warning, 8 für Find und 9 für das Anwendungssymbol. OK Blue folgt in der Symbolliste auf OK; der bisherige
Zahlenwert 18 bleibt für Befehlszeilenargumente und gespeicherte Einstellungen erhalten.

Die Anwendung unterstützt 36 Sprachen, darunter amerikanisches, britisches und australisches Englisch. Die
Windows-Anzeigesprache bestimmt die anfängliche Auswahl. Wählen Sie unter Optionen > Sprache eine andere
Sprache; die Oberfläche wird sofort aktualisiert und die Auswahl gespeichert. Bei späteren Starts hat die
gespeicherte Auswahl Vorrang. Eine gesonderte Option für die Systemsprache ist nicht vorhanden.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` und `UpdateCheckForm` verwenden eine gemeinsame
Implementierung im Namespace `FortSoft.Tools`. Jedes Formular enthält alle 36 Übersetzungen in einer eigenen
sprachneutralen `.resx`-Datei. `ComponentResourceManager` wendet Ressourcenschlüssel mit Sprachpräfix an;
diese Schlüssel können auch Layouteigenschaften beschreiben. Die Komponenten hängen nicht von
anwendungsspezifischen Konstanten, Methoden oder Ressourcen ab.

`Language` aktualisiert eine vorhandene Komponente. `DefaultLanguage` bestimmt die Sprache neuer Instanzen und
hat den Standardwert `en-US`. `GetSupportedLanguages` liefert die Sprachcodes, `GetLanguageName` deren
muttersprachliche Anzeigenamen. Eine Sprachänderung der Komponente verändert weder Windows-Einstellungen noch
die Oberflächenkultur des aufrufenden Threads. Dieselben Komponenten können daher auch in Anwendungen mit
englischer Oberfläche eingesetzt werden.

`MessageForm.IconProvider` ermöglicht der Hostanwendung, Symbole aus eingebetteten Ressourcen bereitzustellen.
Die Komponente wandelt zurückgegebene Symbole in eigene Bitmaps um und gibt die Symbole anschließend frei.
`IconLibraryPath` steht weiterhin für Anwendungen zur Verfügung, die ausdrücklich eine native Symbolbibliothek
bereitstellen. MessageForm selbst lässt sich aus seinen Dateien `.cs`, `.Designer.cs` und `.resx` ohne
anwendungsspezifische Hilfsklassen kompilieren.

Die Gruppe Kontextmenü wählt Natives Menü, `ContextMenu` oder `ContextMenuStrip` für Meldungsdialoge,
Vorschauen, Exporte und erzeugten Code aus. Die Auswahl wird gespeichert und ist bei aktivierter Option
`MessageBox` anzeigen deaktiviert. MessageForm zeigt den Meldungstext in einem `Label` an, das kein
eingebautes Kontextmenü besitzt. `AboutForm` und `HelpForm` akzeptieren außerdem `useCustomMenu: false`, um
das native Bearbeitungsmenü beizubehalten; standardmäßig verwenden sie `ContextMenuStrip`.

Das Ziel .NET Framework 4.8 enthält das gemeinsame Textdrucksystem. Frühere Ziele enthalten dieses System
nicht. Die Suche mit regulären Ausdrücken ist in allen Zielen verfügbar; das integrierte Zeitlimit für
Suchvorgänge ist nur im Ziel 4.8 aktiviert. In den Druckeinstellungen verwenden Druckerränder den bedruckbaren
Bereich des Druckers, Seitenränder dagegen die eingestellten Seitenränder. Rufen Sie `MessageForm.exe /h` oder
`MessageForm.exe /?` für die Befehlszeilenhilfe auf.
