# Ocean Rush 0.6.0 · 27 Aralık 2026

[Görev listesi](../Bugfix.md) · [Önceki sürüm](../Surf/Report.md) · [Cihaz kontrolleri](../Release.md)

## Sürüş

| Hareket | Uygulama | Sonuç |
|---|---|---|
| Ritmik hızlanma | Dalganın inişinde en az 0,16 sn çömel. Yükselişte sol parmağı yukarı çek. | 0,84 sn fırsat, 3,35 m/s ek itiş, 1,05 sn bekleme. Hız sınırı korunur. |
| Dip dönüşü | Dalga dibinde yana doğru yay çizip yükselişe gir. | 100 puan ve kısa püskürme |
| Tepe dönüşü | Tepeye yaklaşırken suyla teması koru ve 0,26 sn içinde yön değiştir. | 175 puan ve daha güçlü püskürme |
| Tahta tutuşu | Havada sağ alt veya sağ üst bölgede tut. Solak modunda hareket tarafı sola geçer. | 0,36 sn sonunda ön kenar 180, arka kenar 220 temel puan. Bırakınca tam yön kontrolü geri gelir. |
| Tüp | Keşif modunda tüpü seç. Merkezden 1,05 m içinde su üstünde kal. | Temiz çıkış başına 250–600 puan. İdeal çizgide geçen sürenin oranı bonusu belirler. Duvar çarpması ve aynı tüpün ikinci çıkışı puan vermez. OR-079 EditMode 208/208. |
| Ters 360 | Havada beceri başparmağını sola kaydır. Solak modunda beceri tarafı sola geçer. | 280 temel puan. Aynı sıçramada ikinci kez ödenmez. |
| 540 | Aynı sıçramada 360 veya ters 360 sonrası ikinci yatay kaydırma. | 340 temel puan. 360 veya ters 360 yazılmadan 540 eklenmez. |
| Zincir | Seri 0 / 3 / 6 ile kapasite 1 / 2 / 3. Tutuş, takla ve dönüş yokken başlar. | Kapasite dolunca yeni numara yazılmaz. Aynı sıçramada aynı numaraya ikinci puan verilmez. OR-077 EditMode 182/182. |
| Denge penceresi | Denge gücü etkinken 40° üzeri ile 49° dahil iniş. | Hata 9° azalır ve düşüş olmaz. 49,01° üzeri Denge ile de düşer. Kalkan ayrı kuraldır. OR-078 EditMode 200/200. |
| Snap / floater / reentry / carve | Yön başparmağı ve burun açısı. Snap tepede çökerek sert yana kırılır. | 140 / 160 / 190 / 120 temel puan. Ayrıntı [liman raporunda](../Harbour/Report.md). |

Kamera havadayken inişi tahmin eder ve tüpe girerken yaklaşır. Sabit kamera seçeneği görüş açısını 49° tutar ve iniş sarsıntısını kaldırır. Kişisel rekor kırılınca kamera sürüşü izlemeye devam eder; yön, hız ve numara açık kalır. OR-081 EditMode 220/220. Yunuslar 3 / 10 / 15 komboda açılır ve iniş hattının dışında kalır. Balina 180–242 m mesafede görünür. OR-082 EditMode 227/227. Ana menüde su, sörfçü ve kamera hareket eder; lobby alt sayfalarında da kamera her karede taban pozdan kurulur ve salınım birikmez. Menü düğmeleri durur. OR-083 EditMode 234/234. Müzik, efekt ve titreşim ayrı ayarlanır. Android titreşim süreleri iniş açısına göre 18, 35, 60 ve 95 ms.

## Unity doğrulaması

139 EditMode testi geçti. Aynı rota ve süreyle karşılaştırmada 5,81 saniye sonunda hızlanma yapan sürücü 15,73 m/s, nötr sürücü 11,07 m/s hıza ulaştı. Bu tek örnek tüm dalgalardaki ortalama kazancı göstermez.

Play Mode kontrolünde ilk 20 bölüm, 20 yeniden başlatma, mağaza, dil, güçler, gece parkuru, sabit görüş açısı ve tüp çıkışı geçti. Tüp çıkışında 446 puan eklendi. Görseller Unity kamera çıktısıdır.

[Önceki tüp](../Explore/NightBarrel.png) · [Yeni tüp](NightBarrel.png) · [Çıkış](ExitLine.png) · [Ayarlar](Controls.png)

## BUGFIX-020 · QA-001 ve QA-002

Uzak kıyı modeli 72 dilim ve 21 halkadan 20 dilim ve 9 halkaya iner. Uzak modelde tekil kaya ve çalılar çizilmez. Düşük kalitede ayrıntılı kıyı 70 m, normalde 118 m mesafede devreye girer. Geri geçişte 5 m pay var. Düşük kalitede kıyı sıçramaları ada başına 12 yerine 6 adetle sınırlı ve tahta püskürmesinin üretim katsayısı 0,48.

ADB cihaz listesi boştu. S22 sonuçları bekleniyor. 0.4.0 referans APK'sı saklandı. Kurulu yeni sürümü kaldırmadan ve kayıtları silmeden ayrı bir test ortamında önce 0.4.0, sonra 0.6.0 denenecek.

1. Aynı S22, aynı ekran parlaklığı, benzer başlangıç sıcaklığı ve şarj koşulları kullan. Keşif modunda Paradise Bay, aynı hava, tüp ve güçler kapalı, sabit rota 137 ile 60 sn sür. İki sürümde aynı kontrol dizisini üçer kez uygula. Her koşunun raporunu sonraki sürüşten önce ayır.
2. 0.6.0 üzerinde Sonsuz modda 30 FPS ve 60 FPS için ayrı 30 dakikalık sürüş yap. Arka plana geçiş veya düşme ölçümü bitirir. Kısa koşuları birleştirme. Uygulamanın yeniden başlatılmasından sonra ses, kamera ve titreşim tercihlerini kontrol et.
3. Android/data/com.oceanrush.prototype/files içinde bay-last-run.txt, bay-30-30min.txt ve bay-60-30min.txt dosyalarını al. Unity belleği uygulamanın toplam RAM tüketimini kapsamaz. Pil sıcaklığı işlemci sıcaklığından farklıdır. p95 değeri 1 ms yukarı yuvarlanır ve 500 ms ile sınırlıdır. Bütçe aşımı sayacının toleransı 1 ms.

| Sürüm ve koşu | FPS / ortalama ms | p95 ms | Unity tepe MiB | Pil sıcaklığı | Durum |
|---|---|---|---|---|---|
| 0.4.0 sabit rota | — | Kaydedilmiyor | — | — | Bekliyor |
| 0.6.0 sabit rota | — | — | — | — | Bekliyor |
| 0.6.0 düşük kalite 30 dk | — | — | — | — | Bekliyor |
| 0.6.0 normal kalite 30 dk | — | — | — | — | Bekliyor |
