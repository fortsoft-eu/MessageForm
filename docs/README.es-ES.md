# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
**Español** · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) · [Polski](README.pl-PL.md) ·
[Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) · [Suomi](README.fi-FI.md) ·
[Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) · [Svenska](README.sv-SE.md) ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm es una aplicación de ejemplo para Windows que muestra el cuadro de diálogo
`FortSoft.Tools.MessageForm`. La solución contiene cuatro destinos x86: .NET Framework 2.0, .NET Framework 3.5
Client Profile, .NET Framework 4.0 Client Profile y .NET Framework 4.8. `MessageForm.Net48` es el proyecto
predeterminado y contiene el código fuente compartido. Los demás destinos hacen referencia a los mismos
archivos mediante MSBuild; no se utilizan enlaces del sistema de archivos.

Abra `MessageForm.sln` en Visual Studio 2026. Compile con `Configuration=Release` y `Platform=x86`. Los
proyectos utilizan C# 7.3 y el formato clásico de MSBuild. Instale los ensamblados de referencia de .NET
Framework necesarios; NuGet proporciona el paquete de ensamblados de referencia para el destino .NET Framework
4.0. La salida de cada proyecto se encuentra en `bin/Release`. Los recursos se procesan mediante una caché de
compilación local, por lo que la solución también puede compilarse desde un recurso compartido de red.

La aplicación se distribuye como un único archivo `MessageForm.exe`. Las traducciones, los iconos y la
biblioteca WebP x86 están integrados en el ejecutable. No se necesitan carpetas de idiomas ni DLL satélite de
recursos. WebP se extrae solo cuando se necesita por primera vez, en una caché situada en
`%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Los cuatro destinos reutilizan la misma biblioteca nativa cuando
su contenido coincide.

`Resources/Resources.dll` es una entrada de compilación, no una dependencia de ejecución. El script de
preparación lee los diez iconos, incluidos todos sus tamaños de imagen, y los integra en el ejecutable. Los
índices basados en cero son 0–6 para los iconos de mensaje personalizados, 7 para Warning, 8 para Find y 9
para el icono de la aplicación. OK Blue aparece después de OK en la lista de iconos; se conserva su valor
numérico existente, 18, para los argumentos de línea de comandos y la configuración guardada.

La aplicación admite 36 idiomas, incluidas las variantes estadounidense, británica y australiana del inglés.
El idioma de la interfaz de Windows determina la selección inicial. Elija otro idioma en Opciones > Idioma; la
interfaz cambia inmediatamente y la selección se guarda. En las siguientes ejecuciones, la selección guardada
tiene prioridad. No existe una opción independiente para el idioma del sistema.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` y `UpdateCheckForm` comparten una implementación en el
espacio de nombres `FortSoft.Tools`. Cada formulario contiene las 36 traducciones en su propio archivo `.resx`
neutro. `ComponentResourceManager` aplica claves de recursos con un prefijo de idioma; estas claves también
pueden describir propiedades de disposición. Los componentes no dependen de constantes, métodos ni recursos
específicos de una aplicación.

`Language` actualiza un componente existente. `DefaultLanguage` selecciona el idioma de las nuevas instancias
y su valor predeterminado es `en-US`. `GetSupportedLanguages` devuelve los códigos de idioma y
`GetLanguageName` sus nombres en el idioma correspondiente. Cambiar el idioma de un componente no modifica la
configuración de Windows ni la cultura de interfaz del subproceso que lo llama. Por tanto, los mismos
componentes pueden utilizarse en aplicaciones que mantengan su interfaz en inglés.

`MessageForm.IconProvider` permite que la aplicación anfitriona proporcione iconos desde sus recursos
integrados. El componente convierte los iconos recibidos en mapas de bits de su propiedad y después libera los
iconos. `IconLibraryPath` sigue disponible para una aplicación que proporcione explícitamente una biblioteca
nativa de iconos. MessageForm puede compilarse a partir de sus archivos `.cs`, `.Designer.cs` y `.resx` sin
clases auxiliares específicas de una aplicación.

El grupo Menú contextual del ejemplo selecciona Menú nativo, `ContextMenu` o `ContextMenuStrip` para los
cuadros de mensaje, las vistas previas, las exportaciones y el código generado. La selección se guarda y queda
deshabilitada al seleccionar Mostrar `MessageBox`. MessageForm muestra el mensaje en un `Label`, que no tiene
un menú contextual integrado. `AboutForm` y `HelpForm` también aceptan `useCustomMenu: false` para conservar
el menú de edición nativo; su opción predeterminada utiliza `ContextMenuStrip`.

El destino .NET Framework 4.8 incluye el sistema compartido de impresión de texto. Los destinos anteriores no
lo incluyen. La búsqueda mediante expresiones regulares está disponible en todos los destinos; el tiempo de
espera máximo integrado solo está activado en el destino 4.8. En las preferencias de impresión, los márgenes
de la impresora utilizan su área imprimible, mientras que los márgenes de la página utilizan los márgenes
configurados. Ejecute `MessageForm.exe /h` o `MessageForm.exe /?` para consultar la ayuda de la línea de
comandos.
