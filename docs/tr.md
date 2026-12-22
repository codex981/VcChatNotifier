# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · [Español](es.md) · [Français](fr.md) · [Deutsch](de.md) · **Türkçe** · [Português (Brasil)](pt-BR.md) · [Русский](ru.md)

Sunucular sessizde kalsın. Bağlı olduğun ses kanalının yazılı sohbetinden ve seçtiğin kişilerden gelen mesajlar için bildirim al. Discord bunları masaüstünde ve oyun içi arayüzü destekleyen oyunlarda gösterir.

**[Windows x64 için indir](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Sürümler ve doğrulama değerleri](https://github.com/codex981/VcChatNotifier/releases/latest)

## Kurulum

Windows için Discord Stable gerekir. Vencord ve eklenti kurulum dosyasına dahildir. Node.js veya Git yüklemen ya da komut yazman gerekmez.

1. Görüşmeni bitir. **VcChatNotifier-Setup.exe** dosyasını indirip aç.
2. **Install** düğmesine tıkla. Discord açıksa yeniden başlar. Kapalıysa kurulumdan sonra aç.
3. Bir ses kanalına katıl ve başka bir sohbete veya oyuna geç. Sunucunun sesini açmana gerek yok.

Eklenti ilk kurulumda etkin olur. Daha önce kapattıysan **Vencord Settings → Plugins** altında **VcChatNotifier** seçeneğini aç. Kurulum mevcut Vencord sürümünü değiştirir ve tercihlerini korur. Diğer özel eklentilerini de kullanmak için [elle kurulum kılavuzunu](manual.md) izle.

Bu bağımsız kurulum dosyasının dijital imzası yoktur. Yalnızca bu depodan indir. 404 hatası alırsan özel depoya erişimi olan bir hesapla giriş yap.

## Kullanım

- **Skip the chat I'm reading** açıkken yalnızca okuduğun sohbetin ek bildirimleri susar. Başka bir sohbette, ses kanalının yazı paneli kapalıyken veya oyundayken bildirim alırsın. Kanal değiştirince takip yeni kanala geçer, ayrılınca durur.
- Bir ada sağ tıklayıp **Add to priority people** seçeneğini kullan. Bu kişinin sunucu kanallarındaki mesajları bildirim gönderir. Listeden çıkarmak için **Remove from priority people** seçeneğini kullan. Ayarlara birden çok kimlik yapıştırıp **Add & save** ile kaydedebilirsin.
- **Test notification in 10 seconds** düğmesine basıp oyuna dön. Test yereldir. Oyun için Discord oyun içi arayüzünü ve mesaj bildirimlerini aç.

Rahatsız Etmeyin ve bildirimlerin kapalı olduğu Yayıncı Modu dikkate alınır. Kendi mesajların, engellediğin veya yok saydığın kişiler, düzenlemeler, tepkiler, sistem mesajları ve `@silent` ek bildirim oluşturmaz. Botlar varsayılan olarak yok sayılır. Discord büyük veya açılmamış sunuculardaki bazı mesajları bilgisayarına iletmeyebilir.

## Güncelleme ve kaldırma

Son kurulum dosyasını açıp **Update / repair** seçeneğine tıkla. Yerleşik güncelleme kapalıdır. Yalnızca eklentiyi kapatmak için **Plugins** bölümünü kullan. **Restore original Discord**, Vencord bağlantısını kaldırır ve yerel dosyalarla ayarları korur. Önceki sürüme dönmek için o sürümün kurulumunu tekrar çalıştır.
