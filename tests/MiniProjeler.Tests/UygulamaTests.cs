using MiniProjeler.Projeler.AracKiralama;
using MiniProjeler.Projeler.KullaniciGirisi;
using MiniProjeler.Projeler.Pansiyon;

namespace MiniProjeler.Tests;

public class KiralamaTests
{
    private static readonly DateTime Zaman = new(2026, 1, 1, 10, 0, 0);

    [Fact]
    public void KiralananAracTekrarKiralanamaz()
    {
        var servis = new KiralamaServisi();
        var arac = servis.AracEkle("Fiat", "Egea", "34 abc 123");
        var ali = servis.MusteriEkle("Ali", "Demir");
        var ayse = servis.MusteriEkle("Ayşe", "Kaya");

        servis.Kirala(arac, ali, Zaman);

        Assert.True(arac.KiradaMi);
        Assert.Throws<InvalidOperationException>(() => servis.Kirala(arac, ayse, Zaman));
    }

    [Fact]
    public void IadeSonrasiAracTekrarKiralanabilirVeGecmisTutulur()
    {
        var servis = new KiralamaServisi();
        var arac = servis.AracEkle("Fiat", "Egea", "34 ABC 123");
        var ali = servis.MusteriEkle("Ali", "Demir");

        servis.Kirala(arac, ali, Zaman);
        servis.IadeEt(arac, Zaman.AddDays(2));
        servis.Kirala(arac, ali, Zaman.AddDays(3));

        Assert.Equal(2, servis.Gecmis.Count);
        Assert.Equal(Zaman.AddDays(2), servis.Gecmis[0].Bitis);
        Assert.True(servis.Gecmis[1].AktifMi);
    }

    [Fact]
    public void AyniPlakaIkiKezEklenemez()
    {
        var servis = new KiralamaServisi();
        servis.AracEkle("Fiat", "Egea", "34 ABC 123");

        Assert.Throws<ArgumentException>(() => servis.AracEkle("Fiat", "Egea", " 34  abc 123 "));
    }

    [Fact]
    public void KiradaOlmayanAracIadeEdilemez()
    {
        var servis = new KiralamaServisi();
        var arac = servis.AracEkle("Fiat", "Egea", "34 ABC 123");

        Assert.Throws<InvalidOperationException>(() => servis.IadeEt(arac, Zaman));
    }
}

public class PansiyonTests
{
    private static readonly DateOnly Bugun = new(2026, 5, 10);

    [Fact]
    public void UcretGeceSayisinaGoreHesaplanir()
    {
        var pansiyon = new PansiyonYonetimi();
        var r = pansiyon.RezervasyonYap(pansiyon.Odalar[0], "Elif Şahin", Bugun, Bugun.AddDays(3));

        Assert.Equal(3, r.GeceSayisi);
        Assert.Equal(3 * pansiyon.Odalar[0].GecelikUcret, r.Ucret);
    }

    [Fact]
    public void CakisanTarihlerdeOdaVerilmez()
    {
        var pansiyon = new PansiyonYonetimi();
        var oda = pansiyon.Odalar[0];
        pansiyon.RezervasyonYap(oda, "Elif", Bugun, Bugun.AddDays(3));

        Assert.False(pansiyon.MusaitMi(oda, Bugun.AddDays(2), Bugun.AddDays(5)));
        Assert.Throws<InvalidOperationException>(() => pansiyon.RezervasyonYap(oda, "Can", Bugun.AddDays(1), Bugun.AddDays(2)));
    }

    [Fact]
    public void CikisGunuYeniGiriseUygundur()
    {
        var pansiyon = new PansiyonYonetimi();
        var oda = pansiyon.Odalar[0];
        pansiyon.RezervasyonYap(oda, "Elif", Bugun, Bugun.AddDays(3));

        Assert.True(pansiyon.MusaitMi(oda, Bugun.AddDays(3), Bugun.AddDays(4)));
    }

    [Fact]
    public void CikisGiristenOnceOlamaz()
    {
        var pansiyon = new PansiyonYonetimi();
        Assert.Throws<ArgumentException>(() => pansiyon.RezervasyonYap(pansiyon.Odalar[0], "Elif", Bugun, Bugun));
    }
}

public sealed class KullaniciDeposuTests : IDisposable
{
    private readonly string _dosya = Path.Combine(Path.GetTempPath(), $"mini-projeler-test-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_dosya);

    [Fact]
    public void SifreDosyadaDuzMetinOlarakTutulmaz()
    {
        new KullaniciDeposu(_dosya).KayitOl("ayse", "GizliSifre123");

        string icerik = File.ReadAllText(_dosya);
        Assert.DoesNotContain("GizliSifre123", icerik);
        Assert.Contains("Hash", icerik);
    }

    [Fact]
    public void DogruSifreyleGirisYapilir()
    {
        new KullaniciDeposu(_dosya).KayitOl("ayse", "GizliSifre123");

        // Yeni bir depo örneği dosyadan okuyarak giriş yapabilmeli.
        var depo = new KullaniciDeposu(_dosya);
        Assert.Equal(GirisSonucu.Basarili, depo.GirisYap("AYSE", "GizliSifre123"));
        Assert.Equal(GirisSonucu.HataliBilgi, depo.GirisYap("ayse", "yanlis123"));
        Assert.Equal(GirisSonucu.HataliBilgi, depo.GirisYap("olmayan", "GizliSifre123"));
    }

    [Fact]
    public void UcHataliDenemedeHesapKilitlenir()
    {
        var depo = new KullaniciDeposu(_dosya);
        depo.KayitOl("ayse", "GizliSifre123");

        depo.GirisYap("ayse", "yanlis1");
        depo.GirisYap("ayse", "yanlis2");
        Assert.Equal(GirisSonucu.HesapKilitli, depo.GirisYap("ayse", "yanlis3"));
        Assert.Equal(GirisSonucu.HesapKilitli, depo.GirisYap("ayse", "GizliSifre123"));
    }

    [Fact]
    public void BasariliGirisHataSayaciniSifirlar()
    {
        var depo = new KullaniciDeposu(_dosya);
        depo.KayitOl("ayse", "GizliSifre123");

        depo.GirisYap("ayse", "yanlis1");
        depo.GirisYap("ayse", "yanlis2");
        depo.GirisYap("ayse", "GizliSifre123");

        Assert.Equal(KullaniciDeposu.EnFazlaHataliDeneme, depo.KalanHak("ayse"));
    }

    [Theory]
    [InlineData("kisa1")]
    [InlineData("sadeceharfler")]
    [InlineData("12345678")]
    public void ZayifSifreKabulEdilmez(string sifre)
    {
        Assert.Throws<ArgumentException>(() => new KullaniciDeposu(_dosya).KayitOl("ayse", sifre));
    }

    [Fact]
    public void SifreDegistirilebilir()
    {
        var depo = new KullaniciDeposu(_dosya);
        depo.KayitOl("ayse", "GizliSifre123");

        depo.SifreDegistir("ayse", "GizliSifre123", "YeniSifre456");

        Assert.Equal(GirisSonucu.Basarili, depo.GirisYap("ayse", "YeniSifre456"));
        Assert.Equal(GirisSonucu.HataliBilgi, depo.GirisYap("ayse", "GizliSifre123"));
        Assert.Throws<UnauthorizedAccessException>(() => depo.SifreDegistir("ayse", "yanlis", "BaskaSifre789"));
    }

    [Fact]
    public void AyniKullaniciAdiIkiKezAlinamaz()
    {
        var depo = new KullaniciDeposu(_dosya);
        depo.KayitOl("ayse", "GizliSifre123");

        Assert.Throws<ArgumentException>(() => depo.KayitOl(" AYSE ", "BaskaSifre456"));
    }
}
