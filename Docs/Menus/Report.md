# Menüler, güvenli alan ve dünya paletleri · OR-085, OR-086, OR-087, OR-095–098 · 28 Aralık 2026

Bu rapor `receparslan1505-prog/oceanrush-audio-social` worktree'sinde, kabul edilen `819d30f` üzerine hazırlandı. Ana çalışma ağacına ve oradaki Unity sürecine dokunulmadı. `SurfRide.cs`, `CareerMenu.cs`, `BaySession.cs`, `CollectionView.cs`, `TouchDeck.cs` ve `RideHud.cs` değişmedi. Yol haritası, `TASKS.md`, `README.md` ve `Docs/Design.md` yazılmadı. Kutular açık kalır; sahne bağlantısı birleştirmede.

## Özet

| Görev | Durum | Kutu |
|---|---|---|
| OR-085 Tahta inceleme ve döndürme | `BoardInspect` ataletli döndürme ve iki dilli kart | Birleştirmede `TouchDeck` / `CareerMenu` bağlantısı |
| OR-086 Harita önizlemesini gerçek rotadan üret | `RoutePreview` yıldız, risk ve kaya örnekler | Birleştirmede kariyer haritası dokusu |
| OR-087 Yarı saydam kontroller ve güvenli alan | `ControlStyle` + `SafeBounds.TryWithCorner` | Birleştirmede `TouchDeck` / `SafeAreaPanel` |
| OR-095–098 Dünya paletleri | `WorldTheme` gökyüzü, su, ışık, sis; CollectionView kum/yaprak | Rota içeriği ayrı; palet bağlanınca sahne denemesi |

## OR-085 · Tahta inceleme

**Kabul.** Sürükleme yalpalamayı değiştirir. Bırakınca açı ataletle döner ve sönerek durur. Kart ad, fiyat, sahiplik ve iki dilli açıklama verir.

`BoardInspect` `TouchDeck.RotatePreview` ile aynı 540° / genişlik hassasiyetini ve `TurnBoard` eksenini kullanır. Sürükleme sırasında `Step` açıyı değiştirmez. Kart `Catalog.Names[1]`, `Catalog.Price` ve `BaySave.Owns` ile aynı kimlikleri paylaşır. On iki açıklama Türkçe ve İngilizce olarak ayrıdır.

### Bağlantı

1. `TouchDeck.RotatePreview` içinde `dragging` alanlarını `BoardInspect.Begin(x, area.width)`, `Move(x, dt)` ve `End()` ile değiştir. `rotation` yerine `inspect.Angle` oku.
2. `SurfRide` kare güncellemesinde, mağaza tahta rafındayken `inspect.Step(Time.deltaTime)` çağır; `TurnBoard` `boardHull` dönüşünü `inspect.Pose()` yapsın.
3. `CareerMenu.Shop` altyazısını `BoardInspect.Of(item, profile, profile.english)` kartından yaz: ad, fiyat, sahiplik, açıklama. `outlines` uzunluk satırı durabilir.
4. `×` ile çıkışta `inspect.Reset()` çağır ki sonraki ürün eski açıyla açılmasın.

## OR-086 · Rota önizlemesi

**Kabul.** Önizleme `BayRoute.X` yıldız ve risk hatlarını ve `WorldRouteSet.Obstacle` kayalarını kullanır. Paradise Bay'de kariyer kayası yoktur. Küçük doku 48×80 `Color32` ızgarasıdır.

`RoutePreview.Build(world, stage)` dünya 0 için `BayCatalog`, 1–4 için `WorldRoutes` okur. `Sample` 18 m yıldız sırasını ve dünya kayalarını üretir. Altın `FFCA18`, mercan `FF4972` (`CollectibleMark` yakın renkleri).

### Bağlantı

1. Kariyer bölüm seçiminde küçük haritayı `RoutePreview.Build(profile.world, selected % 20)` ve `RoutePreview.Texture(sketch)` ile üret. Eski sahte kıvrımı sil.
2. `ResetBay` / fizik kayaları ile aynı `Route` ve `Obstacle` çağrılarını kullan; ikinci bir tohum hesabı ekleme.
3. Doku `Image` veya `RawImage` olarak kariyer kartına konur. `Destroy` ile önceki dokuyu bırak.
4. Dünya 3–4 canlı katalogda yokken önizleme aday `WorldRoutes` üzerinden çalışır. Canlı 60 bölüm bağlanana kadar dünya 0–2 yeter.

## OR-087 · Kontroller ve güvenli alan

**Kabul.** Pad dolgusu kullanımda saydamlığı değiştirir: gizli 0, idle 0,26, tüp 0,42, basılı 0,48, tutuş 0,50, hız 0,56. Idle renkler `TouchDeck.BuildControls` ile aynıdır. Çentik `Screen.safeArea`, köşe payı `SafeBounds.TryWithCorner`.

Tam ekranda pad kotları `(0,105 ; 0,306)` / `(0,895 ; 0,306)` kalır. Derin çentikte kot `bounds.Left + 0,08` içine kayar. `SafeAreaPanel.Apply` hâlâ `TryNormalize` kullanır; köşe payı eklenince `TryWithCorner(..., ControlStyle.DefaultCorner)` ikinci adımdır.

### Bağlantı

1. `TouchDeck.BuildControls` `Layer` renklerini `ControlStyle.IdleFill`, `IdleRing`, `IdleThumb` ile ver.
2. `Controls` içinde `skillGlow.color = ControlStyle.Glow(ControlStyle.FromRide(!active, pressed, boost, grab, tubeZone))`. Doldurma ve halka `Fill` / `Ring`.
3. `Place` kotunu `ControlStyle.PadAnchor(left, bounds)` yap. `bounds` için `ControlStyle.TryLayout(Screen.width, Screen.height, Screen.safeArea, ControlStyle.DefaultCorner, out bounds)`.
4. `SafeAreaPanel.Apply` başarılı `TryNormalize` sonrası `SafeBounds.TryWithCorner(bounds, width, height, ControlStyle.DefaultCorner, out bounds)` ekle. Boş köşe dönüşünde mevcut erken çıkış kalsın.

## OR-095–098 · Dünya temaları

**Kabul.** Her dünya gökyüzü, su, güneş (ışık rengi), sis ve ışık çarpanı taşır. 0–2 kum ve yaprak `CollectionView.ApplyCollection` hex'leriyle aynıdır. 1–4 su / gökyüzü / güneş `WorldRoutes.json` paletidir.

| Dünya | Su | Gökyüzü | Güneş × ışık | Sis | Kum / yaprak |
|---|---|---|---|---|---|
| Paradise Bay | `#006F88` (`SurfRide` su) | `#B8E0FC` (shader ufuk) | `#FF9E36` × 1 | `#388CA3` | `FFD399` / `52B94A` |
| Sunset Coast | `#205A72` | `#FF976C` | `#FFD397` × 1,05 | `#6B2A38` | `D2745B` / `824964` |
| Coral Kingdom | `#008E9B` | `#91E9EB` | `#FFF2CF` × 1,28 | `#2378D4` | `FF8B91` / `46E2CE` |
| Storm Break | `#163F58` | `#536179` | `#DBEAFF` × 0,78 | `#1A2E3C` | `8A8E86` / `3D5C48` |
| Midnight Abyss | `#101D52` | `#241944` | `#9FBDFF` × 0,46 | `#0C0820` | `2A2450` / `1A3A4A` |

Rota tohumları, hedefler ve kaya aralıkları bu işte yok; onlar `WorldRoutes` ve `Docs/Worlds/Report.md` içinde.

### Bağlantı

1. `CollectionView.ApplyCollection` kum ve yaprak `Paint` çağrılarını `WorldThemes.For(w).Sand` ve `.Frond` yap. `w==1` / `w==2` dalları kalkar, 3 ve 4 de çalışır.
2. `SurfRide` su malzemesi `Paint(WorldThemes.For(profile.world).WaterHex)` olsun. Shader `_RushWorld` hâlâ 0–2; 3 ve 4 için ufuk rengi `theme.Sky` ile global vektör eklenebilir.
3. Sahne ışığı `theme.Sun` ve `theme.Light`; sis `theme.Fog`. `AudioSynth.Theme(w)` adları bu palet adlarıyla aynı sıradadır.
4. `Catalog.Names[2]` üç dünyada kalır. Beş isim `WorldThemes.For(w).Name` ile gelir. Canlı kayıt hâlâ 0–2; OR-099 birleşene kadar `profile.world` 3–4 yazma.

## EditMode

Unity 6000.7.1f1, `OceanRush.Tests.ProjectChecks.RunFromBatch`, sonuç `Logs/OceanRush-EditMode.xml` **525/525 geçti**, hata ve atlama yok. XML bitiş saati 28.12.2026 10:47:54 UTC (13:47:54 TRT). Günlük `Logs/p06-tests.log`. Yeni testler (12): `BoardInspectTests` 3 (`CardsMatchCatalogPriceOwnershipAndBilingualCopy`, `DragMapsToYawThenCoastsAndStops`, `PoseUsesTheShopTurntableAxis`), `RoutePreviewTests` 4 (`StarRiskAndRocksMatchBayRouteAndWorldRoutes`, `ParadiseHasLinesWithoutCareerRocks`, `RasterPaintsGoldCoralAndRocks`, `RejectsOutOfRangeStages`), `ControlStyleTests` 3 (`IdleMatchesTouchDeckAndUseRaisesAlpha`, `LayoutAddsCornerInsideTheNotchAndPadsStayClear`, `DeepNotchPushesPadsInward`), `WorldThemeTests` 2 (`PalettesMatchCollectionViewAndWorldRoutes`, `EachWorldKeepsDistinctSkyWaterLightAndFog`).
