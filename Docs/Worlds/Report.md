# Dünya rotaları ve 100 bölüm önizlemesi

28 Aralık 2026 · OR-095–OR-099

**Canlı kariyer 60 bölümde ve kayıt biçimi v3’te kaldı.** Paradise Bay için OR-094 onayı bekleniyor. Aşağıdaki sonuçlar aday katalog ve fizik simülasyonu için geçerli. Oyuncu zorluğu, görüntü ve cihaz performansı henüz ölçülmedi.

## Kabul ve kanıt

OR-095–098 için ortak ölçüt her dünyada 20 farklı tohum, Türkçe ve İngilizce başlık ve ipucu, bölüm başına üç ayrı hedef, giderek sıklaşan engeller ve tamamlanabilir bir sürüş. İlk hedef sonraki bölümü açar. Test üç hedefi de aynı denemede ister.

| İş | Dünyaya özgü kabul ölçütü | EditMode kanıtı, sıfır tabanlı sıra | Kutuyu kapatmak için kalan |
|---|---|---|---|
| OR-095 Sunset Coast | Dik dalga ağırlığı, solda riskli hat, sağda kayalar, gün batımı | 20–39 arası 20/20 sürüş, 60 hedef | Turuncu ışıkta iki yıldız rengini ve sağ kaya açıklığını sahnede dene. |
| OR-096 Coral Kingdom | Sık kıvrımlı çift tepeler, temiz inişler ve kombolar, turkuaz su | 40–59 arası 20/20 sürüş, 60 hedef | İkiz tepelerde ikinci inişi ve sık kıvrımların dokunma rahatlığını dene. |
| OR-097 Storm Break | Dik ve çift tepeler, mesafe, takla ve puan, soğuk ışık | 60–79 arası 20/20 sürüş, 60 hedef | Fırtına görünümünde uzak kayaları ve kalkış işaretlerini dene. |
| OR-098 Midnight Abyss | Üç dalga tipi, en sık kayalar, seri ve hassas iniş, ay ışığı | 80–99 arası 20/20 sürüş, 60 hedef | Gece kontrastını ve 36 m aralığı iki başparmakla dene. |
| OR-099 Toplam 100 bölüm | Paradise Bay’in 20 bölümü ile dört yeni dünya, önceki kayıtları koruma | 0–99 arası 100/100 sürüş, 300 hedef. Canlı 60 bölüm ve v3 boyutları ayrıca doğrulandı. | OR-094 onayı, aşağıdaki v4 geçişi, sahne ve menü bağlantıları, kayıt geri yükleme ve cihaz testleri. |

## İçerik hattı

`Runtime/Resources/WorldRoutes.json` içindeki dört küme mevcut `BayLevel` ve `BayGoal` alanlarını kullanır. `WorldRoutes.Read().Preview(BayCatalog.Read())` yeni bir diziye yalnızca ilk 20 Paradise Bay girdisini ve ardından her kümenin 20 girdisini koyar. Mevcut 20–59 yuvalarındaki deneme rotaları böylece iki kez eklenmez. Kaynak nesneler ortak olduğu için önizlemeyi salt okunur kullan. Dünya numarası `index / 20`, yerel sıra `index % 20`. Sıralar kayıt kimliğidir.

| Dünya | Yumuşak / dik / çift | Süre (sn) | Yanal genlik (m) | Her beş bölümde kaya aralığı (m) | Su / gökyüzü / güneş ve ışık çarpanı |
|---|---|---|---|---|---|
| Sunset Coast | 3 / 17 / 0 | 35–54 | 1,43–2,38 | 144 → 126 → 108 → 90 | #205A72 / #FF976C / #FFD397 × 1,05 |
| Coral Kingdom | 2 / 1 / 17 | 37–56 | 1,53–2,48 | 126 → 108 → 90 → 72 | #008E9B / #91E9EB / #FFF2CF × 1,28 |
| Storm Break | 0 / 13 / 7 | 39–58 | 1,63–2,58 | 108 → 90 → 72 → 54 | #163F58 / #536179 / #DBEAFF × 0,78 |
| Midnight Abyss | 9 / 5 / 6 | 41–60 | 1,73–2,68 | 90 → 72 → 54 → 36 | #101D52 / #241944 / #9FBDFF × 0,46 |

`WaveStyle` üç değer içeriyor. Dört dünya farklı stil dizileri, hedefler ve kaya aralıkları kullanır. Mevcut `Swell` ve `BayRoute.X` 3 ve 4 için ortak temel hesabı kullanır. Yeni dalga denklemi eklenmedi. Her bölümde `width` 0,05 m artar. Bu değer yıldız hattının yanal salınımını büyütür. Aynı türde hedefler gerilemez.

`WorldRouteSet.Gap` ilk aralığı 18 m’lik yıldız sırası biriminden metreye çevirir. `Obstacle(route, stage, ordinal)` 1’den başlayarak altın hattın 2,6 m yanında, riskli hattın karşı tarafında kaya üretir. `Clearance` mevcut `Reef` elipsini ve tahta payını kullanır. Kayanın yatay yarı eksenleri 0,68 ve 1,4 m. Yükseklikten bağımsız denetim, üstünden atlayarak geçişe güvenmez.

## Doğrulama

Unity 6000.7.1f1, Android hedefi, `OceanRush.Tests.ProjectChecks.RunFromBatch` ile EditMode sonucunda **411/411 geçti**, hata ve atlama yok. `Logs/OceanRush-EditMode.xml` 28.12.2026 13:27:38 TRT’de yazıldı. XML bitiş saati 10:27:37 UTC. Yerel günlük `Logs/p03-tests.log`. `WorldRouteTests` içinde 103/103 geçti.

- `PreviewPreservesParadiseAndLeavesLiveCatalogAlone` ilk 20 girdiyi, sıralamayı, kaynak kataloğun değişmediğini, eksik girişin reddini ve mevcut kayıt boyutlarını denetler.
- `DistinctWorldsHaveBilingualGoalsAndRisingDifficulty` iki dili, tohumları, paletleri, stil sıralarını, süreleri, yanal genliği ve hedef artışını denetler.
- `RocksInterceptCrossingsAndLeaveBothStarLinesOpen` ilk 2 km boyunca her kayanın merkezinden geçen süpürmenin çarpıştığını ve aynı sıradaki iki yıldızın açık kaldığını sınar.
- `RidePreviewToAllThreeGoals(0…99)` kariyerdeki klasik çizgiyi, doğal kalkışı ve 120 Hz `SurfMotion` fiziğini kullanır. Sürücü 0,1 sn’de bir komut verir. `BayReview.Pilot` havada inişi hesaplar, sudayken yön bir sonraki yıldızı ve 60 m içindeki kayaları gözetir. Bu mesafe 25 m/sn’de iki saniyelik uçuş ve 10 m yönlenme payıdır. İlk denemede yalnızca yıldızı izlemek sekiz çarpışma üretti. Yeni sürücü su üzerindeyken açık tarafa geçer. Test her adımda kaya payını en az 0,12 m tutar, düşüşü reddeder, süre dolunca son inişi bekler ve `BayRoute.Count` ile üç hedefi ayrı ayrı denetler.

## Birleştirme ve kayıt geçişi

1. OR-094 onayından sonra onaylanan ilk 20 girdiyi yeniden doğrula. `BaySession.InitializeBay` içinde aday diziyi yükle, `Catalog.Names` dünya listesini aynı sırada beşe çıkar. `CareerMenu` içinde dört sayfa × beş bölüm düzenini sürdür. `PlayCourse` içindeki `(WaveStyle)profile.world` dönüşümünü kariyer dışı modlar için açık bir stil seçimiyle değiştir. 3 ve 4 geçerli dalga tipleri değil.
2. `ResetBay` ve harita önizlemesinde aynı `Profile`, `Route`, `Gap` ve `Obstacle` verilerini kullan. `Shoals` şu anda açık kırılmadaki sabit resifleri gösterir. Yeni kariyer kayalarını ayrıca çiz ve aynı konumları fizik alt adımlarında tara. Sırf kayalar için `Course` açmak sabit resifleri ve nitroyu da açar. `CollectionView`, su ve gökyüzü shader’ları ile sahne ışığına paletleri bağla. `AudioSynth` içinde 3 ve 4 hazır.
3. `BayStore.Read` içinde mevcut v1 → v2 → v3 yolunu koru. v3’ü **önce eski kurallarla doğrula**, sonra `medals[60]` dizisini 100’e genişlet ve yeni yuvaları sıfırla, `access[3]` sonuna 1 ve 1 ekle. İlk 60 madalya ve ilk üç erişim değeri yerinde kalır. 20–59 için önceki ilerlemeyi korumak oyuncunun haklarını ve tekrar ödül sınırını korur. `ownedWorlds` alt üç bitini koru, yeni bitleri kapalı başlat. `unlocked=access[0]` kalsın. Seçim, bakiye, XP, `paidRun`, ayarlar, görevler, başarımlar ve şampiyona verilerini taşırken ödeme çalıştırma.
4. Yeni kayıt sürümü 4 olsun. `Fresh` için 100 sıfır madalya, beş adet 1 erişim ve yalnız ilk dünya sahipliği kullan. v4 doğrulamasında tam dizi boyları, madalya 0–3, erişim 1–20, dünya 0–4 ve sahiplik kontrolü yap. `CanPlay`, `Finish` ve `Settle` için 0–99 sınırını ve negatif özel modları ayrı işle. v4’ü ikinci okumada yeniden dönüştürme. Eski hayaletleri yalnız bölüm, tohum ve sürüm eşleşirse yükle. Şampiyona 1000’den başlar.
5. Geçerli v3 kopyasını sakla, v4 geçici dosyasını yazıp tekrar doğrula, ardından değiştir. Ana dosya bozuksa geçici dosya ve yedek sırasını koru. Önceki sürüme dönüşte v3 kopyasını kullan. v1–v4, kesik yazma, bozuk ana dosya, ikinci yükleme, 19/20, 59/60, 79/80, 99/100 sınırları, kilitli dünyalar ve yinelenen ödeme için test ekle. Canlı 60 bölüm beklentilerini ancak geçişte güncelle. Beş dünyayı cihazda çevrimdışı açıp süreç kapanışı sonrası ilerlemeyi doğrula.
