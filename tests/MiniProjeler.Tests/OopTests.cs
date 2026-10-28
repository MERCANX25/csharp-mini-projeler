using MiniProjeler.Projeler.AlisverisSepeti;
using MiniProjeler.Projeler.HayvanatBahcesi;
using MiniProjeler.Projeler.Kalitim;

namespace MiniProjeler.Tests;

public class KalitimTests
{
    [Fact]
    public void HerAltSinifKendiTanitiminiYapar()
    {
        Kisi[] kisiler =
        [
            new Ogrenci("Ayşe", "Yılmaz", 20, "Fizik"),
            new Ogretmen("Mehmet", "Kara", 40, "Matematik"),
            new Personel("Ali", "Demir", 35, "Muhasebe"),
            new Hasta("Elif", "Şahin", 28, "Kardiyoloji"),
        ];

        Assert.Equal(["Öğrenci", "Öğretmen", "Personel", "Hasta"], kisiler.Select(k => k.Tur));
        Assert.Contains("Fizik", kisiler[0].Tanit());
        Assert.Contains("Matematik öğretmeni", kisiler[1].Tanit());
        Assert.All(kisiler, k => Assert.StartsWith(k.AdSoyad, k.Tanit()));
    }

    [Fact]
    public void BosAdKabulEdilmez()
    {
        Assert.Throws<ArgumentException>(() => new Ogrenci(" ", "Yılmaz", 20, "Fizik"));
    }
}

public class SepetTests
{
    [Fact]
    public void KdvUrunTurunuGoreHesaplanir()
    {
        var sepet = new Sepet();
        sepet.Ekle(new Gida("Ekmek", 100));
        sepet.Ekle(new Kitap("Roman", 100));
        sepet.Ekle(new Elektronik("Kulaklık", 100));

        Assert.Equal(300m, sepet.AraToplam);
        Assert.Equal(1m + 10m + 20m, sepet.KdvToplami);
        Assert.Equal(331m, sepet.GenelToplam);
    }

    [Fact]
    public void UrunCikarilabilir()
    {
        var sepet = new Sepet();
        sepet.Ekle(new Tekstil("Tişört", 200));
        sepet.Ekle(new Gida("Peynir", 50));
        sepet.Cikar(0);

        Assert.Single(sepet.Urunler);
        Assert.Equal(50.5m, sepet.GenelToplam);
    }

    [Fact]
    public void GecersizFiyatReddedilir()
    {
        Assert.Throws<ArgumentException>(() => new Gida("Su", 0));
    }
}

public class HayvanatBahcesiTests
{
    [Fact]
    public void AslanKedigillerdenTurer()
    {
        Hayvan aslan = new Aslan("Simba", 5);

        Assert.IsAssignableFrom<Kedigiller>(aslan);
        Assert.Equal("Kükrer", aslan.SesCikar());
        Assert.Contains("avcı", aslan.OzelOzellik());
    }

    [Fact]
    public void KafesKapasitesiAsilamaz()
    {
        var kafes = new Kafes("Küçük", 1);
        kafes.Ekle(new Fil("Dumbo", 10));

        Assert.True(kafes.DoluMu);
        Assert.Throws<InvalidOperationException>(() => kafes.Ekle(new Kus("Maviş", 1, ucabilir: true)));
    }

    [Fact]
    public void KusUcabilmesineGoreTanimlanir()
    {
        Assert.Equal("Penguen", new Kus("Pingu", 3, ucabilir: false).Tur);
        Assert.Equal("Kuş", new Kus("Maviş", 1, ucabilir: true).Tur);
    }
}
