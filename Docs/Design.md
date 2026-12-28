# Oynanış kararları

## 27 Aralık 2026 · Android için onaylanan yön

- C · Dinamik kamera dalgada yan açıya, açık suda arkadan çapraz açıya geçer. Keşif için ufuk ve dönüş yolu görünür kalır.
- B · Sörfçü kırılan dalganın açık yüzü boyunca çapraz ilerler. Dalgadan çıkabilir, tutmadığı dalga altından geçebilir, adaları dolaşıp başka dalgaya bağlanabilir. İleride açık deniz keşfi genişleyecek.
- B · İnandırıcı fizik ve gerçekçi görünüm, nitro ve kombolarla birlikte. Nitro toplanır ve oyuncu istediğinde kullanır. Dar koy ve adacıklara doğrudan çarpma sürüşü bitirir.
- [Sıralı plan](AndroidRoadmap.md) · [Varlıklar](AndroidAssets.md). Eski deneme notlarıyla çelişkide bu kararlar önceliklidir.

## Kesinleşenler

- Yatay ekran, iki başparmak. Sol başparmak iki eksende yön ve açı verir. Sağ başparmak hızlanma ve numaraları yönetir.
- İleri ve yanal hareket birlikte bulunur. Dalganın yüzünde rota seçilir. 3D çevrede kontrollü 2.5D hareket hedeflenir.
- Kısa bölümler ve sonsuz mod ortak sürüş sistemini kullanır. Dalgalar ilerledikçe sertleşir.
- Yıldız, altın, açılabilir karakterler, tahtalar ve haritalar. Rekor ve komboya tepki veren yunuslar.
- Düşüşte su sıçraması, batış ve su altı görünümü.

## İlk deneme için öneriler

Stilize gerçekçilik, turkuaz su, okunaklı karakter silueti ve sabit ufuk. Sol parmak suda rota, havada tahta eğimi ve yanal yatış verir. Sağ parmak suda hız, havada kaydırmayla dönüş verir. Parmağın başladığı bölge bırakana kadar korunur.

Temasta tahtanın üst yüzey normaliyle yerel su normalinin açısını ölç. Görsel dalgacıklar sonucu etkilemez. Ters tahta başarısız sayılır. Açı dereceleri yuvarlanmadan değerlendirilir.

| Açı farkı | Sonuç | Önerilen çarpan |
|---|---|---|
| 0 ≤ açı < 3 | Perfect | 3 |
| 3 ≤ açı < 10 | Excellent | 2 |
| 10 ≤ açı < 20 | Great | 1,5 |
| 20 ≤ açı < 30 | Good | 1 |
| 30 ≤ açı ≤ 40 | Rough | 0,5 |
| 40 üzeri | Wipeout | 0 |

Örnek olarak aynı doğrultuda 30° su ve 34° tahta 4° fark verir. Hareket puanı başarılı inişe kadar bekler. Düşüş aynı sıçramanın puanını siler.

## DEV-011–015 · 26 Aralık 2026

Çapraz takipte ilerideki rota ve yanal konum daha kolay okunuyor. Yan görünüm tahta eğimini daha net gösteriyor. Çapraz takip varsayılan, C ile alternatif açık. İki açı aynı simülasyon anında kaydedildi.

| An | Çapraz | Yan |
|---|---|---|
| Yaklaşma | [Kare](DEV015/approach-follow.png) | [Kare](DEV015/approach-side.png) |
| Zirve | [Kare](DEV015/apex-follow.png) | [Kare](DEV015/apex-side.png) |
| İniş | [Kare](DEV015/landing-follow.png) | [Kare](DEV015/landing-side.png) |

Doğal kalkış varsayılan seçildi. Sağ parmak hız vermeye devam ederken hassas bir bırakma anı gerektirmiyor. J ile zamanlamalı kalkışa geçilebilir. Aynı hızlandırma denemesinde iki yöntem 103. fizik adımında 8,708 metrede havalandı. 0,25 saniye geciken bırakma tepeyi kaçırdı. Bu karar fiziksel telefon denemesinden sonra tekrar değerlendirilebilir.

## OR-075 · 28 Aralık 2026

Seri iniş hızı belgelenen 0 / 3 / 6 tablosuna bağlı kaldı. Nitrosuz tavan 19+seri ve en fazla 25 m/s. 20° altı seriyi artırır, 20–40° bir basamak azaltır, 40° üzeri sıfırlar. Klasik 0.7.0 referansı, 120 Hz adım, iniş puanı, kalkan ve denge korundu. Kusursuz iniş yavaşlaması ile keşif havada yavaşlaması ayrı duruyor.

## OR-076 · 28 Aralık 2026

On beş numara tek tabloda: ad, girdi, koşul ve temel puan. İki başparmak düzeni ve solak seçeneği korundu. Aynı sıçramada aynı numaraya iki kez puan verilmez. OR-073 iniş puanı, OR-074 yavaşlaması, OR-075 seri hızı, klasik 0.7.0 referansı, 120 Hz adım, kalkan ve denge aynı kaldı.

## OR-077 · 28 Aralık 2026

Havada 360, ters 360, 540, takla ve tutuş zinciri mevcut kapasite ve maske kurallarıyla doğrulandı. Tutuş takla veya dönüş sürerken başlamaz. 540, 360 veya ters 360 yazıldıktan sonra eklenir. Kapasite dolunca yeni numara yazılmaz. Solak iki başparmak düzeni, OR-073–076 kuralları, klasik 0.7.0 referansı, 120 Hz adım, kalkan ve denge korundu.

## OR-078 · 28 Aralık 2026

Son anda denge kurtarma penceresi 40° üzeri ile 49° arasıdır. Denge gücü hatayı 9° azaltır. Kalkan 40° üzeri ilk inişi 40°'ye çeker. Kalkan ile Denge birbirinin yerine geçmez. OR-073–077 kuralları, klasik 0.7.0 referansı, 120 Hz adım, kalkan ve denge korundu.

## OR-079 · 28 Aralık 2026

Temiz yakın kaya geçişi bir kez 75 puan verir. Sürtünmede yakın geçiş puanı yoktur; hız %27 düşer. Doğrudan çarpma düşürür. Tüp temiz çıkışta 250–600 öder; duvar çarpması ve aynı tüpün ikinci çıkışı puan vermez. OR-073–078 kuralları, klasik 0.7.0 referansı, 120 Hz adım, kalkan ve denge korundu.

## OR-080 · 28 Aralık 2026

Art arda aynı hareketin katkısı yarıya, üçte bire ve dörtte bire düşer. Farklı numara tam puan alır. Düşüş tekrar sayacını sıfırlar. Aynı sıçramada aynı numaraya ikinci puan verilmez. Çeşitli numaralar tekrar spaminden daha kazançlı kalır. OR-073–079 kuralları, klasik 0.7.0 referansı, 120 Hz adım, kalkan ve denge korundu.

## OR-081 · 28 Aralık 2026

Kişisel rekor kırılınca kamera, hayalet ve kutlama sürüş kontrolünü kesmez. Rekor kaydı güncellenir, kısa yazı görünür, normal kamera ve Pace rider ayrı kalır. Bitiş kamerası yalnız tur kapandıktan sonra açılır. OR-073–080 kuralları, klasik 0.7.0 referansı, 120 Hz adım, kalkan ve denge korundu.

## OR-082 · 28 Aralık 2026

İlk yunus 3 komboda, ek yunuslar 10 ve 15 komboda açılır. Eşik altı kapalıdır. Balina kombo ile değil mesafeyle gelir: 180–242 m. Yunuslar iniş hattının dışında durur. OR-073–081 kuralları, klasik 0.7.0 referansı, 120 Hz adım, kalkan ve denge korundu.

## OR-083 · 28 Aralık 2026

Ana menüde su, sörfçü ve kamera hareket eder. Lobby açıkken her sayfada kamera sabit taban pozdan kurulur; salınım bu taban poza eklenir. Kariyer, Sonsuz, 60 sn, Serbest, Keşif, Mağaza, Görevler ve Ayarlar kullanılabilir kalır. Sürüşe geçiş ve KOY dönüşü bozulmaz. Solak düzen, dil ve ayarlar ayrı kalır. OR-073–082 kuralları, klasik 0.7.0 referansı, 120 Hz adım, kalkan ve denge korundu.

## Bekleyen kararlar

| Karar | Denenecek seçenekler | Karar zamanı |
|---|---|---|
| Gelir | Reklamsız çevrimdışı prototip, satış ve reklam kararı açık | Yayın öncesi |
| Kalıcı isim ve uygulama kimliği | Ocean Rush çalışma adı | İlk mağaza kaydından önce |

## Kapsam

İlk hedef tek dalga parkurunda akıcı ve tekrarlanabilir sürüş. Sonraki hedef tek haritada bitmiş görsellik ve sesle oynanabilir demo. Yayın adayı için 3 dünya, 60 bölüm, 6 karakter, 12 tahta ve 12 numara birer kapasite tahminidir. Üretim hızına göre yeniden değerlendir.
