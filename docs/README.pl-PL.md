# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) · **Polski** ·
[Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) · [Suomi](README.fi-FI.md) ·
[Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) · [Svenska](README.sv-SE.md) ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm to przykładowa aplikacja dla systemu Windows demonstrująca okno dialogowe
`FortSoft.Tools.MessageForm`. Rozwiązanie zawiera cztery kompilacje x86: dla .NET Framework 2.0, .NET
Framework 3.5 Client Profile, .NET Framework 4.0 Client Profile i .NET Framework 4.8. `MessageForm.Net48` jest
projektem domyślnym i zawiera wspólne pliki źródłowe. Pozostałe projekty odwołują się do tych samych plików
przez MSBuild; nie są używane dowiązania systemu plików.

Otwórz `MessageForm.sln` w Visual Studio 2026. Kompiluj z ustawieniami `Configuration=Release` i
`Platform=x86`. Projekty używają C# 7.3 oraz klasycznego formatu MSBuild. Zainstaluj wymagane zestawy
referencyjne .NET Framework; dla kompilacji .NET Framework 4.0 dostarcza je pakiet NuGet. Pliki wynikowe
każdego projektu znajdują się w `bin/Release`. Zasoby są przetwarzane przez lokalną pamięć podręczną
kompilacji, dlatego rozwiązanie można kompilować również z udziału sieciowego.

Aplikacja jest rozpowszechniana jako pojedynczy plik `MessageForm.exe`. Tłumaczenia, ikony i biblioteka WebP
x86 są osadzone w pliku wykonywalnym. Nie są wymagane foldery językowe ani satelitarne biblioteki DLL zasobów.
WebP jest wypakowywana dopiero przy pierwszym użyciu, do pamięci podręcznej w
`%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Wszystkie cztery kompilacje korzystają z tej samej biblioteki
natywnej, jeśli jej zawartość jest identyczna.

`Resources/Resources.dll` jest plikiem wejściowym kompilacji, a nie zależnością wymaganą podczas działania.
Skrypt przygotowawczy odczytuje wszystkie dziesięć ikon, wraz ze wszystkimi rozmiarami obrazów, i osadza je w
pliku wykonywalnym. Indeksy liczone od zera to 0–6 dla niestandardowych ikon komunikatów, 7 dla Warning, 8 dla
Find oraz 9 dla ikony aplikacji. OK Blue występuje na liście ikon po OK; dotychczasowa wartość liczbowa 18
pozostaje używana w argumentach wiersza poleceń i zapisanych ustawieniach.

Aplikacja obsługuje 36 języków, w tym amerykańską, brytyjską i australijską odmianę angielskiego. Język
interfejsu Windows określa wybór początkowy. Inny język można wybrać w menu Opcje > Język; interfejs zmienia
się natychmiast, a wybór jest zapisywany. Przy kolejnych uruchomieniach zapisany wybór ma pierwszeństwo. Nie
ma osobnej opcji języka systemowego.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` i `UpdateCheckForm` mają wspólną implementację w przestrzeni
nazw `FortSoft.Tools`. Każdy formularz zawiera wszystkie 36 tłumaczeń we własnym neutralnym pliku `.resx`.
`ComponentResourceManager` stosuje klucze zasobów z prefiksem języka; klucze te mogą również opisywać
właściwości układu. Komponenty nie zależą od stałych, metod ani zasobów konkretnej aplikacji.

`Language` aktualizuje istniejący komponent. `DefaultLanguage` określa język nowych instancji i domyślnie ma
wartość `en-US`. `GetSupportedLanguages` zwraca kody języków, a `GetLanguageName` ich nazwy w odpowiednich
językach. Zmiana języka komponentu nie zmienia ustawień Windows ani kultury interfejsu wątku wywołującego.
Tych samych komponentów można więc używać w aplikacjach, których interfejs pozostaje angielski.

`MessageForm.IconProvider` pozwala aplikacji udostępniać ikony z osadzonych zasobów. Komponent przekształca
zwrócone ikony w mapy bitowe, którymi sam zarządza, a następnie zwalnia ikony. `IconLibraryPath` pozostaje
dostępne dla aplikacji, która jawnie dostarcza natywną bibliotekę ikon. Sam MessageForm można skompilować z
jego plików `.cs`, `.Designer.cs` i `.resx` bez klas pomocniczych konkretnej aplikacji.

Grupa Menu kontekstowe w przykładzie wybiera Menu natywne, `ContextMenu` lub `ContextMenuStrip` dla okien
komunikatów, podglądów, eksportu i generowanego kodu. Wybór jest zapisywany i zostaje wyłączony po zaznaczeniu
Pokaż `MessageBox`. MessageForm wyświetla komunikat w kontrolce `Label`, która nie ma wbudowanego menu
kontekstowego. `AboutForm` i `HelpForm` przyjmują również `useCustomMenu: false`, aby zachować natywne menu
edycji; domyślnie używają `ContextMenuStrip`.

Kompilacja dla .NET Framework 4.8 zawiera wspólny system drukowania tekstu. Starsze kompilacje go nie
zawierają. Wyszukiwanie za pomocą wyrażeń regularnych działa we wszystkich kompilacjach; wbudowany limit czasu
wyszukiwania jest włączony tylko dla wersji 4.8. W preferencjach drukowania marginesy drukarki wykorzystują
jej obszar drukowania, a marginesy strony — skonfigurowane marginesy strony. Uruchom `MessageForm.exe /h` lub
`MessageForm.exe /?`, aby wyświetlić pomoc wiersza poleceń.
