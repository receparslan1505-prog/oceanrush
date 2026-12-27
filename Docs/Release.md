# Kalite ve yayın

[Panoya dön](../TASKS.md)

- [ ] **Codex** · **QA-001** Performans tabanı çıkar
  - Önkoşul · DEV-020
  - Kabul · Cihaz modeli, FPS, kare süresi, bellek, ısı ve başlangıç süresi kaydedildi.
  - 27.12.2026 · Ölçüm kodu hazır. ADB cihaz listesi boş. [Cihaz testi planı](Career/Report.md). [0.4.0 ve 0.6.0 karşılaştırması](Technique/Report.md) için veriler bekleniyor.

- [ ] **Codex** · **QA-002** Mobil optimizasyon yap
  - Önkoşul · QA-001, DEMO-011
  - Kabul · S22 için 60, düşük kalite için 30 FPS hedefi 30 dakikalık koşuda ölçüldü, sapmalar listelendi.
  - 27.12.2026 · 30 FPS seçeneği, daha düşük su ayrıntısı, uzak kıyı modeli ve p95 kare süresi kaydı eklendi. S22 üzerinde iki ayrı 30 dakika ölçümü bekliyor.

- [ ] **Codex** · **QA-003** Yaşam döngüsü ve kayıt regresyonu yap
  - Önkoşul · GAME-006
  - Kabul · Çevrimdışı açma, süreç sonlandırma, ekran kilidi ve güncellemede ilerleme korunuyor.
  - 27.12.2026 · Duraklama ve çıkışta kayıt eklendi. Profil geçişi ve kurtarma testleri geçti. Android üzerinde kilit, süreç ölümü, çevrimdışı açılış ve güncelleme doğrulanmadı.

- [ ] **Codex + Astra** · **QA-004** İsim, lisans ve gelir kararlarını kapat
  - İsteğe bağlı Astra görüşü · İsim ve gelir seçeneklerini karşılaştır. Nihai kararları proje sahibine bırak.
  - Önkoşul · GAME-006
  - Kabul · Kimlikler, varlık izinleri, veri akışları ve gelir kararı belgeye işlendi.

- [ ] **Codex** · **QA-005** Android adayı üret
  - Önkoşul · QA-002, QA-003, QA-004, GAME-010
  - Kabul · İmzalı AAB dahili testte doğrulandı, anahtarlar depo dışında.

- [ ] **Codex** · **QA-006** iOS adayı üret
  - Önkoşul · QA-002, QA-003, QA-004, GAME-010, IOS-005
  - Kabul · Arşiv ve TestFlight testi doğrulandı.

- [ ] **Codex** · **QA-007** Yayın değerlendirmesi yap
  - Önkoşul · QA-005, QA-006
  - Kabul · Platform bazında hatalar, ekran görüntüleri ve mağaza beyanları incelendi. Yayın ayrı onay bekliyor.
