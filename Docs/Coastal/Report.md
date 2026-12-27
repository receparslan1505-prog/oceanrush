# Ocean Rush 0.7.0 · Kai ve kıyılar

[Oynanış](KaiRide.png) · [Ön görünüm](KaiClose.png) · [Arka görünüm](KaiBack.png) · [Koy](Bay.png) · [Birinci uçurum](Island1.png) · [İkinci uçurum](Island3.png)

## Android için hazırlık

Kai'nin kaplamasını TRELLIS.2 çıktısının renk haritasından aldık. Kaynak geometrideki 17.677 köşe, 35.354 üçgen ve 13 kemik korunuyor. UV sınırlarındaki kopyalarla Unity'de 92.613 köşe kullanılıyor. Orijinal normaller ve kemik ağırlıkları kopyalara dağıtılıyor. Atlasın küçük adaları arasında renk karışmasını azaltmak için Kai ilk mip seviyesini örnekliyor. Parlaklık yaklaşık, metal ve pürüzlülük kanalları kullanılmıyor. Düzenlenebilir Kai.blend önceki düz renkli kaynak olarak kaldı.

Dalgaların yüksekliği ve iniş hesapları aynı. İki farklı ölçekte kayan eğim dokusu, Foam 001 opaklık maskesi, eğime bağlı köpük, tahta izi ve sığ sularda kum örneklemesi eklendi. Gündüz panoraması 1024 × 512 boyutuna küçültüldü. Orta ve yüksek ayarlarda yansımaya da katılıyor. Bunlar canlı sahne yansıması değil. Uzak adalarda ayrıntılı uçurumlar kapanıyor. Yakında her kaya şeridi adayı üç yay halinde sarıyor. İki şerit sırasıyla 5.599 ve 5.600 üçgen.

## Kaynaklar ve yeniden üretim

- [Poly Haven](https://polyhaven.com/license) · Ingwe Beach Sunny, Coast Sand 01, Coast Land Rocks 01, Seaside Rock, Coastal Cliff 01 ve 02. CC0.
- [ambientCG Foam 001](https://ambientcg.com/view?id=Foam001) · CC0.
- [Meshy](https://www.meshy.ai/) · Man T Pose Model, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Geometri ve iskelet değişiklikleri [Kai raporunda](../KaiFit/Report.md). Kullanıcının getirdiği TRELLIS.2 kaplamasının ve kaynak görselin ticari kullanımını mağaza yayını öncesinde ayrıca doğrula.

Hazır Unity kaynakları depoda. Yeniden dönüştürme gerekirse orijinal ZIP, HDR ve trellis2-textured-1798378910255.glb dosyaları Windows Downloads dizinindeyken proje kökünden önce Python, sonra Blender komutunu çalıştır. Bu işlem üretilmiş kaynakların üzerine yazar. Python ortamı NumPy ve Pillow gerektirir.

```powershell
python Tools/coastal_assets.py
& "C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" -b --factory-startup --python-exit-code 1 --python Tools/cliff_export.py
```

## Doğrulama

Görüntüler Unity editöründe kaydedildi. Fiziksel Android cihazdaki kare süreleri, uzun sürüşte ısınma ve GPU bellek tüketimi ölçülmedi. BUGFIX-020 açık.