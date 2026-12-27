# Ocean Rush görev panosu

Kutular yalnızca bağlı listelerde tutulur. Sıra numarası önceliği, Önkoşul alanı bağımlılığı gösterir. Mac erişimi açıldığında iOS kolu ana sprintle paralel ilerleyebilir.

| Liste | Görev | Hedef |
|---|---:|---|
| [İlk Android prototipi](Docs/Sprint01.md) | 20 | DEV-001 – DEV-020 |
| [Mac ve iOS erken doğrulama](Docs/Mac.md) | 5 | IOS-001 – IOS-005 |
| [Oynanabilir demo](Docs/Demo.md) | 11 | DEMO-001 – DEMO-011 |
| [Kariyer ve ilerleme](Docs/Career.md) | 10 | GAME-001 – GAME-010 |
| [Görsellik ve sürüş](Docs/Bugfix.md) | 20 | BUGFIX-001 – BUGFIX-020 |
| [Kalite ve yayın](Docs/Release.md) | 7 | QA-001 – QA-007 |
| [İsteğe bağlı genişlemeler](Docs/Later.md) | 6 | EX-001 – EX-006 |

## Görev etiketleri

- **Codex** · Projeyi Codex'te aç, görevi uygula ve kabul ölçütünü kontrol et.
- **Codex + Astra** · Aynı proje içinde kal. İstersen görevin altındaki soruyla Astra'dan ikinci görüş al. Model seçicide Astra varsa oradan seçebilirsin. Etiket otomatik geçiş yapmaz ve ek onay gerektirmez.

Her görevde sohbet değiştirmeye gerek yok. Tasarım görüşü için ilgili kaydı, ekran görüntüsünü veya ölçümü kullan. Ayrı sohbette alınan kararları görev kimliğiyle birlikte Docs/Design.md içine kaydet. Test sonuçlarını ilgili görev altında tut.

## Çalışma düzeni

- **Sıradaki iş** [BUGFIX-020 · S22 performans karşılaştırması](Docs/Bugfix.md).
- İlk planda 44/59 tamamlandı (%74,6). Yeni listede 19/20 tamamlandı. Öneriler dahil toplam 63/79 (%79,7). DEV-020, DEMO-011 ve QA-001–003 için cihaz kontrolleri açık.
- Önkoşullar sağlandığında görevi al. Kabul ölçütünü doğrulamadan kutuyu kapatma.
- Her oturum sonunda ilgili görev altına tarih, yapılan değişiklik, cihaz veya test sonucu ve varsa engeli ekle. Sonraki adımı README.md içinde güncelle.
- İlk APK alınır ancak cihaz yoksa DEV-020 açık kalır. Derleme ve cihaz testi ayrı raporlanır.
- Yayın, ücretli varlık alımı ve dış servise yükleme ayrı kararlardır.

## Test kaydı biçimi

| Tarih | Görev | Ortam | Sonuç | Sonraki adım |
|---|---|---|---|---|
| 26.12.2026 | DEV-004 | Windows | Git main ve LFS hazır | DEV-001 |
| 26.12.2026 | DEV-001–005 | Unity 6000.7.1f1 · Android hedefi | EditMode 13/13 geçti | DEV-006 |
| 26.12.2026 | DEV-006–010 | Unity EditMode ve Play Mode | 21/21 geçti, 658 sabit ayak ölçümü | DEV-011 |
| 26.12.2026 | DEV-011–015 | EditMode, sanal dokunmatik ve Play Mode | 28/28 geçti, iki açı ve iki kalkış karşılaştırıldı | DEV-016 |
| 26.12.2026 | DEV-016–019 ve DEMO-001–004 | EditMode ve Play Mode | 44/44 geçti, 588 ayak ölçümü, 20 tekrar, ses ve sanal dokunma doğrulandı | DEMO-005 |
| 26.12.2026 | DEV-020 | Unity Android ARM64 | APK üretildi, imza doğrulandı. Cihaz bağlantısı yok | Fiziksel cihaz testi |
| 26.12.2026 | DEV-020 | Kullanıcının telefonu | Oyun açıldı, sorun bildirilmedi | Sürüş, düşüş, yeniden başlama ve arka plandan dönüş teyidi |
| 27.12.2026 | DEMO-005–010 ve GAME-001–003 | EditMode ve Play Mode | İlk beş bölümün ana hedefleri geçti, kayıt kurtarma sınandı | GAME-004 |
| 27.12.2026 | DEMO-011 | Unity kamera kaydı | [180 sn sürüş](Docs/ParadiseBay/Report.md) tamamlandı | Telefon performans ölçümü |
| 27.12.2026 | GAME-004–010 | Unity | [60 bölüm, koleksiyon ve modlar](Docs/Career/Report.md) | QA-001–003 için Android cihaz |
| 27.12.2026 | EX-001–005 | Unity | [Keşif ve hayalet sürüş](Docs/Explore/Report.md) · 128/128 | Cihaz ve yayın kontrolleri |
| 27.12.2026 | BUGFIX-001–013 | Unity EditMode ve Play Mode | [132 test, 18 model, 252 ayak kontrolü](Docs/Surf/Report.md) | BUGFIX-014 |
| 27.12.2026 | BUGFIX-014–019 | Unity EditMode ve Play Mode | [139 test ve gece tüpü](Docs/Technique/Report.md) | BUGFIX-020 · S22 |
