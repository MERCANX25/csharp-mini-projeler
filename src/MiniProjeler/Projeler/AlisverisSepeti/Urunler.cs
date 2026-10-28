namespace MiniProjeler.Projeler.AlisverisSepeti;

/// <summary>
/// Her ürün türü KDV oranını kendisi belirler (çok biçimlilik).
/// Oranlar örnek amaçlıdır, güncel mevzuatı yansıtmayabilir.
/// </summary>
public abstract class Urun
{
    protected Urun(string ad, decimal fiyat)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Ürün adı boş olamaz.");
        if (fiyat <= 0)
            throw new ArgumentException("Fiyat sıfırdan büyük olmalı.");
        Ad = ad.Trim();
        Fiyat = fiyat;
    }

    public string Ad { get; }
    public decimal Fiyat { get; }

    public abstract string Kategori { get; }
    public abstract decimal KdvOrani { get; }

    public decimal Kdv => Math.Round(Fiyat * KdvOrani, 2);
    public decimal KdvliFiyat => Fiyat + Kdv;
}

public class Gida(string ad, decimal fiyat) : Urun(ad, fiyat)
{
    public override string Kategori => "Gıda";
    public override decimal KdvOrani => 0.01m;
}

public class Kitap(string ad, decimal fiyat) : Urun(ad, fiyat)
{
    public override string Kategori => "Kitap";
    public override decimal KdvOrani => 0.10m;
}

public class Tekstil(string ad, decimal fiyat) : Urun(ad, fiyat)
{
    public override string Kategori => "Tekstil";
    public override decimal KdvOrani => 0.10m;
}

public class Elektronik(string ad, decimal fiyat) : Urun(ad, fiyat)
{
    public override string Kategori => "Elektronik";
    public override decimal KdvOrani => 0.20m;
}

public class Sepet
{
    private readonly List<Urun> _urunler = [];

    public IReadOnlyList<Urun> Urunler => _urunler;
    public decimal AraToplam => _urunler.Sum(u => u.Fiyat);
    public decimal KdvToplami => _urunler.Sum(u => u.Kdv);
    public decimal GenelToplam => AraToplam + KdvToplami;

    public void Ekle(Urun urun) => _urunler.Add(urun);

    public void Cikar(int sira) => _urunler.RemoveAt(sira);

    public void Temizle() => _urunler.Clear();
}
