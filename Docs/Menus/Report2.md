# Menü bağlantıları · OR-084, OR-091, e3ca52a · 28 Aralık 2026

Bu not `receparslan1505-prog/oceanrush-audio-social` worktree'sinde hazırlandı. `SurfRide.cs`, `CareerMenu.cs`, `BaySession.cs`, `CollectionView.cs`, `TouchDeck.cs`, `RideHud.cs`, `SurferModels.cs`, `Achievements.cs` ve `Ghost.cs` değişmedi. Kutular açık kalır. Paradise Bay onay listesi [Approval/Report.md](../Approval/Report.md) içindedir.

## OR-084 · Sahilde karakter seçimi

`RiderSelect` altı sörfçü kartını `Catalog.Names[0]`, `Catalog.Price(Category.Rider, id)`, `BaySave.Owns` / `rider` ve `Catalog.Shirts` ile üretir. Kişilik metinleri istatistik eklemez; `RiderPose.Build` ve `FitRider` aynı kalır.

1. `CareerMenu.Shop` sörfçü rafında başlık, fiyat, sahiplik, seçili durum ve altyazıyı `RiderSelect.Of(item, profile, profile.english)` kartından yaz. Gömlek rengi `card.Shirt`. Kai (`item==1`) Meshy satırı footer'da durur.
2. `‹` / `›` `select.Prev()` / `Next()` çağırır, sonra `item=select.Index`. `FitRider(item)` `CollectionView.ApplyCollection` yolundan gelir; ikinci bir beden istatistiği ekleme.
3. Yatay sürüklemede `Begin(x, area.width)`, `Move(x)`, `End()`. Eşik `SwipeShare` (genişliğin %22'si). Sağa kaydırma önceki, sola kaydırma sonraki sörfçüdür. `End` true dönerse `item` güncellenir.
4. Mağaza karesinde `select.Step(Time.deltaTime)`. `Progress` 0→1 yumuşak geçiştir. Sahip olunmayan kartta `card.Shortfall` eksik altını yazar; `Equip` başarısız olursa mevcut "Yetersiz altın" metni durur.
5. `×` çıkışında `select.Reset(profile.rider)` çağır.

## OR-091 · Rozetler ve kişisel rekorlar

`BadgeBoard` `AchievementService` ve `OfflineLadder` satırlarını ekrana hazırlar. `Achievements.cs` değişmedi; yeni kayıt dosyası yok. Dosya hâlâ `achievements.json`.

1. Rozet sayfasında `var store=AchievementStore.Default(); var service=store.Load(); service.Sync(profile, DateTime.UtcNow); var board=new BadgeBoard(service, profile.english);`. Satırlar: yeni (`Fresh`), açık (`Open`), sonra ilerlemeye göre kilitli. Sayfa `PageSize=8`. Başlık `Visible[i].Title`, açıklama `Detail`, kademe `Tier`, oran `Fraction`.
2. Yeni rozeti gösterdikten sonra `service.MarkSeen(id)` ve `store.Save(service)`.
3. Kişisel rekor listesi `board.Records`: anahtar, `Best`, `Rows` (`OfflineLadder` hedefleri + kendi turlar).
4. **`BankRun`.** Antrenman ve lobi dışında, `Settle` ile aynı anda:

```
var store=AchievementStore.Default();
var service=store.Load();
service.Sync(profile, DateTime.UtcNow);
var run=BadgeBoard.FromRide(service, motion, route, mode, profile.world, selected);
var fresh=service.Record(run, DateTime.UtcNow);
store.Save(service);
```

`RunId` olarak `service.NextRunId` kullanılır (`FromRide` bunu yazar). Keşif `paidRun` artırmadığı için `profile.paidRun` doğrudan verilmez. Kusursuz iniş `motion.Landing.Perfects`, tüp `motion.Cleared`.
5. **Kariyer sıfırlama.** `oceanrush.json` taze profille değişince `achievements.json` (ve `.tmp` / `.bak`) de silinir veya boş `AchievementState` yazılır. Aksi halde eski rozetler yeni kariyere taşınır.
6. Bildirim için `service.Unseen()`; sonuç ekranında taze id'ler `fresh` listesinden gelir.

## e3ca52a bağlantı düzeltmeleri

1. Tahta rafı: `BoardInspect.Move` yumuşatılmış hız kullanır; ek bağlantı yok.
2. Canlı kariyer küçük harita: `RoutePreview.BuildLive(levels[selected], profile.world)` ve `Texture`. Aday dünya 1–4 kayalı harita: `Build(world, stage)`. İkisini karıştırma.
3. `TouchDeck.Place`: `ControlStyle.PadAnchor(left)` (panel içi). `PadAnchor(left, bounds)` yalnız pad ekran uzayındaysa.
4. `skillGlow`: `FromRide(..., action.Spin, action.Flip!=0)`.
5. `SafeAreaPanel` köşe için `TryWithCorner` ekleme. Köşe öğesi `CornerAnchor`.

## OR-094 ve ilk geçiş ısınması

Onay listesi [Docs/Approval/Report.md](../Approval/Report.md). `WarmupPlan` bağımsız kuyruk modelidir; `SurfRide` bağlanmadı. Birleştirmede yükleme karelerine `WarmupPlan.Named` işleri `Pump(1)` ile bölünür.
