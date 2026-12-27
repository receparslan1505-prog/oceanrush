# Ocean Rush 0.3.0 · 27 Aralık 2026

[Görevler](../Career.md) · [Cihaz kontrolleri](../Release.md) · [Önceki sürüm](../ParadiseBay/Report.md)

## Test sürümünde neler var?

Her dünyada 20 bölüm var. Ana hedef bir sonraki bölümü açar. Ek hedefler bölüm yıldızlarını artırır. İlk beş eğitim bölümünü koruyup kalan 55 bölümü rota, tohum, süre ve hedefleri değişen şablonlarla oluşturdum.

| Dünya | Altın | Sürüş |
|---|---:|---|
| Paradise Bay | 0 | Yön, kalkış ve iniş eğitimiyle başlayan parkurlar |
| [Sunset Coast](Sunset.png) | 300 | Dik dalgalar, solda riskli hat |
| [Coral Kingdom](Coral.png) | 600 | Çift dalga, daha sık yön değiştiren rota |

[Kariyer](CareerHome.png) · [Koleksiyon](SunsetShop.png) · [Kontroller](Controls.png). Görseller Unity test profiline ait. Bakiye ve açık bölümler otomatik sürüşten geliyor.

Kariyer ve sonsuz moda ek olarak 60 saniyelik puan yarışı ve ödülsüz serbest antrenman test sürümünde açık. İlk yayın için süreli modu ve antrenmanı tutma önerisi oyuncu geri bildirimine açık. Dört mevcut hareket korunuyor. Altı sörfçü ve 12 tahta ortak modellerin görsel varyantları. Seçim sürüş fiziğini değiştirmiyor.

## Ekonomi ve kayıt

İlk tahta ve sörfçü ücretsiz. Diğer tahtalar 75–325, sörfçüler 150–350 altın. Gerçek para kullanılmıyor. Başlangıç fiyatları deneme amaçlı.

- Toplanan yıldız başına 2, yeni bölüm yıldızı başına 15, ana hedefe 20 ve her 200 puana 1 altın verilir. Puandan gelen altın 30 ile sınırlı.
- XP her 30 puana 1, her numaraya 10, toplanan yıldıza 3, yeni bölüm yıldızına 25 artar.
- Günlük 5 yıldız 40 altın, haftalık 20 numara 150 altın, kalıcı 10 kombo 100 altın kazandırır. Gün UTC gece yarısında, hafta pazartesi başlar.
- Profil v3 eski kayıtları taşır. Tamamlanan sürüşün kimliği tekrar ödemeyi önler. Süreç kapanınca son kaydedilen ilerleme korunmalı. Devam eden atlayış kaydedilmez.

## Ölçülen sonuçlar

Unity 6000.7.1f1 üzerinde 118/118 EditMode testi geçti. İki kalite ayarında merkezdeki 1.521 su noktasının eşleştiği, üçgen indekslerinin geçerli olduğu ve düşük kalitede ufkun daralmadığı sınandı. Otomatik sürücü her bölümün ana hedefini fizik simülasyonunda geçti. İlk 20 bölüm ayrıca Play Mode içinde hızlandırılmış sırayla ilk ölçümde 21,29 saniyede tamamlandı. Bu süre oyuncunun bitirme süresi değildir. Bölüm verisinin oluşturulmasından ilk 20 bölümlük sahne kontrolünün bitişine yaklaşık 4 dakika 17 saniye geçti. Bu aralık kod ve test çalışmasını da içeriyor. Elle tasarım ve zorluk ayarı için ayrı bir süre ölçülmedi.

Sanal dokunmalarla iki dünya satın alındı ve seçildi. Dil, kontrol ayarları, sonuç ekranı, sonsuz sürüş ve kariyere dönüş sınandı. Süreli mod bitti, antrenman 60 saniyeyi geçti. Otomatik başarı, gerçek oyuncunun bölüm zorluğunu veya iki başparmak rahatlığını doğrulamıyor.

## Açık Android kontrolleri

ADB bağlı telefon göstermedi. Aşağıdaki ölçümler henüz alınmadı.

1. QA-001 için 3 dakika kesintisiz sürüş yapıp koya dön. Yerel rapor cihaz, işletim sistemi, ekran, GPU, FPS, ortalama ve en uzun kare, 33,34 ms üzerindeki kareler, Unity bellek tepe değeri, varsa batarya sıcaklığı ve Unity başlangıcından menüye süreyi içerir. Batarya değeri işlemci sıcaklığını ölçmez.
2. QA-002 için aynı S22 üzerinde benzer koşullarda 60 ve 30 FPS hedeflerinin her birini 30 dakika kesintisiz dene. Düşük ayarda su yüzeyi 129×129 yerine 81×81 nokta kullanır. Düşüş ve odak kaybı ölçümü sonlandırır. Hedefle ortalama arasındaki farkı ve takılmaları kaydet.
3. QA-003 için 0.2.0 üzerinde bölüm bitir. Uygulamayı silmeden 0.3.0 yükle. Çevrimdışı açılışta rekor ve yıldızları kontrol et. Satın al, ekranı kilitle, geri dön ve iki parmağı dene. Arka planda süreci sonlandırıp tekrar aç. Altın, seçim ve ödül durumunu karşılaştır.

Raporlar uygulamanın Android/data/com.oceanrush.prototype/files dizininde bay-last-run.txt, bay-60-3min.txt, bay-60-30min.txt veya 30 FPS karşılıklarına yazılır. Aynı adlı rapor yenilenir.
