# Paradise Bay kalite onayı · OR-094 hazırlığı · 28 Aralık 2026

Bu liste sahip onayına sunulacak somut denetimdir. **Onay verilmiş gibi yazılmadı.** Canlı kariyer hâlâ 60 bölüm ve kayıt v3. Aday 100 bölüm ve yeni dünyalar [Worlds/Report.md](../Worlds/Report.md) içinde bekler. S22 ölçümü yoktur. Bu dalda APK üretilmedi ve emülatör kullanılmadı.

Kaynaklar: [ParadiseBay/Report.md](../ParadiseBay/Report.md), [Fixes/Report.md](../Fixes/Report.md), [Quality/Report.md](../Quality/Report.md), [Teaching/Report.md](../Teaching/Report.md), [Worlds/Report.md](../Worlds/Report.md).

## Sahibin işaretleyeceği kutu

Her satır ancak listedeki kanıt görüldükten sonra işaretlenir. Boş kutu onay değildir.

### A. İçerik (Paradise Bay 20 bölüm)

- [ ] İlk 20 `BayLevels.json` girdisi duruyor; tohum, süre, genişlik ve üç hedef sahne denemesinde aynı.
- [ ] Klasik kariyer çizgisinde 20 bölümün 60 hedefi EditMode'da ulaşıldı ([Quality OR-093](../Quality/Report.md)).
- [ ] Yeni kırılma çizgileri (`OpenRight` / `OpenLeft`) simülasyonda 20/20 geçti; kariyer bugün hâlâ klasik çizgide. Çizgi değişecekse yıldız / mesafe / puan hedefleri yeniden dengelenmeli (Peak 4 örneği: 280 m hedefine karşı ~830 m).
- [ ] Bölüm 1 dönüş hedefi klasik çizgide `SurfMotion.Turned` ile sayılıyor. Yeni çizgiye geçilirse su dönüşleri (`Carve` vb.) ayrıca doğrulanır.
- [ ] Tüp kapalı kariyer ayarı ve `LaunchMode` sahne ile EditMode sürücüsünün aynı olduğu görüldü.

### B. Görüntü ve okunurluk

- [ ] Altın yıldız ve risk diski 40 m'de silüet ve renkle ayrılıyor ([Quality OR-088](../Quality/Report.md)).
- [ ] Seri göstergesi, yakın geçiş ve karşılaşma etiketleri sörfçü ve birbirine girmiyor ([Fixes FIX-16](../Fixes/Report.md)); emülatör kanıtı `Logs/emu/fix16/`.
- [ ] Yükleme ekranı koyu Unity splash yerine `OceanRushLoading` gösteriyor (FIX-10).
- [ ] Dünya 0 paleti: su `#006F88`, gökyüzü `#B8E0FC`, kum `FFD399` ([Menus/Report.md](../Menus/Report.md)).

### C. Fizik ve öğretim

- [ ] 0.7.0 klasik rota `ReplayParadiseBay070` hâlâ geçiyor.
- [ ] Ters 360 ve 540 girdi eşiği EditMode'da geçti; fiziksel cihazda iki başparmakla tekrar dene (FIX-13).
- [ ] İlk dakika dersi (`TutorialFlow`) sahneye bağlanmadı; bağlanırsa OpenRight/Left ve atla düğmesi denensin ([Teaching/Report.md](../Teaching/Report.md)).
- [ ] Son hareket tekrarı (`ReplayBuffer`) sonuç ekranına bağlanmadı.

### D. Performans — açık

- [ ] **Açık.** Açılıştan sonraki ilk tur geçişinde en uzun kare 166–183 ms (0.12.0 emülatör, FIX-09). Tekrar geçişleri 16,7 ms. Nedeni ayrıştırılmadı; profiler gerekir. S22 yok.
- [ ] **Açık.** OR-106 / OR-107 kalite kademesi ve 30/60 FPS 30 dakika ölçümü S22 bekliyor.
- [ ] Emülatör FPS telefon değildir. Menü hazır 3,9–8,1 s oynadığı için tek başına iyileşme sayılmaz.

### E. Emülatörde görülmeyenler — açık

- [ ] **Açık.** Yakın geçiş etiketi ve ödülü emülatör kaydırmalarında görülmedi; yalnız EditMode (`NearPassCueWarnsThenRewards`).
- [ ] **Açık.** Denge kurtarma sayacı emülatörde görülmedi; yalnız EditMode (`RunReportCountsRideMechanics`).
- [ ] 540 zinciri son 0.12.0 paketinde emülatörde kaydedilmedi; ilk deneme paketinde vardı.

### F. Hayaletler — açık

- [ ] **Açık.** 0.11.0 hayaletleri 0.12.0'da görünmez (`GhostRun.Compatible` sürüm eşitliği, FIX-11). Kariyer ilerlemesi etkilenmez. Her bölüm yeni sürümle yeniden kaydedilir.
- [ ] 0.12.0 ile yeni hayalet kaydı ve okuma sahne / emülatörde doğrulanır.

### G. Kayıt ve ses

- [ ] `oceanrush.json` v3, 60 madalya, üç dünya. v4 / 100 bölüm OR-094 sonrası ayrı iştir.
- [ ] Ses katmanları EditMode'da sentezlenir; kulakla dinleme ve S22 yapılmadı ([Audio/Report.md](../Audio/Report.md)).

## İlk geçiş takılması — pahalı işler

FIX-09: `Restart` hazırlığı ~30 ms; 166–183 ms kare bunun dışında. Olası kaynaklar ilk GPU çizimi, ses yükleme ve genişletilmiş ısıtma. Aşağıdaki işler ilk turda veya ilk `FitRider` / `FitBoard` çağrısında pahalıdır. `WarmupPlan` bunları karelere böler; **mevcut `SurfRide` bağlanmadı.**

| İş | Nerede | Ne pahalı |
|---|---|---|
| Kıyı shader | `SurfRide` `Resources.Load<Shader>("OceanRushCoast")` | Shader derlemesi, ilk varyant |
| Panorama / amber / bulut | `Ingwe`, `AmberBay`, `CloudBay` | Büyük doku yükleme |
| Deniz ve kum | `SeaDetail`, `coast_sand_01`, `seaside_rock`, `coast_land_rocks_01` | Koşullu `Resources.Load` |
| Tahta ağları | `BoardShapes.MakeBoard` 84×64 halka, 12 gövde | İlk seçilen tahtada mesh üretimi |
| Sörfçü ağları | `SurferModels.Tailor` altı stil, `Portrait` | `FitRider` ilk id değişiminde |
| Kai | `KaiRig` `KaiBody` / `KaiMap` / `KaiFabric` | Yalnız id==1; ilk Kai seçiminde |
| Ada boyama | `CollectionView.ApplyCollection` | Dünya değişince malzeme |
| Su ızgarası | `Swell.Indices` / `vertices` | Çözünürlük veya eco değişince |
| Fauna | `ReefMesh`, `ReefLife` shader, `ReefSkin` | Keşif / kıyı ilk çizimi |
| Resif / shoal | `Coastline` / `Shoals` ikili mesh + kayalık doku | Dünya kıyısı |
| Ses sentezi | `AudioSynth.Cue` / `Music` + `AudioClip.Create` | Ana iş parçacığında yükleme; `AudioForge` arka planda pişirir |
| Yükleme görseli | `Resources.Load(LoadingArt)` | Açılışta bir kez |
| Yazı ısınması | `WarmGlyphs` dört punto | Zaten yükleme ekranında |

### Isınma önerisi

1. Mevcut `WarmRide` gizli renderer'ları bir karede açıyor; GPU varyantı orada ısınabilir ama mesh üretimi ve `Resources.Load` çoğu zaman ilk kullanıma kalır.
2. `WarmupPlan.Named` on işi kare bütçesiyle `Pump(1)` veya `Pump(2)` çağrısına böler. Birleştirmede her etiket gerçek yükü (shader, bir tahta ağı, bir sörfçü, ipucu klipleri) çalıştırır; bu dalda kuyruk bağımsızdır.
3. Tahta ve sörfçü mesh'lerini yükleme ekranı arkasında id 0 için üret; Kai'yi ayrı karede yükle (lisans notu Meshy).
4. Ses: `AudioForge.Start` menü teması bitmeden ipuçlarını kareye yay. İlk turda `Wait` ile ana iş parçacığını bloklama.
5. Ölç: ısınmadan sonra ilk Kariyer 01 geçişinin en uzun karesi 33,34 ms altına inmezse sorun GPU ilk çizimidir; o zaman boş bir `Graphics.DrawMeshNow` turu eklenir. S22 olmadan kutu kapanmaz.

## Karar

OR-094 kutusu **açık**. EditMode ve emülatör notları hazırlık niteliğindedir. Sahip A–C maddelerini sahnede görüp D–F açık konularına razı olmadan Paradise Bay kalite onayı verilmiş sayılmaz. 100 bölüme genişleme bu onaydan sonradır.
