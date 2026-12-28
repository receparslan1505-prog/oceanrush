# Ocean Rush 0.10.0 · OR-048–067

27 Aralık 2026 · [Görev panosu](../AndroidRoadmap.md) · [Üreticiler, bağlantılar ve lisanslar](../../Assets/_OceanRush/Runtime/Resources/ReefCredits.txt)

## Telefonda nerelere bakmalı?

- Mağazada tahtayı döndür. Mevcut 12 gövdenin omuz eğrisi ve yüzgeç uzunluğu, açısı, taban genişliği ve geriye yatışı modele göre değişir. Sörfçülerin dinlenme pozları ve başarılı bitişteki kol hareketleri farklıdır.
- Keşif modunda sağ kırılma ve gündüz ile başla. İki yıldızdan sonra kaplumbağayı, üçlü kombodan sonra yakındaki yunusu izle. Ek yunuslar 10 ve 15 komboda belirir. OR-082 bu eşikleri oyun testiyle ölçtü: 2 / 9 / 14 komboda ilgili yunus kapalı, 3 / 10 / 15 ve üstünde açık. Yunuslar iniş hattının dışında kalır.
- İlk şelale yaklaşık 112. metrede sağ kıyıdadır. Turkuaz desen akıntı bölgesini gösterir. OR-067 işaretleme kapsamındadır, sürüklenme fiziği eklenmedi.
- 760 metrelik döngüde balinanın karşılaşma aralığı 180–242 m, orkanınki 485–547 m. Balina kombo eşiğine bağlı değildir. 179 m kapalı, 180 m açık, 242 m yeniden kapalıdır. Kayalar, tüp veya kamera bir canlıyı gizleyebilir.
- Gece denizanalarına, fırtınada martıların yönüne ve palmiyelerin hareketine bak. Mercan dünyasında dallı mercanlar bulunur.

## Modeller

On GLB dosyasından geometri ve malzemeler çıkarıldı. [Blender betiği](../../Tools/marine.py) kaynak dosyaları İndirilenler klasöründen okur. CC BY 4.0 üretici bilgileri GLB metadata alanlarından alındı. Oyun içinde Keşif → Canlılar → Kaynaklar yolundan ulaşılır. Kaynak animasyon klipleri kullanılmadı. Yüzgeçler, kuyruklar, kanatlar ve yapraklar oyun içinde hareket ediyor.

| Karşılaştırma | Sonuç |
|---|---|
| [Yunuslar 1](OceanLife-0a.png) ve [2](OceanLife-0b.png) | Akshat'ın 3.664 üçgenlik modeli yakın planda daha dolgun gövde ve göz ayrıntısı veriyor. nolanfa'nın 736 üçgenlik modeli daha hafif, renkli yan deseni ve daha keskin kıvrımıyla uzak sürü için seçildi. |
| [Köpek balığı ve kaplumbağa](OceanLife-2a.png) | Yanal kuyruk vuruşu, göğüs yüzgeci salınımı ve sığ su rotası. |
| [Balina ve martı](OceanLife-4a.png) | Seyrek geçiş ve rüzgârla dönen sürü. Orka, Akshat modelinden uyarlanmış bir varyanttır. |
| [İki balık](OceanLife-6a.png) | Batuhan13 ve GenEugene modelleri. Bazı balıklar tahtadan kaçarken yüzgeç açıp su dışına çıkar. |
| [İki palmiye](OceanLife-8a.png) | iGauravRajput ve Pixel_Monster modelleri aynı rüzgâr verisini kullanır. |

Vatoz ve denizanası oyun için üretildi. Kaya ve kamera kontrolleri yaklaşık hacimlere dayanır. Riskli konumlarda canlı gizlenir. Her karede kesintisiz rota garantisi yoktur.

## Unity kontrolleri

LivingChecks, test profilindeki 12 tahta ve 6 sörfçünün mağaza görünümünü kayıt ve yükleme sonrasında sürüş modeli ve malzemesiyle karşılaştırdı. Tamamı geçti. Ayrı sahne kontrollerinde ada merkezi canlılara kapalıydı, gece denizanası etkinleşti, şelale sahnede bulundu. Bunlar telefonda performans ölçümü değildir.

[Gündüz](OceanLife-bay.png) · [Gece](OceanLife-night.png) · [Şelale](OceanLife-falls.png)

Görüntüler geliştirme sırasında Unity kamerasından, son çalı, uçan balık yüzgeci ve şelale dokusu ayarlarından önce alındı.

Android ARM64 deneme paketi 0.10.0 (12) üretildi. APK v2 imzası doğrulandı. Sertifika 0.9.0 sürümüyle eşleşiyor.
