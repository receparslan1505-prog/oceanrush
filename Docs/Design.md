# Oynanış kararları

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

## Bekleyen kararlar

| Karar | Denenecek seçenekler | Karar zamanı |
|---|---|---|
| Gelir | Reklamsız çevrimdışı prototip, satış ve reklam kararı açık | Yayın öncesi |
| Kalıcı isim ve uygulama kimliği | Ocean Rush çalışma adı | İlk mağaza kaydından önce |

## Kapsam

İlk hedef tek dalga parkurunda akıcı ve tekrarlanabilir sürüş. Sonraki hedef tek haritada bitmiş görsellik ve sesle oynanabilir demo. Yayın adayı için 3 dünya, 60 bölüm, 6 karakter, 12 tahta ve 12 numara birer kapasite tahminidir. Üretim hızına göre yeniden değerlendir.
