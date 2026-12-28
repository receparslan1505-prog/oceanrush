# Ocean Rush 0.9.0 · OR-023–047

27 Aralık 2026 · [Android görev planı](../AndroidRoadmap.md)

## Paradise Bay

Serbest veya Keşif ekranında sağ ya da sol kırılma ile oyna. İlk denemede tüpü kapalı tut. Altın yıldızlar ana hattı, mercan renkli yıldızlar alternatif hattı işaretler. 108. metrede adanın iki tarafından geçilebilir. Tüpü açınca ada kalkar. Kemer 180. metrede, mağara 234. metrede. Yerleşim 288 metrede bir tekrarlanır.

Çarpışma hesabı her fizik adımında önceki ve yeni tahta konumları arasını tarar. Kayalar yaklaşık eliptik hacimler kullanır. Sürtünmede hız %27 azalır ve yakın geçiş puanı verilmez. Temiz yakın geçişte kayayı geride bıraktıktan sonra bir kez 75 puan kazanırsın. Doğrudan çarparsan suya düşersin. Keşif'te yeniden dokun, Serbest'te otomatik yeniden başlatma da var. OR-079 bu dört sonucu EditMode'da ayırdı; ölçüm [liman raporunda](../Harbour/Report.md).

[Adanın yaklaşımı](Reef-84.png) · [Kemer](Reef-165.png) · [Mağara](Reef-222.png)

## Nitro ve güçler

Turkuaz kapsüller 15. metreden başlayarak 36 metre arayla gelir. Üç bölmeli NITRO düğmesine su üzerindeyken dokun veya klavyede N'ye bas. Solak ayarında düğme sola geçer. Normal hızlanma ve havada tahta tutuşu önceki hareket alanında kalır. II düğmesi sürüşü duraklatır.

| Güç | Etki |
|---|---|
| Nitro | 1 kademe, 1,45 saniye, en fazla 27 m/sn |
| Süper nitro | 3 kademe doluyken hepsini kullanır, 2,6 saniye, en fazla 32 m/sn |
| Mıknatıs | 14 saniye, altın yıldız menzili 3 m, kapsül menzili 3,25 m |
| Denge | 10 saniye, iniş hatasını 9° azaltır. Son anda kurtarma penceresi 40° üzeri ile 49° arasıdır. |
| Kombo | 8 saniye, serinin ikinci ve sonraki inişlerinde çift puan |
| Kalkan | Bir kayayı veya bir sert inişi kurtarır. Tüp duvarına karşı korumaz. |

Nitro bittiğinde 0,65 saniye bekleme uygulanır. Keşif'te seçilen süreli güç her dört kapsülde yenilenir. Düşüşte rezerv silinir.

## Sörfçüler

[Kai](Lineup-1.png) için Blender'da mevcut dokuyu yeni UV adalarına aktardık. Üçgen sayısı 35.354 olarak kaldı. Ayrık tepe sayısı 92.613'ten 26.346'ya düştü ve 16 bit indeks kullanılıyor. Kaynaklar Art/KaiSource altında. Yeniden üretmek için Blender'da Tools/kai_atlas.py çalıştırılır. Avuçlar ve parmaklarla birlikte 25 eklem var. [Ön tutuş](Grip-False.png) ve [arka tutuş](Grip-True.png) tahta genişliğine göre ayarlanır.

Diğer beş karakter prosedürel modellerdir. [Maya](Lineup-0.png) topuzlu, [Lena](Lineup-2.png) kısa bukleli, [Deniz](Lineup-3.png) siperlikli, [Nora](Lineup-4.png) örgülü ve [Atlas](Lineup-5.png) geniş omuzlu. Dönüş ivmesi ağırlık aktarımına yansır. Sert inişlerde denge düzeltme, düşüşte kolların açılması ve suya batış ayrı işlenir.

## Kısa kontrol

Unity Play Mode içinde CourseChecks çalıştı. İki rotada iki kırılma yönünün 9 ve 32 m/sn hızlarında yıldızlar arası açıklığı ve yanal hız gereksinimi denetlendi. Bu geometrik bir kontroldür. Nitrosuz yönlendirmeyle 255 metreye kadar sürüş yapıldı. Doğrudan çarpma, sürtünme, tek ödül, kalkan, rezerv sınırı, tekrar kullanım beklemesi, duraklatma ve yeniden başlatma kontrolleri geçti.

Kai'nin iki ayağının taban yüksekliği üç yön girdisinde hedefin 1,2 cm toleransı içindeydi. İlk tahtada el hedefine en yakın model noktası iki tutuşta 1,91 ve 1,95 cm uzaklıktaydı. Görüntüler Unity kamerasından alındı. Telefon performansı, gerçek dokunma, titreşim ve tüm tahta kombinasyonları son test turuna bırakıldı.

Android ARM64 deneme paketi 0.9.0 (11) üretildi. APK v2 imzası doğrulandı. Sertifika 0.8.0 sürümüyle eşleşiyor.
