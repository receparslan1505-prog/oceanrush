# İlk Android prototipi

[Panoya dön](../TASKS.md)

- [x] **Codex** · **DEV-001** Windows ve Intel Mac için ortak Unity sürümünü doğrula
  - Önkoşul · —
  - Kabul · Hub sürümü ve editör yolu rapora işlendi, editör açılıyor.
  - 26.12.2026 · Hub 4.0.4 ile Unity 6000.7.1f1 açıldı. Mac çalıştırma testi IOS-001 kapsamında.

- [x] **Codex** · **DEV-002** Android modüllerini doğrula
  - Önkoşul · DEV-001
  - Kabul · Hub SDK, NDK ve OpenJDK yolları geçerli, Android profili seçilebiliyor.
  - 26.12.2026 · SDK, NDK ve OpenJDK doğrulandı. Unity test kaydındaki etkin hedef Android.

- [x] **Codex** · **DEV-003** URP ve giriş paketlerini yapılandır
  - Önkoşul · DEV-001
  - Kabul · Boş sahne URP ile hatasız açılıyor, paket kilidi ve meta dosyaları mevcut.
  - 26.12.2026 · SampleScene açıldı, packages-lock.json üretildi. URP, kamera ve HUD sahne testi geçti.

- [x] **Codex** · **DEV-004** Git ve başlangıç dizinlerini hazırla
  - Önkoşul · —
  - Kabul · Yerel main, LFS kancaları, ignore kuralları ve Unity klasörleri mevcut.
  - 26.12.2026 · main, Git LFS filtreleri ve Library dışlaması doğrulandı.

- [x] **Codex** · **DEV-005** Yatay ekran ve güvenli alanı tanımla
  - Önkoşul · DEV-003
  - Kabul · 16:9, 20:9 ve tablette iki yönde arayüz kesilmiyor.
  - 26.12.2026 · Unity EditMode 13/13 geçti. 16:9, 20:9 ve 4:3 ekranlarda iki yatay yönde RectTransform köşeleri ölçüldü. Cihaz testi DEV-020 kapsamında.

- [x] **Codex** · **DEV-006** Okyanus yüzeyini oluştur
  - Önkoşul · DEV-003
  - Kabul · Test yüzeyi mesafe boyunca boşluk bırakmıyor.
  - 26.12.2026 · 129×129 noktalı hareketli yüzeyde 16.384 hücrenin üçgen bağlantıları doğrulandı.

- [x] **Codex** · **DEV-007** Tekrarlanabilir dalga üret
  - Önkoşul · DEV-006
  - Kabul · Aynı konum ve simülasyon zamanında görsel yüzey ve fizik yüksekliği eşleşiyor.
  - 26.12.2026 · Üç ayrı konum ve zamanda iki üçgenin içindeki yüzey örnekleri 0,0003 m toleransla eşleşti.

- [x] **Codex** · **DEV-008** Geçici tahta ve temas noktalarını ekle
  - Önkoşul · DEV-007
  - Kabul · Tahta düz suda dengede, burun ve kuyruk temasları görülebiliyor.
  - 26.12.2026 · Düz su denge testi geçti. Play sırasında Scene görünümünde Gizmos açıkken iki sarı işaret burun ve kuyruğu gösterir.

- [x] **Codex** · **DEV-009** Geçici sörfçü yerleştir
  - Önkoşul · DEV-008
  - Kabul · Karakter tahtayla birlikte hareket ediyor, ayaklar kaymıyor.
  - 26.12.2026 · Play Mode testinde 31,72 m boyunca 658 ölçümde iki ayak da tahtaya göre sabit kaldı.

- [x] **Codex** · **DEV-010** İleri ve yanal hareketi uygula
  - Önkoşul · DEV-008
  - Kabul · 30 ve 60 FPS denemelerinde 30 saniyelik mesafe farkı %2 altında.
  - 26.12.2026 · 30 saniyelik 30 ve 60 FPS adım simülasyonlarında 270,0000 m ve 270,0000 m ölçüldü. Yanal sınır ve ters yön testi geçti.

- [x] **Codex + Astra** · **DEV-011** İki kamera açısını karşılaştır
  - İsteğe bağlı Astra görüşü · İki kamera kaydında iniş noktasının ne kadar erken görüldüğünü karşılaştır.
  - Önkoşul · DEV-009, DEV-010
  - Kabul · Aynı rotada yaklaşan tepe ve iniş görünür, seçilen açı tasarıma kaydedildi.
  - 26.12.2026 · Üç eşzamanlı kare çifti Docs/DEV015 içinde. Çapraz takip varsayılan, C ile yan görünüm.

- [x] **Codex** · **DEV-012** Sol başparmak kontrolünü ekle
  - Önkoşul · DEV-005, DEV-010
  - Kabul · İki eksende hassas yönlendirme var, parmak kalkınca sürüklenme yok.
  - 26.12.2026 · Sürüklendikçe iki eksen tepki veriyor. Sol parmak kalkınca yanal konum sabit. Ölü bölge ve bırakma testleri geçti.

- [x] **Codex** · **DEV-013** Sağ parmak ve eşzamanlı dokunuşları ayır
  - Önkoşul · DEV-012
  - Kabul · İki dokunuş sırası değişince veya parmaklar sınırı geçince roller karışmıyor.
  - 26.12.2026 · Her iki dokunuş sırası ve çapraz geçiş doğrulandı. Unity Input System sanal ekranında sağ parmak bırakıldığında sol yönlendirme korundu.

- [x] **Codex** · **DEV-014** Eğim ve hızlandırma etkisini ayarla
  - Önkoşul · DEV-013
  - Kabul · İnişte hız kazanılıyor, enerji bitince hızlandırma duruyor.
  - 26.12.2026 · Eğim, enerji tükenmesi ve yeniden dolum doğrulandı. Yeni fizik ile 30 ve 60 FPS simülasyonları 30 saniyede 206,1591 m verdi.

- [x] **Codex + Astra** · **DEV-015** Kalkış modellerini karşılaştır
  - İsteğe bağlı Astra görüşü · Kalkış seçeneklerini oyuncunun zamanlama hataları ve iki parmakla kullanım rahatlığı üzerinden değerlendir.
  - Önkoşul · DEV-011, DEV-014
  - Kabul · Aynı tepede doğal ve bırakmalı kalkış denenip tercih kaydedildi.
  - 26.12.2026 · Aynı tepede her iki kalkış 8,708 m konumunda gerçekleşti. Geç bırakma kalkış üretmedi. Doğal kalkış varsayılan. Play Mode içinde 627 sabit ayak ölçümü.

- [x] **Codex** · **DEV-016** Havada dönüş ve açı düzeltmesini uygula
  - Önkoşul · DEV-015
  - Kabul · Tek takla sonrası sol parmakla iniş açısı düzeltilebiliyor.
  - 26.12.2026 · İki yönde takla, ardından sol parmakla eğim düzeltmesi ve başarılı iniş doğrulandı. [Takla](DEV020/flip.png)

- [x] **Codex** · **DEV-017** İniş derecesini hesapla
  - Önkoşul · DEV-016
  - Kabul · 0, 3, 10, 20, 30, 40 ve 40,01 derece sınırları ile ters tahta otomatik testten geçiyor.
  - 26.12.2026 · Sekiz sınır testi geçti. İnişte tahtanın üst normali ile temas üçgeninin normali kullanılıyor.

- [x] **Codex** · **DEV-018** Başarısız inişi işle
  - Önkoşul · DEV-017
  - Kabul · 40 derece oyunu sürdürür, üstü bir kere düşürür ve bekleyen puanı siler.
  - 26.12.2026 · 40° Rough, 40,01° Wipeout. Tek temas iki defa işlenmiyor. Başarısız atlayışın bekleyen puanı siliniyor.

- [x] **Codex** · **DEV-019** Yeniden başlatmayı uygula
  - Önkoşul · DEV-018
  - Kabul · Art arda 20 denemede eski hız, dokunuş veya puan taşınmıyor.
  - 26.12.2026 · EditMode ve Play Mode içinde 20 tekrar geçti. Sanal dokunmatik ile batış atlandı ve ses durdu.

- [ ] **Codex** · **DEV-020** APK üret ve cihazda dene
  - Önkoşul · DEV-002, DEV-004, DEV-019
  - Kabul · APK kuruluyor, açılıyor, iki parmakla sürüş, düşüş, yeniden deneme ve arka plandan dönüş fiziksel cihazda kaydedildi.
  - 26.12.2026 · APK üretildi ve v2 imzası doğrulandı. Yerel çıktı `Builds/OceanRush.apk`, ARM64 IL2CPP, hedef API 36, com.oceanrush.prototype 0.1.0.
  - **Neden açık?** ADB sunucusuna 5037 üzerinden bağlanılamadı. 5049 üzerinden başlatılan sunucu bağlı cihaz listelemedi. x86_64 emülatöründe donanım hızlandırması kullanılamadı (`emulator -accel-check` sonucu 6). Yazılımsal denemede de ADB bağlantısı kurulamadı.
  - **Kapatma koşulu** · ADB'de yetkilendirilmiş bir ARM64 telefona APK'yı kur. Açılış, iki parmakla sürüş, düşüş, dokunarak tekrar ve arka plandan dönüşü cihaz modeli ve Android sürümüyle kaydet. Unity'deki sanal dokunma testi geçti. Telefonda çalıştırma henüz doğrulanmadı.
