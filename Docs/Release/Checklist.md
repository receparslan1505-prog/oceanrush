# Android AAB ve kapalı test kontrol listesi · OR-110

28 Aralık 2026 · [Yayın raporu](Report2.md) · [Kalite ve yayın](../Release.md)

Bu liste AAB üretimini ve Google Play kapalı testini sıraya koyar. Bu dalda AAB üretilmedi, imza anahtarı oluşturulmadı ve hiçbir şey yüklenmedi. **Play Console'a yükleme ayrı sahip onayı ister.**

Play kuralları zamanla değişir. Yüklemeden önce hedef API, test kullanıcı sayısı ve beyan şartlarını Play Console'da yeniden kontrol et.

## 1. Sahip kararları

- [ ] **[SAHİP KARARI]** Kalıcı uygulama adı seçildi ve marka araması yapıldı.
- [ ] **[SAHİP KARARI]** Kalıcı uygulama kimliği seçildi. İlk yüklemeden sonra değiştirilemez. Bugünkü kimlik `com.oceanrush.prototype`.
- [ ] **[SAHİP KARARI]** Geliştirici hesabı türü ve yayıncı adı belli.
- [ ] **[SAHİP KARARI]** Gelir modeli belli.
- [ ] **[SAHİP KARARI]** Hedef yaş grubu belli.
- [ ] **[SAHİP KARARI]** Gizlilik politikası metni onaylandı ve herkese açık bir adreste yayımlandı.
- [ ] **[SAHİP KARARI]** Kai için TRELLIS.2 kaplaması ve referans görselin ticari kullanımı doğrulandı ya da Kai değiştirildi.

## 2. Lisans ve içerik

- [ ] [Lisans envanteri](Report2.md#lisans-envanteri) yeni eklenen varlıklarla güncellendi.
- [ ] Oyun içi Kaynaklar sayfası on modelin tamamını gösteriyor.
- [ ] Kai atfı Kaynaklar sayfasında bağlantılarıyla yer alıyor.
- [ ] Unity paketlerinin üçüncü taraf bildirimleri oyunda erişilebilir.
- [ ] Unity lisans türü gelir eşiğine uygun.

## 3. Proje ayarları

| Ayar | Bugün | Beklenen |
|---|---|---|
| Betik arka ucu | IL2CPP | IL2CPP |
| Mimari | ARM64 | ARM64 |
| En düşük API | 26 | 26 |
| Hedef API | 36 | Play'in istediği güncel düzey, en az 36 |
| Sürüm | 0.11.0, kod 13 | Her yüklemede artan sürüm kodu |
| İnternet izni | Kapalı | Kapalı |
| Hata ayıklama | Kapalı | Geliştirme derlemesi kapalı |
| Uygulama simgesi | Yok | Uyarlanabilir simge hazır |
| Açılış ekranı | Unity varsayılanı | Sahibin seçtiği görünüm |

- [ ] Uygulama simgesi eklendi.
- [ ] Sürüm adı ve sürüm kodu belirlendi.
- [ ] EditMode testleri geçti.
- [ ] `Tools/emulator_regression.py` aynı kaynaktan üretilen APK ile geçti.
- [ ] Fiziksel cihazda QA-001, QA-002 ve QA-003 tamamlandı.

## 4. İmza

- [ ] Yükleme anahtarı (upload key) depo dışında, yedekli ve güvenli bir yerde oluşturuldu. Bu adımı sahip yapar.
- [ ] Anahtar parolaları parola yöneticisinde saklanıyor.
- [ ] Play App Signing kullanılacak.
- [ ] Depoda `.keystore`, `.jks` veya `.p12` dosyası yok.
- [ ] `ProjectSettings/ProjectSettings.asset` içinde anahtar yolu yok.

## 5. AAB üretimi

Üretici `Assets/_OceanRush/Tests/Editor/AndroidBundle.cs` dosyasıdır. Ayarları ortam değişkenlerinden okur, anahtar oluşturmaz ve derleme bitince proje ayarlarını eski haline döndürür.

| Değişken | Anlamı |
|---|---|
| `OCEANRUSH_APP_ID` | Uygulama kimliği |
| `OCEANRUSH_VERSION` | Sürüm adı, ör. `1.0.0` |
| `OCEANRUSH_VERSION_CODE` | Artan sürüm kodu |
| `OCEANRUSH_KEYSTORE` | Depo dışındaki anahtar dosyasının tam yolu |
| `OCEANRUSH_KEYSTORE_PASS` | Anahtar deposu parolası |
| `OCEANRUSH_KEY_ALIAS` | Anahtar takma adı |
| `OCEANRUSH_KEY_PASS` | Anahtar parolası |
| `OCEANRUSH_ALLOW_PROTOTYPE_ID` | Yalnız sahip onaylarsa `1`; `.prototype` kimliğine izin verir |

- [ ] Değişkenler yalnız o oturum için tanımlandı.
- [ ] Editörde **Ocean Rush → Check Android bundle settings** sorun bildirmedi.
- [ ] **Ocean Rush → Build Android bundle (AAB)** çalıştırıldı. Komut satırı için:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe" -batchmode -nographics -projectPath <proje> -buildTarget Android -executeMethod OceanRush.Tests.AndroidBundle.BuildFromBatch -logFile Logs/aab.log
```

- [ ] `Builds/OceanRush-<sürüm>-<kod>.aab` oluştu.
- [ ] `git status` proje ayarlarında kalıcı değişiklik göstermiyor.
- [ ] İmza `jarsigner -verify` ile doğrulandı.
- [ ] `bundletool` ile manifest incelendi: kimlik, sürüm kodu, hedef API ve izinler beklenen değerde.
- [ ] İzin listesinde yalnız beklenen izinler var. Titreşim için `VIBRATE` beklenir.
- [ ] İndirme boyutu Play sınırının altında.
- [ ] Yerel kitaplıklar 16 KB sayfa hizalamasını destekliyor.
- [ ] `bundletool build-apks` ile üretilen APK cihazda açıldı.
- [ ] Yerel hata ayıklama sembolleri arşivlendi.

## 6. Play Console hazırlığı

- [ ] Uygulama kaydı oluşturuldu.
- [ ] Mağaza girişi: ad, kısa ve uzun açıklama, 512×512 simge, 1024×500 öne çıkan görsel, yatay ekran görüntüleri.
- [ ] Kategori ve iletişim e-postası girildi.
- [ ] Gizlilik politikası bağlantısı girildi.
- [ ] Uygulama erişimi: giriş gerekmiyor.
- [ ] Reklam beyanı: reklam yok.
- [ ] İçerik derecelendirme anketi dolduruldu.
- [ ] Hedef kitle ve içerik bölümü dolduruldu.
- [ ] Veri güvenliği formu dolduruldu.
- [ ] Haber, finans, sağlık ve kamu uygulaması beyanları dolduruldu.
- [ ] Reklam kimliği beyanı: kullanılmıyor.

## 7. Yükleme onayı

- [ ] **[SAHİP KARARI]** Sahip, yüklenecek AAB'nin sürümünü ve hedef kanalı açıkça onayladı.

Onay olmadan bu noktadan sonrası yapılmaz.

## 8. Dahili ve kapalı test

- [ ] AAB önce dahili test kanalına yüklendi ve Play üzerinden kurulup açıldı.
- [ ] Ön lansman raporu incelendi.
- [ ] Kapalı test kanalı ve test kullanıcı listesi oluşturuldu.
- [ ] Kişisel geliştirici hesabıysa Play'in istediği sayıda test kullanıcısı gereken süre boyunca kayıtlı kaldı. Bugünkü bilinen şart en az 12 kişi ve 14 gün.
- [ ] Test kullanıcılarına geri bildirim yolu verildi.
- [ ] Android vitals içindeki çökme ve ANR oranları izlendi.
- [ ] Geri bildirimler kaydedildi ve düzeltmeler yeni sürüm koduyla yüklendi.
- [ ] Güncelleme sonrası oyuncu kaydının korunduğu görüldü.
- [ ] Üretim erişimi başvurusu ayrı sahip onayına bırakıldı.
