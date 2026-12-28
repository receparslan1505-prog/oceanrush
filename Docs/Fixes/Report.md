# Android emülatör bulguları · 28 Aralık 2026

[Yol haritası](../AndroidRoadmap.md) · [Görev panosu](../../TASKS.md) · [Liman](../Harbour/Report.md)

Değişikliklerin başlangıç noktası `391dd30`. 0.11.0 paket sürümü ve sürüm kodu 13 korundu. OR-111, OR-112 ve OR-113 yalnızca plana eklendi. Sıradaki iş OR-084.

## Nedenler ve düzeltmeler

| Kimlik | Bulgu ve çözüm |
|---|---|
| FIX-01 | Menüde tahta ucu kadraja sığmıyordu. Sol taraftaki boş alanın merkezine göre göz konumu, bakış açısı ve ekran oranına bağlı mesafe ayarlandı. Salınım her karede sabit taban poza ekleniyor. Alt sayfalar aynı hesabı kullanıyor. |
| FIX-02 | Keşif ve Serbest çapraz sürüşte kamera yüksekliği tabana göre 3,9 m’den 2,65 m’ye indi. Dalga yüzü ve açık su için takip mesafeleri kısaldı. Su yüzeyini denetleyen örnekler, ufuk, geçitlere yaklaşma ve tüp geçişi korundu. |
| FIX-03 | 108 m’deki adanın 6 m derinlik yarıçapı ve 1 m tahta payı 101 m’de başlıyordu. Keşif’in ilk geçişinde orta hat açıldı. Görünürlük, çarpışma, canlıların kaçınması ve yön uyarısı aynı kurala bağlı. 396 m’deki ada ve Serbest’teki ilk ada hâlâ engel. |
| FIX-04 | İniş ve düşüşte ekrana yazılan değer tam dereceye yuvarlanıyor. Puan, denge ve kalkan kesirli değeri kullanmaya devam ediyor. |
| FIX-05 / OR-089 | Son gerçek iniş açısı yeni kalkışta ve çarpışmada saklanıyor. Henüz iniş yoksa çizgi görünüyor. Kaya ve tüp darbesinin animasyon için kullandığı 90° ekrana yazılmıyor. Sonuçta eksik ana hedef veya tur durumu, düşüşte açı sınırı, kaya ya da tüp duvarı gösteriliyor. |
| FIX-06 | Önceki ölçüt merkezden 1,2 m uzaklaşmaktı. Kısa bir dönüşten sonra merkeze dönmek hedefi kaçırabiliyor, havada sürüklemek ise sayılabiliyordu. Artık 120 Hz adımda su üstünde en az %20 yön girdisiyle aynı yönde 32 cm yol almak veya gerçek bir dönüş hareketi yapmak yeterli. Bu aralık kısa sürüklemeyi tanır ve parmak titremesini eler. Rekor bildirimi hedef satırını gizlemiyor. |
| FIX-07 | Türkçe ve İngilizce tekrar metinlerinde mobil platform veya dokunmatik ekran varken klavye kısayolu gizleniyor. Masaüstünde R çalışıyor. |
| FIX-08 | Sonuçta eksik hedef dahil tüm bitişlerde sörfçü sol alana yerleştiriliyor. Zafer pozu hâlâ başarı koşuluna bağlı. Düşüşte kamera ilk çarpma noktasından ayrılıp dönen gövdenin ortasını izliyor. |

## Sayaç denetimi

60 bölümün hedefleri aynı `BayRoute.Count` üzerinden okunuyor. Dönüş yalnızca ilk bölümde isteniyor. Hassas iniş ile takla sayımı görüntü karesinden fizik adımındaki iniş çözümüne alındı. Bir zincirde önce takla sonra 360 yapılırsa önceki kod yalnızca son numarayı gördüğü için taklayı kaçırıyordu. Başarıyla inen zincirin tamamı taranıyor. Düşüşte puan ve hedef ilerlemesi yazılmıyor. Kalkış, iniş, numara, en yüksek kombo, puan, yıldız ve mesafe kendi sayaçlarını kullanıyor. `PlayAllStages` artık bu hesapları test içinde kopyalamadan 60 ana hedefi sınar.

## Doğrulama

Unity 6000.7.1f1 ile toplu çalıştırmada `Logs/OceanRush-EditMode.xml` 28.12.2026 12:55:13 TSİ’de yenilendi. **242/242** geçti. Klasik `ReplayParadiseBay070` ve mevcut OR-073–083 kontrolleri dahil. Yeni testler aşağıda.

- `LobbyAndResultFitLongestBoardBesidePanel`
- `PassageCameraKeepsBothTipsAbovePause`
- `ExploreOpeningClearsBothBreaksWithoutSteering`
- `CareerTurnCountsShortWaterDragAndSurvivesRecentering`
- `AirSteeringDoesNotCompleteWaterTurn`
- `CleanAndFlipGoalsUseEntireLandedChain`
- `ResultPreservesLastAngleAcrossFlightAndObstacle`
- `TouchRetryOmitsKeyboardHintInBothLanguages`

`AndroidPrototype.BuildFromBatch` giriş noktası `-oceanrushApk OceanRush-fix08.apk` ile çalışır. Mevcut dosya adını reddeder. `Builds/OceanRush-fix08.apk` ARM64 IL2CPP, com.oceanrush.prototype, 38.061.774 bayt. APK v2 imzası doğrulandı. Önceki deneme paketleri ayrı adlarla korundu.

### Ekran kanıtı

Android 17, emulator-5554, 2400×1080. Yerel kareler ve tur kayıtları `Logs/emu/fix08/` altında. Emülatör kapanınca aynı sanal cihaz kayıtları silinmeden yeniden başlatıldı. Son paket kuruldu ve kilit bırakıldı.

- İlk düzeltme paketinde `turn.png` ve `cleared.png` kısa sürükleme sonrasında Dönüş 1/1, başarılı sonuçta son iniş 25° gösterdi. `landing.png` üzerinde 18° görüldü. `failTemp.png` üzerinde 0/1, son iniş 16° ve eksik hedef Dönüş görüldü. `fall2.png` üzerinde 63°, 40° sınırı ve klavye ipucu olmayan tekrar düğmesi doğrulandı. Sörfçü başarılı ve başarısız sonuçta sol alana sığdı.
- İlk kontrolde geçitte duraklatma düğmesi tahtayı örtüyordu. Kamera artık iki ucu düğmenin üzerinde tutacak kadar eğiliyor. Menüde yakın dalga bir karede tahta ucunu örttüğü için taban göz yüksekliği ve yakın kesme düzlemi de ayarlandı.
- Son APK’da `final-lobby.png`, `final-idle.png`, `final-explore-menu.png` karelerinde tahta, sörfçü ve menü kadraja sığdı. Sekiz düğme ve KOY dönüşü korundu. `final-practice2.png` 98 m’de adayı, `final-island.png` 110 m’de açık Keşif hattını gösteriyor. Yön vermeden 295 m geçildi ve 392 m’de ikinci adaya çarpıldı. `final-end.png` içinde sörfçü ortada, “Kayaya çarptın”, “Son iniş —” ve “TEKRAR • DOKUN” okunuyor. `final-explore.txt` tur raporudur.

### Kalan gözlemler

`final-cave.png` içinde 226 m’de duraklatma düğmesi tahtayı örtmüyor ancak yön etiketi başın bir kısmına denk geliyor. Son kamera ayarından sonra kariyer sonucu ve açılı düşüş yeniden oynatılmadı. Bunlar önceki pakette görsel olarak kontrol edildi. Fiziksel S22 ölçümü yapılmadı. Emülatör sonucu telefona genellenemez.
