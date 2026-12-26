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

- [ ] **Codex** · **DEMO-005** Numaraları puanla
  - Önkoşul · DEMO-003
  - Kabul · Ön ve arka takla, 360 ve grab ancak tamamlanıp inilince puan veriyor.

- [ ] **Codex + Astra** · **DEMO-006** Kombo ve rekorları ekle
  - İsteğe bağlı Astra görüşü · Örnek skorlarla aynı numarayı tekrarlamanın çeşitlilikten daha çok puan getirip getirmediğini kontrol et.
  - Önkoşul · DEMO-005
  - Kabul · Aynı hareketin getirisi azalıyor, düşüş seriyi bitiriyor ve kişisel rekor korunuyor.

- [ ] **Codex** · **DEMO-007** Yıldız rotalarını kur
  - Önkoşul · DEMO-001
  - Kabul · Güvenli ve riskli rota erişilebilir, aynı yıldız iki kez sayılmıyor.

- [ ] **Codex** · **DEMO-008** Sonsuz parkuru oluştur
  - Önkoşul · DEMO-001, DEMO-007
  - Kabul · Zorluk artıyor, 100 sabit tohumda erişilebilir rota ve parça birleşimleri kontrol edildi.

- [ ] **Codex + Astra** · **DEMO-009** Canlı çevreyi ekle
  - İsteğe bağlı Astra görüşü · Yunusların oyuncuya eşlik ederken iniş rotasını kapatmadığı iki düzen öner.
  - Önkoşul · DEMO-002, DEMO-006
  - Kabul · Balıklar oyuncudan uzaklaşıyor, ×10 komboda yunus eşlik ediyor, ×15'te çift sıçrama görülüyor.

- [ ] **Codex** · **DEMO-010** Ses ve dokunsal geri bildirim ekle
  - Önkoşul · DEMO-004, DEMO-006
  - Kabul · Hız, havalanma ve iniş ayırt ediliyor, titreşim ve müzik ayrı kapanıyor.

- [ ] **Codex** · **DEMO-011** İlk haritayı tamamla
  - Önkoşul · DEMO-008, DEMO-009, DEMO-010
  - Kabul · Paradise Bay'de üç dakikalık kesintisiz kayıt ve fiziksel cihaz performans raporu hazır.
