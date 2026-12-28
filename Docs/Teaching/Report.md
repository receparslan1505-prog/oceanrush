# Son hareket tekrarı ve ilk dakika

28 Aralık 2026 · OR-090 ve OR-092

İki bağımsız model hazır. Oyun akışı, arayüz ve kayıt biçimi değişmedi. İki kutu da sahneye bağlanıp oyuncu denemesi yapılana kadar açık.

Unity 6000.7.1f1, Android hedefi, `OceanRush.Tests.ProjectChecks.RunFromBatch` ile EditMode sonucunda **411/411 geçti**, hata ve atlama yok. `Logs/OceanRush-EditMode.xml` 28.12.2026 13:27:38 TRT’de yazıldı. XML bitiş saati 10:27:37 UTC. Yerel günlük `Logs/p03-tests.log`. `TeachingTests` içinde 8/8 geçti.

## OR-090 · Son hareket tekrarı

**Kabul ölçütü.** Son birkaç saniyenin tahta konumu ve dönüşü sabit kapasiteli bir halka tamponda kalır. Tekrar doğru zaman sırasını, taklayı ve son iniş pozunu korur. Yeni sürüşe eski poz taşınmaz.

`ReplayBuffer` varsayılan olarak son 4 saniyeyi en fazla 481 pozda tutar. 120 Hz fizik için iki uç örnek de sığar. Her kayıt bir `Pose` ve simülasyon zamanı taşır. Kapasite veya zaman sınırı aşılınca en eski örnekler çıkar. Kayıt aralığı değişirse oynatma gerçek zaman damgalarına göre konumu doğrusal, dönüşü `Quaternion.Slerp` ile hesaplar. Oynatırken gelen kayıtları reddeder. Diske yazmaz, hayalet kaydını ve skoru değiştirmez.

| EditMode kanıtı | Sonuç |
|---|---|
| `ReplayRetainsTheFlipAndTouchdownFromSurfMotion` | Gerçek `SurfMotion` ön taklasında ters poz 1 mm ve 0,1° tolerans içinde geri geldi, son iniş pozu eşleşti. |
| `ReplayWrapsAndInterpolatesAcrossTheSeam` | Üç yuva yedi kayıtla sarıldı. 350° ile 10° arasındaki kısa dönüş, son poz, tekrar başlatma ve kayıt kilidi geçti. |
| `ReplayExpiresByTimeAndClearsBetweenRides` | Düzensiz örnekler, dört saniyelik sınır, uzun ara, temizleme ve yetersiz örnekler geçti. |
| `ReplayRejectsInvalidSamplesWithoutMovingTheClock` | Geçersiz poz, geriye giden veya yinelenen zaman ve geçersiz oynatma adımı reddedildi. |

**Birleştirme ve kalan iş**

1. `SurfRide` başına bir tampon oluştur. `ResetBay` içinde `Clear()` çağır. `Advance` içinde `Deck.SetPositionAndRotation` sonrası ve `BayStep` öncesinde `Record(motion.Time, pose)` ile çek. Böylece son iniş ve takladaki dönme merkezi düzeltmesi kayda girer. Lobi, duraklama ve tekrar sırasında çekimi kapat.
2. Sonuç ekranında en az iki kare varsa tekrar seçeneği sun. `Begin(out pose)` ilk pozu verir. Canlı sürüşü durdur, ayrı görsel kopyayı `Advance(Time.unscaledDeltaTime, out pose)` başarılı oldukça güncelle. Son karede `Playing` kapanmış olsa da dönen pozu uygula. Çıkarken `Stop()` çağır ve kamera ile giriş durumunu geri yükle. Tekrarda `BankRun`, hayalet kaydı ve ödülleri yeniden tetikleme.
3. Bu model tahta kökünü kaydeder. Eklem animasyonu, su, kamera ve ses tekrarını içermez. Sahne denemesinde son hareketin kadrajını, sonuç ekranına dönüşü, kesmeyi, azaltılmış hareket ayarını ve ödülün tek kez verilmesini doğrula.

## OR-092 · İlk dakikada öğretim

**Kabul ölçütü.** Türkçe ve İngilizce yönlendirmeler dalgadan ayrılma ve yeniden tutunma, suda dönüş ve nitro kullanımını sırayla öğretir. Girdi denemesi tek başına aşamayı geçirmez. Oyuncu istediği aşamada atlayabilir. 60 saniye dolduğunda tamamlanmayan ders başarı sayılmaz.

| Aşama | İlerleme koşulu |
|---|---|
| `LeaveWave` → `CatchWave` | Sudayken yön büyüklüğü 0,62’yi aşar ve tahta dalgadan ayrılır. |
| `CatchWave` → `Turn` | `Catches` artar. Başlangıçtaki otomatik tutunma sayılmaz. |
| `Turn` → `Nitro` | Yeni puan getiren dip dönüşü, tepe dönüşü, carve, snap veya reentry gerçekleşir. |
| `Nitro` → `Completed` | Rezerv boşken kapsül, doluyken düğme anlatılır. Yalnızca `Activations` artışı tamamlar. |

- `TeachBothBreaksWithActualRideCommands(OpenRight/OpenLeft)` her iki yönde 60 Hz komutlarla, Rolling ve 137 tohumuyla çalıştı. İki koşu da 5,57 sn’de tamamlandı. Her birinde iki tutunma, bir kapsül, boş rezervle başarısız bir dokunuş ve bir başarılı nitro vardı. Bu süre otomatik sürücünündür.
- `IdleBoostAndEarlyNitroCannotSkipLessons` boşta sürüşü, erken nitroyu, değişmeyen zamanı ve kalıcı atlamayı sınadı.
- `FirstMinuteExpiresWithoutGrantingSuccess` 60 saniyenin iki yanında süre sınırını doğruladı. `Expired`, `Skipped` ve `Completed` birbirinden ayrı son durumlardır.

**Birleştirme ve kalan iş**

1. İlk öğretim sürüşünü `OpenRight` veya `OpenLeft` çizgisinde, `Course=true`, tüp kapalı ve bırakınca kalkış ile başlat. Mevcut klasik kariyerde tutunma ve nitro etkin olmadığı için bu dersi doğrudan ilk kariyer bölümüne bağlama. Her yeni denemede ayrı `TutorialFlow` oluştur.
2. `SurfRide.Advance` içinde `motion.Step` öncesi hareketin kopyasını al. Hemen sonrasında `flow.Observe(before, motion)` çağır. Sayaç simülasyon zamanını kullanır. Duraklama sayılmaz. Düşüşte ipucunu gizle ve yeniden başlatırken akışı yenile.
3. `flow.Active` iken `Prompt(profile.english, motion)` ve `SkipLabel(profile.english)` metinlerini güvenli alanda göster. Atla düğmesinin dokunuşunu yön veya nitroya iletmeden `Skip()` çağır. Son durumları ayrı saklama kararını kayıt geçişinde ele al. Gerçek cihazda iki dil, solak düzen, kapsül kaçırma, ara verme, yeniden başlatma ve ilk dakikada anlaşılabilirliği dene.
