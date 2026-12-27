# Paradise Bay · 27 Aralık 2026

Android 0.2.0 (2) ARM64 paketi sıfır hatayla derlendi. APK v2 imzası ve titreşim izni doğrulandı. 53 EditMode testi geçti. Play Mode içinde sanal dokunuşlarla müzik ve titreşim bağımsız değiştirildi, sonsuz moda girildi, koya dönüldü ve ilk bölüm açıldı. APK oyun içinde sentezlenen müzik döngüsünü kullanıyor.

## Unity'de otomatik sürüş

Unity 6000.7.1f1, Android hedefi. Editör pilotu aynı oyun fiziğini kullanır. İniş yüzeyini tahmin ederek tahtanın eğimini düzeltir. Oyuncunun profilini değiştirmez. Aşağıdaki değerler bölümün bitiş anına aittir. Süre havadayken dolarsa sonuç inişte verilir.

| Bölüm | Ana hedef | Süre (sn) | Sıçrama | Puan |
|---|---|---:|---:|---:|
| Dümen | Yanal hareket | 22,5 | 7 | 1.943 |
| Tepeden uç | Kalkış | 25,1 | 6 | 1.601 |
| İlk takla | Taklayı indir | 32,1 | 8 | 3.895 |
| Yumuşak iniş | 20° altı iniş | 35,0 | 9 | 2.453 |
| Koy ustası | İki iniş bağla | 44,1 | 11 | 6.055 |

Beş ana hedef de geçti. İlk turda üçüncü bölümün takla sayacı, inişte silinen bekleyen hareketi okuyordu. İnişle kesinleşen hareket ayrı tutularak düzeltildi.

## Sonsuz mod

Tohum 0 ile 180 saniyelik tek sürüşte 2.206,7 m, 59 yıldız ve 43 başarılı iniş kaydedildi. Editör 3.600 görüntüyü 960×540 boyutunda H.264 olarak kodladı. Film sessizdir ve ekran üstü arayüzü içermez. 20 kare/sn dışa aktarım hızıdır. Tekrar üretmek için Unity'de proje kökünün Library dizininde boş bir `OceanRush.movie` dosyası oluşturup Ocean Rush → Preview ride and verify feet komutunu çalıştır. Çıktı `Builds/ParadiseBay.mp4` konumundadır.

![İki yunus ve yıldız rotaları](Dolphins.png)

## Fiziksel cihaz ölçümü bekleniyor

ADB bu oturumda cihaz listelemedi. Gerçek FPS, kare süresi ve titreşim için telefon verisi alınmadı. Önceki APK'ya ait gözlem bu sürümün ölçümüne dahil edilmedi.

0.2.0 sürümünde telefonda sürüş sırasında kareler sayılır. KOY düğmesiyle geri dönüldüğünde son örneğin süresi, ortalama FPS ve kare başına ortalama süre panelin üstünde görünür. Ölçüm 180 saniyede, düşüşte, odak kaybında veya tur sonunda kapanır. Bir saniyeden uzun son örnek `Application.persistentDataPath/bay-last-run.txt` içinde saklanır. Dosya cihaz modeli, sistem, çözünürlük, GPU, toplam kare, 33,34 ms üzerindeki kare sayısı ve en uzun kareyi içerir. Sonraki örnek öncekinin üzerine yazılır.
