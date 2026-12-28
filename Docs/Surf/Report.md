# Ocean Rush 0.5.0 · 27 Aralık 2026

[Görevler](../Bugfix.md) · [Önceki oyun görüntüleri](../Explore/Report.md) · [Eski mağaza](../Career/SunsetShop.png)

## Telefonda deneyebileceğin değişiklikler

Mağazada ürünün üzerine basıp yatay sürükle. Sörfçü veya tahta döner. × ile çıkınca satın alınmamış önizleme kapanır. Seçim ve bakiye korunur. Sahnedeki modeller kodla üretiliyor. 0.4.0 ürün kimlikleri değişmedi. Dışarıdan model veya doku eklenmedi.

[Sörfçü](Rider0.png) · [Tahta](Board2.png) · [Tahtanın arkası](Rotation1.png) · [Kıyı](Island0.png)

Sonsuz sürüşte açık denize ilerledikçe büyük dalgalar sıklaşıyor. Eğitimde sakin profil korunuyor. Sol başparmak yönü ve açıyı, sağ başparmak hızı ve numaraları yönetiyor. Solak seçeneği bölgeleri değiştirir. Bir hareket bittikten sonra parmağını kaldırıp yenisi için tekrar kaydır. Aynı harekete tek sıçramada iki kez puan verilmez. Art arda aynı hareketin katkısı yarıya, üçte bire ve dörtte bire düşer. OR-080 ölçümü [liman raporunda](Harbour/Report.md).

20° altındaki inişler hız serisini artırır. 20–40° arasında hız serisi bir basamak azalır. 40° üzeri başarısız inişte seri sıfırlanır. Keşif kalkanı etkinse ilk hatalı inişi kurtarır.

| Temiz iniş serisi | Bir saniye sonraki hız | Tahmini havada kalma | Farklı hareket sınırı |
|---:|---:|---:|---:|
| 0 | 11,27 m/s | 1,02 sn | 1 |
| 3 | 13,55 m/s | 1,26 sn | 2 |
| 6 | 15,83 m/s | 1,49 sn | 3 |

Hız deneyi 9 m/s başlangıç ve −0,28 sabit eğimle, güçlendirmesiz 120 adım üzerinden yapıldı. Uçuş süresi aynı yüksekliğe iniş varsayımıyla hesaplandı. Gerçek dalgada süre ve sığan hareket sayısı değişir. Hız üst sınırı 25 m/s.

28 Aralık 2026 · OR-075 aynı deneyi yineledi: 0 / 3 / 6 seride 11,27 / 13,55 / 15,83 m/s, 1,02 / 1,26 / 1,49 sn ve 1 / 2 / 3 hareket. 20–40° iniş seriyi bir basamak düşürünce 2 saniyelik hız 18,74 m/s’den 17,66 m/s’ye indi. Ayrıntı [Liman raporunda](../Harbour/Report.md).

## Görüntüler ve sınırlar

[Sonsuz sürüş](Swell.png) · [Deniz canlıları](Reef.png) · [Gece](Night.png) · [Düşüş](splash.png) · [Su altı](dive.png)

Görüntüler Unity Editörü içindeki test profilinden alındı. Sanat tarzı stilize 3D. Deniz tabanında kum ve mercan rengi kırılan ışın yönünden hesaplanıyor. Dalga köpüğü, su püskürmesi, kıyı ve bulut gölgeleri mobil çalışma için yaklaşık yöntemlerle üretiliyor. Köpek balığı çevresel bir canlı, çarpışma veya saldırı mekaniği yok.

Unity EditMode içinde 132 test geçti. 60 bölümün ana hedefleri otomatik sürücüyle denendi. 137 numaralı dik dalga rotasında 800–2400 m arasında 8.000 yüzey örneği −5,66 ile +6,95 m aralığında kaldı. Bu aralık tek bir dalganın yüksekliğini göstermiyor. Aynı kesitte eğitim profilinin en yüksek mutlak değeri 1,70 m.

Telefon bağlı olmadığı için Android oynanışı, farklı gerçek ekranlarda okunabilirlik, ısı, bellek, FPS ve yerinde güncelleme henüz doğrulanmadı. 0.4.0 hayaletleri sürüm eşleşmediğinden gösterilmez. Yeni başarılı sürüşler kaydedilir.

Sahne testinde üç sekmeden × ile çıkıldı. Ürünler ve bakiye korundu. İki önizleme sürüklendi. Altı sörfçüde toplam 252 ayak örneği alındı. Kıyı sıçramasının dünya koordinatındaki yüksekliği 0,24–3,82 m aralığında değişti.

## Önizleme galerisi

[Bay](Bay.png) · [Board0](Board0.png) · [Board1](Board1.png) · [Board10](Board10.png) · [Board11](Board11.png) · [Board2](Board2.png) · [Board3](Board3.png) · [Board4](Board4.png) · [Board5](Board5.png) · [Board6](Board6.png) · [Board7](Board7.png) · [Board8](Board8.png) · [Board9](Board9.png) · [dive](dive.png) · [Island0](Island0.png) · [Island1](Island1.png) · [Island2](Island2.png) · [Island3](Island3.png) · [Night](Night.png) · [Reef](Reef.png) · [Rider0](Rider0.png) · [Rider1](Rider1.png) · [Rider2](Rider2.png) · [Rider3](Rider3.png) · [Rider4](Rider4.png) · [Rider5](Rider5.png) · [Rotation0](Rotation0.png) · [Rotation1](Rotation1.png) · [splash](splash.png) · [Swell](Swell.png)
