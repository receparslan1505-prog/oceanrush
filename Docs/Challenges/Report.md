# Mücadele, şampiyona ve günlük seri · OR-100, OR-101, OR-112 · 28 Aralık 2026

## Ana dal bağlantısı · w03

`59b2a3c` ile ana dala birleştirildi. İlk derlemede önizleme testi eski `BayRoute.Turned/Clean/Flips` alanlarına yazıyordu. Bu sayaçları ana dalda `SurfMotion` ve `Landing` tutuyor. Önizleme, aynı üç hedefi gerçek sayaçlarla sınamaya devam ediyor. Çalışma kopyasındaki CRLF satır sonları da düzeltildikten sonra 10:32:45 UTC'de 432/432 EditMode testi geçti.

- **OR-100** açılışta ek hedeflerle etkinleşir. `BankRun` başarılı ödeme sonrası ve aynı kayıt öncesinde mesafeyi ve `motion.Landing.Clean` değerini bir kez işler. Görevler ekranı her hedefin adını, ilerlemesini, ödülünü ve alınabilirliğini aynı `ChallengeStatus` kaydından okur.
- **OR-112** en az bir metre gidilen kayıtlı sürüşleri sayar. Keşif de bir sürüş olduğu için dahildir. Ödülsüz Serbest hariçtir. Görevler sayfası seri, rekor, sıradaki ödül, yedi günlük şerit, af hakkı ve varsa saat uyarısını gösterir. Bekleyen ödül tek dokunuşla cüzdana geçer.
- **OR-101** Görevler → Şampiyona yoluyla açılır. Ana menü sekiz düğmede kaldı. Dört etapta tohum, stil, dünya, hat ve süre `SharedRoute` değerleridir. Kupa boyunca ilk seçilen sörfçü korunur. Görüntü, ses ve sürüş geçici etap dünyasını kullanır. Profildeki dünya ve sörfçü değişmez.
- KOY ile çıkışta oyuncu aynı etabı tekrar deneyebilir. Düşüş ve süre bitiminde skor sıralamaya girer. Sonuçta dört bilgisayar rakibi, genel sıralama ve etap puanı görünür. Final ödülü önce profille, ardından kupa dosyasıyla saklanır. Kayıtlı ödül kimliği eski bir kupa dosyasıyla yeniden ödemeyi engeller.

### Doğrulama

Unity 6000.7.1f1, Android hedefi. İlk bağlantıda 10:36:37 UTC'de 435/435 geçti. İngilizce tekil gün düzeltmesi sonrası `Logs/OceanRush-EditMode.xml` bitişi 28.12.2026 10:51:37 UTC, dosya zamanı 10:51:38 UTC. **436/436 geçti**, atlama ve hata yok. `ReplayParadiseBay070` ve 100 aday rotanın sürüş testleri dahil. Yeni testler `CompetitionTests.cs` içinde.

- `BankRunCreditsExtrasAndStreakOnceAndResumesCup` geçici dosyalarda mesafe ve temiz iniş hedeflerini, tek günlük ödeme hakkını, yinelenen kayıtları, yarım etap tekrarını, geçici dünyayı ve dört etap sonunda tek ödemeyi denetler.
- `CreditsAcceptMixedLineEndingsAndIncludeKai` üç satır sonu biçimini, on bir kaydı, Kai bağlantılarını ve paket bildirimlerini denetler.
- `WhaleSightLineRejectsWaterAndReef` açık görüş ile suya veya kayaya takılan görüşü karşılaştırır.
- `EnglishStreakUsesSingularForOneDay` 0, 1 ve 2 günlük İngilizce seri metinlerini sınar.

İlk derleme `Builds/OceanRush-w03-first-pass.apk` adıyla saklandı. Android 17 / emulator-5554 / 2400×1080 üzerinde eski kayıt korunarak denendi. Kanıtlar `Logs/emu/w03/` altında. İlk Görevler görüntüsünde (`hardware/03-quests.png`) mevcut günlük yıldız 5/5 ve haftalık numara 16/20 korundu. Sürüşlerden sonra seri 1 gün, bekleyen 10 ve sıradaki 15 altındı. `quests.png`, `claimed.png` ve `daily.png` sırasıyla 604, 614 ve 654 altını gösterir. İkinci seri dokunuşu ek ödeme yapmadı. Son 40 altın günlük yıldız görevinden geldi.

### Emülatörde Gümüş kupa

İlk etaptan KOY ile çıkıp aynı 235 tohumuyla yeniden başlandı (`cup0.png`, `cup-exit.png`, `reopen.png`, `exit-championship.json`). İlk etabın ardından ana menüden tekrar girildiğinde sıralama ve ikinci etap korundu (`resume.png`). Etap raporlarının tohumları kupa dosyasındaki dört rota koduyla eşleşti.

| Etap | Tohum | Bitiş | Skor | Etap puanı | Görüntü |
|---|---:|---|---:|---:|---|
| 1 | 235 | 60 sn | 230 | 1 | `result1.png` |
| 2 | 305 | 60 sn | 753 | 1 | `result2.png` |
| 3 | 957 | 81° inişle düşüş | 2.697 | 7 | `result3.png` |
| 4 | 540 | 60 sn | 240 | 1 | `result4.png` |

Finalde Maya 3.920 skorla 10 puan topladı. Eşit puanlı Nora daha yüksek toplam skorla dördüncü oldu. Maya'nın beşincilik ödülü 22 altındı. Bakiye 713'ten 752'ye çıktı (17 sürüş + 22 kupa). `result4-championship.json` içindeki `paid=true` ile profilin `championshipPaid` kimliği doğrulandı. Haftalık numara hedefi 20/20 oldu. İki dokunuşta yalnızca bir kez 150 altın ödendi ve bakiye 902'ye çıktı (`weekly.png`, `weekly-claimed.png`).

### Son APK ve kayıt devamlılığı

İlk derlemenin İngilizce ekranında `1 days` yazıyordu (`quests-en.png`). İkinci derleme `Builds/OceanRush-w03.apk` üzerine kuruldu. `verified/03-quests.png` 902 altını, alınmış günlük ve haftalık ödülleri, bir günlük seriyi gösterdi. Sonraki regresyon sürüşlerinden sonra bakiye 910 oldu. `final-en.png` üzerinde `1 day` doğrulandı. Üç ödül düğmesine yeniden dokunulduğunda bakiye 910'da kaldı. Kupa kimliği ve ödeme önceki kayıttan yüklendi. Yeni kupaya farklı kimlikle girildi. İlk etap KOY ile bırakıldığında yeniden oynanabilir kaldı (`final-cup.png`, `final-stage.png`). Türkçeye dönüldü, dünya, solak düzen, ses ve hassasiyet korundu (`final-tr.png`, `final-home.png`). İki etkileşimli turda da logcat taraması çökme veya istisna bulmadı.

Emülatör profilinde yalnız Paradise Bay açıktı. Farklı dünya seçimi ve birden fazla UTC günü EditMode içinde denendi. Oyuncuyla zorluk ve ekonomi değerlendirmesi ayrıca yapılmalı. OR-090, OR-092 ve OR-095–099 oyun akışına bağlanmadı.

## Paralel dalın model raporu

Aşağıdaki model notları ve bağlantı planı birleştirme öncesindeki durumu anlatır.

## Özet

| Görev | Durum | Kutu |
|---|---|---|
| OR-100 Günlük ve haftalık mücadeleleri dengele | Model ve kayıt bağlantısı hazır | Kapatılabilir; arayüz bağlantısı birleştirmede |
| OR-101 Şampiyona modunu prototiple | Bağımsız model hazır | Kapatılabilir; arayüz bağlantısı birleştirmede |
| OR-112 Günlük seri ve ödül takibini oynanabilir yap | Model hazır | Kapatılabilir; yol haritasına eklenmeli |

EditMode sonucu **300/300** (28 Aralık 2026 10:16:06 UTC, `Logs/OceanRush-EditMode.xml`). `ReplayParadiseBay070` geçti. Bu bölüm için 29 yeni test eklendi: `ChallengeTests` 12, `ChampionshipTests` 9, `DailyStreakTests` 8.

## OR-100 · Günlük ve haftalık mücadeleler

**Kabul ölçütü.** `BaySave.Calendar`, `Target`, `Prize`, `Claim` ve `CareerTests` incelenir. Hedef ve ödüller oyuncu ilerlemesine göre ölçeklenir ve çeşitlenir. Eski kayıtlar bozulmaz.

### Önceki durum

Günlük görev her gün 5 yıldız için 40 altın, haftalık görev her hafta 20 numara için 150 altın veriyordu. Kalıcı görev 10 kombo için bir kez 100 altın veriyor. Hedefler oyuncunun ilerlemesinden bağımsızdı ve hiç değişmiyordu. Dönemler UTC gece yarısında ve pazartesi günü yenilenir; saat geri alınırsa dönem geri gitmez.

### Yeni model

Kod `Assets/_OceanRush/Runtime/Challenges.cs` içindedir.

**Kademe.** Geçilen kariyer bölümü veya toplam XP'den hangisi ilerideyse o kullanılır. Böylece yalnız Sonsuz mod oynayan oyuncu da ilerler.

| Kademe | Koşul | Günlük taban ödül | Haftalık taban ödül |
|---|---|---|---|
| Acemi | Başlangıç | 40 | 150 |
| Kıyı | 5 bölüm veya 500 XP | 50 | 180 |
| Açık deniz | 15 bölüm veya 2.500 XP | 60 | 210 |
| Usta | 30 bölüm veya 8.000 XP | 70 | 240 |

**Günlük hedefler**

| Görev | Acemi | Kıyı | Açık deniz | Usta | Ödül katsayısı |
|---|---|---|---|---|---|
| Yıldız topla | 5 | 8 | 12 | 16 | %100 |
| Numara yap | 3 | 5 | 8 | 12 | %100 |
| Tek turda kombo | 3 | 4 | 6 | 8 | %110 |
| Tek turda puan | 600 | 1.000 | 1.500 | 2.200 | %100 |
| Sürüş yap | 2 | 3 | 3 | 4 | %90 |
| Kariyer bölümü geç | 1 | 1 | 2 | 2 | %110 |
| Metre sür (ek) | 400 | 700 | 1.000 | 1.400 | %100 |
| Temiz iniş yap (ek) | 3 | 5 | 8 | 12 | %110 |

**Haftalık hedefler**

| Görev | Acemi | Kıyı | Açık deniz | Usta | Ödül katsayısı |
|---|---|---|---|---|---|
| Numara yap | 20 | 30 | 45 | 60 | %100 |
| Yıldız topla | 30 | 45 | 65 | 90 | %100 |
| Toplam puan | 3.000 | 5.000 | 8.000 | 12.000 | %100 |
| Kariyer bölümü geç | 4 | 6 | 8 | 10 | %110 |
| Farklı günlerde sür | 3 | 3 | 4 | 4 | %100 |
| Tek turda kombo | 4 | 6 | 8 | 10 | %110 |
| Metre sür (ek) | 2.500 | 4.000 | 6.000 | 9.000 | %100 |
| Temiz iniş yap (ek) | 15 | 25 | 40 | 60 | %110 |

Ödül 5'in katına yuvarlanır. Günlük ödül 35–75, haftalık ödül 150–265 altın aralığındadır.

### Kararlar

- **Ekonomi.** Mağazadaki tüm öğeler 4.350 altın tutar. Hedefler kademeyle yaklaşık üç kat artarken ödüller en fazla %75 artar. Böylece ilerlemiş oyuncu mağazayı birkaç günde bitirmez.
- **Başlangıç.** Acemi kademesindeki yıldız ve numara hedefleri eski değerlerle aynıdır.
- **Dönüşüm.** Görevler karışık bir sırayla döner. Bir tur içinde her görev bir kez gelir ve ardışık iki dönemde aynı görev çıkmaz. Sıra tarihten türetilir.
- **Sabit dönem.** Kademe, hedef ve ödül dönem başında belirlenir ve dönem boyunca değişmez.
- **Boş sürüş.** Puan, yıldız ve numarası olmayan sürüş, sürüş sayısı ve farklı gün görevlerine sayılmaz.
- **Ek görevler.** Metre ve temiz iniş `Settle` içinde bulunmaz. Bunlar yalnız `extras: true` ile açılır ve `TrackChallengeExtras` ile beslenir.
- **Kalıcı görev.** 10 kombo görevi değişmedi.
- **Ortak rota.** `ChallengeRoute(id)` o dönemin `SharedRoute` rotasını verir. Görevi tamamlamak için bu rota zorunlu değildir.

### Eski kayıtlar ve açılış

- Yeni alanlar `BaySave` içine eklendi. Kayıt sürümü 3 olarak kaldı. Eski dosyalarda bu alanlar boş gelir.
- Sistem `EnableChallenges` çağrılana kadar kapalıdır. `CareerMenu.cs` hâlâ sabit `BaySave.Target` ve `BaySave.Prize` değerlerini gösterdiği için hemen açmak ekranla ödemeyi tutarsız yapardı. `CareerTests` değişmeden geçer.
- Açıldığı anda ilerlemesi veya alınmış ödülü olan dönem eski görevle biter. Yeni görev bir sonraki dönemde başlar.
- Bozuk veya bilinmeyen görev verisi o dönem için yeniden üretilir.

**Kanıt.** `DisabledChallengesKeepFixedGoals`, `ChallengeTablesGrowWithProgress`, `TierFollowsStagesAndXp`, `RotationNeverRepeatsBackToBack`, `GoalIsFrozenForThePeriod`, `SettleFeedsEachChallengeKind`, `EmptyRunsAndFailedStagesDoNotCount`, `ActiveDaysCountOncePerDay`, `ClaimUsesScaledTargetAndPrize`, `ExtrasAreOptionalAndCountedOnce`, `OldSaveKeepsItsRunningGoals`, `ChallengeProgressSurvivesReloadAndRepairsBadData` ve mevcut `CareerTests`.

**Sınır.** Hedefler bölüm hedeflerinden türetilmiş başlangıç değerleridir. Oyuncu testinden sonra ayarlanmalıdır.

**Kutu.** Kapatılabilir. Arayüz bağlantısı birleştirmede yapılır.

## OR-101 · Şampiyona modu

**Kabul ölçütü.** Birkaç etaplı, puan toplayan ve rakip puanları olan bağımsız bir şampiyonluk modeli kurulur.

### Model

Kod `Assets/_OceanRush/Runtime/Championship.cs` içindedir.

- **Etaplar.** Dört etap, her biri 60 saniyelik bir `SharedRoute`. Rotalar oyuncunun sahip olduğu dünyalar arasında döner ve dalga biçimi her etapta değişir. 60 saniye, mevcut yarış moduyla aynıdır.
- **Katılımcılar.** Oyuncu ve dört bilgisayar rakibi. Rakipler oyuncunun seçmediği sörfçülerden gelir. Arayüzde bilgisayar rakibi oldukları belirtilmelidir.
- **Rakip puanları.** Lig tabanı, rakip becerisi (%70, %85, %100, %120), etap başına %10 artış ve ±%15 sapma ile tohumdan üretilir. Aynı tohum aynı kupayı verir.
- **Ligler.** Bronz 900, Gümüş 1.800, Altın 3.200 taban puan. `LeagueFor` OR-100 kademesini kullanır.
- **Puanlama.** Her etapta sıraya göre 10, 7, 5, 3 ve 1 puan verilir. Eşit puan aynı sırayı paylaşır.
- **Genel sıralama.** Toplam puan, sonra etap birinciliği, sonra toplam skor. Tam eşitlikte oyuncu öne geçer.
- **Akış.** Etaplar sırayla ve birer kez oynanır. Düşüş de o anki skorla kaydedilebilir.
- **Hayalet.** `Championship.GhostStage(i)` kariyer bölümlerinden ayrı bir hayalet numarası (1000+) verir. `UseGhostRival` uyumlu bir `GhostRun` skorunu yaklaşan etapta bir rakibin yerine koyar.
- **Ödül.** Bronz ligde sıraya göre 150, 100, 60, 30, 15 altın. Gümüşte 1,5 kat, Altında 2 kat. Ödül bir kez ödenir.
- **Kayıt.** `championship.json` ayrı dosyadır. Ödenen kupa kimliği `BaySave.championshipPaid` içinde de tutulur; eski bir kupa dosyası geri yüklense bile ödül ikinci kez verilmez.

**Kanıt.** `CupHasDistinctStagesAndRivals`, `SameSeedBuildsTheSameCup`, `CupUsesOwnedWorldsAndLeague`, `StagesArePlayedInOrderOnce`, `PointsAccumulateAcrossStages`, `TiedScoresShareAPlace`, `GhostCanStandInForARival`, `PrizeIsPaidOnceAfterTheFinal`, `StoreRoundTripsAndRejectsBrokenCups`.

**Sınır.** Rakip puanları oynanışla ölçülmedi. Hayalet eşleşmesi etap numarası ve tohumla yapılır; aynı tohumlu başka bir kupanın hayaleti de kabul edilebilir.

**Kutu.** Prototip olarak kapatılabilir.

## OR-112 · Günlük seri

**Kabul ölçütü.** Ardışık gün serisi, artan ödül, kaçırılan gün toleransı ve saat geri alma koruması içeren bir model yazılır.

### Model

Kod `Assets/_OceanRush/Runtime/DailyStreak.cs` içindedir. Durum `BaySave.streak` alanında tutulur; ödül ile altın aynı kayıtta birlikte yazılır.

- **Seri.** Oyuncu o gün sürüş yaptığında `CheckIn` seriyi ilerletir. Gün sınırı UTC gece yarısıdır. Aynı gün ikinci çağrı bir şey değiştirmez.
- **Ödül.** Yedi günlük döngü: 10, 15, 20, 25, 30, 40, 60 altın. Tamamlanan her hafta için her güne 5 altın eklenir; ek en fazla 20 olur.
- **Birikim.** Kazanılan ödül bekleyen bakiyeye yazılır ve `Claim` ile alınır. Oyuncu almayı unutursa ödül kaybolmaz. Bekleyen bakiye en fazla 500 altındır.
- **Tolerans.** Bir günlük boşluk bir kez affedilir. Af hakkı, ardından beş gün üst üste oynanınca geri gelir. İki veya daha fazla gün kaçırılırsa ya da af hakkı yoksa seri 1'den başlar. En iyi seri saklanır.
- **Saat geri alma.** Görülen en ileri zaman saklanır. Saat bundan 5 dakikadan fazla gerideyse veya son oynanan günden önceki bir güne düşerse `CheckIn` ve `Claim` reddedilir. 5 dakikaya kadar küçük sapmalar aynı zaman sayılır.

**Kanıt.** `ConsecutiveDaysBuildTheStreak`, `RewardsGrowAndStayCapped`, `ClaimPaysBankedRewardsOnce`, `OneMissedDayIsForgiven`, `GraceReturnsAfterSteadyPlay`, `LongerBreaksResetTheStreak`, `ClockRollbackPaysNothing`, `StreakSurvivesReloadAndOldSaves`.

**Sınır.** Çevrimdışı model saatin ileri alınmasını engelleyemez. Saati yanlışlıkla çok ileri alınmış bir cihazda saat düzeltilince seri o tarihe kadar bekler. UTC gün sınırı Türkiye'de saat 03:00'e denk gelir.

**Kutu.** Kapatılabilir. OR-112 yol haritasında yok; birleştirmede eklenmelidir.

## Birleştirmede yapılacaklar

### OR-100

1. `BaySession.InitializeBay` içinde profil yüklendikten sonra `profile.EnableChallenges(DateTime.UtcNow, extras: true)` çağrılır ve `Persist()` yapılır.
2. `BaySession.BankRun` içinde başarılı `Settle` çağrısından hemen sonra, `Persist()` öncesinde `profile.TrackChallengeExtras(runId, (int)motion.Distance, route.Clean)` çağrılır. Bu satır eklenmeyecekse `extras` verilmez.
3. `CareerMenu.cs` içindeki `Page.Quests` bölümünde `profile.Challenge(id)` kullanılır. Etiket `Title(profile.english)`, sayaç `Progress/Target`, ödül `Prize`, tıklanabilirlik `Ready` olur. `Claim` çağrısı aynı kalır.
4. İstenirse `ChallengeRoute(id)` ile o günün rotasına giden bir düğme eklenir.

### OR-101

1. Ana menüye şampiyona girişi eklenir. `ChampionshipStore.Default().Load()` boşsa veya bitmiş ve ödenmişse `Championship.For(profile, DateTime.UtcNow)` ile yeni kupa açılır.
2. Etap başlatılırken `cup.Route(cup.Current)` değerleri `PlayCourse` akışına aktarılır: `seed`, `waveStyle`, dünya ve 60 saniyelik süre. `PlayCourse` bugün tohumu rastgele seçtiği için rotayı dışarıdan alan bir yol gerekir. `profile.world` kalıcı olarak değiştirilmemeli veya etap sonunda geri alınmalıdır.
3. Etap bitince veya oyuncu düşünce `cup.Submit(cup.Current, Points)` çağrılır ve kupa kaydedilir. Yarıda bırakılan etap için yeniden deneme mi yoksa mevcut skorla kayıt mı olacağı arayüzde seçilir.
4. Sonuç ekranında `Standings()` gösterilir. Finalde `cup.ClaimPrize(profile)` çağrılır, önce `Persist()`, sonra kupa kaydı yapılır.
5. Hayalet rakip istenirse kayıt `Championship.GhostStage(i)` numarasıyla ayrı dosyaya yazılır ve `UseGhostRival` ile verilir.
6. Kariyer kaydı sıfırlanırsa `ChampionshipStore.Clear()` çağrılır.

### OR-112

1. `BaySession.BankRun` içinde sürüş kaydedilirken `DailyStreak.CheckIn(profile, DateTime.UtcNow)` çağrılır. Keşif modu da sayılacaksa keşif dalına eklenir ve ardından `Persist()` yapılır.
2. Görevler sayfasına seri satırı eklenir. `DailyStreak.Status` seri, en iyi seri, bekleyen ödül, sonraki ödül, af hakkı ve saat uyarısını verir. `DailyStreak.Cycle` yedi günlük ödül şeridini doldurur.
3. Ödül düğmesi `SaveOption(() => DailyStreak.Claim(profile, DateTime.UtcNow))` çağırır.
4. OR-112 yol haritasına ve panoya eklenir.
