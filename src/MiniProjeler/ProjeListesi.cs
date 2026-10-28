using MiniProjeler.Projeler.AlisverisSepeti;
using MiniProjeler.Projeler.AracKiralama;
using MiniProjeler.Projeler.AracSecimi;
using MiniProjeler.Projeler.AtYarisi;
using MiniProjeler.Projeler.BilgiYarismasi;
using MiniProjeler.Projeler.HareketliNesne;
using MiniProjeler.Projeler.HayvanatBahcesi;
using MiniProjeler.Projeler.HesapMakinesi;
using MiniProjeler.Projeler.Kalitim;
using MiniProjeler.Projeler.KucukAraclar;
using MiniProjeler.Projeler.KullaniciGirisi;
using MiniProjeler.Projeler.NimOyunu;
using MiniProjeler.Projeler.Pansiyon;
using MiniProjeler.Projeler.SayiTahmin;
using MiniProjeler.Projeler.WebTarayici;

namespace MiniProjeler;

public record ProjeBilgisi(string Anahtar, string Simge, string Ad, string Aciklama, string Konu, Func<Form> Olustur);

public static class ProjeListesi
{
    public static readonly IReadOnlyList<ProjeBilgisi> Tumu =
    [
        new("sayi-tahmin", "🎯", "Sayı Tahmin", "1-10 arası sayıyı 3 hakta bul.", "Oyun", () => new SayiTahminFormu()),
        new("nim", "🪙", "Nim Oyunu", "Sırayla 1 ya da 2 taş al, sonuncuyu alan kazanır.", "Oyun", () => new NimFormu()),
        new("at-yarisi", "🐎", "At Yarışı", "Timer ile ilerleyen üç at, rastgele hızlar.", "Oyun", () => new AtYarisiFormu()),
        new("bilgi-yarismasi", "❓", "Bilgi Yarışması", "Dört şıklı sorular, puan ve sonuç ekranı.", "Oyun", () => new BilgiYarismasiFormu()),
        new("hareketli-nesne", "🌍", "Ok Tuşlarıyla Hareket", "Klavye olayları ve sınır kontrolü.", "Olaylar", () => new HareketliNesneFormu()),
        new("kucuk-araclar", "🧰", "Küçük Araçlar", "Tek/çift, Fibonacci, ters metin, sayaç.", "Temeller", () => new KucukAraclarFormu()),
        new("hesap-makinesi", "🧮", "Hesap Makinesi", "Dört işlem, sıfıra bölme kontrolü.", "Temeller", () => new HesapMakinesiFormu()),
        new("arac-secimi", "🚗", "Araç Yapılandırıcı", "Markaya göre değişen motor ve renk seçimi.", "Temeller", () => new AracSecimiFormu()),
        new("kalitim", "👥", "Kalıtım", "Kişi → Öğrenci, Öğretmen, Personel, Hasta.", "OOP", () => new KalitimFormu()),
        new("alisveris-sepeti", "🛒", "Alışveriş Sepeti", "Çok biçimlilik ile ürüne göre KDV.", "OOP", () => new AlisverisSepetiFormu()),
        new("hayvanat-bahcesi", "🦁", "Hayvanat Bahçesi", "Soyut sınıf, kalıtım ve kafes yönetimi.", "OOP", () => new HayvanatBahcesiFormu()),
        new("arac-kiralama", "🔑", "Araç Kiralama", "Araç ve müşteri ekleme, kiralama, iade, geçmiş.", "Uygulama", () => new AracKiralamaFormu()),
        new("pansiyon", "🏨", "Pansiyon", "Oda doluluğu, tarih çakışması ve ücret hesabı.", "Uygulama", () => new PansiyonFormu()),
        new("kullanici-girisi", "🔒", "Kullanıcı Girişi", "Şifreler hash'lenerek saklanır, deneme sınırı.", "Uygulama", () => new GirisFormu()),
        new("web-tarayici", "🌐", "Web Tarayıcı", "WebView2 ile adres çubuğu, ileri/geri.", "Uygulama", () => new WebTarayiciFormu()),
    ];
}
