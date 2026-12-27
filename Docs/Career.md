# Kariyer ve ilerleme

[Panoya dön](../TASKS.md)

- [x] **Codex** · **GAME-001** Veri tabanlı bölüm yapısı kur
  - Önkoşul · DEMO-011
  - Kabul · Kod değişmeden rota, süre ve üç hedef tanımlanabiliyor.
  - 27.12.2026 · BayLevels.json üzerinden tohum, rota genişliği, dalga, süre, ipucu ve üç hedef yükleniyor. Unity testleri beş tanımı okudu.

- [x] **Codex + Astra** · **GAME-002** Eğitim ve ilk beş bölümü hazırla
  - İsteğe bağlı Astra görüşü · İlk beş bölümde her seferinde tek beceri öğreten bir sıra öner.
  - Önkoşul · GAME-001
  - Kabul · Yeni oyuncu yön, kalkış, takla ve inişi sırayla uyguluyor.
  - 27.12.2026 · Unity otomatik sürüşü beş bölümün ana hedefini sırayla tamamladı. [Bölüm sonuçları](ParadiseBay/Report.md). Yeni oyuncuyla kullanılabilirlik testi yapılmadı.

- [x] **Codex** · **GAME-003** Kayıt sistemini ekle
  - Önkoşul · GAME-001
  - Kabul · Sürüm geçişi, kesilen kayıt ve yedekten dönüş testleri geçti.
  - 27.12.2026 · Profil v1 → v2 geçişi, yarım geçici dosya, ana dosyanın kaybı ve bozuk dosyadan yedeğe dönüş geçti.

- [x] **Codex + Astra** · **GAME-004** Altın, XP ve bölüm yıldızlarını ayır
  - İsteğe bağlı Astra görüşü · Örnek ödüllerle ilk tahtayı açmak için gereken süreyi karşılaştır.
  - Önkoşul · GAME-003
  - Kabul · Yeniden açılan sonuç ekranı ödülü iki kere vermiyor.
  - 27.12.2026 · Altın, XP ve bölüm yıldızları ayrı saklanıyor. Aynı sürüşü yeniden işleme testi geçti.

- [x] **Codex** · **GAME-005** Karakter, tahta ve harita kilitlerini uygula
  - Önkoşul · GAME-004
  - Kabul · Yetersiz bakiye, satın alma, seçme ve yeniden açma testleri geçti.
  - 27.12.2026 · Yetersiz altın, seçme ve tekrar yükleme sınandı. İki dünya menüden sanal dokunmayla satın alındı.

- [x] **Codex** · **GAME-006** Menü ve ayarları tamamla
  - Önkoşul · GAME-002, GAME-005
  - Kabul · Kariyer, sonsuz, sonuç, solak modu ve hassasiyet TR ve EN çalışıyor.
  - 27.12.2026 · Menüde dil, solak modu, hassasiyet, ses, titreşim ve kalite değiştirildi. Kariyer ve sonsuz geçişleri sınandı.

- [x] **Codex** · **GAME-007** Görev ve başarımları ekle
  - Önkoşul · GAME-004
  - Kabul · Günlük, haftalık ve kalıcı hedeflerde ödül bir kez veriliyor.
  - 27.12.2026 · Günlük ve haftalık dönemler UTC üzerinden hesaplanıyor. Tekrar ödül ve kalıcı başarı testleri geçti.

- [x] **Codex** · **GAME-008** İçerik üretim süresini ölç
  - Önkoşul · GAME-006
  - Kabul · Birinci dünya 20 bölümle oynandı, sonraki dünyaların kapsamı kayıtlı.
  - 27.12.2026 · İlk 20 ana hedef Play Mode içinde sırayla tamamlandı. [Süre ve kapsam](Career/Report.md).

- [x] **Codex + Astra** · **GAME-009** Yeni dünyaları ve koleksiyonu üret
  - İsteğe bağlı Astra görüşü · Üç dünyanın rota ve risk açısından nasıl ayrışacağını öner.
  - Önkoşul · GAME-008
  - Kabul · Sunset Coast ve Coral Kingdom farklı oynanış sunuyor, onaylanan içerik listesi test edildi.
  - 27.12.2026 · Üç dünyada 60 ana hedef otomatik sürüşle geçildi. Altı sörfçü ve 12 tahta ortak modellerin varyantları. Kapsam prototip için seçildi.

- [x] **Codex + Astra** · **GAME-010** Ek modları değerlendir
  - İsteğe bağlı Astra görüşü · Test sonuçlarına göre hangi ek modun ilk sürüme girmeye değer olduğunu değerlendir.
  - Önkoşul · GAME-007, GAME-009
  - Kabul · Zamana karşı ve serbest sürüş denendi, yayın kapsamı belirlendi.
  - 27.12.2026 · 60 saniye modu bitişi ve 62 saniyeyi aşan serbest sürüş sınandı. İkisi de test sürümünde açık.
