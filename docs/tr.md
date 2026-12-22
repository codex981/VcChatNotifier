# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · [Español](es.md) · [Français](fr.md) · [Deutsch](de.md) · **Türkçe** · [Português (Brasil)](pt-BR.md) · [Русский](ru.md)

Sunucular sessizde kalsın. Bağlı olduğun ses kanalının yazılı sohbetinden ve seçtiğin kişilerden gelen mesajlar için bildirim al. Discord bunları masaüstünde ve oyun içi arayüzü destekleyen oyunlarda gösterir.

**[Windows x64 için indir](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Sürümler ve doğrulama değerleri](https://github.com/codex981/VcChatNotifier/releases/latest)

## Kurulum

Windows için Discord Stable gerekir. Vencord ve eklenti kurulum dosyasına dahildir. Node.js veya Git yüklemen ya da komut yazman gerekmez.

1. **VcChatNotifier-Setup.exe** dosyasını indirip aç. Görüşmeni bitir. Saatin yanındaki Discord simgesine sağ tıkla ve **Quit Discord** seçeneğine bas.
2. Düğmeler etkinleşince **Install** seçeneğine tıkla. Ardından Başlat menüsünden Discord’u aç.
3. Bir ses kanalına katıl ve başka bir sohbete veya oyuna geç. Sunucunun sesini açmana gerek yok.

Kurulum olağan ayarlarını ve temalarını korur. Başka bir özel sürüm algılarsa kurulumu durdurur. Bu durumda [elle kurulum kılavuzunu](manual.md) izle. Eklentiyi daha önce kapattıysan **Vencord Settings → Plugins** bölümünden aç.

Bu dosya dijital imzalı değildir. Yalnızca bu depodan indir.

## Kullanım

- **Skip the chat I'm reading** açıkken yalnızca okuduğun sohbetin ek bildirimleri susar. Başka bir sohbette, ses kanalının yazı paneli kapalıyken veya oyundayken bildirim alırsın. Kanal değiştirince takip yeni kanala geçer, ayrılınca durur.
- Bir ada sağ tıklayıp **Add to priority people** seçeneğini kullan. Bu kişinin sunucu kanallarındaki mesajları bildirim gönderir. Listeden çıkarmak için **Remove from priority people** seçeneğini kullan. Ayarlara birden çok kimlik yapıştırıp **Add & save** ile kaydedebilirsin.
- **Test notification in 10 seconds** düğmesine basıp oyuna dön. Test yereldir. Oyun için Discord oyun içi arayüzünü ve mesaj bildirimlerini aç.

Rahatsız Etmeyin ve bildirimlerin kapalı olduğu Yayıncı Modu dikkate alınır. Kendi mesajların, engellediğin veya yok saydığın kişiler, düzenlemeler, tepkiler, sistem mesajları ve `@silent` ek bildirim oluşturmaz. Botlar varsayılan olarak yok sayılır. Discord büyük veya açılmamış sunuculardaki bazı mesajları bilgisayarına iletmeyebilir.

## Güncelleme ve kaldırma

Discord’u sistem tepsisinden kapat ve en son kurulum dosyasını aç. **Update / repair** sürümü günceller ve 0.1.0 sonrasında normal profiline dönmene yardımcı olur. **Uninstall this plugin** yalnızca VcChatNotifier’ı kaldırır. Vencord, diğer eklentiler ve temaların kalır.

**Uyarı.** **Restore original Discord** Vencord bağlantısını kaldırır. Tüm eklenti ve temalara erişimin durur. Onaylamadan önce **Backup & Restore** ile yedek al ve temalarını kopyala. Yerel dosyalar kalsa da yedek olmadan her şeyi geri almak zor olabilir. Ardından Discord’u normal şekilde aç.
