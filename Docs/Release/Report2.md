# Yayın hazırlığı · OR-109, OR-110, OR-113 · 28 Aralık 2026

Bu rapor `receparslan1505-prog/oceanrush-audio-social` dalında hazırlandı. Yol haritası ve pano dosyalarına dokunulmadı. APK veya AAB üretilmedi, emülatör kullanılmadı, imza anahtarı oluşturulmadı ve dış servise yükleme yapılmadı.

## Özet

| Görev | Durum | Kutu |
|---|---|---|
| OR-109 Lisans, gizlilik, hata raporlama ve mağaza kararlarını kapat | Denetlendi, teknik düzeltmeler yapıldı | Denetim olarak kapatılabilir; sahip kararları açık |
| OR-110 Android AAB ve kapalı test kontrol listesini hazırla | Liste ve AAB üreticisi hazır | Kapatılabilir; ilk AAB üretimi ve yükleme bekliyor |
| OR-113 Android emülatör regresyon turunu otomatikleştir | Betik yazıldı ve kuru çalıştırıldı | Kuru çalıştırma tamam; gerçek emülatör turundan sonra kapatılmalı |

EditMode sonucu **300/300** (28 Aralık 2026 10:16:06 UTC, `Logs/OceanRush-EditMode.xml`). `ReleaseTests` 6 yeni test içerir.

## OR-109 · Lisans, gizlilik, hata raporlama ve mağaza

**Kabul ölçütü.** `Docs/AndroidAssets.md`, `Docs/Release.md` ve proje ayarları denetlenir. Lisans envanteri çıkarılır. Teknik olarak kapatılabilenler kapatılır, sahip kararı gerekenler işaretlenir ve öneriler yazılır.

### Lisans envanteri

Dosyalar `Assets/_OceanRush/Runtime/Resources/` altındadır.

| Varlık | Kaynak | Lisans | Oyundaki dosya |
|---|---|---|---|
| Dolphin Animated · Akshat | Sketchfab | CC BY 4.0 | `ReefMesh0.bytes`, orka varyantı |
| Dolphin - animated - marine mammals series · nolanfa | Sketchfab | CC BY 4.0 | `ReefMesh1.bytes`, `ReefSkin1.png` |
| Shark · Optic_idealist | Sketchfab | CC BY 4.0 | `ReefMesh2.bytes`, `ReefSkin2.png` |
| Sea Turtle · Eloi | Sketchfab | CC BY 4.0 | `ReefMesh3.bytes`, `ReefSkin3.png` |
| Humpback Whale (Swimming) · Connlan_Immure | Sketchfab | CC BY 4.0 | `ReefMesh4.bytes`, `ReefSkin4.png` |
| Seagull · Dayvable | Sketchfab | CC BY 4.0 | `ReefMesh5.bytes`, `ReefSkin5.png` |
| Stylized Fish · Batuhan13 | Sketchfab | CC BY 4.0 | `ReefMesh6.bytes`, `ReefSkin6.png` |
| Shiny Fish · GenEugene | Sketchfab | CC BY 4.0 | `ReefMesh7.bytes`, `ReefSkin7.png` |
| Low poly Coconut Palm Tree · iGauravRajput | Sketchfab | CC BY 4.0 | `ReefMesh8.bytes`, `ReefSkin8.png` |
| Coconut Tree Low poly · Pixel_Monster | Sketchfab | CC BY 4.0 | `ReefMesh9.bytes`, `ReefSkin9.png`, `ReefSkin10.png` |
| Kai gövdesi · Man T Pose Model | Meshy | CC BY 4.0 | `KaiBody.bytes`, `KaiMap.bytes` |
| Kai kaplaması | TRELLIS.2 çıktısı ve Meshy referans görseli | Doğrulanmadı | `KaiMobile.png` |
| Ingwe Beach Sunny | Poly Haven | CC0 | `Ingwe.png` |
| The Sky Is On Fire | Poly Haven | CC0 | `AmberBay.jpg` |
| Salt Rock Beach Cloudy | Poly Haven | CC0 | `CloudBay.jpg` |
| Coastal Cliff 01 ve 02 | Poly Haven | CC0 | `Reef01.bytes`, `Reef02.bytes`, `coastal_cliff_01.jpg`, `coastal_cliff_02.jpg` |
| Coast Rocks 02 ve 05 | Poly Haven | CC0 | `Shoal02.bytes`, `Shoal05.bytes`, `coast_rocks_02.jpg`, `coast_rocks_05.jpg` |
| Coast Sand 01, Seaside Rock, Coast Land Rocks 01 | Poly Haven | CC0 | `coast_sand_01.jpg`, `seaside_rock.jpg`, `coast_land_rocks_01.jpg` |
| Foam 001 | ambientCG | CC0 | `SeaDetail.png` mavi kanalı |
| Unity 6 ve paketleri | Unity | Unity Editor şartları, Unity Companion License | URP, Input System, uGUI, Cinemachine ve bağımlılıkları |
| Arayüz yazı tipi | Unity yerleşik `LegacyRuntime.ttf` | Unity ile gelir | `RideHud` |
| Ses, müzik, gölgelendiriciler, bölümler, diğer sörfçüler, tahtalar, vatoz, denizanası | Proje içinde üretildi | Proje sahibine ait | Kod ve `Resources` |

`Art/` altındaki Kai kaynak dosyaları derlemeye girmez. Test Framework ve NUnit yalnız editörde kullanılır. `Docs/AndroidAssets.md` içindeki No Skill Modelling balığı kullanılmadı.

### Kapatılanlar

- **Eksik görünen model atıfları.** Windows'ta `core.autocrlf` açıkken `ReefCredits.txt` CRLF satır sonuyla çıkıyordu. `Fauna.Credits` kayıtları `\n\n` ile ayırdığı için sayfa yalnız ilk modeli gösteriyordu. `.gitattributes` bu dosyayı LF'ye sabitledi. `CreditsSplitIntoOneEntryPerModel` on kaydın ayrı okunduğunu doğrular.
- **Donanım istatistiği bayrağı.** `ProjectSettings.asset` içindeki `submitAnalytics` kapatıldı. Bu eski bir Unity alanıdır; etkisinin derlenmiş manifestte doğrulanması gerekir.
- **Yerel hata kaydı.** `LocalErrorLog.cs` hata, istisna ve doğrulama hatalarını cihazdaki `errors.log` dosyasına yazar. En fazla 20 kayıt tutar, tekrarları atar ve hiçbir yere göndermez. Oyuna bağlanmadı.
- **Gizlilik ayarlarının korunması.** `PlayerStaysOfflineAndKeyless` internet ve depolama izninin, çökme raporlama API'sinin, Unity servislerinin ve proje içi imza anahtarının kapalı olduğunu denetler.

### Gizlilik denetimi

| Konu | Bulgu |
|---|---|
| Ağ erişimi | Oyun kodunda ağ isteği yok. `ForceInternetPermission` kapalı. |
| Unity servisleri | Analytics, Ads, Purchasing, Insights, Performance ve Cloud Diagnostics kapalı. Bulut projesi bağlı değil. |
| Cihazdaki veriler | `oceanrush.json`, `ghost-*.json`, `bay-last-run.txt`. Bağlanınca `achievements.json`, `championship.json`, `errors.log`. |
| Ölçüm dosyası | `bay-last-run.txt` cihaz modeli, işletim sistemi, ekran kartı, çözünürlük ve pil sıcaklığı içerir. Yalnız cihazda durur. |
| İzinler | Titreşim kullanılıyor; `VIBRATE` izni beklenir. Konum, kamera, mikrofon yok. |
| Hesap, reklam, satın alma | Yok. |
| Şifresiz HTTP | Kapalı. |

Öneri: ilk sürüm çevrimdışı, hesapsız ve reklamsız kalsın. Veri güvenliği formunda veri toplanmadığı beyan edilebilir; beyan öncesinde derlenmiş manifestteki izinler kontrol edilmelidir. Yayın sürümünde `bay-last-run.txt` yazımının kapatılması veya geliştirici seçeneğine alınması önerilir.

### Hata raporlama

| Seçenek | Değerlendirme |
|---|---|
| Android vitals | Kod ve ek SDK gerektirmez. Play üzerinden dağıtılan sürümlerde çökme ve ANR gösterir. Önerilen temel. |
| `LocalErrorLog` | Kapalı testte test kullanıcısının paylaşabileceği yerel kayıt. |
| Unity Cloud Diagnostics veya Firebase Crashlytics | Ayrıntılı rapor verir; veri toplama beyanı ve gizlilik metni gerektirir. İlk sürüm için önerilmez. |

### Mağaza

| Konu | Bugün | Öneri |
|---|---|---|
| Ad | Ocean Rush, çalışma adı | Marka ve Play aramasından sonra kesinleştir |
| Uygulama kimliği | `com.oceanrush.prototype` | İlk yüklemeden önce kalıcı kimlik seç |
| Şirket adı | OceanRush | Yayıncı adıyla eşle |
| Simge | Yok | Uyarlanabilir simge hazırla |
| Gelir | Yok, `Docs/Design.md` içinde açık | Kapalı testte ücretsiz ve reklamsız kal |
| Hedef yaş | Belirsiz | 13+ seçmek Aileler politikası yükünü azaltır |
| Derleme | IL2CPP, ARM64, API 26–36 | Uygun |

`overrideDefaultApplicationIdentifier` değeri 0 görünüyor. Önceki APK kayıtları `com.oceanrush.prototype` kimliğini doğruluyor. Kalıcı kimlik seçilirken bu ayar da açılmalıdır.

### Sahip kararı gerekenler

- **[SAHİP KARARI]** Kalıcı oyun adı ve uygulama kimliği.
- **[SAHİP KARARI]** Geliştirici hesabı türü ve yayıncı adı.
- **[SAHİP KARARI]** Gelir modeli: ücretsiz, ücretli, reklamlı veya uygulama içi satın alma.
- **[SAHİP KARARI]** Hedef yaş grubu.
- **[SAHİP KARARI]** Gizlilik politikası metni ve yayımlanacağı adres.
- **[SAHİP KARARI]** Hata raporlama: yalnız Android vitals mı, ek bir servis mi?
- **[SAHİP KARARI]** Kai kaplaması ve referans görselin ticari kullanım izni; doğrulanamazsa Kai'nin değiştirilmesi.
- **[SAHİP KARARI]** Unity lisans türünün gelir eşiğine uygunluğu.
- **[SAHİP KARARI]** Yayın sürümünde ölçüm dosyasının kalıp kalmayacağı.

**Kanıt.** Bu bölümdeki envanter ve denetim; `CreditsSplitIntoOneEntryPerModel`, `PlayerStaysOfflineAndKeyless`, `BuildOutputsAndKeysAreIgnored`, `LocalErrorLogIsCappedAndDeduplicated`.

**Kutu.** Denetim olarak kapatılabilir. Sahip kararları açık kalır. `Docs/Release.md` içindeki QA-004 bu kararlar verilene kadar açık kalmalıdır.

## OR-110 · Android AAB ve kapalı test

**Kabul ölçütü.** Kontrol listesi `Docs/Release/Checklist.md` içine yazılır. AAB üretimi için ayrı bir editör dosyası eklenir. `AndroidPrototype.cs` değişmez, imza anahtarı oluşturulmaz ve bu dalda AAB üretilmez.

- Liste: [Checklist.md](Checklist.md).
- Üretici: `Assets/_OceanRush/Tests/Editor/AndroidBundle.cs`.
- Kimlik, sürüm, sürüm kodu ve imza bilgileri ortam değişkenlerinden okunur.
- Anahtar dosyası var olmalı ve proje klasörünün dışında durmalıdır. Üretici anahtar oluşturmaz.
- `.prototype` ile biten kimlik açık onay olmadan reddedilir, çünkü Play'de kimlik ilk yüklemeden sonra değişmez.
- Derleme sonunda proje ayarları geri alınır ve parolalar temizlenir.
- Var olan bir AAB'nin üzerine yazılmaz. Yükleme yapılmaz.

**Kanıt.** `BundleRequestNeedsSigningAndIdentity`, `BundleKeystoreMustExistOutsideTheProject`, `BuildOutputsAndKeysAreIgnored`.

**Sınır.** Gerçek AAB derlemesi çalıştırılmadı. Yerel sembol dosyası üretimi otomatik açılmıyor; kontrol listesinde elle arşivleme adımı var.

**Kutu.** Kapatılabilir. İlk AAB üretimi ve yükleme ayrı onayla yapılır.

## OR-113 · Emülatör regresyon turu

**Kabul ölçütü.** `Tools/emulator_regression.py` verilen APK'yı kurar, oyunu başlatır, ana menü ve birkaç modu gezer, ekran görüntüsü alır, logcat'te çökme arar, `bay-last-run.txt` dosyasını toplar ve özet rapor yazar. Yalnız `adb shell input tap/swipe` kullanılır, oyun verisi silinmez, kilide uyulur ve betik `--dry-run` ile sınanır.

### Kullanım

```powershell
python Tools/emulator_regression.py Builds/OceanRush-0.11.0.apk
python Tools/emulator_regression.py --dry-run
python Tools/test_emulator_regression.py
```

Seçenekler: `--adb`, `--serial`, `--out`, `--lock-wait`, `--ride`, `--launch-wait`, `--insets`, `--strict`.

### Akış

1. `%TEMP%\oceanrush-emulator.lock` kilidi alınır. Kilit doluysa `--lock-wait` kadar beklenir, alınamazsa tur başlamaz. Betik yalnız kendi kilidini siler.
2. Tek bir `emulator-*` cihazı seçilir ve ekran boyutu 2400x1080 ile karşılaştırılır.
3. APK `adb install -r` ile kurulur. Kaldırma veya veri temizleme yapılmaz.
4. Uygulama durdurulur, logcat temizlenir ve başlatıcı etkinlik açılır.
5. Ana menü, Kariyer, Görevler, Ayarlar ve Mağaza gezilir. Ayar değiştirilmez.
6. Sonsuz, 60 sn yarış, Serbest ve Keşif modlarında kısa sürüş yapılır, yön ve hız kaydırması verilir, KOY düğmesiyle dönülür.
7. Her adımda ekran görüntüsü alınır ve sürecin yaşadığı doğrulanır.
8. Logcat çökme, yerel sinyal ve ANR için taranır. Unity istisnaları ayrıca listelenir.
9. `bay-last-run.txt` alınır. Dosya yoksa veya bu turda yenilenmediyse tur başarısız sayılır.
10. `report.md`, `report.json`, `commands.txt`, `logcat.txt`, `bay-last-run.txt` ve ekran görüntüleri `Logs/emulator-regression/<zaman>/` altına yazılır.

### Düğme konumları

Konumlar çalışma anında `CareerMenu.cs` kaynağından okunur. Keşif başlat düğmesi `Explore.cs` içindedir. Beklenen düzen bulunamazsa betik durur.

| Düğme | x | y |
|---|---|---|
| Kariyer | 1330 | 502 |
| Sonsuz | 1970 | 502 |
| 60 sn yarış | 1330 | 679 |
| Serbest | 1802 | 679 |
| Keşif | 2116 | 679 |
| Mağaza | 1330 | 855 |
| Görevler | 1814 | 855 |
| Ayarlar | 2129 | 855 |
| Koy (Kariyer, Ayarlar) | 2126 | 855 |
| Koy (Görevler) | 2130 | 852 |
| Mağaza kapat | 2215 | 134 |
| Keşif başla | 1330 | 855 |
| Sürüşten çık (KOY) | 167 | 982 |

**Kanıt.** `--dry-run` 11 adımlık turu planladı ve rapor yazdı. `Tools/test_emulator_regression.py` içindeki 5 test geçti: düğme konumları, güvenli alan kayması, kilit, logcat taraması ve yalnız tap/swipe kullanımı.

**Sınır.** Betik ekran içeriğini tanımaz; bir dokunuş boşa giderse sonraki adımlar yanlış sayfada sürebilir. Ekran görüntüleri gözle incelenmelidir. Tur sırasında yapılan sürüşler cihazdaki oyuncu kaydına altın ve XP ekler. Kilit biçimi projede tanımlı değildi; özel oluşturulan bir dosya kullanıldı. Diğer araçlar aynı dosyayı aynı biçimde kullanmalıdır.

**Kutu.** Gerçek emülatörde bir tur geçtikten sonra kapatılmalı. OR-113 yol haritasında yok; birleştirmede eklenmelidir.

## Birleştirmede yapılacaklar

1. `Fauna.Credits` satır sonlarını her durumda normalleştirsin. Kaynaklar sayfasına Kai için Meshy atfı, lisans bağlantısı ve değişiklik notu eklensin; alt bilgideki sabit `Sketchfab` yazısı kayda göre değişsin. Unity paketlerinin üçüncü taraf bildirimleri için bir sayfa eklensin.
2. `LocalErrorLog.Default()` açılışta `Attach()` ile bağlansın ve kapanışta `Dispose()` edilsin.
3. OR-109 sahip kararları alınsın.
4. Onaydan sonra ilk AAB üretilsin ve `Checklist.md` izlensin.
5. `Tools/emulator_regression.py` gerçek emülatörde çalıştırılsın. Ana menü düzeni değişirse betikteki ayrıştırma güncellensin.
6. OR-113 yol haritasına ve panoya eklensin.
