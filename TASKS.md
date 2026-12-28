# Ocean Rush görev panosu

Kutular yalnızca bağlı listelerde tutulur. Sıra numarası önceliği, Önkoşul alanı bağımlılığı gösterir. iOS beklemede. [Android kalite planı · 113 görev](Docs/AndroidRoadmap.md) · [İndirme listesi](Docs/AndroidAssets.md).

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

- **Sıradaki iş** [OR-090 · Son hareket tekrarını dene](Docs/AndroidRoadmap.md). S22 erişildiğinde [BUGFIX-020](Docs/Bugfix.md) paralel ilerler. Aşağıdaki sayılar önceki panoya aittir.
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
| 28.12.2026 | OR-075 | Unity EditMode | [164/164, seri 0/3/6 hız 11,27 / 13,55 / 15,83 m/s](Docs/Harbour/Report.md) | OR-076 |
| 28.12.2026 | OR-076 | Unity EditMode | [173/173, 15 numara tablosu](Docs/Harbour/Report.md) | OR-077 |
| 28.12.2026 | OR-077 | Unity EditMode | [182/182, havada zincir](Docs/Harbour/Report.md) | OR-078 |
| 28.12.2026 | OR-078 | Unity EditMode | [200/200, 40–49° denge penceresi](Docs/Harbour/Report.md) | OR-079 |
| 28.12.2026 | OR-079 | Unity EditMode | [208/208, yakın geçiş 75 ve tüp 250–600](Docs/Harbour/Report.md) | OR-080 |
| 28.12.2026 | OR-080 | Unity EditMode | [214/214, tekrar 1/2–1/4](Docs/Harbour/Report.md) | OR-081 |
| 28.12.2026 | OR-081 | Unity EditMode | [220/220, rekor sırasında kontrol açık](Docs/Harbour/Report.md) | OR-082 |
| 28.12.2026 | OR-082 | Unity EditMode | [227/227, yunus 3/10/15 ve balina 180–242 m](Docs/Harbour/Report.md) | OR-083 |
| 28.12.2026 | OR-083 | Unity EditMode | [234/234, lobby alt sayfa kamerası taban pozda kalır](Docs/Harbour/Report.md) | OR-084 |
| 28.12.2026 | FIX-01–08 ve OR-089 | Unity EditMode ve Android emülatörü | [242/242, Kariyer 01 dönüşü ve sonuç bilgisi, Keşif 392 m](Docs/Fixes/Report.md) | OR-084 |
| 28.12.2026 | OR-102–OR-105 ve OR-111 | Unity EditMode ve Android emülatörü | [Birleştirme sonrası 273/273](Docs/Social/Report.md), [ses katmanlarında hata yok](Docs/Audio/Report.md). OR-104 sahip kararları açık | OR-084 |
| 28.12.2026 | FIX-09–16 ve QA-2 | Unity EditMode ve Android emülatörü | [286/286, 0.12.0 (14), seri göstergesi, yükleme ekranı, ters 360 ve 540](Docs/Fixes/Report.md) | OR-084 |
| 28.12.2026 | OR-100, OR-101, OR-112 | Unity EditMode ve Android 17 emülatörü | [436/436, eski hedefler, günlük seri, Gümüş kupa ve tek ödeme](Docs/Challenges/Report.md) · [Yarım tur ve balina görüşü](Docs/Fixes/Report.md) | OR-084 |
| 28.12.2026 | OR-109, OR-110 hazırlığı | Unity EditMode, APK manifesti, emülatör | [Kaynaklar ve yerel günlük bağlandı, kontrol listesi hazır](Docs/Release/Report2.md) | Sahip kararı ve internet izni denetimi |
| 28.12.2026 | OR-113 | Python ve Android 17 emülatörü | [9/9 test, w03 APK ile 11/11 adım, dört yeni tur raporu, sıfır çökme ve istisna](Docs/Release/Report2.md) | OR-084 |
| 28.12.2026 | OR-084–OR-088 ve OR-093 | Unity EditMode ve Android 17 emülatörü | [545/545, sörfçü kartı, ataletli tahta, kariyer haritası, kontroller ve sonuç kamerası](Docs/Menus/Report2.md) · [Uzak ödüller ve 62/62 bölüm denetimi](Docs/Quality/Report.md) · Regresyon 11/11 | OR-090 |
