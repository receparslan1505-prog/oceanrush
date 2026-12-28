# Hayalet, başarım ve bulut kayıt · OR-102, OR-103, OR-104 · 28 Aralık 2026

Bu rapor `receparslan1505-prog/oceanrush-audio-social` dalında hazırlandı. Hiçbir çevrimiçi servis bağlanmadı. Yol haritası ve pano dosyalarına dokunulmadı.

## Özet

| Görev | Durum | Kutu |
|---|---|---|
| OR-102 Hayalet yarış ve ortak rota fizibilitesini güncelle | Değerlendirildi, küçük iyileştirme uygulandı | Kapatılabilir |
| OR-103 Başarım ve sıralama için çevrimdışı alternatif tasarla | Tasarlandı ve bağımsız servis olarak uygulandı | Kapatılabilir |
| OR-104 Bulut kayıt çakışması ve hesap kararlarını değerlendir | Seçenekler ve öneri yazıldı | Değerlendirme olarak kapatılabilir; sahip kararları açık |

EditMode sonucu **265/265** (28 Aralık 2026 09:55:43 UTC, `Logs/OceanRush-EditMode.xml`). `AchievementTests` 14 yeni test içerir.

## OR-102 · Hayalet yarış ve ortak rota

**Kabul ölçütü.** `Ghost.cs` incelenir, hayalet yarış ve ortak rota fizibilitesi güncellenir, güvenli küçük bir iyileştirme uygulanır.

### Mevcut hayalet

- Her kariyer bölümü için cihazda `ghost-<bölüm>.json` tutulur. Yalnız ana hedefi geçen ve önceki puandan yüksek sürüş kaydedilir.
- Kayıt yaklaşık 20 Hz'de tahta konumu ve dönüşünü saklar. Sürüm, bölüm ve tohum eşleşmezse gösterilmez.
- Sınırlar: 5.000 kare, 300 saniye, 1,5 MB. En uzun bölüm 57 saniye olduğundan kayıt yaklaşık 1.150 kare ve birkaç yüz KB tutar.
- Sonsuz, 60 sn yarış, antrenman ve keşif modlarında hayalet yoktur. Sonsuz ve yarış her turda rastgele tohum kullanır.

### Uygulanan iyileştirme

- `SaveTrace` boş kaydı atlar ve yazmadan önce kaydın yeniden yüklenebilir olduğunu doğrular. Önceden geçersiz bir kayıt diskteki sağlam hayaletin üzerine yazılabiliyordu.
- `GhostRun.At` geri sarma ve aralık dışı imleçte baştan arar. İleri oynatma aynı kaldı.
- `GhostRun.Lead` oyuncunun hayaletin kaç metre önünde olduğunu verir. Arayüze bağlanmadı.
- `SharedRoute.cs` eklendi. Dünya, tohum, dalga biçimi, kırılma yönü ve süreyi tek bir kodda toplar (`OR1-1-482-2-0-60`). UTC gününe ve haftasına göre her cihazda aynı rotayı üretir. Oyuna bağlanmadı.

### Fizibilite

| Seçenek | Gereken | Maliyet | Değerlendirme |
|---|---|---|---|
| Kişisel hayalet | Mevcut | Yok | Çalışıyor |
| Çevrimdışı günlük ortak rota | `SharedRoute.Daily` sonucunu `PlayCourse` içine vermek | Düşük | İlk adım olarak önerilir |
| Arkadaşla hayalet paylaşımı | Sıkıştırılmış ikili kayıt ve dosya paylaşımı | Orta | Sonraki adım |
| Çevrimiçi eşzamansız yarış | Sunucu, hesap, hile denetimi | Yüksek | Yayın sonrasına |
| Gerçek zamanlı yarış | Ağ eşitleme, eşleştirme, sürekli sunucu gideri | Çok yüksek | Önerilmez |

Ortak rota için teknik zemin uygundur. Rota tohum, dünya, dalga biçimi ve kırılma yönünden üretilir; simülasyon 120 Hz sabit adımla ilerler. Konum kaydı oynatmak için cihazlar arasında birebir aynı fizik sonucu gerekmez.

Dikkat edilecekler:

- Sürüm eşleşmesi `Application.version` ile yapılır. Her güncelleme eski hayaletleri gizler. Paylaşılan hayalet için ayrı bir rota sürümü numarası gerekir.
- JSON kayıt paylaşım için büyüktür. Nicemlenmiş ikili biçim boyutu birkaç kat küçültür.
- Konum kaydı puanı kanıtlamaz. Çevrimiçi sıralama için girdi kaydı ve sunucuda yeniden oynatma gerekir; bu da kayan nokta farklarına duyarlıdır.
- Cihaz saatine dayalı günlük rota saat değiştirilerek öne alınabilir. Çevrimdışı kullanımda kabul edilebilir.
- Kusursuz iniş yavaşlaması ve keşif güçleri karşılaştırmayı etkiler. Ortak rotada bu seçenekler sabitlenmelidir.

**Kanıt.** `GhostCursorRecoversFromRewindAndBadIndex`, `OnlyValidBetterGhostsAreSaved`, `SharedRoutesAreStableAndShareable` ve mevcut `ReplayRoundTrip`, `GhostPaceAndRecordSaveStaySeparate`.

**Kutu.** Kapatılabilir.

## OR-103 · Çevrimdışı başarım ve sıralama

**Kabul ölçütü.** Çevrimdışı başarım ve sıralama tasarımı yazılır ve bağımsız bir veri modeli ile servis olarak uygulanır. Arayüz bağlaması OR-091'e bırakılır.

### Tasarım

Kod `Assets/_OceanRush/Runtime/Achievements.cs` içindedir.

- **Başarımlar.** 29 rozet; bronz, gümüş ve altın kademeleri. Her rozetin sabit kimliği, Türkçe ve İngilizce adı ile açıklaması, izlediği istatistik ve hedefi vardır. Konular: sürüş sayısı, kariyer bölümleri, madalya, dünya, kombo, numara, takla, temiz ve kusursuz iniş, yıldız, puan, mesafe, tüp ve keşif.
- **Kayıt.** `achievements.json` ayrı dosyadır. `oceanrush.json` sürüm 3 biçimi değişmez. Geçici dosya ve yedek ile bozulmaya karşı korunur. Bilinmeyen kimlikler, yinelenenler ve negatif değerler yüklemede temizlenir.
- **Geriye dönük açılma.** `Sync(BaySave)` kariyer kaydını yalnız okuyarak madalya, bölüm, dünya, rekor, en iyi kombo ve keşif rozetlerini açar.
- **Tekrar koruması.** Her sürüş artan bir `RunId` taşır. Aynı sürüş iki kez sayılmaz.
- **Modlar.** Antrenman sayılmaz. Keşif yalnız keşif mesafesi, tüp ve kendi tablosunu besler; kariyer istatistiklerine karışmaz.
- **Sıralama.** Her kariyer bölümü ve her mod-dünya çifti için oyuncunun en iyi 5 turu saklanır. Tablo bu turları dört sabit ve açıkça etiketli hedefle birlikte gösterir: Bronz, Gümüş, Altın ve Efsane hedef. Sahte oyuncu adı kullanılmaz. Hedefler dünya başına %20 artar.

### Kararlar

- Rozetler altın veya XP vermez. Ekonomi dengesi değişmez. Ödül eklemek ayrı bir karardır.
- Mevcut günlük ve haftalık görevler `BaySave` içinde kalır. Yeni servis kalıcı rozetleri ve kişisel rekorları üstlenir.
- Hedef puanlar başlangıç değeridir; oyun testinden sonra ayarlanmalıdır.

### OR-091 için kullanım

```csharp
var store = AchievementStore.Default();
var service = store.Load();
service.Sync(profile, DateTime.UtcNow);

long id = service.NextRunId;
var fresh = service.Record(new AchievementRun { RunId = id, Mode = mode, World = world, Stage = selected, Score = points }, DateTime.UtcNow);
store.Save(service);

var badges = service.All();          // Progress, Fraction, Unlocked, Seen
var unseen = service.Unseen();       // bildirim için; sonra MarkSeen(id)
var table = service.Ranking("endless:0");
int best = service.PersonalBest("stage:3");
```

**Kanıt.** `CatalogIdsAreUniqueAndBilingual`, `FirstRideUnlocksOnce`, `PracticeDoesNotCount`, `ExploreStaysOutOfCareerStats`, `ProgressAndSeenFlags`, `SyncReadsCareerSaveWithoutChangingIt`, `BoardKeepsTopPersonalRuns`, `RankingMixesOwnRunsWithLabelledTargets`, `BoardKeysRoundTrip`, `StoreRoundTripsAndRecoversFromCorruption`, `SanitizeDropsUnknownAndDuplicateData`.

**Kutu.** Kapatılabilir.

## OR-104 · Bulut kayıt çakışması ve hesap

**Kabul ölçütü.** Bulut kayıt ve hesap seçenekleri ile çakışma çözümleri değerlendirilir, öneri yazılır ve sahip kararı gereken noktalar işaretlenir. Bulut servisi bağlanmaz.

### Bugünkü kayıt

`oceanrush.json` sürüm 3; ilerleme, altın, XP, sahip olunan öğeler, ayarlar ve görevleri tek dosyada tutar. Kayıtta zaman damgası, cihaz kimliği veya revizyon numarası yoktur. `paidRun` yalnız aynı cihazda çift ödemeyi önler. Hayaletler ve yeni başarım dosyası ayrı durur.

### Depolama seçenekleri

| Seçenek | Artı | Eksi |
|---|---|---|
| Yalnız yerel | Sıfır maliyet, gizlilik yükü az | Telefon değişince ilerleme kaybolur |
| Android Auto Backup | Kod değişikliği az, hesap gerekmez | Zamanlaması belirsiz, cihazlar arası eşitleme yok |
| Elle dışa ve içe aktarma | Sunucusuz, oyuncu denetiminde | Kullanımı zahmetli |
| Google Play Games Saved Games | Hazır altyapı, çakışma geri çağrısı | Play Games SDK ve hesap bağımlılığı |
| Kendi sunucumuz | Tam denetim, platformlar arası | İşletme gideri, güvenlik ve gizlilik sorumluluğu |

### Çakışma çözümleri

| Yöntem | Sonuç |
|---|---|
| Son yazan kazanır | Basit; yanlış cihaz saati veya eski cihaz ilerlemeyi silebilir |
| Oyuncu seçer | Şeffaf; iki kaydın özetini gösteren bir ekran gerekir |
| Alan bazında birleştirme | Rekor, madalya, açılan bölüm ve rozetler için güvenli. Altın ve harcanan para için istismara açık |
| Revizyon zinciri | Ortak atadan ayrılan kayıtları tespit eder; yalnız gerçek çakışmada oyuncuya sorar |

### Hesap seçenekleri

- **Hesapsız.** Oyun bugün olduğu gibi açılır.
- **İsteğe bağlı platform hesabı.** Google Play Games ile giriş; oyun hesapsız da oynanır.
- **Zorunlu kendi hesabımız.** E-posta veya sosyal giriş, hesap silme akışı ve veri saklama yükümlülüğü getirir.

### Öneri

1. İlk Android sürümünde oyun hesapsız ve yerel kalsın. Android Auto Backup kapsamı OR-108 sırasında doğrulansın.
2. Bulut eklenmeden önce kayda `revision`, `savedAt`, `deviceId` ve `profileId` alanları eklensin.
3. Bulut gerekirse isteğe bağlı Google Play Games Saved Games kullanılsın.
4. Çakışmada revizyon karşılaştırılsın. Gerçek çakışmada oyuncu iki özetten birini seçsin. Rekor, madalya, açılan bölümler ve rozetler seçimden sonra en yüksek değerle birleştirilsin. Altın ve sahip olunan öğeler seçilen kayıttan birlikte gelsin; ayrı ayrı en yükseği alınmasın.
5. Ayarlar cihazda kalsın. Hayalet kayıtları boyut nedeniyle buluta gönderilmesin.

### Sahip kararı gerekenler

- **[SAHİP KARARI]** İlk yayında bulut kayıt olacak mı, yoksa yerel kayıtla mı çıkılacak?
- **[SAHİP KARARI]** Bulut seçilirse sağlayıcı: Google Play Games Saved Games mı, kendi sunucumuz mu?
- **[SAHİP KARARI]** Hesap zorunlu mu, isteğe bağlı mı, hiç olmayacak mı?
- **[SAHİP KARARI]** Çakışmada oyuncuya sorulsun mu, otomatik mi çözülsün?
- **[SAHİP KARARI]** İleride gerçek parayla satın alma olacak mı? Olacaksa altın ve sahiplik sunucuda doğrulanmalıdır.
- **[SAHİP KARARI]** Hedef yaş grubu ve gizlilik metni. Çocuklara yönelik yayın hesap ve veri toplamayı sınırlar; OR-109 ile birlikte ele alınmalı.

**Kanıt.** Bu bölümdeki değerlendirme. Kod değişikliği yapılmadı.

**Kutu.** Değerlendirme görevi olarak kapatılabilir. Yukarıdaki sahip kararları açık kalır.

## Birleştirmede yapılacaklar

1. OR-091 `AchievementService` ve `AchievementStore` kullanır. `BankRun` içinde sürüş başına bir kez `Record` çağrılır. `RunId` olarak `NextRunId` alınır; keşif `paidRun` değerini artırmadığı için `profile.paidRun` doğrudan kullanılmamalıdır. Kusursuz iniş sayısı için sürüş sırasında sayaç gerekir.
2. Kariyer kaydı sıfırlanırsa `achievements.json` da sıfırlanmalıdır.
3. Günlük ortak rota istenirse OR-100 veya OR-101, `SharedRoute.Daily` değerlerini `PlayCourse` içine aktarır.
4. Hayalet farkı gösterilmek istenirse `RideHud` `GhostRun.Lead` değerini okur.
5. OR-104 sahip kararları alınır.

## main birleştirmesi · 28 Aralık 2026

`d999a4a` main dalına `a01db94` ile birleştirildi. Birleştirme sonrası EditMode **273/273** geçti (10:00:30 UTC). OR-102, OR-103 ve OR-104 yol haritasında kapatıldı. **OR-104 sahip kararları açık kalır.**

0.12.0 ile mobil cihazda hayalet kayıtları arka planda okunup yazılıyor ve bellekte tutuluyor (FIX-09). Sürüm 0.12.0'a çıktığı için 0.11.0 hayaletleri gösterilmez (FIX-11). Ayrıntılar [düzeltme raporunda](../Fixes/Report.md).
