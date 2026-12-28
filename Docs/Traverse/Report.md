# Ocean Rush 0.8.0 · OR-003–022

27 Aralık 2026 · [Android planı](../AndroidRoadmap.md)

Keşif ekranında önce Sağ kırılma, Dik ve Gündüz ayarlarını dene. Sol parmakla yukarı ve aşağı kaydırarak dalga yüzündeki yüksekliği değiştir. Yana güçlü bir hareketle açık suya çık, sonra dalgaya dön. Hız ve açı uyduğunda tahta yeniden dalgaya tutunur. Dalga kendiliğinden sıçratmaz. Bırakarak sıçrama ayarında tepeye yaklaşırken sağ parmağını kaldır.

Serbest ve Keşif yeni sürüşü kullanır. Karşılaştırma için Keşif ekranında Klasik seçilebilir. Paradise Bay'de yıldızlar iki hattı işaretler. Kayalar henüz sürüşü bitirmez. Ada çevresinde yol seçimi OR-023, kıyı çarpışma hacimleri OR-026 kapsamındadır.

## Kısa Unity kontrolü

[Kaydedilen iki parmak girdisi](../RideReference/touches.csv) üç kez aynı zamanlamayla oynatıldı. Bunlar simülasyon süreleridir.

| Rota | 60 saniyede mesafe | Sıçrama |
|---|---:|---:|
| Klasik | 569,02 m | 1 |
| Sağ kırılma | 673,69 m | 0 |
| Sol kırılma | 680,66 m | 0 |

İki yönde ayrılma ve yeniden yakalama kontrolü geçti. Her görüntü senaryosunda 11,5 saniye boyunca tahta yüksekliği, düşme, istemsiz uçuş ve kamera kadrajı kontrol edildi. Kadraj testi kayaların görüşü kapatmadığını garanti etmez. Fiziksel cihaz, performans ve kapsamlı oynanış testleri bekliyor.

| Dalga | Gündüz, sağ | Fırtına, sol |
|---|---|---|
| Yumuşak | [Görüntü](Line-Rolling-0-22.png) | [Görüntü](Line-Rolling-1-22.png) |
| Dik | [Görüntü](Line-Steep-0-22.png) | [Görüntü](Line-Steep-1-22.png) |
| Çift tepe | [Giriş](Line-Twin-0-22.png) · [Devam](Line-Twin-0-62.png) | [Giriş](Line-Twin-1-22.png) · [Devam](Line-Twin-1-62.png) |

Kaya modelleri Poly Haven [Coast Rocks 02](https://polyhaven.com/a/coast_rocks_02) ve [Coast Rocks 05](https://polyhaven.com/a/coast_rocks_05) (CC0). Blender ile model başına yaklaşık 3.600 üçgen ve 1K dokuya indirildi.

Android ARM64 APK üretildi. Sürüm kodu 10. APK v2 imzası doğrulandı ve sertifika 0.7.0 ile eşleşti.
