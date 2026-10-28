using MiniProjeler.Projeler.SayiTahmin;

namespace MiniProjeler.Tests;

public class TahminOyunuTests
{
    // Gizli sayıyı sabitlemek için her zaman aynı değeri döndüren Random.
    private sealed class SabitRandom(int deger) : Random
    {
        public override int Next(int minValue, int maxValue) => deger;
    }

    [Fact]
    public void DogruTahmin_OyunuKazandirir()
    {
        var oyun = new TahminOyunu(new SabitRandom(7));

        Assert.Equal(TahminSonucu.Dogru, oyun.TahminEt(7));
        Assert.True(oyun.BittiMi);
        Assert.Equal(TahminOyunu.BaslangicHakki, oyun.KalanHak);
    }

    [Fact]
    public void YanlisTahmin_YonGosterirVeHakDusurur()
    {
        var oyun = new TahminOyunu(new SabitRandom(5));

        Assert.Equal(TahminSonucu.DahaBuyuk, oyun.TahminEt(2));
        Assert.Equal(TahminSonucu.DahaKucuk, oyun.TahminEt(9));
        Assert.Equal(1, oyun.KalanHak);
        Assert.False(oyun.BittiMi);
    }

    [Fact]
    public void HakBitince_OyunBiter()
    {
        var oyun = new TahminOyunu(new SabitRandom(5));
        oyun.TahminEt(1);
        oyun.TahminEt(2);

        Assert.Equal(TahminSonucu.HakBitti, oyun.TahminEt(3));
        Assert.True(oyun.BittiMi);
        Assert.Throws<InvalidOperationException>(() => oyun.TahminEt(5));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void AralikDisiTahmin_Reddedilir(int tahmin)
    {
        var oyun = new TahminOyunu(new SabitRandom(5));

        Assert.Throws<ArgumentOutOfRangeException>(() => oyun.TahminEt(tahmin));
        Assert.Equal(TahminOyunu.BaslangicHakki, oyun.KalanHak);
    }

    [Fact]
    public void GizliSayi_HerZamanAraliktadir()
    {
        var oyun = new TahminOyunu(new Random(42));
        var gorulenler = new HashSet<int>();

        for (int i = 0; i < 1000; i++)
        {
            oyun.YeniOyun();
            Assert.InRange(oyun.GizliSayi, TahminOyunu.EnKucuk, TahminOyunu.EnBuyuk);
            gorulenler.Add(oyun.GizliSayi);
        }

        // Eski sürümde 10 hiç çıkmıyordu; artık uç değerler de geliyor.
        Assert.Contains(TahminOyunu.EnBuyuk, gorulenler);
        Assert.Contains(TahminOyunu.EnKucuk, gorulenler);
    }
}
