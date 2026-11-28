# İstemci-Sunucu Chat Uygulaması

TCP/IP üzerinden çalışan, sunucu ve istemciden oluşan temel sohbet uygulaması.

## Kullanılan Teknolojiler / NuGet Paketleri
- C#, .NET 8, Windows Forms
- `TcpListener`, `TcpClient`, `StreamReader`/`StreamWriter`, `async/await`
- Ek NuGet paketi kullanılmamıştır

## Kurulum ve Çalıştırma
1. Windows, Visual Studio 2022 (".NET masaüstü geliştirme") ve .NET 8 SDK kurulu olmalıdır.
2. Depoyu klonlayın.
3. Depo klasöründeki `baslat.bat` dosyasına çift tıklayın. Projeler derlenir, sunucu ve istemci birlikte açılır. Sunucu 5000 portunda otomatik başlar.
4. İstemcide kullanıcı adı yazıp **Bağlan** deyin. İkinci istemci için ayrı bir terminalde `dotnet run --project ChatClient` komutunu çalıştırın.

**Visual Studio'da F5 ile birlikte başlatmak için:** İki projeyi aynı çözüme ekleyin. Çözüme sağ tıklayıp başlangıç projeleri ayarından (**Configure Startup Projects**) **Multiple startup projects** seçin. `ChatServer` ve `ChatClient` için **Start** seçin, sunucuyu üstte tutun.

**Yerel ağ:** İstemciye sunucu bilgisayarının yerel IP adresini (`ipconfig`) yazın. Windows Güvenlik Duvarı sorarsa özel ağ için izin verin.

## Temel Özellikler
- Kullanıcı adı ile bağlanma
- Zaman bilgili gönderilen/alınan mesajlar
- Bağlan, Mesaj Gönder, Bağlantıyı Kes
- Sunucunun açılışta otomatik başlaması
- Sohbet balonları: giden mesaj sağda, gelen mesaj solda, sistem bildirimi ortada
- Sol panelde bağlantı ayarları ve renkli durum göstergesi
- Sunucuda yerel IP adresi gösterimi
- Sunucuda bağlı istemci listesi (ad, adres, bağlanma saati)
- Hataların uygulama kapanmadan bildirilmesi

## Ekran Görüntüleri
![Sunucu ekranı ve istemci listesi]![alt text](<Ekran görüntüsü 2026-11-28 200408.png>)

![İstemciler arası mesajlaşma]![alt text](<Ekran görüntüsü 2026-11-28 200050.png>)

## Bilinen Sınırlamalar / Geliştirme Notları
- Mesajlar şifrelenmez; yalnızca güvenilen yerel ağda kullanılmalıdır.
- Kimlik doğrulama yoktur.
- Mesaj geçmişi saklanmaz.
- Mesajlarda gösterilen saat, mesajın o ekrana ulaştığı saattir.

## Öğrenci Bilgileri
- Ad Soyad:SelimYagbasan    
- Öğrenci Numarası: 250541111
- Ders: Nesne Tabanlı Programlama (YMH 219)
