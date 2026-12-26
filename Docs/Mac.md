# Mac ve iOS erken doğrulama

[Panoya dön](../TASKS.md)

- [ ] **Codex** · **IOS-001** Mac araçlarını doğrula
  - Önkoşul · DEV-001
  - Kabul · İşlemci, macOS, Xcode, iOS SDK ve ortak Unity editör sürümü kayıtlı.

- [ ] **Codex** · **IOS-002** Projeyi Mac'e taşı
  - Önkoşul · IOS-001, DEV-003, DEV-004
  - Kabul · Aynı revizyon temiz açıldı, eksik LFS dosyası veya paket hatası yok.

- [ ] **Codex** · **IOS-003** iOS Build Support ve profil ekle
  - Önkoşul · IOS-002
  - Kabul · Xcode projesi üretiliyor, kullanıcıya özel yollar depoya girmiyor.

- [ ] **Codex** · **IOS-004** İlk derlemeyi al
  - Önkoşul · IOS-003
  - Kabul · Xcode derlemesi başarılı, hedef ve imza durumu rapora işlendi.

- [ ] **Codex** · **IOS-005** iPhone testi yap
  - Önkoşul · IOS-004, DEV-019
  - Kabul · Fiziksel iPhone üzerinde çoklu dokunma, güvenli alan ve duraklatma doğrulandı.
