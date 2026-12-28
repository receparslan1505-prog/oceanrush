# Ocean Rush 0.11.1 · Liman ve keşif

28 Aralık 2026 · [FIX-01–08 ve OR-089](../Fixes/Report.md) ile Keşif’in ilk 108 m adası kaldırıldı. Menü ve bitiş kadrajı, dönüş sayacı ve sonuç metni emülatörde denendi. EditMode 242/242 geçti.

28 Aralık 2026 · Android · OR-068–083

## İlk keşif rotası

Keşif menüsünde **Sağ kırılma** ve **Değişken hava** seç. Tüp dalgayı kapat. İlk kayayı geçince sola açıl ve 58. metredeki şamandıranın yanından geç. Okları izleyip 36 metre ilerideki yeşil halkadan geçerek koya dönüşü tamamla. Sürüş devam eder. Sonraki iki şamandıra 156 ve 270. metrede. Sol kırılmada yönler tersine döner.

![Sürüş kamerasından rota](Port-route.png)

## Değişiklikler

- **OR-068 ve OR-069** · İskele, dalgayı izleyen şamandıralar, motorlu tekne rotası ve döner ışıklı deniz feneri eklendi.
- **OR-070** · Değişken hava gündüzden gün batımına, kapalı havaya ve geceye geçer. Sabit hava seçenekleri de kullanılabilir.
- **OR-071 ve OR-072** · Üç keşif noktasını ziyaret etmek isteğe bağlı. Ziyaret ve dönüş bilgileri ayrı kaydedilir. Keşif mesafe ve puan rekorları kariyer ve sonsuz moddan bağımsızdır.
- **OR-073** · İniş hatası, temas noktasındaki su yüzeyiyle tahtanın yönü ve eğimi arasındaki uyuma göre hesaplanır. 3° altı kusursuz, 10° altı harika. 40° üzeri düşme sınırıdır. Kalkan ve denge kuralları korunur.
- **OR-074** · Kusursuz inişte yaklaşık 0,42 sn süren kısa yavaşlama isteğe bağlıdır. Ayarlar menüsünden açılıp kapanır; varsayılan kapalıdır. Keşif modundaki havada %35 yavaşlama gücünden bağımsızdır.
- **OR-075** · Seri inişte hız akışı belgelenen kurala bağlandı. 20° altı iniş seriyi artırır, 20–40° bir basamak azaltır, 40° üzeri sıfırlar. Nitrosuz tavan 19+seri ve en fazla 25 m/s. Nitro 27, süper nitro 32 m/s tavanını korur. OR-073 açı puanı ve OR-074 yavaşlaması ayrı kaldı.
- **OR-076** · On beş numaranın girdi, koşul ve temel puan tablosu `TrickBook` içinde toplandı. Mevcut ön/arka takla, 360, iki tutuş, dip/tepe dönüşü, ritmik hızlanma ve tüp korundu. Ters 360, 540, snap, floater, reentry ve carve eklendi. Aynı sıçramada aynı numaraya ikinci kez puan verilmez. Solak seçeneği yön ve beceri bölgelerini yer değiştirir; kaydırma yönü ekrana göredir.
- **OR-077** · Havada 360, ters 360, 540, ön/arka takla ve ön/arka tutuş zinciri mevcut kurallarla doğrulandı. Tutuş, takla veya dönüş sürerken başlamaz; bırakınca yön kontrolü geri gelir. 540 ancak 360 veya ters 360 yazıldıktan sonra eklenir. Zincir kapasitesi `1+min(2,Flow/3)` dolunca yeni numara yazılmaz. Aynı sıçramada aynı numaraya ikinci puan verilmez. Solak iki başparmak düzeni korundu.
- **OR-078** · Son anda denge kurtarma penceresi 40° üzeri ve 49° dahil olarak ayarlandı. Denge gücü iniş hatasını 9° azaltır; 40,01–49° iniş kurtulur, 49,01° ve üzeri düşer. Kalkan ilk 40° üzeri inişi 40°'ye çeker ve bir kez kullanılır. Kalkan 9° azaltmaz; Denge 52° inişi kurtarmaz. İkisi birlikteyken önce Denge, sonra kalkan uygulanır.
- **OR-079** · Riskli geçiş ve tüp puanı mevcut kurallarla ölçüldü. Temiz yakın kaya geçişi bir kez 75 puan verir. Sürtünmede hız %27 düşer ve yakın geçiş puanı yazılmaz. Doğrudan çarpma düşürür. Uzak geçiş risk puanı vermez. Tüp temiz çıkışta 250+350×ideal/süre, 250–600. Duvara çarpınca bonus yok. Aynı tüp ikinci kez ödenmez. Keşif yıldızındaki Risk×60 ayrı kalır.
- **OR-080** · Tekrarlanan numaranın kazancı mevcut kuralla ölçüldü. İlk kez tam taban puanı yazılır. Art arda aynı hareket yarıya, üçte bire ve dörtte bire düşer; tavan dörtte birdir. Farklı numara tam puan alır. Düşüş tekrar sayacını sıfırlar. Aynı sıçramada aynı numaraya ikinci puan verilmez. Çeşitli numaralar tekrar spaminden daha çok puan getirir.
- **OR-081** · Kişisel rekor kırılınca sürüş açık kalır. Kayıt güncellenir ve kısa “Yeni rekor” yazısı görünür. Kamera oyuncuyu izlemeye devam eder; bitiş kamerası yalnız tur kapandıktan sonra açılır. Hayalet Pace rider ayrı kalır. Yön, hız, numara ve dokunma kesilmez. Keşif ve antrenman normal rekoru yazmaz.
- **OR-082** · Yunus ve balina eşikleri oyun testiyle ölçüldü. İlk yunus 3 komboda, ek yunuslar 10 ve 15 komboda açılır. Eşik altı kapalı, eşik ve üstü açıktır. Düşüş komboyu sıfırlar ve yunusları kapatır. Balina kombo ile değil mesafeyle gelir: 760 m döngüde 180–242 m. Orka 485–547 m ayrı kalır. Yunuslar iniş hattının dışında durur; görüş ve iniş rotası açık kalır. OR-073–081 kuralları ayrı kaldı.
- **OR-083** · Ana menüde su, sörfçü ve kamera hareket eder. Lobby açıkken her sayfada kamera sabit taban pozdan kurulur; Ayarlar, Mağaza, Görevler, Kariyer ve Keşif mevcut kamera konumunu taban yapmaz. Salınım taban poza eklenir ve önceki kareye binmez. Kariyer, Sonsuz, 60 sn, Serbest, Keşif, Mağaza, Görevler ve Ayarlar düğmeleri durur. Sürüşe geçiş ve KOY dönüşü aynı kalır. Solak düzen, dil ve ayarlar ayrı kalır. Menüde sürüş kontrolü kapalıdır. OR-073–082 kuralları ayrı kaldı.

## OR-075 · Seri hız ölçümü

Hız deneyi 9 m/s başlangıç ve −0,28 sabit eğimle, güçlendirmesiz 120 adım üzerinden yenilendi. Uçuş süresi aynı yüksekliğe iniş varsayımıyla hesaplandı.

| Temiz iniş serisi | Bir saniye sonraki hız | Tahmini havada kalma | Farklı hareket sınırı | Nitrosuz tavan |
|---:|---:|---:|---:|---:|
| 0 | 11,27 m/s | 1,02 sn | 1 | 19 m/s |
| 3 | 13,55 m/s | 1,26 sn | 2 | 22 m/s |
| 6 | 15,83 m/s | 1,49 sn | 3 | 25 m/s |

Aynı deney 2 saniye uzatılınca hız 12,24 / 15,49 / 18,74 m/s oldu. 6 seriden sonra 28° iniş seriyi 5’e indirdi ve 2 saniyelik hız 17,66 m/s ölçüldü. Klasik canlı sürüşte 1 saniye hızlanma ile 16,20 / 18,23 / 20,24 m/s, sağ kırılmada 15,72 / 17,12 / 18,54 m/s görüldü.

## OR-076 · On beş numara

Yön başparmağı suda rotayı, beceri başparmağı hızı ve havadaki numaraları yönetir. Solak ayarında bölgeler yer değiştirir. Tüp puanı temiz çıkışta 250–600 arasındadır; tablodaki 250 taban puandır. Ritmik hızlanma hız verir, temel puanı 0’dır.

| # | Ad | Girdi | Koşul | Temel puan |
|---:|---|---|---|---:|
| 1 | Ön takla | Beceri başparmağını aşağı kaydır · Q | Havada, zincirde yer varsa | 300 |
| 2 | Arka takla | Beceri başparmağını yukarı kaydır · E | Havada, zincirde yer varsa | 300 |
| 3 | 360 | Beceri başparmağını sağa kaydır · F | Havada, zincirde yer varsa | 250 |
| 4 | Ters 360 | Beceri başparmağını sola kaydır · B | Havada, zincirde yer varsa | 280 |
| 5 | 540 | Aynı sıçramada ikinci yatay kaydırma · F veya B | Havada, 360 veya ters 360 sonrası | 340 |
| 6 | Ön tutuş | Beceri tarafının alt yarısında 0,36 sn tut · G | Havada, takla ve dönüş yokken | 180 |
| 7 | Arka tutuş | Beceri tarafının üst yarısında 0,36 sn tut · H | Havada, takla ve dönüş yokken | 220 |
| 8 | Ritmik hızlanma | İnerken çömel, yükselirken yukarı çek · S sonra W | Suda, eğim ve zaman penceresi uyunca | 0 |
| 9 | Dip dönüşü | Dipte yönü yana yatır · A veya D | Yükseklik −0,34 altında, hız ≥ 6 | 100 |
| 10 | Tepe dönüşü | Tepede yönü 0,26 sn içinde tersine çevir · A veya D | Yükseklik 0,48 üstünde, hız ≥ 6 | 175 |
| 11 | Snap | Tepede çöküp sert yana kır · S ile A veya D | Yükseklik 0,48 üstünde, yön > 0,72 | 140 |
| 12 | Floater | Tepede burnu kaldır, yönü nötr tut · W | Yükseklik 0,55 üstünde 0,28 sn | 160 |
| 13 | Reentry | Tepeden inerken yana dön · A veya D | Tepeden sonra iniş eğiminde | 190 |
| 14 | Carve | Yüz ortasında yana yay çiz · A veya D | Orta yükseklikte 0,32 sn | 120 |
| 15 | Tüp | Merkeze yakın kal, tüpte zıplama | Tüp açık, temiz çıkış | 250 |

## Unity kontrolleri

İlk şamandıra ve dönüş, ayrı bir dosyaya kayıt ve yeniden yükleme, mod değişimi, üç dalga profilinde 0°, 9°, 20° ve 42° açıları kontrol edildi. OR-074 için EditMode **148/148** (28 Aralık 2026 01:55 UTC, `Logs/OceanRush-EditMode.xml`); `PerfectLandingSlowIsOptional` ve `PerfectLandingSlowShortensSimTime` geçti. OR-075 için EditMode **164/164** (28 Aralık 2026 05:47 UTC, `Logs/OceanRush-EditMode.xml`); `DocumentedStreakTrial`, `StreakSpeedRisesThenFallsWithFlow`, `LiveRideKeepsStreakOrderAndCap`, `ReplayParadiseBay070` ve `PerfectSlowAndExploreAirStaySeparate` geçti. OR-076 için EditMode **173/173** (28 Aralık 2026 05:51 UTC, `Logs/OceanRush-EditMode.xml`); `TableHasFifteenNamedRows`, `SameJumpDoesNotPayTheSameTrickTwice`, `SkillSwipeKeepsTwoThumbAndLeftHandSides`, `ReverseAndFiveFortyCreditOncePerJump`, `AddedSurfaceMovesNeedTheirOwnEdges`, `ReplayParadiseBay070`, `DocumentedStreakTrial` ve `ShieldAndBalanceKeepTheirOwnRules` geçti. OR-077 için EditMode **182/182** (28 Aralık 2026 06:08 UTC, `Logs/OceanRush-EditMode.xml`); `AirChainCreditsSpinFlipAndGrabOnce`, `FiveFortyNeedsACompletedSpin`, `GrabWaitsForFlipAndSpinThenReleaseRestoresSteer`, `FullChainRejectsTheNextTrick`, `SameJumpKeepsOneScorePerTrick`, `LeftHandKeepsGrabHalvesAndSkillSide`, `ReplayParadiseBay070`, `DocumentedStreakTrial`, `PerfectLandingSlowIsOptional` ve `ShieldAndBalanceKeepTheirOwnRules` geçti. OR-078 için EditMode **200/200** (28 Aralık 2026 06:13 UTC, `Logs/OceanRush-EditMode.xml`); `WindowLimitsStayOnTheDocumentedRules`, `BareLandingSeparatesTheFallEdge`, `BalanceSavesOnlyInsideTheWindow`, `BalanceDoesNotSaveOutsideTheWindow`, `ShieldClampsAnyOverLimitLandingOnce`, `ShieldAndBalanceDoNotReplaceEachOther`, `BalanceWindowKeepsScoreSlowFlowAndChainIntact`, `ReplayParadiseBay070`, `DocumentedStreakTrial`, `PerfectLandingSlowIsOptional` ve `ShieldAndBalanceKeepTheirOwnRules` geçti. OR-079 için EditMode **208/208** (28 Aralık 2026 06:19 UTC, `Logs/OceanRush-EditMode.xml`); `DocumentedRiskAndTubeScoresStayFixed`, `CleanNearPassPaysOnce`, `ScrapeDropsSpeedAndPaysNothing`, `DirectHitFallsWithoutNearScore`, `FarPassPaysNoRiskScore`, `CleanTubeExitPaysBasePlusLineShare`, `WallHitAndSecondExitPayNothing`, `RiskAndTubeLeaveLandingFlowChainAndBalanceAlone`, `ReplayParadiseBay070`, `DocumentedStreakTrial`, `WindowLimitsStayOnTheDocumentedRules` ve `ShieldAndBalanceKeepTheirOwnRules` geçti. OR-080 için EditMode **214/214** (28 Aralık 2026 06:22 UTC, `Logs/OceanRush-EditMode.xml`); `DocumentedRepeatSharesStayFixed`, `FirstRepeatAndVarietyStaySeparate`, `FallResetsTheRepeatCounter`, `SameJumpStillPaysTheSameTrickOnce`, `VarietyPaysMoreThanRepeatingTheSameTrick`, `RepeatRuleLeavesLandingFlowChainBalanceAndRiskAlone`, `RepeatsAndCrash`, `SameJumpDoesNotPayTheSameTrickTwice`, `ReplayParadiseBay070`, `CleanNearPassPaysOnce` ve `WindowLimitsStayOnTheDocumentedRules` geçti. OR-081 için EditMode **220/220** (28 Aralık 2026 06:25 UTC, `Logs/OceanRush-EditMode.xml`); `RecordBreakLeavesRideControlOpen`, `FinishPauseLobbyAndFallStillCloseControl`, `ExplorePracticeAndTiedScoreDoNotCountAsRecordBreak`, `SteerBoostAndTrickStayLiveAfterARecordBeat`, `GhostPaceAndRecordSaveStaySeparate`, `RecordCameraLeavesLandingFlowChainBalanceRiskAndRepeatAlone`, `ReplayRoundTrip`, `ReplayParadiseBay070`, `DocumentedRepeatSharesStayFixed` ve `CleanNearPassPaysOnce` geçti. OR-082 için EditMode **227/227** (28 Aralık 2026 06:27 UTC, `Logs/OceanRush-EditMode.xml`); `DocumentedComboAndWhaleGatesStayFixed`, `DolphinsOpenBelowAtAndAboveEachComboGate`, `LandingComboCrossesTheDocumentedGates`, `LiveRideReachesDolphinComboGates`, `WhaleMeetUsesDistanceBelowAtAndAbove`, `DolphinsStayOffTheLandingLane`, `ComboMeetLeavesLandingFlowChainBalanceRiskRepeatAndRecordAlone`, `ReplayParadiseBay070`, `RecordBreakLeavesRideControlOpen`, `DocumentedRepeatSharesStayFixed` ve `ShieldAndBalanceKeepTheirOwnRules` geçti. OR-083 için EditMode **232/232** (28 Aralık 2026 06:31 UTC, `Logs/OceanRush-EditMode.xml`); `MainMenuKeepsTheEightLobbyActions`, `LobbyWaterAndRiderMoveWhileRideStaysClosed`, `RideStartAndHomeKeepTheirOwnGates`, `LeftHandLanguageAndSettingsStaySeparate`, `LobbyMenuLeavesLandingFlowChainBalanceRiskRepeatRecordAndComboAlone`, `ReplayParadiseBay070`, `DocumentedComboAndWhaleGatesStayFixed`, `RecordBreakLeavesRideControlOpen` ve `ShieldAndBalanceKeepTheirOwnRules` geçti. OR-083 kamera düzeltmesi için EditMode **233/233** (28 Aralık 2026 06:37 UTC, `Logs/OceanRush-EditMode.xml`); `LobbyCameraStaysNearBaseAfterManyIdleSteps`, `MainMenuKeepsTheEightLobbyActions`, `LobbyWaterAndRiderMoveWhileRideStaysClosed`, `RideStartAndHomeKeepTheirOwnGates`, `LeftHandLanguageAndSettingsStaySeparate`, `LobbyMenuLeavesLandingFlowChainBalanceRiskRepeatRecordAndComboAlone`, `ReplayParadiseBay070` ve `ShieldAndBalanceKeepTheirOwnRules` geçti. OR-083 alt sayfa kamera düzeltmesi için EditMode **234/234** (28 Aralık 2026 06:43 UTC, `Logs/OceanRush-EditMode.xml`); `LobbySubpageCameraStaysNearBaseAfterManyIdleSteps`, `LobbyCameraStaysNearBaseAfterManyIdleSteps`, `MainMenuKeepsTheEightLobbyActions`, `LeftHandLanguageAndSettingsStaySeparate`, `ReplayParadiseBay070` ve `ShieldAndBalanceKeepTheirOwnRules` geçti. İkinci ve üçüncü dönüşler ile fiziksel Android cihazdaki ana menü hareketi henüz denenmedi.

Aşağıdaki kareler aynı test kamerasından alındı. Oyun arayüzü görüntülere dahil değil.

![Gün batımı](Port-3.png)
![Kapalı hava](Port-4.png)
![Gece](Port-2.png)

Poly Haven kaynakları (CC0) [The Sky Is On Fire](https://polyhaven.com/a/the_sky_is_on_fire) ve [Salt Rock Beach Cloudy](https://polyhaven.com/a/salt_rock_beach_cloudy). Blender ile 1024 × 512 dönüşümü için [sky_maps.py](../../Tools/sky_maps.py) kullanıldı.
