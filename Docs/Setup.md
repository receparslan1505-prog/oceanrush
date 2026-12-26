# Kurulum kontrolü · 26.12.2026

Windows oturumunda yapılan kontroller. Yerel kurulumun varlığı Unity ile uyumluluğu kanıtlamaz.

| Bileşen | Gözlem | Sonraki kontrol |
|---|---|---|
| Donanım | i5-12400F, RTX 3060, yaklaşık 16 GB RAM ve 280 GB boş alan | Editör açıkken bellek tüketimini ölç |
| Git | 2.56.0.windows.4 ve LFS 3.8.1 bu oturumda çalışıyor | Yerel main deposu ve LFS kancaları hazır |
| Unity Hub ve Editor | Hub 4.0.4 ve Editor 6000.7.1f1 kurulu | Hub üzerinden açıldı |
| Unity sürümü | 6000.7.1f1, d6f3d73be958 | Intel Mac paketi ve Windows sürümü eşleşmeli |
| Android Studio | Kurulu, dahili OpenJDK 25.0.3 çalışıyor | Unity için editörle gelen JDK'yı kullan |
| Android Studio SDK | Platform 34, 35, 36, 37.0 · Build Tools 36.0.0 · NDK 28.2.13676358 | Unity için editörün kendi araçlarını kullan |
| Unity AndroidPlayer | Platform 34, 36, 37.0 · Build Tools 36.0.0 · NDK r27c (27.2.12479018) · OpenJDK 17.0.21.1 | Android etkin hedef olarak doğrulandı |
| ADB | 37.0.1, devices çıktısı boş | USB hata ayıklaması yetkilendirilmiş fiziksel cihaz gerekli |
| Emülatör | Medium_Phone_API_37.0 listelendi | Başlatılmadı, gerçek cihaz testinin yerine geçmez |
| Blender | Standart konumlarda doğrulanamadı | Model üretimine kadar isteğe bağlı |
| macOS ve Xcode | Bu oturumda erişim yok | IOS-001 ile kontrol et |

ADB yolu · `%USERPROFILE%\AppData\Local\Android\Sdk\platform-tools\adb.exe`

## DEV-001 · 26.12.2026

Unity arşivinde 6000.7.1f1 için Windows ve macOS x64 paketleri, ARM64 paketlerinden ayrı listeleniyor. ProjectVersion.txt sürümü ve d6f3d73be958 revizyonu eşleşiyor. Intel Mac üzerinde çalıştırma henüz sınanmadı.

Editör · `C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe`

- DEV-001 · İlk komut satırı denemesi 199 ile kapandı. Hub üzerinden Android seçilerek başlatıldığında Unity Personal lisansı doğrulandı. Editör ve SampleScene açıldı.
- DEV-002 · Editörün Data/PlaybackEngines/AndroidPlayer dizininde Android uzantısı, IL2CPP ve Mono bulundu. AAPT2 ve ADB çalıştı. Clang ile API 26 için ARM64 paylaşımlı kitaplık, javac ve D8 ile API 36 SDK üzerinden classes.dex üretildi. Bu kontroller Unity dışında yapıldı. ADB listesinde cihaz yoktu.
- DEV-003 · Kurulu editörün URP Blank şablonu temel alındı. URP 17.7.0, Input System ve Cinemachine 6.7.0, Test Framework 1.9.0 manifestte. Paket yöneticisi ilk denemede Splines 2.8.4 ve Settings Manager 1.0.3 bulamadı. Hub ile açılışta bağımlılıklar çözüldü ve packages-lock.json oluştu. UPM bazı yerleşik modüllerin .sha1 dosyalarının eksik olduğunu bildirdi. Derleme ve testler geçti.
- DEV-005 · Geçici kimlik com.oceanrush.prototype. Tam ekran Canvas altında Safe Area yalnızca arayüzü sınırlar. 1920×1080, 2400×1080 ve 2048×1536 için iki yön, sınır kırpma ve geçersiz ölçüm testleri Unity Roslyn ve Mono ile geçti. 13 EditMode testi geçti. 3 RectTransform testi aynı panelde çentiği iki yana taşıyarak güvenli alanı kontrol etti.

## Doğrulama

Ocean Rush → Run project checks menüsü EditMode testlerini çalıştırır. 26 Aralık 2026 21.47 TSİ koşusunda 13 başarılı, 0 başarısız, 0 atlanan test var. Bu aşamada APK veya cihaz testi yapılmadı.

[Unity sürüm kaydı](https://unity.com/releases/editor/whats-new/6000.7.1f1) · [iOS hazırlığı](https://docs.unity3d.com/6000.0/Documentation/Manual/ios-environment-setup.html)
