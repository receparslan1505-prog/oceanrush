# Android · Ocean Rush kalite planı

27 Aralık 2026 · [Pano](../TASKS.md) · [İndirmeler](AndroidAssets.md) · [Kararlar](Design.md)

**Sıradaki görev OR-090.** [OR-084–087 · Menü ve kontroller](Menus/Report2.md) · [OR-068–083 · Liman, keşif ve numaralar](Harbour/Report.md) · [OR-048–067 · Koleksiyon, canlılar ve kıyılar](Living/Report.md) · [OR-023–047 · Koy, nitro ve sörfçüler](Course/Report.md) · [OR-001 ve OR-002](RideReference/Report.md) · [OR-003–022 ve Unity kontrolleri](Traverse/Report.md). Referans sürüm 0.7.0 (a832ae3). iOS beklemede.

Kesin kararlar dinamik kamera, dalgadan bağımsız rota seçimi ve gerçekçi görünümle eğlenceli güçler. Sayılar, kombo eşikleri ve içerik adetleri öneridir. Tam açık dünya şimdilik kapsam dışı. Eski görevlerde mevcut olan özellikleri önce denetle ve yalnız eksikleri geliştir.

İlk kabul turunda oyuncu dalgayı takip eder, bir dalgayı altından geçirir, açık suya çıkar, diğer dalgaya döner. Kamera geçişlerinde yön tersine dönmez ve tahta kendiliğinden sıçramaz. Koy denemesinde iki yol da nitrosuz geçilebilir, doğrudan çarpışma sürüşü bitirir.

Her aşamada oyun içi kayıt, test sonucu ve Android deneme APK'sı hazırla. S22 erişildiğinde eski BUGFIX-020 ve QA-001–003 ile birlikte ölçümleri erkenden başlat. Görsel kaliteyi ve FPS'i ayrı değerlendir. Yayın ve ücretli servis kararlarını otomatik uygulama.

## 1. Sürüş ve kamera

- [x] **OR-001** 0.7.0 referans rotasını ve dokunma girdilerini kaydet, yeni sürüşü ayrı ayarla aç
- [x] **OR-002** Dalga tepesinin yerel doğrultusunu ve açık yüz yönünü hesapla
- [x] **OR-003** Başlangıç rotasını dalga boyunca çapraz kur, iki kırılma yönünü dene
- [x] **OR-004** Sol parmakla dalga yüzünde yükselme ve alçalma sağla
- [x] **OR-005** Açık suya çıkış ve geri dönüşte hızı kesintisiz taşı
- [x] **OR-006** Yakalanmayan dalgayı tahtanın altından geçir, otomatik sıçramayı engelle
- [x] **OR-007** Yeni dalgayı hız ve açı uyumuyla yakalat
- [x] **OR-008** Dalga yüzünde yandan, açık suda arkadan çapraz kamera uygula
- [x] **OR-009** Kamera geçişinde ufku, kontrol yönünü ve ilerideki engel görüşünü koru
- [x] **OR-010** Paradise Bay'de 60 saniyelik iki rota, iki başparmak ve eski sürüş karşılaştırması yap

## 2. Dalga ve su

- [x] **OR-011** Dalga gruplarını farklı yükseklik ve aralıklarla üret
- [x] **OR-012** Yüzey eğimini ve tahta temasını aynı örnekten hesapla
- [x] **OR-013** Dalga tepesini öne yatır, kırılmayı yüz boyunca ilerlet
- [x] **OR-014** Köpüklü bölge ile sürülebilir yüzü ayır
- [x] **OR-015** Tüpün iç boşluğunu ve giriş sınırını eşleştir
- [x] **OR-016** Tüp çıkışı ile kapanma tehlikesini önceden göster
- [x] **OR-017** Rüzgâr serpintisini tepe hızına bağla
- [x] **OR-018** Tahta dönüşünde yönlü iz ve sıçrama üret
- [x] **OR-019** Batışta ışık, kabarcık ve kısa kamera damlası ekle
- [x] **OR-020** Üç dalga şiddetinde, iki hava durumunda temas ve görünürlük testi yap

## 3. Koylar ve çarpışma

- [x] **OR-021** Paradise Bay için ana ve alternatif rotayı çiz
- [x] **OR-022** Kaya ve adacıkları oynanabilir alana yerleştir
- [x] **OR-023** Sağından ve solundan geçilebilen ada oluştur
- [x] **OR-024** Dar geçitlerde çıkış çizgisini görünür tut
- [x] **OR-025** Kaya kemeri ve mağara geçişini dene
- [x] **OR-026** Görünen kıyıya uyan basit çarpışma hacimleri kur
- [x] **OR-027** Yüksek hızda kayanın içinden geçmeyi önle
- [x] **OR-028** Doğrudan çarpmada düşüş, batış ve yeniden deneme uygula
- [x] **OR-029** Sürtünme ile yakın geçişi ayır, bonusu tek kez ver
- [x] **OR-030** Tüm rotaları nitrosuz ve en yüksek hızda geçilebilirlik için denetle

## 4. Nitro ve güçler

- [x] **OR-031** Nitro kapsülü ve toplama tepkisi tasarla
- [x] **OR-032** Üç kademeli rezervi sürüş ekranında göster
- [x] **OR-033** Sağ başparmakla oyuncu istediğinde nitroyu çalıştır
- [x] **OR-034** Mevcut hızlanma, tahta tutuşu ve nitro girdilerini ayır
- [x] **OR-035** Hız artışına kamera, köpük, ses ve titreşim bağla
- [x] **OR-036** Mıknatıs, denge ve kombo çarpanı sürelerini dengele
- [x] **OR-037** Tek çarpışmalık kalkan ile süper nitroyu sınırla
- [x] **OR-038** Seri toplama, duraklatma, düşüş ve tekrar testlerini yap

## 5. Karakter ve tahta

- [x] **OR-039** Kai'nin yakın plan cilt ve giysi hatalarını düzelt
- [x] **OR-040** UV dikişlerinin mobil maliyetini azalt
- [x] **OR-041** El ve parmak iskeletini iyileştir
- [x] **OR-042** Tahta tutuşunda el temasını sabitle
- [x] **OR-043** Diz ve ayak temasını yeni eğimlerde doğrula
- [x] **OR-044** Ağırlık aktarımını dönüş kuvvetine bağla
- [x] **OR-045** Denge kurtarma ve düşüş hareketlerini ayır
- [x] **OR-046** Saç ve ıslak kumaş tepkisi ekle
- [x] **OR-047** Altı sörfçü için farklı siluetler tasarla
- [x] **OR-048** On tahta için farklı gövde ve yüzgeç formu oluştur
- [x] **OR-049** Karaktere özel duruş ve kutlama ekle
- [x] **OR-050** Mağaza ile sürüşte model, kayıt ve malzeme eşleşmesini denetle

## 6. Deniz yaşamı

- [x] **OR-051** İki yunusu yakın plan ve hareket kalitesinde karşılaştır
- [x] **OR-052** Kombo ile oyuncunun yanına yunus çağır
- [x] **OR-053** Sıçrayış ve suya dönüşü yerel yüzeye bağla
- [x] **OR-054** Balık sürüsünü tahtadan kaçır
- [x] **OR-055** Köpek balığının kuyruk ve yüzgeç hareketini düzenle
- [x] **OR-056** Kaplumbağa ve vatoza sığ su rotaları ver
- [x] **OR-057** Balina ve orka karşılaşmalarını seyrekleştir
- [x] **OR-058** Uçan balık ve gece denizanası ekle
- [x] **OR-059** Martı sürüsünü rüzgâra bağla
- [x] **OR-060** Hayvanların kayaya girmesini ve oyuncunun görüşünü kapatmasını önle

## 7. Dünya ve keşif

- [x] **OR-061** Palmiye ve yaprakları rüzgâra bağla
- [x] **OR-062** Kıyı bitki örtüsünü çeşitlendir
- [x] **OR-063** Uzak dağlarda katman ve atmosfer derinliği oluştur
- [x] **OR-064** Islak kum ve kıyı köpüğünü eşleştir
- [x] **OR-065** Kayaya çarpan dalganın serpintisini zamanla
- [x] **OR-066** Mercan ve su altı ışığını geliştir
- [x] **OR-067** Şelale ve akıntı bölgelerini işaretle
- [x] **OR-068** İskele, şamandıra ve tekne rotaları yerleştir
- [x] **OR-069** Deniz fenerini açık sudan görünen yön işareti yap
- [x] **OR-070** Gün batımı, kapalı hava ve gece geçişlerini dene
- [x] **OR-071** Açık denizde isteğe bağlı keşif noktası ve koya dönüş yönü ekle
- [x] **OR-072** Keşif ilerlemesini kaydet, sonsuz mod ve kariyerden ayır

## 8. Beceri ve kombo

- [x] **OR-073** İniş açısını yerel dalga yüzüne göre puanla
- [x] **OR-074** Kusursuz inişte isteğe bağlı kısa yavaşlama ekle
- [x] **OR-075** Seri inişte hız akışını dengele
- [x] **OR-076** On beş numaranın girdi ve puan tablosunu oluştur
- [x] **OR-077** Havada dönüş ve tutuş zincirini doğrula
- [x] **OR-078** Son anda denge kurtarma penceresini ayarla
- [x] **OR-079** Riskli geçiş ve tüp puanını dengele
- [x] **OR-080** Tekrarlanan numaranın kazancını azalt
- [x] **OR-081** Rekor kamerasının kontrolü engellemesini önle
- [x] **OR-082** Yunus ve balina kombo eşiklerini oyun testiyle ayarla

## 9. Menüler ve öğretim

- [x] **OR-083** Hareketli ana menü oluştur
- [x] **OR-084** Sahilde karakter seçimini geliştir · [Menü bağlantıları](Menus/Report2.md)
- [x] **OR-085** Tahta inceleme ve döndürme ekle · [Menü bağlantıları](Menus/Report2.md)
- [x] **OR-086** Harita önizlemesini gerçek rotadan üret · [Menü bağlantıları](Menus/Report2.md)
- [x] **OR-087** Yarı saydam kontrolleri ve güvenli alanı düzenle · [Menü bağlantıları](Menus/Report2.md)
- [x] **OR-088** Yıldız ve altınların uzaktan ayırt edilmesini sağla · [Kalite raporu](Quality/Report.md)
- [x] **OR-089** Sonuç ekranında iniş açısı ve kayıp nedenini göster · [FIX-05 doğrulaması](Fixes/Report.md)
- [ ] **OR-090** Son hareket tekrarını dene
- [ ] **OR-091** Rozetler ve kişisel rekorları göster
- [ ] **OR-092** İlk dakikada dalga geçişi, dönüş ve nitroyu öğret

## 10. İçerik ve Android doğrulaması

- [x] **OR-093** Mevcut 20 bölümün yeni rotalara uyumunu denetle · [Kalite raporu](Quality/Report.md)
- [ ] **OR-094** Paradise Bay için kalite onayı al
- [ ] **OR-095** Sunset Coast rotalarını oluştur
- [ ] **OR-096** Coral Kingdom rotalarını oluştur
- [ ] **OR-097** Storm Break rotalarını oluştur
- [ ] **OR-098** Midnight Abyss rotalarını oluştur
- [ ] **OR-099** Onaylanan tasarımla toplam 100 bölüme genişlet
- [x] **OR-100** Günlük ve haftalık mücadeleleri dengele · [Hedefler ve eski kayıt denemesi](Challenges/Report.md)
- [x] **OR-101** Şampiyona modunu prototiple · [Gümüş kupa, dört etap ve final ödemesi](Challenges/Report.md)
- [x] **OR-102** Hayalet yarış ve ortak rota fizibilitesini güncelle · [Sosyal raporu](Social/Report.md)
- [x] **OR-103** Başarım ve sıralama için çevrimdışı alternatif tasarla · [Sosyal raporu](Social/Report.md)
- [x] **OR-104** Bulut kayıt çakışması ve hesap kararlarını değerlendir · [Değerlendirme tamam, sahip kararları açık](Social/Report.md)
- [x] **OR-105** Ses katmanlarını ve özgün müzik ihtiyacını değerlendir · [Ses raporu](Audio/Report.md)
- [ ] **OR-106** Kalite seçimini cihaz ölçümlerine göre ayarla
- [ ] **OR-107** S22'de 30 ve 60 FPS için iki ayrı 30 dakika ölç
- [ ] **OR-108** Çevrimdışı açılış, kilit, süreç ölümü ve kayıt yükseltmesini doğrula
- [ ] **OR-109** Lisans, gizlilik, hata raporlama ve mağaza kararlarını kapat · [Hazırlık tamam, sahip kararları ve manifest denetimi açık](Release/Report2.md)
- [ ] **OR-110** Android AAB ve kapalı test kontrol listesini hazırla, yüklemeyi ayrı onaya bırak · [Liste ve üretici hazır, imza ve test onayı bekleniyor](Release/Checklist.md)

## 11. Sonraki adımlar

- [x] **OR-111** Ses ve müzik katmanlarını oyuna uygula · [Ses raporu](Audio/Report.md) · [Emülatör denetimi](Fixes/Report.md)
- [x] **OR-112** Günlük seri ve ödül takibini oynanabilir yap · [İlk gün ve tek ödeme](Challenges/Report.md)
- [x] **OR-113** Android emülatör regresyon turunu otomatikleştir · [11 adım, dört mod ve güncel raporlar](Release/Report2.md)
