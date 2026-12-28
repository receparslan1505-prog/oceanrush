# OR-001 ve OR-002 · 27 Aralık 2026

## Tekrarlanabilir Paradise Bay sürüşü

0.7.0 (a832ae3) çalışma zamanı değişmeden önce Unity EditMode'da [dokunma dizisi](touches.csv) ile [referans rota](route070.csv) alındı. 1920 × 1080 sanal güvenli alan, 60 Hz girdi, 120 Hz fizik, Rolling, tohum 137, dünya 0, LaunchMode.Release. Elle tasarlanan iki parmak senaryosudur. Fiziksel cihaz verisi içermez. Kareler sıfırdan başlar. Başlangıç, yarım saniye aralıkları ve sağ parmak bırakmaları dahil 127 örnek var. 60 saniyede 569,0191 m, bir sıçrama.

Unity'de Ocean Rush menüsünden Run project checks çalıştır. ReplayParadiseBay070 testi girdileri RideInput üzerinden tekrar oynatır. Konum, hız, enerji, su yüksekliği ve çubuk değerlerinde tolerans 0,001. Kare, sıçrama sayısı, hızlanma ve bırakma tam eşleşir. Test referans dosyalarını değiştirmez.

## Dalga yönü

Play sırasında SurfRide bileşenindeki Ride Line alanını Classic, Open Right veya Open Left olarak seç. Scene görünümünde Gizmos açıkken turkuaz çizgi tepeye paralel, yeşil nokta açık taraf, mavi çizgi dalganın ilerleme yönü. Classic eski davranışı korur ve çizimleri kapatır.

Ana dalganın eş faz eğrisine teğet yön kullanılır. Kısa yüzey dalgacıkları yönü ters çevirmesin diye toplam yüksekliğin eğimi kullanılmaz. Normal parkurda analitik türev, sonsuzda değişen faz için merkezî fark alınır. Henüz hareketli kırılma cephesi olmadığından açık taraf sağ veya sol ayarıyla seçilir. Bu aşamada tahta ve kamera yönü değişmez.

EditMode 146/146. Üç profil, üç dünya, iki rota türü ve 40 örnek ile 720 koşulda her iki yön kontrol edildi. Sonraki adım OR-003.