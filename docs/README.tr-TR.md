# MessageForm

[Čeština](README.cs-CZ.md) · [English (US)](../README.md) · [English (UK)](README.en-GB.md) ·
[English (Australia)](README.en-AU.md) · [Deutsch](README.de-DE.md) · [Français](README.fr-FR.md) ·
[Español](README.es-ES.md) · [Italiano](README.it-IT.md) · [Português](README.pt-PT.md) ·
[Polski](README.pl-PL.md) · [Slovenčina](README.sk-SK.md) · [Dansk](README.da-DK.md) ·
[Suomi](README.fi-FI.md) · [Íslenska](README.is-IS.md) · [Norsk (bokmål)](README.nb-NO.md) ·
[Svenska](README.sv-SE.md) · **Türkçe** · [Eesti](README.et-EE.md) · [Gaeilge](README.ga-IE.md) ·
[Lietuvių](README.lt-LT.md) · [Latviešu](README.lv-LV.md) · [Magyar](README.hu-HU.md) ·
[Malti](README.mt-MT.md) · [Nederlands](README.nl-NL.md) · [Română](README.ro-RO.md) ·
[Ελληνικά](README.el-GR.md) · [Bosanski](README.bs-Latn-BA.md) · [Hrvatski](README.hr-HR.md) ·
[Slovenščina](README.sl-SI.md) · [Crnogorski](README.cnr-Latn-ME.md) · [Беларуская](README.be-BY.md) ·
[Български](README.bg-BG.md) · [Македонски](README.mk-MK.md) · [Српски](README.sr-Cyrl-RS.md) ·
[Українська](README.uk-UA.md) · [Русский](README.ru-RU.md)

MessageForm, `FortSoft.Tools.MessageForm` iletişim kutusunu gösteren bir Windows örnek uygulamasıdır. Çözüm
dört x86 hedefi içerir: .NET Framework 2.0, .NET Framework 3.5 Client Profile, .NET Framework 4.0 Client
Profile ve .NET Framework 4.8. `MessageForm.Net48` varsayılan projedir ve ortak kaynak dosyalarını içerir.
Diğer hedefler aynı dosyalara MSBuild aracılığıyla başvurur; dosya sistemi bağlantıları kullanılmaz.

`MessageForm.sln` dosyasını Visual Studio 2026 ile açın. `Configuration=Release` ve `Platform=x86` ayarlarıyla
derleyin. Projeler C# 7.3 ve klasik MSBuild biçimini kullanır. Gerekli .NET Framework başvuru derlemelerini
yükleyin; .NET Framework 4.0 hedefinin başvuru derlemeleri paketi NuGet tarafından sağlanır. Her projenin
çıktısı `bin/Release` klasöründedir. Kaynaklar yerel bir derleme önbelleği üzerinden işlendiğinden çözüm bir
ağ paylaşımından da derlenebilir.

Uygulama tek bir `MessageForm.exe` dosyası olarak dağıtılır. Çeviriler, simgeler ve x86 WebP kitaplığı
çalıştırılabilir dosyaya gömülüdür. Dil klasörleri veya uydu kaynak DLL dosyaları gerekmez. WebP yalnızca ilk
gerektiğinde `%LOCALAPPDATA%/FortSoft/MessageForm/Native` altındaki bir önbelleğe çıkarılır. İçerikleri aynı
olduğunda dört hedef de aynı yerel kitaplığı yeniden kullanır.

`Resources/Resources.dll` bir derleme girdisidir; çalışma zamanı bağımlılığı değildir. Hazırlık betiği on
simgenin tümünü, tüm görüntü boyutlarıyla birlikte okur ve çalıştırılabilir dosyaya gömer. Sıfır tabanlı
indeksler, özel ileti simgeleri için 0–6, Warning için 7, Find için 8 ve uygulama simgesi için 9’dur. Örneğin
simge listesinde OK Blue, OK’den sonra gelir; mevcut sayısal değer 18, komut satırı bağımsız değişkenleri ve
kayıtlı ayarlar için korunur.

Uygulama, Amerikan, Britanya ve Avustralya İngilizcesi dâhil 36 dili destekler. İlk tercih Windows arayüz
dilinden belirlenir. Seçenekler > Dil menüsünden başka bir dil seçin; arayüz hemen değişir ve seçim
kaydedilir. Sonraki çalıştırmalarda kayıtlı seçim önceliklidir. Sistem dili için ayrı bir seçenek yoktur.

MessageForm, `AboutForm`, `HelpForm`, `FindForm` ve `UpdateCheckForm`, `FortSoft.Tools` ad alanında ortak bir
uygulama kullanır. Her form 36 çevirinin tümünü kendi kültürden bağımsız `.resx` dosyasında içerir.
`ComponentResourceManager`, dil öneki taşıyan kaynak anahtarlarını uygular; bu anahtarlar yerleşim
özelliklerini de tanımlayabilir. Bileşenler uygulamaya özgü sabitlere, yöntemlere veya kaynaklara bağımlı
değildir.

`Language` mevcut bir bileşeni günceller. `DefaultLanguage` yeni örneklerin dilini seçer ve varsayılan değeri
`en-US` olur. `GetSupportedLanguages` dil kodlarını, `GetLanguageName` ise dillerin kendi dillerindeki görünen
adlarını döndürür. Bileşenin dilini değiştirmek Windows ayarlarını veya çağıran iş parçacığının arayüz
kültürünü değiştirmez. Bu nedenle aynı bileşenler, arayüzünü İngilizce tutan uygulamalarda da kullanılabilir.

`MessageForm.IconProvider`, ana uygulamanın gömülü kaynaklarından simge sağlamasına olanak tanır. Bileşen
döndürülen simgeleri sahip olduğu bit eşlemlere dönüştürür ve ardından simgeleri serbest bırakır.
`IconLibraryPath`, açıkça yerel bir simge kitaplığı sağlayan ana uygulamalar için kullanılabilir durumda
kalır. MessageForm, uygulamaya özgü yardımcı sınıflar olmadan `.cs`, `.Designer.cs` ve `.resx` dosyalarından
derlenebilir.

Örnekteki Bağlam menüsü grubu, ileti kutuları, önizlemeler, dışa aktarmalar ve üretilen kod için Yerel menü,
`ContextMenu` veya `ContextMenuStrip` seçimini yapar. Seçim kaydedilir ve `MessageBox` göster seçildiğinde
devre dışı bırakılır. MessageForm iletiyi, yerleşik bir bağlam menüsü olmayan `Label` denetiminde gösterir.
`AboutForm` ve `HelpForm`, yerel düzenleme menüsünü korumak için `useCustomMenu: false` değerini de kabul
eder; varsayılanları `ContextMenuStrip` kullanır.

.NET Framework 4.8 hedefi ortak metin yazdırma sistemini içerir. Önceki hedefler bu sistemi içermez. Düzenli
ifadelerle arama tüm hedeflerde kullanılabilir; yerleşik eşleşme zaman aşımı yalnızca 4.8 hedefinde etkindir.
Yazdırma tercihlerinde yazıcı kenar boşlukları yazıcının yazdırılabilir alanını, sayfa kenar boşlukları ise
yapılandırılmış sayfa kenar boşluklarını kullanır. Komut satırı yardımı için `MessageForm.exe /h` veya
`MessageForm.exe /?` komutunu çalıştırın.
