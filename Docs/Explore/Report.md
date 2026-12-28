# Keşif · 0.4.0 · 27 Aralık 2026

Ana menüde [Keşif](Explore.png) ekranını aç. Sol üst düğme hava durumunu, sağ üst düğme tüpü değiştirir. Sol ortadaki düğme güçler arasında geçiş yapar. Bir tur 60 oyun saniyesidir. Kullanılan dünya mağazada seçilen dünyadır.

## Tüp ve hava

İlk [tüp](NightBarrel.png) 40–98 metre arasında, devamı 140 metre arayla gelir. Girişte ortada kal ve yön parmağını aşağı çekerek sıçramayı önle. Duvar ve tavan kontrolü tahtayı ve baş hizasını kapsar. Kalkan duvara çarpmayı engellemez. Prototip isteğe bağlıdır. DEMO-011 telefon ölçümü bekliyor.

[Fırtınada](Storm.png) yağmur çizgileri iki yanda, [gecede](Night.png) parlayan planktonlar sürüş hattının dışında yoğunlaşır. Bunlar mevcut üç dünyaya uygulanabilen hava seçenekleri. Yeni kariyer bölümü eklenmedi.

## Kaydedilen ilerleme

- [Hayalet](Ghost.png) aynı sürümde ve aynı rota tohumunda bölümün en yüksek puanlı başarılı sürüşünü gösterir. Kayıt cihazda tutulur. Tahta konumu ve dönüşü örneklenir. Oyuncuyla çakıştığında siluet gizlenir. Keşif → Canlılar üzerinden kapatılabilir.
- Bir sürüşte iki yıldız kaplumbağayı, üç kombo beyaz yunusu ve 180 metre balinayı çağırır. Canlı yüzeye çıktığında keşif profile işlenir. OR-082 ölçümü: yunus 3 / 10 / 15 komboda, balina 180–242 m mesafe aralığında. Balina kombo sayısına bakmaz.
- Keşif rekoru ayrı tutulur. Kariyer, altın, XP, normal rekor ve görevler etkilenmez.

## Unity kontrolleri

128 EditMode testi geçti. Tüp sınırları, iç sürüş ve çarpma, tek kullanımlık iniş kalkanı, yıldız menzili, profil ve hayalet kayıtları sınandı. 60 saniyelik örnek kaydın tamamı 3.601 zaman noktasında karşılaştırıldı.

Sanal dokunmalarla aynı rotada her güç için 12 saniyelik girdi uygulandı. Sonuçlar tek bir otomatik sürücüye ait.

| Güç | Puan | Yıldız | Oyun süresi |
|---|---:|---:|---:|
| Mıknatıs, altın yıldız menzili 3 m | 900 | 7 | 12 sn |
| Tek sert iniş için kalkan | 780 | 3 | 12 sn |
| Havada %35 yavaşlama | 450 | 3 | 10,21 sn |

Kalkanı ayrıca iki kötü inişle sınadım. Yavaş çekimde oyun saati de yavaşlıyor. Güçlerin oyuncu deneyimine etkisi ve Android performansı fiziksel telefonda ölçülmedi.
