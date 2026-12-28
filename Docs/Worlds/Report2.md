# Dünya kayaları, v4 kayıt taslağı ve rozet tekilleştirme · 28 Aralık 2026

Bu not `receparslan1505-prog/oceanrush-audio-social` worktree'sinde hazırlandı. `SurfRide.cs`, `CareerMenu.cs`, `BaySession.cs`, `BayProgress.cs`, `Career.cs`, `SurfModel.cs`, `Shoals.cs`, `WorldRoutes.cs`, `Achievements.cs`, `Challenges.cs`, `Championship.cs` ve `DailyStreak.cs` değişmedi. Canlı kariyer 60 bölüm ve kayıt v3'te kaldı. Kutular açık kalır.

## Bağımsız bileşenler

| Dosya | İş | Canlı bağ |
|---|---|---|
| `WorldRocks.cs` | OR-095–098 kariyer kayaları, sabit pencere, Shoals eşikleri | Hayır |
| `SaveExpansion.cs` | OR-099 v3 → v4 taslağı | Hayır |
| `WorldWave.cs` | Kariyer dışı dünya 0–4 dalga stili | Hayır |
| `BadgeLedger.cs` | Rozet kaydı tur başına bir kez | Hayır |

`RiderSelect` başlangıçta `Progress=1` ve `Direction` verir. `RoutePreview.Stone` koyu suda altın ve mercandan ayrı gri taştır.

## WorldRocks · OR-095–098

`Bind(world, stage)` seçilen dünya ve bölümü yükler. Dünya 0 boş döner; `SurfMotion.Course` açılmaz. Konumlar `WorldRouteSet.Gap`, `Obstacle` ve `Clearance` ile üretilir; ikinci tohum yoktur.

`Follow(z)` sörfçünün hemen arkasındaki ve önündeki dört kayayı sabit dizide tutar. `Sweep(from, to)` bir alt adımda çarpışma (`gap < -0,18`), sıyırma (`gap < 0,12`) veya yakın geçiş (`gap < 0,94`, bölgeden çıkınca bir kez) döner. Aynı kaya ikinci kez ödül almaz. Eşikler `Shoals.CheckReefs` ile aynıdır; hız düşüşü ve `Crash` hâlâ `SurfMotion` tarafındadır.

### Birleştirme

1. `ResetBay` içinde `rocks.Bind(profile.world, selected>=0?selected%20:0)` çağır. Dünya 0 ve lobi boş pencere bırakır.
2. `SurfMotion` alt adımında, `Course` açmadan, önceki ve yeni `(Lateral, Distance)` ile `rocks.Sweep` çalıştır. `RockHit.Crash` olursa mevcut resif düşüşünü kullan (`FallCause.Rock`, hız 0). `Scrape` için `Speed=Max(5, Speed*ReefScrapeKeep)`. `Near` için `ReefBonus += ReefNearScore` ve `ReefEvent` 1/2/4.
3. `Shoals` sabit resifleri çizmeye devam eder. Kariyer kayalarını ayrı mesh'lerle `Obstacle` konumuna koy; `Follow(motion.Distance)` görünür pencereyi verir.
4. `RoutePreview.Build(world, stage)` aday haritada aynı kayaları gösterir. Canlı 60 bölüm için `BuildLive` kayasız kalır.

## SaveExpansion · OR-099

`FromV3` kaynak `BaySave`'i değiştirmez. `Kept` v3 kopyasıdır, `Draft` 100 madalya ve 5 erişim taşır. İlk 60 madalya, ilk üç erişim ve `ownedWorlds` alt üç biti kalır; yeni erişim yuvaları 1, yeni dünya bitleri kapalıdır. `unlocked=access[0]`. `paidRun` ve bakiyeler kopyalanır, ödeme çalışmaz.

`IsV4` dizi boylarını, madalya 0–3, erişim 1–20, dünya 0–4 ve seçili dünya sahipliğini denetler. Geçerli v4 ikinci kez dönüşmez. `Revert()` saklanan v3 kopyasını verir. `CanPlay` 0–99 içindir; negatif indeksler `SpecialMode`. `PreviewFresh` canlı `Fresh` yerine geçmez.

### Birleştirme

1. `BayStore.Read` v1 → v2 → v3 yolunu olduğu gibi bırak. v3'ü **eski kurallarla** doğrula, sonra `SaveExpansion.TryFromV3`. Taslak geçerli değilse v3 kopyasına dön.
2. Geçerli v3 kopyasını yan dosyada tut, v4 `.tmp` yaz, `IsV4` ile oku, sonra ana dosyayı değiştir. İkinci yüklemede `IsV4` ise yeniden dönüştürme.
3. Canlı `BaySave.Fresh`, `CanPlay` (0–59) ve v3 doğrulaması ancak OR-094 sonrası güncellenir. `Catalog.Names` dünya listesi beşe çıkınca `world` 0–4 olur.
4. Hayaletler bölüm, tohum ve sürüm eşleşirse yüklenir. Şampiyona 1000'den başlar; bu dosyada yok.

## WorldWave

`(WaveStyle)profile.world` dünya 3 ve 4 için geçersiz. `WorldWave.Of(world)` 0–2 için mevcut dönüşümü korur (Rolling / Steep / Twin). Storm Break (3) dik, Midnight Abyss (4) yumuşak dalga verir.

### Birleştirme

`PlayCourse` içinde:

```
waveStyle=Exploring || mode==SessionMode.Practice?breakStyle:level?.style??WorldWave.Of(profile.world);
```

Kariyer bölümü `level.style` kullanmaya devam eder.

## BadgeLedger

`BankRun` tur sonunda ve `GoHome` sırasında iki kez çağrılabilir. `BadgeBoard.FromRide` her seferinde `NextRunId` verdiği için aynı tur iki kez sayılır.

`BadgeLedger` bir `AchievementService` tutar ve `AchievementStore` ile yazar. `CloseRide` antrenman, lobi, 18 m'den kısa ve boş turları atlar. Aynı sürüşte ikinci çağrı boş döner. `BeginRide` yeniden başlatmada kilidi açar. `ResetCareer` `achievements.json`, `.tmp` ve `.bak` dosyalarını siler.

### Birleştirme

1. `InitializeBay` sonrası `ledger=new BadgeLedger(Path.Combine(Application.persistentDataPath, AchievementStore.FileName))`.
2. `ResetBay` / `Restart` içinde `ledger.BeginRide()`.
3. `BankRun` içinde, antrenman ve lobi zaten dönüyorsa bile, `Settle` ile aynı anda:

```
var fresh=ledger.CloseRide(motion, route, mode, profile.world, selected, lobby, DateTime.UtcNow);
```

`GoHome` mevcut `BankRun()` çağrısını korur; ikinci `CloseRide` no-op olur.

4. Kariyer sıfırlamasında `oceanrush.json` taze profille değişince `ledger.ResetCareer()` çağır.
5. Rozet sayfası aynı `ledger.Service` örneğini `BadgeBoard` ile bağlar; ikinci `Load` yok.

## RiderSelect ve RoutePreview

1. Mağaza sörfçü rafında `Progress` yerleşik 1'dir; `Reset` şart değildir. Kaydırma yönü `Direction`: −1 önceki, +1 sonraki, 0 durulmuş. Kart kayması `Direction` ve `Progress` ile okunur.
2. Küçük haritada `RoutePreview.Stone` (`#7A868E`) altın yıldız (`Gold`) ve risk (`Coral`) ile karışmaz.

## EditMode

Yeni testler: `WorldRocksTests`, `SaveExpansionTests`, `WorldWaveTests`, `BadgeLedgerTests`. Testler geçici dizin kullanır; `persistentDataPath`'e yazılmaz.
