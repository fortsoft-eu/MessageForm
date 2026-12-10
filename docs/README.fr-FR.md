# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · **Français** ·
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

MessageForm est une application d’exemple Windows pour la boîte de dialogue `FortSoft.Tools.MessageForm`. La
solution comprend quatre cibles x86 : .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework
4.0 Client Profile et .NET Framework 4.8. `MessageForm.Net48` est le projet par défaut et contient les sources
communes. Les autres cibles référencent les mêmes fichiers par MSBuild ; aucun lien du système de fichiers
n’est utilisé.

Ouvrez `MessageForm.sln` dans Visual Studio 2026. Compilez avec `Configuration=Release` et `Platform=x86`. Les
projets utilisent C# 7.3 et le format MSBuild classique. Installez les assemblys de référence .NET Framework
nécessaires ; NuGet fournit le package d’assemblys de référence pour la cible .NET Framework 4.0. La sortie de
chaque projet se trouve dans `bin/Release`. Les ressources passent par un cache de compilation local, ce qui
permet aussi de compiler la solution depuis un partage réseau.

L’application est distribuée sous la forme d’un seul fichier `MessageForm.exe`. Les traductions, les icônes et
la bibliothèque WebP x86 sont intégrées à l’exécutable. Aucun dossier de langue ni aucune DLL satellite de
ressources n’est nécessaire. WebP est extrait uniquement lors de sa première utilisation, dans un cache sous
`%LOCALAPPDATA%/FortSoft/MessageForm/Native`. Les quatre cibles réutilisent la même bibliothèque native
lorsque son contenu est identique.

`Resources/Resources.dll` est une entrée de compilation, pas une dépendance d’exécution. Le script de
préparation lit les dix icônes, y compris toutes leurs tailles d’image, et les intègre à l’exécutable. Les
indices commençant à zéro sont 0–6 pour les icônes de message personnalisées, 7 pour Warning, 8 pour Find et 9
pour l’icône de l’application. OK Blue suit OK dans la liste des icônes ; sa valeur numérique existante, 18,
est conservée pour les arguments de ligne de commande et les paramètres enregistrés.

L’application prend en charge 36 langues, dont l’anglais américain, britannique et australien. La langue
d’affichage de Windows détermine le choix initial. Choisissez une autre langue dans Options > Langue ;
l’interface change immédiatement et le choix est enregistré. Lors des lancements suivants, le choix enregistré
est prioritaire. Il n’existe pas d’option distincte correspondant à la langue du système.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` et `UpdateCheckForm` partagent une même implémentation dans
l’espace de noms `FortSoft.Tools`. Chaque formulaire contient les 36 traductions dans son propre fichier
`.resx` neutre. `ComponentResourceManager` applique des clés de ressources préfixées par la langue ; ces clés
peuvent aussi décrire des propriétés de disposition. Les composants ne dépendent pas de constantes, de
méthodes ou de ressources propres à une application.

`Language` met à jour un composant existant. `DefaultLanguage` détermine la langue des nouvelles instances et
vaut `en-US` par défaut. `GetSupportedLanguages` renvoie les codes de langue et `GetLanguageName` les noms
affichés dans leur langue d’origine. Changer la langue d’un composant ne modifie ni les paramètres Windows ni
la culture d’interface du thread appelant. Les mêmes composants peuvent donc être utilisés dans des
applications qui conservent une interface anglaise.

`MessageForm.IconProvider` permet à l’application hôte de fournir des icônes à partir de ses ressources
intégrées. Le composant convertit les icônes reçues en bitmaps dont il est propriétaire, puis libère les
icônes. `IconLibraryPath` reste disponible pour un hôte qui fournit explicitement une bibliothèque d’icônes
native. MessageForm peut être compilé à partir de ses fichiers `.cs`, `.Designer.cs` et `.resx` sans classes
auxiliaires propres à une application.

Le groupe Menu contextuel de l’exemple choisit Menu natif, `ContextMenu` ou `ContextMenuStrip` pour les boîtes
de dialogue de message, les aperçus, les exportations et le code généré. Le choix est enregistré et désactivé
lorsque Afficher `MessageBox` est sélectionné. MessageForm affiche le message dans un `Label`, qui ne possède
pas de menu contextuel intégré. `AboutForm` et `HelpForm` acceptent aussi `useCustomMenu: false` pour
conserver le menu d’édition natif ; leur valeur par défaut utilise `ContextMenuStrip`.

La cible .NET Framework 4.8 inclut le système commun d’impression de texte. Les cibles antérieures ne
l’incluent pas. La recherche par expressions régulières est disponible pour toutes les cibles ; le délai
maximal intégré n’est activé que pour la cible 4.8. Dans les préférences d’impression, les marges de
l’imprimante utilisent sa zone imprimable, tandis que les marges de la page utilisent les marges configurées.
Lancez `MessageForm.exe /h` ou `MessageForm.exe /?` pour obtenir l’aide de la ligne de commande.
