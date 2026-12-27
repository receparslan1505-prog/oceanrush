# Ocean Rush · Görsellik ve sürüş

[Görev panosu](../TASKS.md) · [0.4.0 görüntüleri](Explore/Report.md) · [Mevcut mağaza](Career/SunsetShop.png)

27 Aralık 2026 · BUGFIX-001–013 uygulandı. [Görüntüler, ölçümler ve açık kontroller](Surf/Report.md). [BUGFIX-014–019 testleri ve BUGFIX-020 ölçüm planı](Technique/Report.md).

## Oyuncunun doğrudan talepleri

- [x] **Codex** · **BUGFIX-001** Mağazayı çarpıyla kapat
  - Mağazada Koy / Home düğmesini kaldır. Sağ üstte güvenli alan içinde kolay dokunulan × kullan.
  - Kabul · Üç sekmede de çarpı tek dokunuşla ana menüye döner. Önizlenen ürün satın alınmaz, seçili ürün ve bakiye korunur. Sürüşteki Koy düğmesi değişmez.
  - 27.12.2026 · Üç sekmede × ile çıkıldı, bakiye korundu.

- [x] **Codex + Astra** · **BUGFIX-002** Sörfçüleri ve tahtaları gerçekçi, özgün 3D modellerle yenile
  - Altı sörfçüye farklı yüz, saç, vücut oranı, duruş, kıyafet kesimi ve kumaş dokusu ver. On iki tahtada boy, genişlik, burun, kuyruk, alt yüzgeç ve kaplama çeşitliliği oluştur.
  - Kabul · Renkler kaldırıldığında bile seçenekler ayırt edilir. Mağazada görülen model sürüşte kullanılır. Ayaklar tahtaya oturur. Satın alma kimlikleri ve mevcut kayıtlar korunur.
  - 27.12.2026 · Altı sörfçü ve 12 tahta ayrı geometri kullanıyor. Stilize 3D.

- [x] **Codex** · **BUGFIX-003** Adaların boyutunu, yüksekliğini ve kıyılarını çeşitlendir
  - Alçak kumsallar, dik kayalıklar ve geniş adalar oluştur. Dalganın kıyıya ulaştığı hatta kırılma, köpük ve sıçrama üret.
  - Kabul · Aynı sürüşte farklı siluetler görülür. Köpük dalgayla birlikte yükselip çekilir. Su karanın içinden geçmez ve rota açık kalır.
  - 27.12.2026 · Dört farklı kıyı, dalga köpüğü ve sıçrama eklendi.

- [x] **Codex** · **BUGFIX-004** Çok daha büyük dalgalar ve değişken dalga serileri oluştur
  - Yükseklik, diklik, dalga aralığı ve seriler arasındaki sakin süreyi ayrı ayarla. Sonsuz modda ilerledikçe büyük dalgaların sıklığını artır. Eğitimde düşük genliği koru.
  - Kabul · Aynı rotada küçük, orta ve dev dalgalar ölçülebilir. Görünen yüzey, tahta teması ve iniş eğimi eşleşir. Kamera büyük tepenin arkasında kalmaz.
  - 27.12.2026 · Sonsuz mod ve eğitim 8.000 örnekte karşılaştırıldı.

- [x] **Codex** · **BUGFIX-005** Dalga inişini, kombo hızını ve hareket zincirlerini geliştir
  - Çalışma varsayımı · Dalgada düşüş, tepeyi aşıp dalganın yüzünden aşağı kayma ve başarılı iniş olarak yorumlandı. Suya düşüp batma ayrı bir durum.
  - Dik yamaçta ivmelenme ve temiz inişlerle artan hız bonusu ekle. Korunan hız daha yüksek kalkış ve aynı sıçramada birden çok hareket sağlayabilsin. Başarısız inişte seri sona ersin.
  - Kabul · Aynı dalgada 0, 3 ve 6 kombolu denemelerde hız, havada kalma ve yapılabilen hareket sayısı karşılaştırılır. Hızın üst sınırı vardır. 40° üstü başarısız iniş kuralı korunur.
  - 27.12.2026 · 0, 3 ve 6 temiz inişte hız, hareket limiti ve uçuş tahmini karşılaştırıldı.

- [x] **Codex + Astra** · **BUGFIX-006** Dağları ve ufuk çizgisini yenile
  - Yakın kayalıklar, orta mesafede sırtlar ve uzakta puslu zirveler tasarla. Her dünyaya farklı kaya biçimleri, bitki örtüsü ve ışık ver.
  - Kabul · Kamera hareket ederken yakın ve uzak katmanlar farklı hızlarda kayar. Gündüz, gece ve fırtınada zemin ile ufuk ayrılır. Dağlar aniden belirmez.
  - 27.12.2026 · Üç farklı derinlikte dağlar, sis ve dünya renkleri eklendi.

- [x] **Codex + Astra** · **BUGFIX-007** Yarı saydam kontrolleri ve mağaza panelini yeniden tasarla
  - **Sürüş** · Solda yön ve açı için yarı saydam hareket halkası, sağda hız ve yetenekler için dokunma ve kaydırma ipuçları göster. Dokunulan kontrol belirginleşsin. Solak ayarı bölgeleri aynalasın.
  - **Mağaza** · Büyük, döndürülebilen 3D önizleme, ürün kartları, kategori sekmeleri, bakiye, fiyat, kilit, satın al ve seç durumları tasarla. BUGFIX-001 çarpısını koru.
  - Kabul · İki parmak aynı anda bağımsız çalışır. İniş hattı kapanmaz. Küçük ve geniş yatay ekranlarda TR/EN metinler taşmaz. Önizlemeyi döndürmek satın alma başlatmaz.
  - 27.12.2026 · Kontrol alanları, solak desteği, ürün bilgileri ve döndürme eklendi. İki sürükleme testi geçti. Telefon ekran kontrolü açık.

- [x] **Codex + Astra** · **BUGFIX-008** Deniz canlılarını ve ağaçları gerçekçi hale getir
  - Köpek balığı ekle. Kaplumbağa, balık, yunus ve balinayı türe uygun anatomi, doku ve yüzme animasyonlarıyla yenile. Ağaçlarda gövde eğrisi, kabuk, farklı yaprak kümeleri ve rüzgâr hareketi kullan.
  - Kabul · Köpek balığının kuyruğu yana, yunus ve balinanın kuyruğu dikey hareket eder. Kaplumbağa yüzgeçleriyle ilerler. Canlılar kıyıya girmez. Ağaçlar tek bir modelin tekrarı gibi görünmez.
  - 27.12.2026 · Köpek balığı, balık, kaplumbağa, yunus, balina ve palmiye yenilendi. Kuyruk, yüzgeç ve yaprak hareketi shader ile uygulanıyor.

## Dokuzuncu talep için ek öneriler

### Su, ışık ve atmosfer

- [x] **Codex** · **BUGFIX-009** Derinliğe göre su rengi ve ışık kırılması
  - Kabul · Sığlıkta kum ve mercanlar su altında seçilir. Açık denizde renk koyulaşır. Su altındaki nesneler yüzey hareketiyle kırılarak görünür.
  - 27.12.2026 · Kırılan ışınla kum ve mercan rengi hesaplanıyor. Düşük kalitede kapalı.

- [x] **Codex** · **BUGFIX-010** Tahtaya bağlı köpük izi ve su püskürmesi
  - Kabul · Keskin dönüşte su dış kenardan savrulur. Hızla iz uzar, havalanınca kesilir. İniş şiddeti sıçramayı değiştirir.
  - 27.12.2026 · Dönüş yönüne ve iniş hızına göre püskürme ve değişken iz eklendi.

- [x] **Codex + Astra** · **BUGFIX-011** Güneş, yansıma ve hareketli bulut gölgeleri
  - Kabul · Parlama kamera açısıyla değişir. Bulutlar denizi ve adaları aynı yönde gölgeler. Güneşe karşı sürüşte yıldızlar ve iniş hattı görünür kalır.
  - 27.12.2026 · Güneş parıltısı ve ortak bulut gölgesi alanı eklendi. Mobil maliyet henüz ölçülmedi.

- [x] **Codex** · **BUGFIX-012** Düşüş ve su altına batma sekansını yenile
  - Kabul · Düşüş yönü son hız ve tahta açısını izler. Tahta yüzeye çıkar, kabarcıklar yükselir ve ses boğuklaşır. Tek dokunuşla yeniden başlatma tüm efektleri temizler.
  - 27.12.2026 · Son hız ve yöne bağlı düşüş, yüzen tahta, kabarcıklar ve ses geçişi. 20 tekrar geçti.

### Sörf becerileri ve animasyon

- [x] **Codex** · **BUGFIX-013** Ağırlık aktarımı ve denge animasyonları
  - Kabul · Dizler inişte bükülür, gövde dönüşe yatar, kollar dengeyi sağlar. Altı karakterde ayaklar tahta üzerinde kaymaz.
  - 27.12.2026 · Altı sörfçüde 252 ayak örneği geçti.

- [x] **Codex** · **BUGFIX-014** Dalga yüzünde ritmik hız kazanma
  - Kabul · Doğru zamanda çömelip yükselme, aynı parkurda sabit duruştan daha çok hız kazandırır. Rastgele hızlı dokunuşlar sınırsız hız üretmez.
  - 27.12.2026 · 5,81 saniyede aynı rotada 15,73 m/s ve nötr sürüşte 11,07 m/s ölçüldü. Hızlı dokunuş testinde ek itiş oluşmadı.

- [x] **Codex** · **BUGFIX-015** Dip dönüşü ve dalga tepesine geri dönüş
  - Kabul · Dalganın dibinde çizilen yay ile tepede yapılan keskin geri dönüş ayrı algılanır. Dönüş açısı, püskürme ve puan geri bildirimi farklıdır.
  - 27.12.2026 · Dip dönüşü +100, tepe dönüşü +175. Yön, püskürme ve seri puanı farklı. İki dönüşün ardışık testi geçti.

- [x] **Codex** · **BUGFIX-016** Havada tahta tutuşları ve kontrollü bırakma
  - Kabul · İki farklı tutuşta el doğru kenara uzanır. Erken bırakma inişi düzeltmeye zaman verir. Tamamlanmayan hareket puan kazandırmaz.
  - 27.12.2026 · İki tahta kenarı için tutuş, 0,36 saniye eşiği ve erken bırakma testleri geçti. Tutuş sırasında açı düzeltme hızı %32.

- [x] **Codex** · **BUGFIX-017** Tüp içinde ideal çizgi ve çıkış bonusu
  - Kabul · Tüp içinde geçirilen süre ve temiz çıkış ayrı ölçülür. Duvara çarpınca çıkış bonusu verilmez. Aynı tüpten tekrar puan alınamaz.
  - 27.12.2026 · Gece parkurunda temiz çıkış +446 verdi. Çarpma, ikinci ödeme ve tam çizgi testleri geçti.

### Sürüş hissi ve mobil kalite

- [x] **Codex** · **BUGFIX-018** Hıza ve dalgaya uyum sağlayan kamera
  - Kabul · Kamera hızla görüşü genişletir, kalkışta iniş alanını gösterir ve tüpe kesintisiz geçer. Hareket azaltma ayarı sallantıyı kapatır.
  - 27.12.2026 · İniş hedefi, tüp geçişi ve hızla değişen görüş alanı eklendi. Sabit kamera açıkken görüş alanı 49° olarak doğrulandı.

- [x] **Codex** · **BUGFIX-019** Dalga sesi, rüzgâr ve dokunsal geri bildirim
  - Kabul · Köpük, rüzgâr ve tüp uğultusu konuma ve hıza göre değişir. Temiz inişle sert iniş farklı hissedilir. Ses ve titreşim tercihleri korunur.
  - 27.12.2026 · Köpük, rüzgâr ve tüp sesi sürüşe bağlandı. Ayarlar ve titreşim süreleri Unity testinden geçti. Motorun hissi telefonda kontrol edilecek.

- [ ] **Codex** · **BUGFIX-020** Yeni modellerin ve efektlerin mobil maliyetini ölç
  - Kabul · Aynı rotada 0.4.0 referansı ve yeni sürüm karşılaştırılır. Uzak modellerin ayrıntısı ve parçacık sayısı kaliteye göre azalır. S22 üzerinde 30 ve 60 FPS hedefleri, kare süresi, ısı ve bellek QA-001–002 raporlarına işlenir.
  - 27.12.2026 · Uzak kıyı için daha basit model ve kare süresi dağılımı eklendi. ADB listesi boş. 0.4.0 ile aynı rota karşılaştırması ve S22 üzerinde iki uzun koşu bekliyor.

## Uygulama sırası

Önce BUGFIX-001–008. Ardından su ve atmosfer, sörf becerileri, kamera ve ses. Her görsel değişiklikte aynı kamera açısından önce ve sonra görüntüsü al. Yeni modelleri eklerken kaynak ve kullanım izinlerini QA-004 için kaydet. Performans karşılaştırması için 0.4.0 APK’sını koru.
