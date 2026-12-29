# OceanRush devir notu

Bu dosya, OceanRush Bot silinmeden önce 29 Aralık 2026 03:46 (+03:00) itibarıyla alınan kalıcı devir kaydıdır. Yeni yönetim altyapısı buradan devam etmelidir. Yeni bir görev listesi oluşturma. Tamamlanmış işleri tekrarlama. Mevcut OR kimliklerini koru.

Kaynak gerçekler:

- Görev kutuları: `Docs/AndroidRoadmap.md`
- Pano ve test günlüğü: `TASKS.md`
- Tasarım kararları: `Docs/Design.md`
- Sıradaki adım: `README.md`
- Bu dosya, botun yerel alanında kalıp repoya yazılmamış teknik bilgileri de taşır.

## 1. Şu anki durum

| Alan | Değer |
|---|---|
| Proje | OceanRush, Unity Android sörf oyunu |
| Yerel kök | `C:/Users/aslan/Documents/Codex/2026-12-26/new-chat/OceanRush` |
| GitHub | `https://github.com/receparslan1505-prog/oceanrush` |
| Dal | `main` |
| Oyun kaynağı | `3464aa5` — Maya için menüde tüm tahtayı kadraja al ve dalga dönüşünde gövde yatışını göster |
| Devir kaydı | Bu dosya `main` üzerine ayrı bir commit olarak eklendi. Güncel HEAD için `git log -1` bak. |
| Çalışma ağacı | Devir yazılırken temizdi. Commitlenmemiş kaynak değişikliği yoktu. |
| Sürüm | `0.12.0`, Android `versionCode` 14 |
| Paket | `com.oceanrush.prototype` |
| Unity | `6000.7.1f1` |
| Hedef | Android ARM64, min SDK 26 |
| iOS | Beklemede |
| Sıradaki pano işi | OR-090 · Son hareket tekrarını dene |
| Görsel standart | Maya adımı sahip tarafından kabul edildi. Hareket adımı, sahibin güncel APK bakışından sonra başlar. |

Son üç commit, daha önce yerelde duran Maya işidir ve 29 Aralık 2026’da `origin/main` üzerine gönderildi:

- `5c6fcec` Maya için RiderPose hedeflerine bağlı dokulu Blender modelini ekle
- `9d8616d` Maya için ana menü ve mağazada yakın kadraj ve bükülü kol pozu kullan
- `3464aa5` Maya için menüde tüm tahtayı kadraja al ve dalga dönüşünde gövde yatışını göster

Bu devir sırasında kaynak kod değiştirilmedi. Yeni geliştirme başlatılmadı.

## 2. Aktif iş ve otomasyon

29 Aralık 2026 03:46 kontrolü:

- Canlı işçi yok. Son işçiler bitmiş durumda.
- Orca otomasyonu yok. `orca automations list` boş döndü.
- Unity süreci çalışmıyor.
- Yan çalışma alanı `oceanrush-audio-social` temiz ve `origin` ile aynı.
- Açık sahip sorusu: görsel standart maddesi. Maya kabul edildi; sahip güncel APK’ya bakacak. Hareket adımı bu bakıştan önce başlamamalı.

Durdurulacak canlı geliştirme veya zamanlanmış otomasyon yoktu. Yeni iş başlatılmadı.

## 3. Görev listesi

Android kalite planı 113 görevdir: OR-001–OR-113. Kutular yalnız `Docs/AndroidRoadmap.md` içindedir. Açık kutu, işin hiç yapılmadığı anlamına gelmez. Bazı işlerin modeli hazırdır; oyuna bağlama, sahip onayı veya cihaz ölçümü kaldığı için kutu açıktır.

### Tamamlanan kutular

OR-001–OR-089, OR-093, OR-100–OR-105, OR-111–OR-113 kapalıdır.

Özet gruplar:

- OR-001–OR-073: sürüş, dalga, rota, nitro, karakter, fauna, çevre, keşif
- OR-074–OR-083: iniş, numara, denge, fauna eşikleri, hareketli ana menü
- OR-084–OR-089: sörfçü seçimi, tahta inceleme, harita önizleme, kontroller, uzak ödüller, sonuç ekranı
- OR-093: mevcut 20 bölümün yeni rotalara uyumu
- OR-100–OR-105: mücadele, şampiyona, hayalet, çevrimdışı başarım, bulut kayıt değerlendirmesi, ses değerlendirmesi
- OR-111–OR-113: ses katmanları, günlük seri, emülatör regresyonu
- FIX-01–FIX-16 ve QA-2: emülatör bulguları; rapor `Docs/Fixes/Report.md`

OR-104 değerlendirme olarak kapalıdır. Bulut kayıt, hesap, yaş grubu ve satın alma kararları sahibde açıktır. Ayrıntı: `Docs/Social/Report.md`.

### Açık kutular

| Kimlik | İş | Durum |
|---|---|---|
| OR-090 | Son hareket tekrarını dene | Model hazır: `ReplayBuffer.cs`. Sonuç ekranına bağlanmadı. |
| OR-091 | Rozetler ve kişisel rekorları göster | Rozet panosu ve yan daldaki `BadgeLedger` hazır. Canlı bağ ve emülatör denemesi kaldı. |
| OR-092 | İlk dakikada dalga geçişi, dönüş ve nitroyu öğret | Model hazır: `TutorialFlow.cs`. Açık dalgaya bağlanmadı. |
| OR-094 | Paradise Bay için kalite onayı al | Sahip onayı bekler. `Docs/Approval/Report.md` |
| OR-095 | Sunset Coast rotalarını oluştur | 20 rota modeli hazır. Oyuna bağlanmadı. |
| OR-096 | Coral Kingdom rotalarını oluştur | 20 rota modeli hazır. Oyuna bağlanmadı. |
| OR-097 | Storm Break rotalarını oluştur | 20 rota modeli hazır. Oyuna bağlanmadı. |
| OR-098 | Midnight Abyss rotalarını oluştur | 20 rota modeli hazır. Oyuna bağlanmadı. |
| OR-099 | Toplam 100 bölüme genişlet | 100 bölüm önizlemesi ve v4 kayıt taslağı hazır. OR-094 onayı olmadan canlıya bağlanmaz. |
| OR-106 | Kalite seçimini cihaz ölçümlerine göre ayarla | Kod hazır. Samsung S22 ölçümü yok. |
| OR-107 | S22’de 30 ve 60 FPS için iki ayrı 30 dakika ölç | `Tools/perf_session.py` kuru çalıştı. S22 yok. |
| OR-108 | Çevrimdışı açılış, kilit, süreç ölümü ve kayıt yükseltmesini doğrula | Kayıt dayanıklılığı kodu ana dalda. `Tools/lifecycle_check.py` emülatörde henüz kabul edilmedi. |
| OR-109 | Lisans, gizlilik, hata raporlama ve mağaza kararlarını kapat | Hazırlık tamam. Sahip kararları, Kai kaplama izni ve INTERNET izni açık. |
| OR-110 | Android AAB ve kapalı test listesi | Liste ve üretici hazır. İmza, AAB ve yükleme ayrı onay ister. AAB ve anahtar üretilmedi. |

Pano dışı açık işler:

- DEV-020, DEMO-011, QA-001–QA-003 ve BUGFIX-020 için fiziksel cihaz / S22 kontrolleri açık.
- Görsel standart: Maya kabul edildi; sırada Maya hareketleri, Citrus tahtası, Paradise Bay ışık ve gökyüzü, sprey ve düşüş var.

### Önerilen devam sırası

1. Sahip güncel Maya APK’sını inceler.
2. Onaydan sonra görsel standart: Maya hareketleri.
3. Pano sırası: OR-090, sonra OR-091, OR-092, OR-108.
4. OR-095–OR-098 ve OR-099, OR-094 onayından sonra bağlanır.
5. OR-106 ve OR-107 için S22 gerekir.
6. OR-109 ve OR-110 sahip kararı olmadan kapanmaz.

Yeni OR kimliği ekleme. Bitmiş işi yeniden açma.

## 4. Yarım kalan iş

### Görsel standart

Sahip, standardı önce bir sörfçü, bir tahta ve bir harita üzerinde istedi. Sıra:

1. Maya
2. Maya hareketleri
3. Citrus tahtası
4. Paradise Bay ışık ve gökyüzü
5. Sprey ve düşüş

Post-process bu beş adımdan sonra ve yalnız yüksek kalitede gelir. Diğer sörfçü, tahta ve haritalar standart oturunca yapılır. İlk sörfçüde Codex önceliklidir. En iyi sonuç hedeflenir. Bu adımda kota tükenmesi kabul edildi. Ücretli varlık ve ücretli AI planı yok.

Maya durumu:

- Katalog kimliği 0. Kimlik: turuncu üst, koyu şort, topuz.
- Özgün CC0 model. İlk teslimde 14.414 üçgen, 18 kemik, bir 1024 atlas, bir malzeme.
- Kaynak: `Art/Maya.blend`. Üretim: `Tools/maya_atlas.py`, `Tools/maya_blender.py`.
- `SurferModels.FitRider` yalnız kimlik 0 için `MayaRig`, kimlik 1 için `KaiRig` gösterir.
- Diğer sörfçüler eski prosedürel gövdeyi kullanır. Kai ayrı Meshy gövdesidir.
- Ayak tabanı tahta yerel ekseninde 0,068 m kalmalıdır.
- Sahip 28 Aralık 2026’da kadraj ve eğilme kareleriyle Maya adımını kabul etti: “Evet, Maya bu haliyle kabul; hareketlere geç”.
- Bot puanı, sahip puanı değildir: menü ve mağaza 8/10, sürüş eğilmesi 7/10, Maya adımı 7/10. Oyunun geneli eski ışık, tahta ve sprey yüzünden 9/10 değildir.
- Kalan görünen kusurlar: bazı dönüşlerde “Dip dönüşü +100” bildirimi yüzü örter; bir karede pembe nesne tahtanın önünden geçer; geç sürüş karesi yeniden daha arkadan bakar.
- Hareket işçisi başlatılmadı.

### Yan dal, ana dala alınmamış iş

Dal: `receparslan1505-prog/oceanrush-audio-social`  
Commit: `168da5b`  
Durum: `origin` üzerinde duruyor. `main` bu commit’i içermiyor.  
EditMode: işçi raporu 550/550.  
Rapor: yan daldaki `Docs/Worlds/Report2.md`. Bu dosya `main` üzerinde yoktur.

`168da5b` canlıya bağlanmamış bileşenler ekler:

- `WorldRocks.cs` — aday dünya kayaları
- `SaveExpansion.cs` — v3’ten v4’e kayıt taslağı
- `WorldWave.cs` — dünya 0–4 dalga stili
- `BadgeLedger.cs` — rozet kaydını tur başına bir kez tutar

Birleştirme kuralları:

- `WorldRocks` yalnız aday dünya rotalarında açık olsun. Dünya 0 boş kalsın. `SurfMotion.Course` açılmasın.
- `WorldWave` bağlanırken şampiyona `stage.Style` korunsun.
- `SaveExpansion` OR-094 onayına kadar canlı kayıt yoluna bağlanmasın.
- `BadgeLedger` otomatik testte dosya yazmasın. IO hataları yakalansın. `MarkSeen` sonrası kayıt yolu eklensin.
- Ana dal birleştirmesi tek yazıcıda yapılsın.

### Ana dalda duran, oyuna bağlanmamış modeller

- `Assets/_OceanRush/Runtime/ReplayBuffer.cs` — OR-090, son 4 saniye, en çok 481 poz
- `Assets/_OceanRush/Runtime/TutorialFlow.cs` — OR-092, atlanabilir iki dilli öğretim
- `Assets/_OceanRush/Runtime/WorldRoutes.cs` ve `Resources/WorldRoutes.json` — OR-095–OR-099 aday katalog
- Raporlar: `Docs/Teaching/Report.md`, `Docs/Worlds/Report.md`

Canlı kariyer hâlâ 60 bölüm ve kayıt v3’tür. Katalog: 6 sörfçü, 12 tahta, 3 dünya. Dünyalar: Paradise Bay, Sunset Coast, Coral Kingdom. Storm Break ve Midnight Abyss yalnız aday katalogdadır.

## 5. Mimari kararlar

Ayrıntı `Docs/Design.md` içindedir. Çelişkide 27 Aralık 2026 Android kararları önceliklidir.

- Yatay ekran, iki başparmak. Sol yön ve açı, sağ hızlanma ve numara. Solak düzende bölgeler yer değiştirir.
- Dinamik kamera: dalgada yan, açık suda arkadan çapraz. Ufuk ve dönüş yolu görünür kalır.
- Sörfçü kırılan dalganın açık yüzünde çapraz ilerler. Dalgadan çıkabilir, tutmadığı dalga altından geçebilir, başka dalga yakalayabilir.
- Tam açık dünya bu aşamanın kapsamı dışındadır.
- Simülasyon `SurfMotion` içinde 120 Hz sabit adımdır. `SurfRide` girdi, kamera ve sahneyi yönetir.
- Klasik çizgi, 0.7.0 (`a832ae3`) referansını korur. EditMode adı: `ReplayParadiseBay070`.
- İniş açısı yerel temas yüzeyine göredir. 3° altı kusursuz, 40° dahil kabul, üzeri düşüştür. OR-078 sonrası Balance 9° yardım eder; pencere 49° olur. Kalkan ilk aşımı 40°’ye çeker ve 9° düşmez.
- Hareket puanı başarılı inişe kadar bekler. Düşüş aynı sıçramanın puanını siler.
- Kalkan ve denge korunur.
- Ana menüde sekiz düğme kalır: Kariyer, Sonsuz, 60 sn yarış, Serbest, Keşif, Mağaza, Görevler, Ayarlar. Şampiyona gibi yeni girişler mevcut ikincil sayfaya konur. Dokuzuncu ana düğme eklenmez.
- KOY lobiye döner. Sürüşe giriş korunur.
- Lobi kamerası her karede sabit taban pozdan yeniden kurulur. Salınım birikmez.
- Dil `L(Türkçe, İngilizce)` iledir. `profile.english` dili seçer.
- Su kalitesi 0–2’dir. Mobil ayrıntı 1 ile sınırlıdır. S22 ölçümü olmadan su kalitesi 2’ye çıkarılmaz.
- Kai Meshy atfı ve ReefCredits düzeni korunur. `ReefCredits.txt` satır sonları LF olmalıdır; CRLF kaynak sayfasında yalnız ilk kaydı göstermişti.
- Kayıt: `Application.persistentDataPath/oceanrush.json`, sürüm 3, yanında `.tmp` ve `.bak`. Hayalet ve başarımlar ayrı dosyadadır.
- Hayalet uyumu sahne, tohum ve `Application.version` ister. 0.11.0 hayaletleri 0.12.0’da görünmez.

Korunacak değişmezler: klasik tekrar, 120 Hz, kalkan ve denge, solak düzen, dil ve ayarlar, sekiz ana menü düğmesi, sürüşe giriş, KOY dönüşü, sabit lobi tabanı.

## 6. Test sonuçları

Kabul kanıtı işçi raporu değildir. EditMode XML, adlandırılmış testler, commit ve oyuncunun gördüğü kareler birlikte bakılır. Geçici kopyadaki XML tek başına kabul değildir.

Son kayıtlı EditMode:

- Dosya: `Logs/OceanRush-EditMode.xml` (gitignore; yerelde durur)
- Sonuç: 561/561 geçti, 0 kaldı
- Zaman: 2026-12-28 21:20:59Z – 21:21:26Z
- `ReplayParadiseBay070` ve `MayaRigTests` 16/16 geçti
- XML derleme yolu geçici kopyadır: `C:/Users/aslan/AppData/Local/Temp/OceanRush-Maya-d47708/`
- Karşılaştırılan dosyalar ana proje ile SHA256 olarak eşleşmişti: `MayaRig.cs`, `SurfRide.cs`, `TouchDeck.cs`, `MayaRigTests.cs`, `MayaBody.bytes`
- Bu 561 sonucu ana proje yolundan yeniden koşulmuş kabul sayılmaz. Yeni yönetim, devam etmeden önce ana projede taze EditMode almalıdır.

Önceki ana kabul sayıları:

- OR-083: 234/234
- FIX-01–08 ve OR-089: 242/242
- FIX-09–16 ve QA-2: 286/286
- OR-100, OR-101, OR-112: 436/436
- OR-084–OR-088 ve OR-093: 545/545
- Maya kadraj öncesi: 554/554

Cihaz:

- Emülatör: `emulator-5554`, Android 17, 2400×1080 yatay. FPS, S22 ölçümü değildir.
- Fiziksel Samsung S22 ölçümü yapılmadı.
- OR-074–OR-083 EditMode ile doğrulandı; fiziksel Android cihazda doğrulanmadı.
- w04 paketi 11/11 emülatör regresyonunu geçmişti. Regresyon betiği: `Tools/emulator_regression.py`.

EditMode komutu, editör kapalıyken:

```text
Unity.exe -batchmode -nographics -projectPath <proje> -executeMethod OceanRush.Tests.ProjectChecks.RunFromBatch -logFile <log>
```

Açık editör varken ikinci batchmode reddedilir. Sonuç `Logs/OceanRush-EditMode.xml` dosyasına yazılır. XML yeniden kullanıldığı için zaman ve `_PID` kontrol edilir. PowerShell çıkış kodu güvenilir değildir.

## 7. Derleme ve APK

APK’lar git’e alınmaz. `.gitignore` `Builds/`, `*.apk`, `Logs/` ve anahtarları dışlar.

29 Aralık 2026 03:46’da `Builds/` altında duran APK’lar:

| Dosya | Boyut | Zaman |
|---|---:|---|
| `Builds/OceanRush-Maya-rebuild.apk` | 39.076.736 | 29.12.2026 01:17:26 |
| `Builds/OceanRush-0.11.0.apk` | 38.045.242 | 27.12.2026 21:28:08 |
| `Builds/OceanRush-0.7.0.apk` | 34.776.732 | 27.12.2026 16:53:11 |

Güncel Maya paketi:

- Yol: `C:\Users\aslan\Documents\Codex\2026-12-26\new-chat\OceanRush\Builds\OceanRush-Maya-rebuild.apk`
- SHA256: `65675323DA6AF4FA7AF81DBA4F5BF7724189A77792BFD4140470AEB533F4E5FF`
- Kaynak: `3464aa5`
- Log: `Logs/Maya-Rebuild-Android.log` — `Build Finished, Result: Success` ve `Ocean Rush APK: Succeeded, 0 errors`
- Paket: `com.oceanrush.prototype`, ARM64

Daha önce üretilmiş Maya ve 0.12.0 paketleri (`OceanRush-Maya-frame2.apk`, `OceanRush-w04.apk` ve diğerleri) bu kontrolde `Builds/` içinde yoktu. Silinme nedeni bu devir kaydında doğrulanmadı. Yeni paket üzerine yazılmamalıdır. `BuildFromBatch` hedef dosya varsa hata verir.

Batch derleme:

```text
-executeMethod OceanRush.Tests.AndroidPrototype.BuildFromBatch -oceanrushApk OceanRush-<ad>.apk
```

Ad `OceanRush-[a-zA-Z0-9_.-]+.apk` kuralına uymalıdır. Editör yolu: `C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe`.

## 8. Bilinen artıklar

Oturum 2 kapanışından kalanlar:

- İlk geçişte en uzun kare 166–183 ms; nedeni bulunmadı.
- Yakın geçiş ve denge kurtarma emülatörde görülmedi; EditMode kanıtı var.
- 0.11.0 hayaletleri 0.12.0’da görünmüyor.
- Kai kartındaki renk noktası `Catalog.Shirts` değerini gösterir; model koyu gömlek giyer.
- Kariyer haritası yalnız vurgulu bölümü gösterir.
- Sonuç kamerası kaya ve adaları hesaba katmaz; yakındaki ödül kadraja girebilir.
- OR-109: Kai kaplaması, INTERNET izni ve sahip kararları açık.
- APK manifestinde `INTERNET` ve `VIBRATE` görüldü. `submitAnalytics: 0` internet iznini kaldırmadı.
- OR-110: imza ve yükleme onayı açık. AAB yok.
- Görsel kalite emülatör değerlendirmesinde yaklaşık 5,6/10 idi. 9/10 için S22 60 FPS ve Kai kaplama hakkı gerekir.

## 9. Depo düzeni

- Oyun kodu: `Assets/_OceanRush/Runtime`
- Editör testleri ve derleme: `Assets/_OceanRush/Tests/Editor`
- Sahne: `Assets/Scenes/SampleScene.unity`
- Araçlar: `Tools/` — varlık üretimi, `emulator_regression.py`, `lifecycle_check.py`, `perf_session.py`
- Belgeler: `Docs/`
- Görev dizini: `TASKS.md`
- LFS: `.blend`, `.fbx`, `.psd`, `.wav`
- Satır sonu: `.md`, `.meta`, `.unity`, `.prefab`, `.cs` için LF
- Yan çalışma alanı: `C:/Users/aslan/orca/workspaces/OceanRush/oceanrush-audio-social`

Ana dal ortak dosyaları yan işte gelişigüzel değiştirilmez: `SurfRide.cs`, `CareerMenu.cs`, `BaySession.cs`, `CollectionView.cs`, `TouchDeck.cs`, `RideHud.cs`. Yan iş `TASKS.md`, `README.md`, `Docs/AndroidRoadmap.md` ve `Docs/Design.md` yazmaz.

## 10. Bot yerelinden aktarılan teknik hafıza

Aşağıdakiler OceanRush Bot evinde duruyordu ve silinince kaybolabilir. Oyun kaynağı değildir.

### Çalışma ve kabul

- İşçi raporu kabul değildir. XML, commit, kaynak ve emülatör karesi birlikte incelenir.
- Yakın plan render, menü ve mağaza karesinin yerini tutmaz.
- Maya işi işçi raporuyla kabul edilmez.
- Kutu, kabul ölçütü doğrulanmadan kapanmaz.
- Sahip onayı veya S22 gereken işte kutu açık kalır.
- Yeni görev yalnız sahibin açık onayıyla açılır.
- Yayın, dış servise yükleme, ücretli varlık ve iOS ayrı karardır.
- `reset --hard`, `stash` ve `checkout` ile değişiklik silinmez.
- Emülatör kilidi: `%TEMP%\oceanrush-emulator.lock`. 25 dakikadan yeniyse beklenir. Oyun verisi silinmez.
- Emülatör girdisi `adb shell input tap` ve `input swipe` iledir.
- Cihaz tur raporu: `/sdcard/Android/data/com.oceanrush.prototype/files/bay-last-run.txt`

### Kota kuralı

- Codex 5 saatlik veya haftalık kalan kota yüzde 15 ve altındaysa yeni iş başlamaz.
- Kalan yüzde 25’in altındaysa ve 15’in üstündeyse yeni iş Grok’a verilir.
- Kota `orca account list --json` ile canlı okunur. Eski sohbet yüzdesi kullanılmaz.
- 28 Aralık 2026 14:18’de oturum 2, Codex 5 saatlik kotası yüzde 10 kaldığı için durdu. Bu tarihli bir kayıttır; canlı kota değildir.

### RAT ve bağlama

- Toolkit: Recep AI Toolkit 0.1.0. Bot kaydı pin `4fe8bc3` der; bazı profil dosyaları `4ed242aa` pinler. Yeni yönetim canlı kurulumu yeniden doğrulamalıdır.
- Unity bağlama şeması: `rat-workspace-binding/v1`. Orca repo kimliği: `6d515910-e2db-4b78-a7c2-d48864b73644`.
- Repo içi taşınır indeks: `.rat/memory/topics/rat-technical-memory-index.md`
- Bot overlay mimari özeti: bot home `.rat/oceanrush_overlay/memory/topics/oceanrush-architecture.md`
- Canlı kota, onay ve sırlar yalnız yerel durumda tutulur; repoya yazılmaz.
- Kurulu toolkit Markdown görev panosunu içe aktarmaz. OR kimliği ve `Docs/AndroidRoadmap.md` kaynak olarak izlenir.

### Görsel araştırma

Sahibin istediği görsel araştırma Grok kotası yüzünden yarım kalmıştı. Sonraki salt okunur araştırma maddesi kapandı. Ayrıntılı rapor oyun deposunun dışında duruyordu:

`C:\Users\aslan\.grok\agent-host\projects\C-Users-aslan-Documents-Codex-2026-12-26-new-chat-OceanRush\visual-quality-report-tr.md`

Bu yol makineye özeldir. Yeni yönetim gerekirse raporu ayrıca kopyalamalıdır.

### Oturum 2 birleştirme notları

- OR-091 `AchievementService` ve `AchievementStore` kullanmalı; `BankRun` içinde `NextRunId` ile `Record`.
- Kariyer kaydı sıfırlanırsa `achievements.json` da sıfırlanmalı.
- Ses katmanları birleştirmeden sonra emülatörde denenmeli.
- OR-108 için `Tools/lifecycle_check.py` emülatörde çalıştırılmalı.
- Dünya temaları `RideWorld` kullanmalı.
- OR-090 kaydı `SurfRide.Advance` içinde, `Deck.SetPositionAndRotation` sonrası ve `BayStep` öncesi alınır. `ResetBay` tamponu temizler. Tekrar sırasında `BankRun` ve ödül yeniden tetiklenmez.
- `TutorialFlow` klasik ilk kariyer bölümüne bağlanmaz; orada dalga yakalama ve nitro kapalıdır. Açık sağ veya sol kırılma ve `Course=true` gerekir.
- `WaveStyle` üç değerlidir. `PlayCourse` içindeki `(WaveStyle)profile.world` dönüşümü dünya 3 ve 4 için geçersizdir.
- v4 kayıt 100 madalya ve 5 erişim taşır. Geçiş ilk 60 madalyayı, ilk üç erişimi ve `ownedWorlds` alt üç bitini korur. v3 yedeği tutulur.

## 11. Yeni yönetimin ilk kontrol listesi

1. Bu dosyayı, `TASKS.md` ve `Docs/AndroidRoadmap.md` dosyalarını oku.
2. `git status` ile `main`in `origin/main` ile aynı olduğunu doğrula. Oyun kaynağı `3464aa5` üzerindedir; bu dosya ondan sonraki devir commit’indedir.
3. Ana projede taze EditMode çalıştır. Geçici kopya XML’ini tek kanıt sayma.
4. `Builds/OceanRush-Maya-rebuild.apk` dosyasının durduğunu kontrol et.
5. Sahibin Maya APK bakışını bekle. Hareket adımını erken başlatma.
6. `168da5b` yan dalını incele; OR-094 ve birleştirme kuralları olmadan canlıya alma.
7. S22, AAB, imza, INTERNET izni ve Kai kaplama kararlarını sahip olmadan kapatma.
8. Yeni görev listesi açma. Bitmiş OR işini tekrarlama.

## 12. Bu kaydın sınırı

- Kaynak kod, görev kutuları ve mevcut belgeler bu devirde değiştirilmedi.
- APK, log, Library ve geçici kopyalar git’e eklenmedi.
- Tarihli kota ve eski APK listeleri canlı ölçüm değildir.
- Bot evi silinince Orca sohbetleri, madde yorumları ve bot yerel hafızası kaybolabilir. Kalıcı kaynak bu repo ve bu dosyadır.
