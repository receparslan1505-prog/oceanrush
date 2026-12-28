# Maya · Ocean Rush

Katalog kimliği 0. Model, iskelet, UV çizimi ve doku bu proje için sıfırdan hazırlandı. Harici model, fotoğraf, görsel üretim servisi veya ücretli paket kullanılmadı.

- Yazar — Ocean Rush projesi için Codex
- Lisans — [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/), yalnızca bu yeni Maya modelinin, iskeletinin ve dokusunun kaynak ve oyun kopyaları için. Ticari kullanıma açık.
- Düzenlenebilir kaynak — [Art/Maya.blend](https://github.com/receparslan1505-prog/oceanrush/blob/main/Art/Maya.blend)
- Model ve dışa aktarım — [Tools/maya_blender.py](https://github.com/receparslan1505-prog/oceanrush/blob/main/Tools/maya_blender.py)
- Doku çizimi — [Tools/maya_atlas.py](https://github.com/receparslan1505-prog/oceanrush/blob/main/Tools/maya_atlas.py)

Bağlantılar deponun kaynak adreslerini gösterir. Dosyalar yerel çalışma ağacındadır.

## Tekrar üretim

Proje kökünde Python, NumPy ve Pillow ile dokuyu üret. Ardından Blender 5.3 ile modeli oluştur. Bu komutlar mevcut Maya kaynak dosyasını ve oyun varlıklarını yeniden yazar.

```sh
python Tools/maya_atlas.py
blender -b --factory-startup --python-exit-code 1 -P Tools/maya_blender.py
```

Blender dosyasında doku gömülü, iskelet görünümde gizlidir. Birleşik gövde yüzeyi, topuz, parmaklar ve aksesuarlar toplam 14.414 üçgen ve UV ayrımından sonra 8.593 köşedir. MayaBody.bytes, 18 kemiğin başlangıç noktalarını, konumları, normalleri, UV koordinatlarını, köşe başına en çok iki kemik ağırlığını ve 16 bit indisleri taşır. Tek malzeme MayaSunset.png atlasını (1024 × 1024) kullanır.

## Poz

MayaRig, RiderPose içindeki kalça, yaka, baş, diz ve el hedeflerini izler. Arka elin daha aşağıda kalması iki kolun simetrisini kırar. Ön diz parmak tarafındaki tutuşta göğse yer açar. Ayak kemikleri mevcut ön ve arka ayak hedeflerinden türetilir. Taban yüksekliği tahta yerel ekseninde 0,068 m'dir. MayaRigTests bu yüksekliği, iki yönde ray tutuşunu ve model bütçesini denetler.
