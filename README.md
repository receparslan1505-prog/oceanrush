# Ocean Rush

Yatay ekranda iki başparmakla oynanan 2.5D sörf oyunu. İsim geçici. Windows'ta Android öncelikli, aynı depodan Mac'te iOS hedefleniyor.

**26 Aralık 2026** · Android ARM64 prototipi derlendi. Unity EditMode testleri 44/44 geçti. Fiziksel Android testi bekliyor.

## Sürüşü dene

Assets/Scenes/SampleScene.unity dosyasını açıp Play tuşuna bas. Okyanus ve sörfçü çalışma anında oluşturulur. Tahta otomatik ilerler. Hız, eğim ve enerjiye göre değişir. Gösterge hız, enerji ve kalkış durumunu gösterir.

| İşlem | Klavye | Dokunma veya fare |
|---|---|---|
| Yanal yön | A/D veya oklar | Sol yarıda yatay sürükle |
| Burun yukarı veya aşağı | W/S veya oklar | Sol yarıda dikey sürükle |
| Hızlan | Boşluk tuşunu basılı tut | Sağ yarıda basılı tut |
| Havada takla | Q / E | Sağ başparmağı yukarı / aşağı kaydır |
| Düşüşü geç ve yeniden başla | R | Düşüşten sonra yeniden dokun |
| Parkuru değiştir ve başa dön | Tab | Editörde Surf Ride → Wave Style |
| Su ayrıntısını değiştir | V | Editörde Surf Ride → Water Quality |
| Kamera değiştir | C | Editörde Surf Ride → Side View |
| Kalkış değiştir | J | Editörde Surf Ride → Launch Mode |

Doğal modda en az 7 m/s hızla tepeye ulaş. Aşağı kuvvetli basmak sıçramayı engeller. Manuel modda hızlandırmayı tepe yakınında bırak. Havalanınca sağ başparmağını kaydır. Takla 0,6 saniye sürer. Sol parmağınla tahtayı suyun eğimine yaklaştır. 40° dahil iniş kabul edilir. Daha büyük farkta o atlayışın puanı silinir. Parkur ve su kalitesi şu aşamada geliştirici ayarıdır.

Android hedefinde Ocean Rush → Build Android prototype ile ARM64 APK üret. Yerel çıktı `Builds/OceanRush.apk`. Cihazda kontrol için yatay ekranda iki parmağı aynı anda kullan, takladan sonra sert iniş yap, batış sırasında yeniden dokun ve uygulamayı arka plana alıp geri dön. Kontrollerin takılmadığını ve önceki puanın taşınmadığını kaydet.

![Havada takla](Docs/DEV020/flip.png)

Ocean Rush → Preview ride and verify feet ile kayıtlı sahnede varsayılan doğal kalkışı ve iki kamera açısını kontrol et. Kamera kareleri Logs içine kaydedilir. Bu karelerde ekran üstü arayüz yer almaz. [Karşılaştırma](Docs/Design.md)

## Kaldığımız yer

1. DEV-001–019 ve DEMO-001–004 tamamlandı. **DEV-020** için fiziksel Android doğrulaması açık. Sıradaki oyun geliştirmesi **DEMO-005** numara puanlaması. [Kurulum raporu](Docs/Setup.md)
2. [Görev panosundan](TASKS.md) ilgili listeye git. Bir defada doğrulanabilir bir görev al.
3. [Tasarım kararlarını](Docs/Design.md) kontrol et. Açık seçimleri kesinleşmiş sayma.
4. Çalışma sonunda ilgili kutuyu, test kanıtını ve bu bölümdeki sonraki adımı güncelle.

Unity Hub'da mevcut proje olarak **OceanRush** kökünü seç. Yeni şablonu bu klasörün üzerine oluşturma. İlk açılışta paketlerin çözülmesini bekle. Ocean Rush → Run project checks ile testleri tekrarla. Sonuçlar Logs/OceanRush-EditMode.xml dosyasına yazılır. Arayüz öğelerini HUD/Safe Area altına ekle.

Mac'e taşırken Assets, Packages, ProjectSettings, Docs ve kök belgeleri birlikte taşı. Library, Temp ve yerel SDK yollarını taşıma. LFS dosyaları eklendiğinde iki makinede de Git LFS kullan.
