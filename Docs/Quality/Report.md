# Kalite, ölçüm ve kayıt dayanıklılığı · OR-088, OR-106, OR-107, OR-108 · 28 Aralık 2026

Bu rapor `receparslan1505-prog/oceanrush-audio-social` dalında hazırlandı. Ana çalışma ağacına ve oradaki Unity sürecine dokunulmadı. `SurfRide.cs`, `CareerMenu.cs`, `BaySession.cs`, `RideHud.cs`, `Fauna.cs`, `AndroidPrototype.cs` ve `ProjectSettings` değişmedi. Yol haritası ve pano dosyalarına yazılmadı.

S22 cihaz ölçümü yoktur. OR-106 ve OR-107 kutuları bu yüzden açık kalır. OR-108 emülatör turu da açık kalır.

## Özet

| Görev | Durum | Kutu |
|---|---|---|
| OR-088 Yıldız ve altınların uzaktan ayırt edilmesi | Ölçek, kontrast ve şekil uygulandı | Birleştirmede görsel bakış sonrası kapatılabilir |
| OR-106 Kalite seçimini cihaz ölçümlerine göre ayarla | `QualityTier` yazıldı, kullanıcı `eco` seçimi öncelikli | S22 ölçümü olmadığı için açık |
| OR-107 S22'de 30 ve 60 FPS için iki 30 dakika ölçümü | Protokol ve `Tools/perf_session.py` hazır | S22 olmadığı için açık |
| OR-108 Çevrimdışı açılış, kilit, süreç ölümü, kayıt yükseltmesi | `BayStore` dayanıklılığı test edildi, `lifecycle_check.py` kuru çalıştı | Emülatör turu olmadığı için açık |

## OR-088 · Yıldız ve altın

**Kabul ölçütü.** Altın yıldız ile risk (coral) ödülü uzaktan ölçek, kontrast ve silüetle ayrılır.

- Altın: beş kollu yıldız, yakın `FFCA18`, uzak `FFF4A0`, mesafe ile 1× → 2,6×.
- Risk: altıgen disk, yakın `FF4972`, uzak `FF2AD4`, biraz küçük başlar, 2,15×'e büyür.
- `CollectibleMark` saf fonksiyondur. `BayLife.BuildBay` iki ayrı ağ kullanır; `MoveBay` her karede mesafe ölçeği ve rengi yazar.

**Gerekçe.** Aynı ağ ve yakın sarı-pembe, 40 m'de birer piksel gibi görünüyordu. Silüet farkı renk körlüğünde de işe yarar; uzak büyütme toplama kararını erken verir.

**Kanıt.** `GoldAndRiskUseDifferentShapes`, `DistantMarksGrowAndKeepGoldLarger`, `DistantTintsRaiseHueGapBetweenGoldAndRisk`, `SlotParityMatchesPickupKind`.

**Birleştirme.** Sahne denemesinde 40 m'de altın yıldız ile pembe diskin ayırt edildiğini, eco'da ilk altı ödülün durduğunu kontrol et.

## OR-106 · Cihaz kalite kademesi

**Kabul ölçütü.** Bellek, GPU adı ve ölçülen p95 kare süresine göre kademe seç. Kullanıcı `eco` seçimi kare hızını belirler.

| Sinyal | Eco | Balanced | High |
|---|---|---|---|
| RAM | < 3500 MiB | < 6000 MiB | aksi |
| GPU | Mali-G31/51/52, Adreno 3xx/4xx/505–512/610, PowerVR | Adreno 6xx, Mali-G57/68/71/72/76 | Adreno 7xx ve üstü (S22 Adreno 730 dahil) |
| p95 | ≥ 33 ms | ≥ 22 ms | ölçüm yok veya daha düşük |

Üç sinyalin en düşüğü seçilir. `profile.eco == true` iken `TargetFps` 30, `waterQuality` 0 kalır. `eco == false` iken kare hızı 60 kalır; su ayrıntısı 0/1/2 kademeye göre düşebilir. `CollectionView` eco varsayılanını yazmaya devam eder. `QualityGate` yalnızca `isMobilePlatform` iken `SurfRide.SyncQualityTier()` çağırır, böylece EditMode su değeri değişmez.

Eşikler S22 30 dakikalık ölçüm olmadan geçicidir. S22 8 GB + Adreno 730 ipucu High önerir; kutu yine açık kalır.

**Kanıt.** `UserEcoWinsOverHighHardware`, `WeakGpuAndLowMemorySelectEco`, `MidRangeAndSlowFramesStayBalanced`, `MeasuredFrameTimeCanDropAHighGpu`, `RememberKeepsUserEcoAsLastBand`.

**Birleştirme.** `CareerMenu` eco düğmesi aynı kalır. `QualityGate` zaten `RuntimeInitializeOnLoadMethod` ile kurulur. S22 raporu gelince eşikleri `QualityTier` içinde güncelle.

## OR-107 · S22 30/60 FPS protokolü

`BayTiming` 1800 s sonra `bay-{hedef}-30min.txt` yazar. Yeni satır: `quality {band} / water {n} / user eco {bool}`.

Araç: `Tools/perf_session.py`. `--dry-run` örnek raporu çözer ve protokolü basar; gerçek dosya yoktur.

Protokol özeti: uçak modu, aynı bölüm 0 / tohum 137, 30 FPS eco sonra 15 dk soğuma, sonra 60 FPS, her biri 30 dakika. Kabul taslağı: 30 FPS p95 ≤ 34 ms; 60 FPS p95 ≤ 22 ms ve 33,34 ms üstü kare < %2.

**Kanıt.** `python Tools/perf_session.py --dry-run` çıkış kodu 0. S22 oturumu yok.

## OR-108 · Kayıt yaşam döngüsü

`BayStore.Save` artık kilit dosyası, diske `Flush(true)` ve mümkünse `File.Replace` kullanır. `Replace` başarısız olursa eski kopyala-sil-taşı yolu durur. `Load` sırası aynıdır: asıl, `.tmp`, `.bak`, taze profil. Sürüm 1 ve 2 hâlâ 3'e yükselir. `SurfRide` odak kaybında `Persist` çağırır (kilit / arka plan); bu dosyada değiştirilmedi.

`Tools/lifecycle_check.py` soğuk açılış, ekran kilidi (`keyevent 26/224/82`), `am kill` ve v1 kayıt itip yükseltmeyi planlar. `uninstall` ve `pm clear` yok. `--dry-run` kilit dosyasını özel klasörde tutar.

**Kanıt.** `VersionOneAndTwoUpgradeToThree`, `ProcessDeathKeepsTmpThenBak`, `TruncatedAndLockedWritesDoNotDropTheBackup`, `SaveRejectsInvalidProfileAndLeavesThePreviousFile`, `MissingFilesYieldAFreshProfile`. `python Tools/lifecycle_check.py --dry-run`.

**Birleştirme.** Emülatörde aracı APK ile çalıştır. Android Auto Backup `ProjectSettings` dışında bırakıldığı için cihaz yedeklemesi ayrı doğrulanır.

## EditMode

Unity 6000.7.1f1, `OceanRush.Tests.ProjectChecks.RunFromBatch`, sonuç `Logs/OceanRush-EditMode.xml` **446/446 geçti**, hata ve atlama yok. XML bitiş saati 28.12.2026 10:37:21 UTC (13:37:21 TRT). Günlük `Logs/p04-tests.log`. Yeni test sınıfları: `CollectibleTests` (4), `QualityTierTests` (5), `StoreDurabilityTests` (5).

## 3f72a7a düzeltmeleri · 28 Aralık 2026

Bu bölüm yukarıdaki OR-088, OR-106 ve OR-108 notlarının ilgili kısımlarının yerine geçer.

1. **Kalite kademesi maliyeti.** Her karede `FindAnyObjectByType` çağıran `QualityGate` kaldırıldı. Kademe yalnız `BayTiming.SampleRun` içinde ilk karede ve 45 karede bir güncellenir. RAM ve GPU sınıflandırması `QualityTier.Device` içinde bir kez hesaplanır. `FromGpu` sabit anahtar dizileri ve büyük/küçük harf duyarsız arama kullanır. `SyncQualityTier` bellek ayırmaz.
2. **Su kalitesi ve kararlılık.** `QualityTier.WaterQuality` en fazla 1 döner; High kademesi önceki varsayılanı korur. `QualityHold` düşürme için 8 saniye kesintisiz yavaş kare ister. Yükselme için p95, eşiğin 4 ms altında olmalı ve bu durum 30 saniye sürmelidir. Kademe turlar arasında korunur. Kullanıcı eco seçiliyken 30 FPS sınırı yavaşlık sayılmasın diye kare süresi ölçüme katılmaz.
3. **Kayıt yedeği.** `BayStore.Save` ana kayıt geçersizse `File.Replace` işlemini yedeksiz yapar ve mevcut `.bak` dosyasını korur. Geçerli ana kayıt önceki gibi yedeğe geçer.
4. **Kullanılmayan alanlar.** `BayRoute` içindeki `Flips`, `Clean` ve `Turned` alanları kaldırıldı. `WorldRouteTests.cs` ana depodaki sürümle birebir aynı hale getirildi.
5. **Toplanabilirler.** Uzak altın yıldız büyümesi en fazla 1,8 kat, risk diski 1,5 kat oldu. Dört malzeme `BuildBay` içinde bir kez önbelleğe alınır ve yalnız yakın/uzak durumu değişince atanır. Yıldız ağının yüz yönü doğruydu. Altıgen diskin bütün yüzleri içe bakıyordu; sarım yönü düzeltildi.

Yeni testler: `DeviceBandIsCachedAndSyncDoesNotAllocate`, `HoldWaitsBeforeDroppingAndNeedsMarginToRise`, `SavingOverABrokenProfileKeepsTheGoodBackup`, `DistantScaleStaysWithinLimit`, `MarkFacesAndNormalsPointOutward`.

## OR-093 · Paradise Bay bölümlerinin yeni rotalara uyumu

Yeni rota olarak Serbest ve Keşif'te kullanılan sağ ve sol kırılma çizgileri (`OpenRight`, `OpenLeft`) alındı. Her bölüm kendi tohumu, dalga stili ve süresiyle, `Course=true`, tüp kapalı ve `LaunchMode.Release` ile sürüldü. Nitro kullanılmadı. Canlı kariyerin klasik çizgisi de aynı dosyada denetlendi.

Sürücü 0,05 saniyede bir komut verir. Suda altın yıldız hattını izler, dalgaya tutunmuşken ve ileride kaya yokken kalkış ister. Kalkıştan önce aynı uçuşu kopya bir `SurfMotion` üzerinde dener ve yalnız 20° altında inilecekse kalkar. Havada iniş yüzeyine göre eğim ve yatışı düzeltir, hedef gerektiriyorsa takla veya dönüş yapar.

**Sonuç.** 20 bölümün 60 hedefi sağ kırılmada, sol kırılmada ve klasik çizgide ulaşıldı. Düşüş olmadı. `BayLevels.json` değiştirilmedi.

| Gözlem | Ayrıntı |
|---|---|
| Dönüş hedefi | `SurfMotion.Turned` yalnız klasik çizgide sayılıyor. İlk bölümün ana hedefi `turn` ve `CareerTurnCountsShortWaterDragAndSurvivesRecentering` bu hedefi klasik çizgide beklediği için JSON değişikliği uygun değildi. `BayRoute.Count` yeni çizgilerde simülasyonun kaydettiği su dönüşlerini (`Carve`, `BottomTurn`, `Cutback`, `Snap`, `Reentry`) okur. Klasik davranış aynıdır. |
| En dar pay | Land 4: 5 iniş hedefine karşı 7. |
| Yıldız, mesafe ve puan | Yeni çizgide bu hedefler çok geniş payla aşılıyor. Örneğin Peak 4'te 280 m hedefine karşı yaklaşık 830 m, 1450 puan hedefine karşı yaklaşık 12.700 puan. Kariyer yeni çizgiye taşınırsa bu hedefler yeniden dengelenmeli. |

`StageAuditTests` (62 test): `ParadiseBayHasTwentyStagesWithThreeGoals`, `TraverseTurnNeedsADeliberateWaterTurn`, `ClassicLineReachesEveryGoal(0…19)`, `OpenRightReachesEveryGoal(0…19)`, `OpenLeftReachesEveryGoal(0…19)`.

**Sınırlar.** Kariyer bugün hâlâ klasik çizgide oynanır; `BaySession.cs` bu işin kapsamı dışındadır. Sürücü ileriye bakan bir simülasyon pilotudur ve oyuncu zorluğunu ölçmez. Yeni çizgide dönüş hedefinin kısa bir sürüklemeyle de sayılması istenirse `SurfModel.cs` içinde ayrı bir düzeltme gerekir.

## EditMode · p05

Unity 6000.7.1f1, `OceanRush.Tests.ProjectChecks.RunFromBatch`, `Logs/OceanRush-EditMode.xml` **513/513 geçti**. XML bitiş saati 28.12.2026 10:42:56 UTC (13:42:56 TRT). Günlük `Logs/p05-tests.log`.

## w04 birleştirme sonrası · 28 Aralık 2026

- **OR-088 kapatıldı.** `Builds/OceanRush-w04.apk` emülatörde Sonsuz, Kariyer 01 ve Serbest sürüşte denendi. Uzaktaki altın yıldızlar ile pembe altıgen risk işaretleri renk ve silüetle ayrıldı (`Logs/emu/w04/ride-steer.png`, `f-ride.png`, `lefty.png`).
- **OR-093 kapatıldı.** Birleştirme sonrası ve son derlemede `StageAuditTests` 62/62 geçti. Son EditMode sonucu 545/545, 28.12.2026 11:11:34 UTC.
- OR-106, OR-107 ve OR-108 açık kalır.
