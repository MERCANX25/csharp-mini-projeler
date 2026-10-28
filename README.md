# C# Mini Projeler

Windows Forms ile yaptığım küçük C# alıştırmaları tek bir uygulamada. Açılışta bir menü çıkıyor, her kart ayrı bir projeyi açıyor.

![Ana menü](docs/ekranlar/ana-menu.png)

## Çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download). Web Tarayıcı projesi için [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) da gerekiyor (Windows 11'de zaten yüklü).

```bash
dotnet run --project src/MiniProjeler
```

Tek bir projeyi doğrudan açmak için:

```bash
dotnet run --project src/MiniProjeler -- --proje nim
```

Testler:

```bash
dotnet test
```

## Projeler

| | Proje | Ne öğretiyor | Önceki repo |
|---|---|---|---|
| 🎯 | **Sayı Tahmin** | Rastgele sayı, oyun durumu | `say-Tahmin` |
| 🪙 | **Nim Oyunu** | Sıra tabanlı oyun, basit yapay zekâ | `s-ral-oyun` |
| 🐎 | **At Yarışı** | Timer, özel çizim (GDI+) | `atYar-` |
| ❓ | **Bilgi Yarışması** | Ekranlar arası geçiş, puanlama | `bilgiYar-mas-`, `sayfalarAras-` |
| 🌍 | **Ok Tuşlarıyla Hareket** | Klavye olayları, sınır kontrolü | `nesneHarTu-la` |
| 🧰 | **Küçük Araçlar** | Tek/çift, Fibonacci, ters metin, sayaç | `teklik-ciftlik`, `fibonacci`, `tersString`, `say-art-r` |
| 🧮 | **Hesap Makinesi** | Dört işlem, hata yönetimi | `k-yas` |
| 🚗 | **Araç Yapılandırıcı** | Birbirine bağlı ComboBox'lar | `araba-ozell-k-secme` |
| 👥 | **Kalıtım** | Temel sınıf, `virtual`/`override` | `kal-t-m`, `-renciY-netimSistemi` |
| 🛒 | **Alışveriş Sepeti** | Soyut sınıf, çok biçimlilik | `polimorfizim-kdv-`, `-okBi-imlilik` |
| 🦁 | **Hayvanat Bahçesi** | Çok seviyeli kalıtım, koleksiyonlar | `zootopia` |
| 🔑 | **Araç Kiralama** | Servis sınıfı, iş kuralları, geçmiş | `ARACkiralama` |
| 🏨 | **Pansiyon** | Tarih aralığı çakışması, ücret hesabı | `pANS-YON` |
| 🔒 | **Kullanıcı Girişi** | PBKDF2 ile şifre hash'leme, deneme sınırı | `kullan-c-girisi` |
| 🌐 | **Web Tarayıcı** | WebView2, adres çözümleme | `web-taray-c-` |

<table>
<tr>
<td><img src="docs/ekranlar/at-yarisi.png" alt="At Yarışı"></td>
<td><img src="docs/ekranlar/pansiyon.png" alt="Pansiyon"></td>
</tr>
<tr>
<td><img src="docs/ekranlar/arac-kiralama.png" alt="Araç Kiralama"></td>
<td><img src="docs/ekranlar/alisveris-sepeti.png" alt="Alışveriş Sepeti"></td>
</tr>
<tr>
<td><img src="docs/ekranlar/kullanici-girisi.png" alt="Kullanıcı Girişi"></td>
<td><img src="docs/ekranlar/hayvanat-bahcesi.png" alt="Hayvanat Bahçesi"></td>
</tr>
</table>

Diğer ekran görüntüleri [docs/ekranlar](docs/ekranlar) klasöründe.

## Proje yapısı

```
src/MiniProjeler/
  Program.cs            Giriş noktası (--proje parametresi)
  AnaMenu.cs            Kartlı açılış ekranı
  ProjeListesi.cs       Menüdeki projelerin listesi
  Ortak/                Tema, kontrol yardımcıları, temel form
  Projeler/<Proje>/     Her projenin mantık sınıfları ve formu
tests/MiniProjeler.Tests/  xUnit testleri (oyun kuralları, hesaplamalar, şifre deposu...)
docs/ekranlar/          Ekran görüntüleri
```

Her projede kurallar ayrı bir sınıfta (ör. `Nim`, `KiralamaServisi`, `PansiyonYonetimi`), form sadece bu sınıfı kullanıp sonucu ekrana yazıyor. Bu sayede mantık arayüz olmadan test edilebiliyor.

## Yeniden düzenlerken neler değişti

Bu projeler ilk olarak ayrı repolarda, .NET Framework ile yazılmıştı. Hepsi .NET 10'a taşındı ve tek uygulamada toplandı. Bu sırada düzeltilenler:

- **Derlenmeyen projeler:** `öğrenciYönetimSistemi` (iç içe aynı isimli sınıf, eksik `base`) ve `zootopia` (boş `Kedigiller`, uyumsuz `override`) artık derleniyor.
- **Mantık hataları:** Sayı tahminde 10 hiç çıkmıyordu; Nim'de bilgisayar oynadıktan sonra sıra oyuncuya geçmiyordu; at yarışında bitiş çizgisinden önce, biri öne geçer geçmez yarış duruyordu; ok tuşlarıyla hareket eden nesne pencerenin üstünden dışarı çıkabiliyordu; araç seçiminde başka markanın motoru seçilebiliyordu.
- **Çökmeler:** Sayı beklenen kutulara harf yazınca uygulamalar çöküyordu; artık giriş kontrollü.
- **Güvenlik:** Kullanıcı girişindeki sabit şifre (`abcd`) kaldırıldı. Şifreler tuzlanıp PBKDF2-SHA256 ile hash'leniyor, 3 hatalı denemede hesap kilitleniyor. Kayıtlar `%AppData%\MiniProjeler\kullanicilar.json` dosyasında, repoda değil.
- **Eskimiş bileşenler:** Internet Explorer tabanlı `WebBrowser` yerine WebView2; çalışmayan Windows Media Player (YouTube) bileşenleri kaldırıldı.
- **Yarım kalanlar tamamlandı:** Araç kiralama, pansiyon, bilgi yarışması ve hayvanat bahçesi formları boştu ya da çalışmıyordu; artık uçtan uca çalışıyor.

## Kullanılan teknolojiler

C#, .NET 10, Windows Forms, WebView2, xUnit
