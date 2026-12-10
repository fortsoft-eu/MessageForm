# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · **Português** · [Polski](README.pl-PL.md) ·
[Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) · [Suomi](README.fi-FI.md) ·
[Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) · [Svenska](README.sv-SE.md) ·
[Türkçe](README.tr-TR.md) · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm é uma aplicação de exemplo para Windows que demonstra a caixa de diálogo
`FortSoft.Tools.MessageForm`. A solução contém quatro destinos x86: .NET Framework 2.0, .NET Framework 3.5
Client Profile, .NET Framework 4.0 Client Profile e .NET Framework 4.8. `MessageForm.Net48` é o projeto
predefinido e contém o código-fonte partilhado. Os restantes destinos referenciam os mesmos ficheiros através
do MSBuild; não são utilizadas ligações do sistema de ficheiros.

Abra `MessageForm.sln` no Visual Studio 2026. Compile com `Configuration=Release` e `Platform=x86`. Os
projetos utilizam C# 7.3 e o formato clássico do MSBuild. Instale os assemblies de referência do .NET
Framework necessários; o NuGet fornece o pacote de assemblies de referência para o destino .NET Framework 4.0.
O resultado de cada projeto encontra-se em `bin/Release`. Os recursos são processados através de uma cache de
compilação local, pelo que a solução também pode ser compilada a partir de uma partilha de rede.

A aplicação é distribuída como um único ficheiro `MessageForm.exe`. As traduções, os ícones e a biblioteca
WebP x86 estão incorporados no executável. Não são necessárias pastas de idiomas nem DLL satélite de recursos.
A biblioteca WebP só é extraída quando é utilizada pela primeira vez, para uma cache em
`%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Os quatro destinos reutilizam a mesma biblioteca nativa quando o
conteúdo é idêntico.

`Resources/Resources.dll` é uma entrada da compilação, não uma dependência de execução. O script de preparação
lê os dez ícones, incluindo todos os tamanhos de imagem, e incorpora-os no executável. Os índices com início
em zero são 0–6 para os ícones de mensagem personalizados, 7 para Warning, 8 para Find e 9 para o ícone da
aplicação. OK Blue surge depois de OK na lista de ícones; o valor numérico existente, 18, mantém-se nos
argumentos da linha de comandos e nas definições guardadas.

A aplicação suporta 36 idiomas, incluindo as variantes americana, britânica e australiana do inglês. O idioma
da interface do Windows determina a escolha inicial. Selecione outro idioma em Opções > Idioma; a interface
muda imediatamente e a escolha é guardada. Nas execuções seguintes, a escolha guardada tem prioridade. Não
existe uma opção separada para o idioma do sistema.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` e `UpdateCheckForm` partilham uma implementação no espaço de
nomes `FortSoft.Tools`. Cada formulário contém as 36 traduções no seu próprio ficheiro `.resx` neutro.
`ComponentResourceManager` aplica chaves de recursos com um prefixo de idioma; estas chaves também podem
descrever propriedades de disposição. Os componentes não dependem de constantes, métodos ou recursos
específicos da aplicação.

`Language` atualiza um componente existente. `DefaultLanguage` seleciona o idioma das novas instâncias e tem o
valor predefinido `en-US`. `GetSupportedLanguages` devolve os códigos dos idiomas e `GetLanguageName` os nomes
nos respetivos idiomas. Alterar o idioma de um componente não muda as definições do Windows nem a cultura da
interface da thread que o chamou. Assim, os mesmos componentes podem ser utilizados em aplicações que
mantenham uma interface em inglês.

`MessageForm.IconProvider` permite que a aplicação anfitriã forneça ícones a partir dos seus recursos
incorporados. O componente converte os ícones recebidos em bitmaps que passam a ser da sua propriedade e
depois liberta os ícones. `IconLibraryPath` continua disponível para uma aplicação que forneça explicitamente
uma biblioteca nativa de ícones. MessageForm pode ser compilado a partir dos seus ficheiros `.cs`,
`.Designer.cs` e `.resx` sem classes auxiliares específicas da aplicação.

O grupo Menu de contexto do exemplo permite selecionar Menu nativo, `ContextMenu` ou `ContextMenuStrip` para
caixas de mensagem, pré-visualizações, exportações e código gerado. A escolha é guardada e fica desativada
quando Mostrar `MessageBox` está selecionado. MessageForm apresenta a mensagem num `Label`, que não possui um
menu de contexto incorporado. `AboutForm` e `HelpForm` também aceitam `useCustomMenu: false` para manter o
menu de edição nativo; a opção predefinida utiliza `ContextMenuStrip`.

O destino .NET Framework 4.8 inclui o sistema partilhado de impressão de texto. Os destinos anteriores não o
incluem. A pesquisa por expressões regulares está disponível em todos os destinos; o tempo limite integrado só
está ativo no destino 4.8. Nas preferências de impressão, as margens da impressora utilizam a área imprimível
da mesma, enquanto as margens da página utilizam as margens configuradas. Execute `MessageForm.exe /h` ou
`MessageForm.exe /?` para consultar a ajuda da linha de comandos.
