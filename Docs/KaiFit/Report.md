# Kai 0.6.2

[Önden](KaiClose.png) · [Arkadan](KaiBack.png) · [Sürüş](KaiRide.png) · [Mağaza](KaiShop.png) · [Önceki sürüm](../Kai/Report.md)

Blender 5.3 ile bel genişletildi, kalça derinliği artırıldı ve birbirine bağlı bacaklar ayrıldı. 17.677 köşe, 35.354 üçgen, 13 kemik ve köşe başına iki ağırlık kullanılıyor. Unity diz ve dirsekleri sabit kemik uzunluklarıyla çözüyor.

Blender kaynağı [Kai.blend](../../Art/Kai.blend). İskeleti görmek için Outliner'da göz simgesini aç. Blender'daki renkler taslak. Unity ön görseli yansıttığı için özellikle yan ve arka yüzlerde doku gerilebiliyor. Parmaklar ayrı hareket etmiyor. Tahta tutuşlarında el teması garanti edilmiyor.

## Kontroller

141 EditMode testi geçti. Bacak uzunlukları 558 duruşta kontrol edildi. PlayMode sırasında iki ayağın tahta yüzeyine uzaklığı 11 örnekte 1,2 cm toleransla denetlendi. 20 bölüm ve yeniden deneme kontrolleri geçti. Telefon testi bekliyor.

## Yeniden üretim

Aşağıdaki işlem Art/Kai.blend ve KaiBody.bytes dosyalarının üzerine yazar. Elle yapılan değişiklikleri önce ayrı kaydet. OceanRush dizininden PowerShell ile çalıştır.

```powershell
& "C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" -b --factory-startup --python-exit-code 1 --python Tools/kai_blender.py -- "$HOME/Downloads/Meshy_AI_Man_T_Pose_Model_20261227_generate.fbx"
```

Model created with [Meshy](https://www.meshy.ai/) under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Adapted for Ocean Rush through mesh repair, reshaping, simplification, UV mapping, rigging and animation. Ön görselin kullanım koşullarını yayından önce ayrıca kontrol et.
