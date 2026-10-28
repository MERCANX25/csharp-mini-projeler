using MiniProjeler.Projeler.AtYarisi;
using MiniProjeler.Projeler.BilgiYarismasi;
using MiniProjeler.Projeler.HareketliNesne;
using MiniProjeler.Projeler.NimOyunu;

namespace MiniProjeler.Tests;

public class NimTests
{
    [Fact]
    public void SonTasiAlanKazanir()
    {
        var oyun = new Nim();
        for (int i = 0; i < 4; i++)
            oyun.Al(2);       // 8 taş alındı, sıra her seferinde değişir
        oyun.Al(1);           // 9. taş: insan
        Assert.False(oyun.BittiMi);
        oyun.Al(1);           // 10. taş: bilgisayar

        Assert.Equal(Oyuncu.Bilgisayar, oyun.Kazanan);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void GecersizAdetReddedilir(int adet)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Nim().Al(adet));
    }

    [Fact]
    public void KalandanFazlaAlinamaz()
    {
        var oyun = new Nim();
        for (int i = 0; i < 4; i++)
            oyun.Al(2);
        oyun.Al(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => oyun.Al(2));
    }

    [Theory]
    [InlineData(10, 1)]
    [InlineData(8, 2)]
    [InlineData(4, 1)]
    public void BilgisayarRakibe3unKatiBirakir(int kalan, int beklenen)
    {
        var oyun = new Nim();
        int alinacak = Nim.BaslangicTasi - kalan;
        while (alinacak > 0)
        {
            int adet = Math.Min(2, alinacak);
            oyun.Al(adet);
            alinacak -= adet;
        }

        Assert.Equal(beklenen, oyun.BilgisayarHamlesi(new Random(1)));
    }
}

public class YarisTests
{
    [Fact]
    public void BirAtBitiseUlasincaYarisBiter()
    {
        var yaris = new Yaris();
        var rastgele = new Random(7);
        int adim = 0;
        while (yaris.Kazanan is null && adim++ < 1000)
            yaris.Ilerle(rastgele);

        Assert.NotNull(yaris.Kazanan);
        Assert.Equal(Yaris.BitisMesafesi, yaris.Konumlar[yaris.Kazanan.Value]);
        Assert.All(yaris.Konumlar, k => Assert.InRange(k, 0, Yaris.BitisMesafesi));
    }

    [Fact]
    public void BittiktenSonraAtlarIlerlemez()
    {
        var yaris = new Yaris();
        var rastgele = new Random(3);
        while (yaris.Kazanan is null)
            yaris.Ilerle(rastgele);
        var once = yaris.Konumlar.ToArray();

        yaris.Ilerle(rastgele);

        Assert.Equal(once, yaris.Konumlar);
    }
}

public class YarismaTests
{
    private static readonly Soru[] Sorular =
    [
        new("1+1?", ["1", "2", "3", "4"], 1),
        new("2+2?", ["4", "5", "6", "7"], 0),
    ];

    [Fact]
    public void PuanDogruCevaplaraGoreHesaplanir()
    {
        var yarisma = new Yarisma(Sorular);

        Assert.True(yarisma.Cevapla(1));
        Assert.False(yarisma.Cevapla(3));

        Assert.True(yarisma.BittiMi);
        Assert.Equal(1, yarisma.DogruSayisi);
        Assert.Equal(Yarisma.DogruPuani, yarisma.Puan);
        Assert.Throws<InvalidOperationException>(() => yarisma.MevcutSoru);
    }

    [Fact]
    public void VarsayilanSorularinDogruSikkiGecerli()
    {
        Assert.All(Yarisma.VarsayilanSorular, s =>
        {
            Assert.Equal(4, s.Siklar.Length);
            Assert.InRange(s.DogruSik, 0, 3);
        });
    }
}

public class HareketTests
{
    private static readonly Size Alan = new(100, 100);
    private static readonly Size Nesne = new(20, 20);

    [Fact]
    public void OkTusuNesneyiAdimKadarTasir()
    {
        Assert.Equal(new Point(50 + Hareket.Adim, 50), Hareket.YeniKonum(new Point(50, 50), Keys.Right, Alan, Nesne));
        Assert.Equal(new Point(50, 50 - Hareket.Adim), Hareket.YeniKonum(new Point(50, 50), Keys.Up, Alan, Nesne));
    }

    [Theory]
    [InlineData(Keys.Left, 0, 0, 0, 0)]
    [InlineData(Keys.Up, 0, 0, 0, 0)]
    [InlineData(Keys.Right, 75, 0, 80, 0)]
    [InlineData(Keys.Down, 0, 75, 0, 80)]
    public void NesneAlandanCikamaz(Keys tus, int x, int y, int beklenenX, int beklenenY)
    {
        Assert.Equal(new Point(beklenenX, beklenenY), Hareket.YeniKonum(new Point(x, y), tus, Alan, Nesne));
    }

    [Fact]
    public void BaskaTuslarKonumuDegistirmez()
    {
        Assert.Equal(new Point(10, 10), Hareket.YeniKonum(new Point(10, 10), Keys.A, Alan, Nesne));
    }
}
