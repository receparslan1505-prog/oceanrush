# Ocean Rush

[Sıradaki adım OR-090 · Son hareket tekrarı](Docs/AndroidRoadmap.md) · [İndirilecek modeller ve dokular](Docs/AndroidAssets.md) · Android öncelikli, iOS beklemede.

Yatay ekranda iki başparmakla oynanan 2.5D sörf oyunu. İsim geçici. Windows'ta Android öncelikli, aynı depodan Mac'te iOS hedefleniyor.

**28 Aralık 2026** · [Düzeltmeler 0.12.0](Docs/Fixes/Report.md) · [Ses](Docs/Audio/Report.md) · [Sosyal](Docs/Social/Report.md) · [Liman, keşif ve seri iniş 0.11.1](Docs/Harbour/Report.md) · [Deniz yaşamı 0.10.0](Docs/Living/Report.md) · [Koy ve nitro 0.9.0](Docs/Course/Report.md) · [Çapraz sürüş 0.8.0](Docs/Traverse/Report.md) · [Kai ve kıyılar 0.7.0](Docs/Coastal/Report.md) · [Kai Blender düzenlemesi 0.6.2](Docs/KaiFit/Report.md). Sürüş becerileri 0.6.0. [Oynanış ve test raporu](Docs/Technique/Report.md)

**w03 · 28 Aralık 2026** · [Görevler, günlük seri ve şampiyona](Docs/Challenges/Report.md) · [Emülatör regresyonu ve yayın hazırlığı](Docs/Release/Report2.md). Görevler'den günlük ve haftalık ödülleri topla veya dört etaplı Şampiyona'ya gir. KOY ile yarım bıraktığın etabı yeniden deneyebilirsin. Düşüşte o ana kadar kazandığın skor sayılır. İmza ve mağaza kararları açık.

**w04 · 28 Aralık 2026** · [Sörfçü kartı, tahta inceleme, kariyer haritası ve kontroller](Docs/Menus/Report2.md) · [Uzak ödüller ve bölüm denetimi](Docs/Quality/Report.md). Mağazada sörfçü ve tahta açıklamaları görünür; kariyer ekranı sıradaki bölümün rotasını gösterir.

## Sürüşü dene

Assets/Scenes/SampleScene.unity dosyasını açıp Play tuşuna bas. Okyanus ve sörfçü çalışma anında oluşturulur. Tahta otomatik ilerler. Hız, eğim ve enerjiye göre değişir. Gösterge hız, enerji ve kalkış durumunu gösterir.

| İşlem | Klavye | Dokunma veya fare |
|---|---|---|
| Yanal yön | A/D veya oklar | Sol yarıda yatay sürükle |
| Burun yukarı veya aşağı | W/S veya oklar | Sol yarıda dikey sürükle |
| Hızlan | Boşluk tuşunu basılı tut | Sağ yarıda basılı tut |
| Havada takla | Q / E | Sağ başparmağı yukarı / aşağı kaydır |
| Havada 360 | F | Beceri tarafında sağa kaydır |
| Havada ters 360 | B | Beceri tarafında sola kaydır |
| Havada 540 | F veya B | Aynı sıçramada 360 sonrası ikinci yatay kaydırma |
| Ön / arka kenar tutuşu | G / H | Havada beceri tarafının alt / üst yarısında 0,36 sn basılı tut, inişten önce bırak |
| Ritmik hızlanma | S → W | İnişte çömel, yükselişe geçerken yukarı çek |
| Dip / tepe dönüşü | A veya D | Dipte yana doğru yay çiz, tepede yönü hızla tersine çevir |
| Snap / floater / reentry / carve | A/D ve W/S | Tepede çökerek kır, tepede nötr kal, inişte yana dön, yüzde yay çiz |
| Düşüşü geç ve yeniden başla | R | Düşüşten sonra yeniden dokun |
| Parkuru değiştir ve başa dön | Tab | Editörde Surf Ride → Wave Style |
| Su ayrıntısını değiştir | V | Editörde Surf Ride → Water Quality |
| Kamera değiştir | C | Editörde Surf Ride → Side View |
| Kalkış değiştir | J | Editörde Surf Ride → Launch Mode |

Doğal modda en az 7 m/s hızla tepeye ulaş. Aşağı kuvvetli basmak sıçramayı engeller. Manuel modda hızlandırmayı tepe yakınında bırak. Havalanınca sağ başparmağını kaydır. Takla 0,6 saniye sürer. Sol parmağınla tahtayı suyun eğimine yaklaştır. 40° dahil iniş kabul edilir. Daha büyük farkta o atlayışın puanı silinir. Parkur ve su kalitesi şu aşamada geliştirici ayarıdır.

Android hedefinde Ocean Rush → Build Android prototype ile ARM64 APK üret. Yerel çıktı `Builds/OceanRush-0.12.0.apk`. Cihazda kontrol için yatay ekranda iki parmağı aynı anda kullan, takladan sonra sert iniş yap, batış sırasında yeniden dokun ve uygulamayı arka plana alıp geri dön. Kontrollerin takılmadığını ve önceki puanın taşınmadığını kaydet.

Kariyerde 01 ile eğitime başla veya sonsuz, 60 saniye ve serbest sürüş modlarından birini seç. Solak modunda dokunma bölgeleri yer değiştirir. İlk hedef bir sonraki bölümü açar. Üç temiz inişle iki, altı temiz inişle üç farklı numarayı aynı sıçramada bağlayabilirsin. Altın yıldız 30, mercan yıldız 90 puandır. KOY ile geri dön. Kişisel rekor, en iyi bölüm sonuçları ve ses tercihleri cihazda saklanır.

Keşif ekranından hava, tüp ve güç seç. Canlılar bölümünde hayaleti açıp kapatabilirsin. [Kariyer rehberi](Docs/Career/Report.md)

![Gece tüp sürüşü](Docs/Explore/NightBarrel.png)

Ocean Rush → Preview ride and verify feet ile kayıtlı sahnede varsayılan doğal kalkışı ve iki kamera açısını kontrol et. Kamera kareleri Logs içine kaydedilir. Bu karelerde ekran üstü arayüz yer almaz. [Karşılaştırma](Docs/Design.md)

## Kaldığımız yer

Sıradaki iş [OR-090 · Son hareket tekrarını dene](Docs/AndroidRoadmap.md). [FIX-01–16, QA-2 ve OR-089 doğrulaması](Docs/Fixes/Report.md) için yerel paket `Builds/OceanRush-fix16.apk` (0.12.0, sürüm kodu 14). OR-102–OR-105 ve OR-111 birleştirildi; [OR-104 sahip kararları](Docs/Social/Report.md) açık. S22 ölçümü [BUGFIX-020](Docs/Bugfix.md) için açık duruyor. Hareketli ana menü [liman raporunda](Docs/Harbour/Report.md).

1. DEV-001–019, DEMO-001–010, GAME-001–010 ve EX-001–005 tamamlandı. DEV-020, DEMO-011 ve QA-001–003 için fiziksel Android cihaz testleri açık. [Kurulum raporu](Docs/Setup.md)
2. [Görev panosundan](TASKS.md) ilgili listeye git. Bir defada doğrulanabilir bir görev al.
3. [Tasarım kararlarını](Docs/Design.md) kontrol et. Açık seçimleri kesinleşmiş sayma.
4. Çalışma sonunda ilgili kutuyu, test kanıtını ve bu bölümdeki sonraki adımı güncelle.

Unity Hub'da mevcut proje olarak **OceanRush** kökünü seç. Yeni şablonu bu klasörün üzerine oluşturma. İlk açılışta paketlerin çözülmesini bekle. Ocean Rush → Run project checks ile testleri tekrarla. Sonuçlar Logs/OceanRush-EditMode.xml dosyasına yazılır. Arayüz öğelerini HUD/Safe Area altına ekle.

Mac'e taşırken Assets, Packages, ProjectSettings, Docs ve kök belgeleri birlikte taşı. Library, Temp ve yerel SDK yollarını taşıma. LFS dosyaları eklendiğinde iki makinede de Git LFS kullan.
