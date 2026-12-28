# Ses ve müzik · OR-105, OR-111 · 28 Aralık 2026

Bu rapor `receparslan1505-prog/oceanrush-audio-social` dalında hazırlandı. Yol haritası ve pano dosyalarına dokunulmadı.

## Özet

| Görev | Durum | Kutu |
|---|---|---|
| OR-105 Ses katmanlarını ve özgün müzik ihtiyacını değerlendir | Tamamlandı | Kapatılabilir |
| OR-111 Ses ve müzik katmanlarını oyuna uygula | Uygulandı | Kapatılabilir; yol haritasına eklenmesi gerekiyor |

EditMode sonucu **265/265** (28 Aralık 2026 09:55:43 UTC, `Logs/OceanRush-EditMode.xml`). Önceki 234 teste 31 yeni test eklendi; 17'si `AudioLayerTests` içinde. `ReplayParadiseBay070` geçti.

## OR-105 · Mevcut ses katmanları ve müzik ihtiyacı

**Kabul ölçütü.** `BayAudio.cs` içindeki sentez sesleri ve bağlı ses ayarları incelenir. Eksik katmanlar ve özgün müzik ihtiyacı gerekçesiyle yazılır.

### Önceki durum

| Katman | Kaynak | Davranış |
|---|---|---|
| Rüzgâr / iz (`Wake`) | 3 sn alçak geçiren gürültü | Hız, nitro ve uçuşla yükselir; tüpte kısılır |
| Köpük (`Rail foam`) | 4 sn yüksek geçiren gürültü | Hız, yön, serpinti ve iniş darbesiyle değişir; yöne göre sağa sola kayar |
| Tüp (`Barrel roar`) | 4 sn derin uğultu | Tüp içinde ve tüp hattından sapınca artar |
| Kalkış (`Lift`) | 0,38 sn gürültü + yükselen ton | Havalanma ve nitro |
| İniş (`Touchdown`) | 0,55 sn gürültü + 86 Hz ton | 10° altında kısık, üstünde yüksek |
| Yıldız (`Star`) | 0,3 sn iki ton | Yıldız ve nitro kapsülü |
| Düşüş (`Breaking water`) | `Spill.cs` | Düşüşte su sesi |
| Müzik (`Tidepool`) | 16 sn tek döngü | Menüde ve sürüşte aynı parça; kombo yalnız perdeyi en çok %7,5 yükseltir |

Ayarlar üç ayrı anahtardır: `profile.mute` müziği, `profile.quietFx` efektleri, `profile.noVibration` titreşimi kapatır. Duraklatma mevcut beş kaynağı durdurur. Düşüşte müzik kısılır ve perdesi düşer.

### Bulgular

- `Resources/BayTheme` projede yok. Oyun her zaman sentez `Tidepool` döngüsünü çalıyordu.
- `Tidepool` açılışta ana iş parçacığında üretiliyordu: 352.800 örnek ve her örnekte birkaç `Pow` ile `Sin` çağrısı.
- Menü ile sürüş aynı müziği paylaşıyordu. Üç dünya seste ayrışmıyordu.
- Yoğunluk yalnız perde kaymasıyla anlatılıyordu. Perde kayması tempoyu ve tonu birlikte değiştirir.
- İniş derecesi, havadaki numara, zincir, su üstü hareketi, tüp çıkışı ve kombo eşiği için ayrı ses ipucu yoktu.
- Döngülerin uçları birbirine bağlanmadığı için döngü başında küçük bir süreksizlik oluşabiliyordu.

### Karar

Özgün müzik gerekiyor. Bu aşamada kodla üretilen katmanlı müzik seçildi. Gerekçe: dış varlık, lisans ve indirme gerektirmez; APK boyutunu büyütmez; `Docs/AndroidAssets.md` oyun seslerinin mevcut altyapıdan genişletilmesini istiyor. Stüdyo kaydı yayın öncesinde ayrı bir sahip kararıdır. Sentez müzik o zamana kadar oyunun kimliğini taşır ve katman mantığını hazırlar.

**Kanıt.** Yukarıdaki inceleme `BayAudio.cs`, `Nitro.cs`, `SurfRide.cs`, `CareerMenu.cs` ve `Spill.cs` kaynaklarından çıkarıldı.

**Kutu.** Kapatılabilir.

## OR-111 · Ses ve müzik katmanlarının uygulanması

**Kabul ölçütü.** Menü müziği, hıza ve komboya göre yoğunlaşan sürüş müziği, dünya başına farklı tema ve iniş, numara, kombo ipuçları kodla üretilir. Mevcut müzik ve efekt ayarlarına uyulur. Uzun klipler açılışı uzatmadan arka planda üretilir.

### Uygulama

Yeni kod `Assets/_OceanRush/Runtime/AudioLayers.cs` içindedir. `BayAudio.cs` yalnız iki bağlantı noktası taşır: `BuildAudio` katmanları kurar, `SoundStep` ipuçlarını tetikler.

- **Menü müziği.** 80 BPM, yumuşak akor ve seyrek tuş ezgisi. Lobi açıkken çalar.
- **Sürüş müziği.** Aynı uzunlukta ve aynı anda başlayan üç katman:
  - Zemin: akor, bas ve hafif arpej. Sürüş boyunca açıktır.
  - Ritim: davul ve sekizlik bas. Hız 7 ile 24 arasında arttıkça yükselir.
  - Ezgi: dünya motifini çalar. Kombo 0 ile 12 arasında arttıkça yükselir.
- Geçişler yumuşatılır. Sonuç ekranında ve düşüşte ritim ile ezgi çekilir.
- **Dünya temaları.**

| Tema | Tempo | Dizi | Renk |
|---|---|---|---|
| Paradise Bay | 112 | Majör | Parlak tel tınısı |
| Sunset Coast | 98 | Miksolidyen | Sıcak tuş, salınımlı ritim |
| Coral Kingdom | 120 | Lidyen | Çan tınısı |
| Storm Break | 132 | Minör | Sert davul, bakır tını |
| Midnight Abyss | 88 | Doryen | Seyrek ve karanlık |

Storm Break ve Midnight Abyss, OR-097 ve OR-098 için hazırlandı. Şimdilik Keşif modunda fırtına ve gece havasında çalar. Gün batımı havası Sunset Coast temasını kullanır.

- **İpuçları.** On bir kısa ses, seçili dünyanın dizisinden üretilir: kusursuz iniş, temiz iniş, sert iniş, numara, büyük numara, zincir, su üstü hareketi, tüp çıkışı, kombo, büyük kombo ve yakın geçiş. Kombo ipucu 3, 5, 10 ve sonrasında her beşte çalar; 3, 10 ve 15 yunus eşikleriyle örtüşür. Su üstü hareketi en sık 0,6 saniyede bir duyulur.

### Ayarlar ve yaşam döngüsü

- Mevcut `music` kaynağı ortak ses ve perde denetimi olarak kaldı. Katmanlar bu değerleri izler. Böylece müzik kapatma, düşüşteki kısılma ve kombo perdesi aynen geçerlidir.
- İpuçları mevcut `cues` kaynağından çalar ve `profile.quietFx` kapalıyken susturulur.
- `SoundStep` lobide, duraklatmada ve düşüşten sonra çağrılmadığı için katmanları ayrı bir `AudioLayers` bileşeni her karede günceller. Duraklatma yeni kaynaklara da uygulanır.
- Titreşim kurallarına dokunulmadı.

### Açılış ve bellek

Açılışta artık müzik üretilmez. `AudioForge` ipuçlarını, menü döngüsünü ve seçili dünyanın üç katmanını arka planda üretir. Ana iş parçacığı her karede bir yükleme adımı yapar. Dünya değişince yalnız yeni tema üretilir ve eski klipler bırakılır. Bellekte menü ile tek bir dünya teması durur; 22.050 Hz mono örneklerle yaklaşık 8 MB. Arka plan üretimi hata verirse eski `Tidepool` döngüsü yedek olarak çalar.

Editörde bir tam üretim yaklaşık 0,26 saniye sürdü. Telefonda müzik açılıştan kısa bir süre sonra yavaşça girer.

### Kararlar

- `BayTheme` yükleme yolu kaldırıldı. Dosya projede yoktu ve tek parça bir kayıt katmanlı yapıyla uyumsuzdu.
- Mevcut efekt sesleri ve kombo perdesi korundu. Yeni katmanlar bunların üzerine eklenir.
- Müzik kapalı başlasa da üretim yapılır; ayar açılınca müzik hemen duyulur.

**Kanıt.** `AudioLayerTests`: `MenuMusicIsACleanSeamlessLoop`, `RideStemsShareLengthAndLoopCleanly`, `EachWorldHasItsOwnTheme`, `ExploreWeatherPicksMatchingTheme`, `ScaleDegreesWrapAcrossOctaves`, `SynthesisIsDeterministic`, `EveryCueIsShortCleanAndEndsSilent`, `SpeedAndComboThickenTheRideMix`, `MenuResultAndWipeoutMixes`, `MusicSettingAndMasterGainControlLayers`, `LandingGradesMapToCues`, `TricksChainsAndCombosFireOnce`, `SurfaceTubeAndNearPassCues`, `CueTrackerFollowsARealLanding`, `ForgeBakesInTheBackground`, `DisposedForgeStartsNothing`, `AudioLayersLeaveRideRulesAlone`.

**Sınır.** EditMode testleri sentezi, karışımı ve ipucu mantığını doğrular. `SurfRide` bağlantısı Play Mode içinde çalıştırılmadı ve ses kulakla dinlenmedi. APK ve emülatör bu işin kapsamı dışındaydı.

**Kutu.** Kod teslimi açısından kapatılabilir. OR-111 yol haritasında yok; birleştirmede eklenmelidir.

## Birleştirmede yapılacaklar

1. OR-111'i yol haritasına ve panoya ekle.
2. Play Mode içinde menüden sürüşe geçişi, dünya değişimini, duraklatmayı, düşüşü ve müzik ile efekt anahtarlarını dinle.
3. Telefonda katman seviyelerini ayarla. Tam yoğunlukta toplam müzik eski döngüden daha yüksek olabilir; `AudioLayerMix.Target` içindeki katsayılar buradan düşürülür.
4. OR-097 ve OR-098 dünyaları eklendiğinde `profile.world` 3 ve 4 değerleri hazır temaları kullanır.

## main birleştirmesi · 28 Aralık 2026

`d999a4a` main dalına `a01db94` ile birleştirildi. Birleştirme sonrası EditMode **273/273** geçti (10:00:30 UTC). OR-105 ve OR-111 yol haritasında kapatıldı.

OR-111, `Builds/OceanRush-fix16.apk` ile emulator-5554 üzerinde denendi. logcat içinde `Audio layers unavailable` veya Unity istisnası görülmedi. Tur raporu `Ses katmanları: Paradise Bay / menü var / ipucu var` yazdı ve Android ses akışı `started` durumundaydı. Ses kulakla dinlenmedi; telefon seviye ayarı açık. Ayrıntılar [düzeltme raporunda](../Fixes/Report.md).
