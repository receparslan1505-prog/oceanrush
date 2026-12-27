# Kai · 0.6.1

[Yeni Blender sürümü](../KaiFit/Report.md). Bu sayfa 0.6.1 arşividir. Mağazada Sörfçü sekmesinin ikinci kartı. Önizlemek ücretsiz, kilidi açmak 150 oyun altını. Diğer karakterler ve kayıt şeması korunuyor.

[Mağaza](KaiShop.png) · [Önden](KaiClose.png) · [Arkadan](KaiBack.png) · [Serbest sürüş](KaiRide.png)

## Model ve kaynak

Model created with [Meshy](https://www.meshy.ai/) under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Adapted for Ocean Rush with seam separation, simplification, rigging, projected materials and animation.

Kullanıcının Meshy_AI_Man_T_Pose_Model_20261227_generate.fbx dosyasındaki 34.239 köşe ve 68.486 üçgen, çalışma zamanı için 21.198 köşe ve 42.986 üçgene indirildi. Dosyada iskelet ve UV bulunmadığı için 13 kemikli özel bir iskelet oluşturuldu. Ön yüz referansı Meshy_AI_Ocean Rush Surfer Character.png. Yayımdan önce referans görselin kullanım koşullarını ayrıca doğrula.

Oyunun çalışması için Python gerekmiyor. Orijinal FBX ve NumPy ile dönüştürmeyi tekrarlamak için proje kökünde çalıştır.

```powershell
python Tools/convert_kai.py "$HOME/Downloads/Meshy_AI_Man_T_Pose_Model_20261227_generate.fbx" Logs/KaiLegacy.bytes
```

## Sınırlar

Yüz ve kıyafet renkleri tek açıdan alındı. Arka yüz ve saç yaklaşık. Omuz, kasık ve dizlerde derin çömelme sırasında esneme olabilir. Modelin iskeleti Unity içinde sürüşe göre hareket eder. Orijinal FBX değişmedi. Telefon performansı ve dokunmatik kontroller ayrıca denenmeli.

## Doğrulama

Unity EditMode testleri 139/139. Play Mode sırasında mağazada model, iskelet ve doku kontrol edildi. 62 saniyelik serbest sürüşte 11 örnekte deforme edilmiş modelin üçgen kenarlarının sonlu olduğu ve 39 cm sınırını aşmadığı doğrulandı. Bu kontrol tüm eklem hareketlerini ve tahta temasını kapsamaz.
