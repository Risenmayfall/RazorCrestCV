# Razor Crest CV

Unity 6000.7 ile hazırlanmış etkileşimli kokpit portfolyosu.

## Açılış

Unity Hub’da `RazorCrestCV` klasörünü aç. `Assets/RazorCrest/Scenes/RazorCrest.unity` sahnesinde **Play** düğmesine bas.

Girişte kamera gemiye yaklaşır ve kokpite geçer. **Boşluk**, **Esc** veya **Atla** düğmesiyle girişi geçebilirsin.

## Etkileşimler

Kokpitte alttaki büyük düğmelere tıkla veya **1**, **2**, **3** tuşlarını kullan.

- **1 / Yetenekler** — Mando sıçrama şalterini kullanır. Kamera dışarı geçer, ışık hızı çizgileri belirir ve holografik kayıt açılır. Çarpıya basınca gemi ışık hızından çıkar ve kamera kokpite döner.
- **2 / Deneyimler** — Grogu topu kendisine çeker. Kamera yaklaşır ve hologram açılır. Çarpıya basınca Mando topu Grogu’dan alıp şaltere yerleştirir.
- **3 / İletişim** — Mando üstteki tuşa basarak hologramı açar. Çarpıya basınca tekrar tuşa uzanır.

Kokpitteki kontrollere de tıklayabilirsin. Açık kayıtları sağ üstteki çarpı veya Esc ile kapatabilirsin. Geçiş bitene kadar yeni bir kontrol seçilemez.

## Kendi CV bilgilerini yazma

1. Project penceresinde `Assets/RazorCrest/Data/RazorProfile.asset` dosyasını seç.
2. Inspector’da **Display Name** ve **Role** alanlarına adını ve unvanını yaz.
3. **Sections** listesindeki Yetenekler, Deneyimler ve İletişim bölümlerini aç. Bölüm sırasını koru.
4. Her bölümde **Introduction** alanına kısa açıklama yazabilirsin. **Records** listesinin **Size** değerini artırıp her kaydın **Title**, **Detail** ve isteğe bağlı **Link** alanlarını doldur.
5. Bağlantılar için `https://` veya `mailto:` kullan. Değişiklikleri kaydet ve Play ile kontrol et.

Başlangıçta kişisel kayıtlar boştur. Kokpit ve karakterler stilize 3D modellerdir.

## Sesler

Kokpit uğultusu, giriş geçişi, şalterler, hologram, Grogu’nun top hareketi ve ışık hızı için özgün sesler `Assets/RazorCrest/Resources/CockpitAudio` klasöründedir. Sesler hareketlerle birlikte çalar. Kokpitteki **Ses açık / Ses kapalı** düğmesi tercihini hatırlar.

Ses dosyalarını yeniden üretmek için `Tools/CockpitSoundSynth.cs` içindeki `CockpitSoundSynth.Generate` yöntemini kullanabilirsin. Ses dengeleri `Assets/RazorCrest/Runtime/CockpitAudio.cs` dosyasında ayarlanır.

## Yetenek alt menüleri

Yetenekler listesindeki her başlık kendi iç ekranını açar. **Geri** veya **Esc** listeye döner. İçerik için `RazorProfile.asset → Sections → Yetenekler → Records` içindeki ilgili kaydın **Detail** alanını düzenle. İsteğe bağlı **Link** alanı da iç ekranda bağlantı düğmesi oluşturur.

## Web sürümünde tam ekran

Unity’de **File → Build Profiles → Web → Build** ile web çıktısını oluştur. Web şablonu **RazorCrest** olarak seçildi. Sayfanın sağ altındaki **Tam ekran** düğmesi tarayıcının tam ekranını açar ve kapatır. Tarayıcının desteklediği yerlerde Esc ile de çıkılabilir.

Web çıktısını bir web sunucusu üzerinden aç. Unity’nin sıkıştırılmış çıktısını kullanıyorsan sunucunun ilgili sıkıştırma başlıklarını doğru göndermesi gerekir. Başka bir siteye gömüyorsan iframe’e `allowfullscreen` izni ver.
