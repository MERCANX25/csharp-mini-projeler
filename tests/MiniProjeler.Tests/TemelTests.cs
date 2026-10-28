using System.Numerics;
using MiniProjeler.Projeler.AracSecimi;
using MiniProjeler.Projeler.HesapMakinesi;
using MiniProjeler.Projeler.KucukAraclar;
using MiniProjeler.Projeler.WebTarayici;

namespace MiniProjeler.Tests;

public class AraclarTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(7, false)]
    [InlineData(-4, true)]
    [InlineData(-3, false)]
    public void CiftMi(long sayi, bool beklenen) => Assert.Equal(beklenen, Araclar.CiftMi(sayi));

    [Fact]
    public void FibonacciIlkTerimler()
    {
        Assert.Equal(new BigInteger[] { 1, 1, 2, 3, 5, 8, 13, 21, 34, 55 }, Araclar.Fibonacci(10));
        Assert.Empty(Araclar.Fibonacci(0));
    }

    [Fact]
    public void FibonacciBuyukTerimlerdeTasmaz()
    {
        Assert.Equal(BigInteger.Parse("2880067194370816120"), Araclar.Fibonacci(90).Last());
    }

    [Theory]
    [InlineData("merhaba", "abahrem")]
    [InlineData("", "")]
    [InlineData("çığ 👍🏽", "👍🏽 ğıç")]
    public void TersCevir(string metin, string beklenen) => Assert.Equal(beklenen, Araclar.TersCevir(metin));

    [Theory]
    [InlineData("Ey Edip Adana'da pide ye", true)]
    [InlineData("Kayık", false)]
    [InlineData("   ", false)]
    public void PalindromMu(string metin, bool beklenen) => Assert.Equal(beklenen, Araclar.PalindromMu(metin));
}

public class HesapTests
{
    [Theory]
    [InlineData(Islem.Topla, 15)]
    [InlineData(Islem.Cikar, 9)]
    [InlineData(Islem.Carp, 36)]
    [InlineData(Islem.Bol, 4)]
    public void DortIslem(Islem islem, decimal beklenen) => Assert.Equal(beklenen, Hesap.Hesapla(12, 3, islem));

    [Fact]
    public void SifiraBolmeHataVerir()
    {
        Assert.Throws<DivideByZeroException>(() => Hesap.Hesapla(5, 0, Islem.Bol));
    }
}

public class AracKatalogTests
{
    [Fact]
    public void HerMarkaKendiSecenekleriyleOzetlenir()
    {
        var togg = AracKatalogu.Bul("Togg");
        Assert.Equal($"Togg · {togg.Motorlar[0]} · {togg.Renkler[0]}", AracKatalogu.Ozet("Togg", togg.Motorlar[0], togg.Renkler[0]));
    }

    [Fact]
    public void BaskaMarkanınMotoruSecilemez()
    {
        // Eski sürümdeki hata: BMW seçiliyken Togg motoru seçilebiliyordu.
        var togg = AracKatalogu.Bul("Togg");
        Assert.Throws<ArgumentException>(() => AracKatalogu.Ozet("BMW", togg.Motorlar[0], "Beyaz"));
    }
}

public class AdresTests
{
    [Theory]
    [InlineData("https://example.com/a", "https://example.com/a")]
    [InlineData("google.com", "https://google.com/")]
    [InlineData("  github.com/MERCANX25 ", "https://github.com/MERCANX25")]
    [InlineData("", Adres.AnaSayfa + "/")]
    public void AdresleriTamamlar(string girdi, string beklenen) => Assert.Equal(beklenen, Adres.Cozumle(girdi).ToString());

    [Theory]
    [InlineData("hava durumu")]
    [InlineData("csharp")]
    [InlineData("javascript:alert(1)")]
    public void AdresOlmayanlarAranir(string girdi)
    {
        var uri = Adres.Cozumle(girdi);
        Assert.Equal("www.google.com", uri.Host);
        Assert.StartsWith("/search", uri.AbsolutePath);
    }
}
