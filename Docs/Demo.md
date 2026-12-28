# Oynanabilir demo

[Panoya dön](../TASKS.md)

DEMO-001–004 için Unity içindeki kontroller tamamlandı. DEV-020 kapsamındaki fiziksel cihaz doğrulaması bekliyor. Görüntüler Unity kamerasından alındı.

- [x] **Codex** · **DEMO-001** Dalga çeşitlerini üret
  - Önkoşul · DEV-020
  - Kabul · Yumuşak, dik ve çift tepeli parkurlar sabit tohumla tekrar üretilebiliyor.
  - 26.12.2026 · Üç profil için tohum ve yüzey testleri geçti. [Yumuşak](DEV020/course-Rolling.png) · [Dik](DEV020/course-Steep.png) · [Çift tepe](DEV020/course-Twin.png)

- [x] **Codex + Astra** · **DEMO-002** Okyanus malzemesini geliştir
  - İsteğe bağlı Astra görüşü · Su ve köpük örneklerinde tahtanın siluetinin kaybolduğu yerleri belirle.
  - Önkoşul · DEMO-001
  - Kabul · Turkuaz derinlik, görüş açısına bağlı yansıma ve köpük üç kalite seviyesinde okunuyor.
  - 26.12.2026 · Aynı inişte yansıma, köpük ve tahta silueti incelendi. [Düşük](DEV020/water-0.png) · [Orta](DEV020/water-1.png) · [Yüksek](DEV020/water-2.png)

- [x] **Codex** · **DEMO-003** Sörfçü animasyonlarını bağla
  - Önkoşul · DEV-020
  - Kabul · Diz, ayak, ağırlık aktarımı ve havalanma geçişleri yakından incelendi.
  - 26.12.2026 · 588 örnekte ayaklar sabit kaldı. Yakın çekimde diz ve gövde geçişleri incelendi. [Dönüş](DEV020/pose-carve.png) · [Kalkış](DEV020/pose-launch.png) · [İniş](DEV020/pose-landing.png)

- [x] **Codex** · **DEMO-004** Su izini ve batma sekansını ekle
  - Önkoşul · DEMO-002, DEMO-003
  - Kabul · Sıçrama, ayrılan tahta, baloncuk ve su altı sesi oynuyor, dokunarak geçilebiliyor.
  - 26.12.2026 · Play Mode içinde sesin başladığı ve sanal dokunuşla kesildiği doğrulandı. [Sıçrama](DEV020/splash.png) · [Batış](DEV020/dive.png)

- [x] **Codex** · **DEMO-005** Numaraları puanla
  - Önkoşul · DEMO-003
  - Kabul · Ön ve arka takla, 360 ve grab ancak tamamlanıp inilince puan veriyor.
  - 27.12.2026 · İki takla yönü, 360 ve grab için tamamlama ve iniş kontrol edildi. Geç başlayan 360 ve kısa grab puan vermedi.

- [x] **Codex + Astra** · **DEMO-006** Kombo ve rekorları ekle
  - İsteğe bağlı Astra görüşü · Örnek skorlarla aynı numarayı tekrarlamanın çeşitlilikten daha çok puan getirip getirmediğini kontrol et.
  - Önkoşul · DEMO-005
  - Kabul · Aynı hareketin getirisi azalıyor, düşüş seriyi bitiriyor ve kişisel rekor korunuyor.
  - 27.12.2026 · Art arda aynı hareketin bonusu yarıya, üçte bire ve dörtte bire düşüyor. Düşüşte seri sıfırlandı, önceki puan ve rekor korundu.
  - 28.12.2026 · OR-080 aynı kuralı EditMode 214/214 ile ölçtü. İlk kez tam puan, tekrar 1/2–1/4, farklı numara tam puan, düşüş sayacı sıfırlar. Ayrıntı [liman raporunda](Harbour/Report.md).

- [x] **Codex** · **DEMO-007** Yıldız rotalarını kur
  - Önkoşul · DEMO-001
  - Kabul · Güvenli ve riskli rota erişilebilir, aynı yıldız iki kez sayılmıyor.
  - 27.12.2026 · Altın rota 30, mercan rota 90 puan veriyor. Bir kapıdan tek yıldız alınabiliyor. [Rotalar](ParadiseBay/Bay.png)

- [x] **Codex** · **DEMO-008** Sonsuz parkuru oluştur
  - Önkoşul · DEMO-001, DEMO-007
  - Kabul · Zorluk artıyor, 100 sabit tohumda erişilebilir rota ve parça birleşimleri kontrol edildi.
  - 27.12.2026 · 100 tohumda 90 kapı için iki rotanın ayrı ayrı yanal erişimi ve 90 metrede bir yüzey sürekliliği sınandı. İlk riskli yıldız yaklaştırıldı. Ana dalga genliği ilk 1.200 metrede %65 artıyor.

- [x] **Codex + Astra** · **DEMO-009** Canlı çevreyi ekle
  - İsteğe bağlı Astra görüşü · Yunusların oyuncuya eşlik ederken iniş rotasını kapatmadığı iki düzen öner.
  - Önkoşul · DEMO-002, DEMO-006
  - Kabul · Balıklar oyuncudan uzaklaşıyor, ×10 komboda yunus eşlik ediyor, ×15'te çift sıçrama görülüyor.
  - 27.12.2026 · Yaklaşan sörfçüden uzaklaşan balıklar ve iki yanda yunuslar eklendi. [Çift sıçrama](ParadiseBay/Dolphins.png) ×15 sonrasında kaydedildi.

- [x] **Codex** · **DEMO-010** Ses ve dokunsal geri bildirim ekle
  - Önkoşul · DEMO-004, DEMO-006
  - Kabul · Hız, havalanma ve iniş ayırt ediliyor, titreşim ve müzik ayrı kapanıyor.
  - 27.12.2026 · Dalga izi, kalkış, yıldız ve iniş sesleri eklendi. Müzik ve titreşim tercihleri ayrı saklanıyor. Telefonda titreşim şiddeti değerlendirilmedi.

- [ ] **Codex** · **DEMO-011** İlk haritayı tamamla
  - Önkoşul · DEMO-008, DEMO-009, DEMO-010
  - Kabul · Paradise Bay'de üç dakikalık kesintisiz kayıt ve fiziksel cihaz performans raporu hazır.
  - 27.12.2026 · Kısmi. Builds/ParadiseBay.mp4 sessiz Unity kamera kaydı, 180 sn, 960×540, 20 kare/sn. Otomatik sürüşte 2.206,7 m, 59 yıldız ve ×43 seri. ADB cihaz listelemedi. [Cihaz ölçümü](ParadiseBay/Report.md) bekliyor.
