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

# FIX-09–FIX-16 ve QA-2 · 0.12.0

Başlangıç noktası, `d999a4a` commitini main dalına alan `a01db94` birleştirmesidir. Paralel dalın daha yeni commitleri alınmadı. `Career.cs`, `AudioLayers.cs` ve `Achievements.cs` dosyalarına dokunulmadı. Sıradaki iş OR-084.

| Bulgu | Düzeltme |
|---|---|
| FIX-09 | Hayalet kayıtları mobil cihazda arka planda okunup yazılıyor ve bellekte tutuluyor. Ada renklendirmesi, HUD metinleri, pil sıcaklığı ve titreşim bağlantısı tekrarlanmıyor. Gizli nesneler yükleme ekranının arkasında bir kez çiziliyor. |
| FIX-10 | Android açılış görseli ve oyun içi yükleme ekranı eklendi. Koyu Unity açılış karesi kapatıldı. |
| FIX-11 | Sürüm adı 0.12.0, sürüm kodu 14. Hayalet kayıtları sürüme bağlı olduğu için 0.11.0 hayaletleri gösterilmez. |
| FIX-12 | Puanın altına `SERİ n/6` (`FLOW n/6`) yazısı ve altı bölmeli gösterge eklendi. |
| FIX-13 | Yatay kaydırma eşiği kısaldı, aynı dokunuşta ikinci dönüş alınabiliyor, dönüş sırasında gelen ikinci komut sıraya alınıyor ve kaydırma başlarken tutuş bastırılıyor. Beceri yastığı sıradaki dönüşü yazıyor. |
| FIX-14 | Kaya kenarındayken turuncu uyarı, başarılı yakın geçişte altın renkli `YAKIN GEÇİŞ +75` etiketi gösteriliyor. |
| FIX-15 | Balina gövdesi genişletildi, sırtı koyu maviye boyandı ve su fışkırması eklendi. Yunus, balina ve orka için karşılaşma etiketi gösteriliyor. |
| FIX-16 | Keşif yön etiketi ekranın ortasından sol üstteki hız göstergesinin altına taşındı. |
| QA-2 | `bay-last-run.txt` içine mekanik sayaçları, geçiş süresi ve ses katmanı durumu eklendi. |

## FIX-09 · Uzun kareler

Tur ölçümü `Time.unscaledDeltaTime` değerini `Update` başında okuduğu için menüden tura geçiş karesi de turun en uzun karesine giriyor. Kod incelemesinde şu kaynaklar bulundu:

- Hayalet JSON dosyası tur başında eşzamanlı okunuyor, tur sonunda eşzamanlı yazılıyordu. `GhostCache` okumayı ve yazmayı arka plan görevine aldı. Açılışta ve kariyer sayfasında ilgili beş bölümün kayıtları önceden isteniyor. Yeni turun kare listesi baştan ayrılıyor. Kayıt geçici dosyaya yazılıp değiştiriliyor; uygulama arka plana geçerken en fazla 500 ms bekleniyor. Editör ve otomatik testler eski eşzamanlı yolu kullanıyor.
- `ApplyCollection` menüde her karede ada parçalarının adlarını okuyordu. Renklendirme yalnızca dünya değişince yapılıyor.
- İlk ölçüm karesindeki pil sıcaklığı sorgusu açılışa alındı. Sonraki turlar önceki turun son değerini kullanıyor.
- Titreşim servisi ve `VibrationEffect` sınıfı bir kez bulunup saklanıyor.
- Havadaki numara yazısı ve keşif yön etiketi yalnızca değer değişince yeniden üretiliyor. Kıyı gölgelendiricisi bir kez yükleniyor.
- Gizli sürüş nesneleri, HUD ve sık kullanılan yazı karakterleri yükleme ekranının arkasında önceden hazırlanıyor.

Ölçümler emulator-5554 üzerinde Kariyer 01 ile alındı. Görevdeki 300 ms değeri bu oturumda tekrarlanmadı; önceki FIX-08 kaydı 66,7 ms idi.

| Paket | Tur | En uzun kare | En uzun karenin anı | Geçiş hazırlığı | Menü hazır |
|---|---|---|---|---|---|
| 0.11.0 fix08 | Açılıştan sonraki ilk | 150,0 ms | — | — | 8,08 s |
| 0.11.0 fix08 | Tekrar | 50,0 ms | — | — | 8,08 s |
| 0.12.0 ilk deneme | Açılıştan sonraki ilk | 116,7 ms | 3,98 s | 21,6 ms | 6,34 s |
| 0.12.0 ilk deneme | Tekrar | 16,7 ms | 0,02 s | 15,1 ms | 6,34 s |
| 0.12.0 son | Açılıştan sonraki ilk | 183,3 ms | 0,18 s | 30,1 ms | 5,60 s |
| 0.12.0 son | Tekrar | 16,7 ms | 0,02 s | 14,4 ms | 5,60 s |
| 0.12.0 son, yeniden açılış | Açılıştan sonraki ilk | 166,7 ms | 0,17 s | 28,8 ms | 4,24 s |
| 0.12.0 son, yeniden açılış | Tekrar | 16,7 ms | 0,02 s | 15,3 ms | 4,24 s |

Tekrar geçişleri 50,0 ms’den 16,7 ms’ye indi ve bu turlarda 33,34 ms’yi aşan kare kalmadı. Açılıştan sonraki ilk geçiş iyileşmedi; son pakette 0.11.0 ölçümünden 17–33 ms daha uzun. `Restart` hazırlığı yaklaşık 30 ms sürdüğü için gecikmenin büyük kısmı hazırlığın dışında. İlk denemenin ilk turunda 0.12.0 hayaleti henüz yoktu. Son pakette yükleme sırasındaki ısıtma genişletildi. 0.11.0 ölçümünde yeni ses katmanları da bulunmuyordu. Olası kaynaklar ilk çizim veya GPU hazırlığı, ses kliplerinin yüklenmesi ve eklenen ısıtmadır; hangisi olduğu ayrıştırılamadı. İki APK sınırı dolduğu için üçüncü derleme yapılmadı. Menü hazır süresi emülatörde 3,9–8,1 s arasında oynadığı için tek başına iyileşme kanıtı sayılmadı.

## FIX-10 · Yükleme ekranı

Eski koyu kare Unity açılış ekranının arka plan rengiyle aynıydı. `AndroidPrototype.ApplySplash` bu ekranı kapatıyor ve `Resources/OceanRushLoading.png` görselini Android açılış görseli yapıyor. Oyun açılınca aynı görsel ilerleme çubuğuyla gösteriliyor, sahne bir kare sonra kuruluyor ve hazırlık bitince ekran kaldırılıyor. Editör ve toplu çalıştırma doğrudan kuruluyor. Görseldeki yazı iki dilli, çünkü Android açılış görseli oyun dili okunmadan önce gösteriliyor.

## FIX-11 · Sürüm

`AndroidPrototype.Version` 0.12.0, `VersionCode` 14. `GhostRun.Compatible` kayıt sürümünü `Application.version` ile karşılaştırır. Bu nedenle 0.11.0 ile kaydedilmiş hayaletler 0.12.0’da gösterilmez; her bölüm yeniden oynandığında yeni sürümle kaydedilir. Kariyer ilerlemesi, altın ve ayarlar bu kontrolden etkilenmez.

## FIX-12 · Seri göstergesi

Gösterge `Landing.Flow` değerini okur. İlk iki bölme turkuaz, zincir kapasitesinin arttığı üçüncü bölmeden itibaren altın renklidir. Metin yalnızca değer veya dil değişince yenilenir.

## FIX-13 · Ters 360 ve 540

Eski `RideInput` yatay dönüş için ekran yüksekliğinin %12’sini istiyor, her dokunuşta tek hareket kabul ediyor ve parmak kayarken tutuşu açık tutuyordu. Dönüş sürerken gelen ikinci komut boşa gidiyordu. `TouchDeck` üzerindeki `TUT · 540` yazısı da 540’ın tutuşla yapıldığını düşündürüyordu.

- `RideInput.EasySpin` oyun oturumunda açılıyor. Varsayılanı kapalı olduğu için `ReplayParadiseBay070` ve mevcut testler eski girdiyi kullanıyor.
- Yatay eşik ekran yüksekliğinin %7’si ve hafif çapraz kaydırmalar da kabul ediliyor. Takla eşiği %8,5 olarak kaldı.
- Parmak yatayda %3,5’ten fazla kaydığında tutuş bastırılıyor. Parmak yaklaşık 12 kare durursa tutuş yeniden açılıyor.
- Kalkış anında basılı tutulan parmağın başlangıç noktası yenileniyor.
- Aynı dokunuşta geri kaydırma veya kısa bir duraklamadan sonra yeni kaydırma ikinci dönüşü başlatıyor.
- Dönüş veya takla sürerken gelen dönüş komutu saklanıyor ve hareket bitince uygulanıyor. İnişte bekleyen komut siliniyor.
- Dokunuşun başlangıç, durma ve bitiş konumları da işleniyor.
- Beceri yastığı havada `‹TERS 360›` ve `TUT · TUTUŞ` yazıyor. Dönüşten sonra zincirde yer varsa `540°` ve `TEKRAR KAYDIR` gösteriyor.

Puan, zincir kapasitesi ve 540 koşulu değişmedi. Solak düzen aynı `RideInput` yolunu kullanıyor ve iki düzende de test edildi.

## FIX-14 · Yakın geçiş

Sörfçü kayanın yakın geçiş bandındayken seri göstergesinin altında `Kaya kenarı • Temiz geç` uyarısı çıkıyor. Geçiş tamamlanınca etiket 1,1 saniye `YAKIN GEÇİŞ +75` oluyor ve kısa bir büyüme hareketi yapıyor. Azaltılmış hareket ayarında büyüme kapalı. Puan ve bant genişliği aynı.

## FIX-15 · Balina

Balina gövdesi ortada en fazla %32 genişliyor ve %28 kalınlaşıyor. Sırt maviye, karın açığa çekildi. Karşılaşmanın ortasında sırttan kısa bir su fışkırması çıkıyor. Canlı kadrajdayken sol üstte `Yunus eşlik ediyor`, `Balina göründü` veya `Orka göründü` etiketi 1,5 saniye kalıyor. Karşılaşma mesafeleri ve keşif koşulları değişmedi.

## FIX-16 · Yön etiketi

Etiket sol üstteki hız göstergesinin altında. Karşılaşma etiketi onun altına, yakın geçiş etiketi sağda seri göstergesinin altına yerleşiyor. Bu alanların birbirine ve sörfçünün bulunduğu orta bölgeye girmediği testle denetleniyor.

## QA-2 · Tur raporu sayaçları

`RunTally.Report` dört satır ekliyor:

- Kusursuz iniş, yavaşlama, en yüksek seri (Flow) ve en yüksek kombo.
- Denge kurtarma, yakın geçiş ve en uzun zincir. Denge kurtarma, denge gücü açıkken 40° sınırını aşıp denge penceresinde kalan inişleri sayıyor.
- Tekrar indirimi: kaç kez uygulandığı ve taban puandan düşen toplam.
- Kullanılan hava ve su numaralarının adları.

Hava numaraları, zincir ve tekrar indirimi yalnızca başarılı inişte yazılıyor. Sayaçlar puanlamayı değiştirmiyor. Rapor, hareket durumu sıfırlanmadan önce yazılıyor. Ayrıca `Restart` süresi, en uzun karenin anı ve ses katmanlarının durumu eklendi.

## 0.12.0 doğrulaması

Birleştirmeden sonra EditMode **273/273** geçti (10:00:30 UTC). Düzeltmelerden sonra `Logs/OceanRush-EditMode.xml` 28.12.2026 10:18:00 UTC’de yenilendi ve **286/286** geçti. `ReplayParadiseBay070` dahil. Yeni testler `Fix16Tests.cs` içinde:

- `GhostCacheLoadsOnceAndWritesInBackground`
- `LoadingScreenCoversPlayerBootOnly`
- `AndroidVersionIsRaisedAndGhostsFollowIt`
- `HudShowsFlowStreak`
- `EasySpinCatchesShortAndRepeatedSwipes(False)` ve `(True)`
- `EasySpinRearmsAtTakeoffAndKeepsGrabs`
- `SecondSpinWaitsForTheFirstToFinish`
- `SkillPadNamesTheNextSpin`
- `NearPassCueWarnsThenRewards`
- `WhaleIsBulkierAndEncountersAreNamed`
- `RideCuesStayClearOfTheSurferAndEachOther`
- `RunReportCountsRideMechanics`

`Builds/OceanRush-fix16.apk` ARM64 IL2CPP, com.oceanrush.prototype, 38.228.192 bayt. Kurulu pakette sürüm adı 0.12.0 ve sürüm kodu 14 okundu. İlk deneme paketi `Builds/OceanRush-fix16-first-pass.apk` adıyla saklandı.

### 0.12.0 ekran kanıtı

Android 17, emulator-5554, 2400×1080. Kareler, tur kayıtları ve logcat çıktıları `Logs/emu/fix16/` altında.

- `before-boot1.png` eski koyu açılışı, `final-boot2.png` yeni yükleme ekranını, `first-pass-loading.png` oyun içi yükleme ekranını gösteriyor. `final-boot11.png` içinde sekiz ana menü düğmesi ve sörfçü yerinde.
- `final-result.png` Kariyer 01 sonucunu gösteriyor: Hedef tamam, 345 puan, son iniş 25°.
- `final-fall6.png` açılı düşüşü gösteriyor: 178°, “İniş açısı 40° sınırını aştı” ve “TEKRAR • DOKUN”.
- `final-whale8.png` içinde `SERİ 3/6`, `Balina göründü` ve koyu, geniş gövdeli balina görünüyor. İlk denemede su fışkırması direk gibi duruyordu ve etiket balina kadraj dışındayken çıkıyordu; son pakette ikisi de düzeltildi.
- `final-pass8.png` içinde `Mavi resif 48 m` sol üstte ve sörfçünün başı açık.
- İlk deneme paketinde `spins.txt` Ters 360 ve 540 ile 2’lik zincir kaydetti; tutuş kaydedilmedi. Son pakette `final-spins.txt` Ters 360, 1 kusursuz iniş, 1 yavaşlama, en yüksek seri 3 ve 2 kez tekrar indirimi kaydetti. Diğer turlarda Floater, Reentry ve Dip dönüşü de raporlandı.
- logcat içinde Unity istisnası, `Audio layers unavailable` veya hayalet kayıt hatası yok. Tur raporu `Ses katmanları: Paradise Bay / menü var / ipucu var` yazdı ve Android ses akışı başladı. OR-111 bu denetime dayanarak kapatıldı.

### 0.12.0 kalan gözlemler

- Açılıştan sonraki ilk tur geçişinde 167–183 ms’lik kare sürüyor. Nedeni için profiler ölçümü gerekiyor.
- Yakın geçiş etiketi ve denge kurtarma sayacı yalnızca EditMode testleriyle doğrulandı. adb kaydırmalarıyla kayaya çarpıldı veya bant kaçırıldı.
- 540 zinciri emülatörde ilk deneme paketinde görüldü; son pakette yalnızca Ters 360 kaydedildi. İki paket arasında girdi kodu değişmedi.
- Keşif geçidinde `Balina göründü` etiketi, balina dalga veya kaya arkasında kalırken de görünebiliyor (`final-pass5.png`, `final-pass6.png`). Kadraj kontrolü engelleri hesaba katmıyor.
- Kapsam dışı: `GoHome` tur ortasında `selected` değerini -1 yaptığı için yarıda bırakılan turun raporu `Course -1` yazıyor.
- Ses kulakla dinlenmedi. Fiziksel S22 ölçümü yapılmadı ve emülatör süreleri telefona genellenemez.

## w03 · Tur raporu ve balina etiketi

KOY ile çıkışta `FinishSample()` artık `selected` ve geçici dünya silinmeden önce çağrılır. Önceki sürümde yarım kalan tur hangi moddan gelirse gelsin `Course -1` yazıyordu. Sonsuz modun kodu hâlâ -1. `Logs/emu/w03/hardware/` altındaki dört tur raporunda Sonsuz -1, Yarış -2, Serbest -3, Keşif -4 olarak doğrulandı.

Balina etiketi güncel kameradan balinanın merkezine görüş açıkken gösterilir. Su yüzeyi yarım metre aralıklarla örneklenir, resiflerin çarpışma hacimleri de sınanır. Etiket önceki 1,5 saniyelik bekleme süresini kullanmaz. Keşif kaydı görüşle birlikte açılır. `WhaleSightLineRejectsWaterAndReef` su ve kaya engellerini sınar. `Logs/emu/w03/sight0.png` içinde 189 m'de etiket yok. `sight1–3.png` içinde 197, 207 ve 220 m'de balina ve etiket beraber görünür. `sight4–6.png` içinde 231–241 m'de dalış sırasında etiket kalkar. Merkez suya girdiğinde kuyruk hâlâ görünebilir.

Keşif geçidindeki önceki sorun da yeniden denendi. `pass5.png` ile `pass9.png` arasında 196–236 m'de kaya ve dalga arkasındaki balina için etiket görünmedi. `pass-home.png` KOY dönüşünü doğruluyor.

Kariyer 01 yarıda bırakıldı. `Logs/emu/w03/career1.png` ekranında Dümen bölümü açıkken KOY'a basıldı ve `career1-bay-last-run.txt` içine `Course 0 / seed 0` yazıldı. Kalan gözlem, bazı dalgalarda standart sonuç kamerasının tahtayı dalganın arkasında bırakması (`Logs/emu/w03/result1.png`). Sıralama ve dokunma alanları açık kaldı. Lobi kamerası değiştirilmedi. Emülatör süreleri S22 ölçümü yerine kullanılamaz.
