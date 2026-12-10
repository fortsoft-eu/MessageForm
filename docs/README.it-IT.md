# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · **Italiano** · [Português](README.pt-PT.md) · [Polski](README.pl-PL.md) ·
[Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) · [Suomi](README.fi-FI.md) ·
[Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) · [Svenska](README.sv-SE.md) ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm è un’applicazione di esempio per Windows che dimostra la finestra di dialogo
`FortSoft.Tools.MessageForm`. La soluzione contiene quattro destinazioni x86: .NET Framework 2.0, .NET
Framework 3.5 Client Profile, .NET Framework 4.0 Client Profile e .NET Framework 4.8. `MessageForm.Net48` è il
progetto predefinito e contiene i sorgenti condivisi. Le altre destinazioni fanno riferimento agli stessi file
tramite MSBuild; non vengono usati collegamenti del file system.

Aprire `MessageForm.sln` in Visual Studio 2026. Compilare con `Configuration=Release` e `Platform=x86`. I
progetti usano C# 7.3 e il formato MSBuild classico. Installare gli assembly di riferimento .NET Framework
necessari; NuGet fornisce il pacchetto di assembly di riferimento per la destinazione .NET Framework 4.0.
L’output di ogni progetto si trova in `bin/Release`. Le risorse vengono elaborate tramite una cache di
compilazione locale, quindi la soluzione può essere compilata anche da una condivisione di rete.

L’applicazione viene distribuita come singolo file `MessageForm.exe`. Le traduzioni, le icone e la libreria
WebP x86 sono incorporate nell’eseguibile. Non servono cartelle delle lingue né DLL satellite di risorse. WebP
viene estratta solo al primo utilizzo, in una cache sotto `%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Tutte
e quattro le destinazioni riutilizzano la stessa libreria nativa se il contenuto coincide.

`Resources/Resources.dll` è un file di input della compilazione, non una dipendenza in fase di esecuzione. Lo
script di preparazione legge tutte e dieci le icone, comprese tutte le dimensioni delle immagini, e le
incorpora nell’eseguibile. Gli indici a base zero sono 0–6 per le icone dei messaggi personalizzate, 7 per
Warning, 8 per Find e 9 per l’icona dell’applicazione. OK Blue segue OK nell’elenco delle icone; il valore
numerico esistente, 18, viene mantenuto per gli argomenti della riga di comando e le impostazioni salvate.

L’applicazione supporta 36 lingue, incluse le varianti americana, britannica e australiana dell’inglese. La
lingua dell’interfaccia di Windows determina la scelta iniziale. Selezionare un’altra lingua in Opzioni >
Lingua: l’interfaccia cambia immediatamente e la scelta viene salvata. Negli avvii successivi, la scelta
salvata ha la precedenza. Non esiste un’opzione separata per la lingua del sistema.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` e `UpdateCheckForm` condividono un’implementazione nello
spazio dei nomi `FortSoft.Tools`. Ogni modulo contiene tutte le 36 traduzioni nel proprio file `.resx` neutro.
`ComponentResourceManager` applica chiavi di risorse con prefisso della lingua; queste chiavi possono
descrivere anche proprietà di disposizione. I componenti non dipendono da costanti, metodi o risorse specifici
dell’applicazione.

`Language` aggiorna un componente esistente. `DefaultLanguage` seleziona la lingua delle nuove istanze e ha
come valore predefinito `en-US`. `GetSupportedLanguages` restituisce i codici delle lingue e `GetLanguageName`
i nomi nelle rispettive lingue. Cambiare la lingua di un componente non modifica le impostazioni di Windows né
la cultura dell’interfaccia del thread chiamante. Gli stessi componenti possono quindi essere usati anche in
applicazioni che mantengono l’interfaccia in inglese.

`MessageForm.IconProvider` consente all’applicazione ospitante di fornire icone dalle proprie risorse
incorporate. Il componente converte le icone ricevute in bitmap di cui assume la proprietà, quindi rilascia le
icone. `IconLibraryPath` rimane disponibile per un’applicazione che fornisce esplicitamente una libreria
nativa di icone. MessageForm può essere compilato dai suoi file `.cs`, `.Designer.cs` e `.resx` senza classi
ausiliarie specifiche dell’applicazione.

Il gruppo Menu contestuale dell’esempio seleziona Menu nativo, `ContextMenu` o `ContextMenuStrip` per le
finestre dei messaggi, le anteprime, le esportazioni e il codice generato. La scelta viene salvata ed è
disabilitata quando si seleziona Mostra `MessageBox`. MessageForm visualizza il messaggio in un `Label`, che
non ha un menu contestuale incorporato. `AboutForm` e `HelpForm` accettano anche `useCustomMenu: false` per
mantenere il menu di modifica nativo; l’impostazione predefinita usa `ContextMenuStrip`.

La destinazione .NET Framework 4.8 include il sistema condiviso di stampa del testo. Le destinazioni
precedenti non lo includono. La ricerca tramite espressioni regolari è disponibile in tutte le destinazioni;
il timeout integrato è abilitato solo per la destinazione 4.8. Nelle preferenze di stampa, i margini della
stampante usano l’area stampabile della periferica, mentre i margini della pagina usano quelli configurati.
Eseguire `MessageForm.exe /h` o `MessageForm.exe /?` per la guida della riga di comando.
