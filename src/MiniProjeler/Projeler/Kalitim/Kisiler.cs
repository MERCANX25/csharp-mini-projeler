namespace MiniProjeler.Projeler.Kalitim;

/// <summary>
/// Ortak özellikler (ad, soyad, yaş) temel sınıfta; her alt sınıf kendi
/// özelliğini ekler ve <see cref="Tanit"/> metodunu kendine göre yazar.
/// </summary>
public abstract class Kisi
{
    protected Kisi(string ad, string soyad, int yas)
    {
        if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
            throw new ArgumentException("Ad ve soyad boş olamaz.");
        ArgumentOutOfRangeException.ThrowIfNegative(yas);

        Ad = ad.Trim();
        Soyad = soyad.Trim();
        Yas = yas;
    }

    public string Ad { get; }
    public string Soyad { get; }
    public int Yas { get; }
    public string AdSoyad => $"{Ad} {Soyad}";

    public abstract string Tur { get; }

    public virtual string Tanit() => $"{AdSoyad} ({Yas})";
}

public class Ogrenci(string ad, string soyad, int yas, string bolum) : Kisi(ad, soyad, yas)
{
    public string Bolum { get; } = bolum;
    public override string Tur => "Öğrenci";
    public override string Tanit() => $"{base.Tanit()} · {Bolum} bölümünde okuyor";
}

public class Ogretmen(string ad, string soyad, int yas, string brans) : Kisi(ad, soyad, yas)
{
    public string Brans { get; } = brans;
    public override string Tur => "Öğretmen";
    public override string Tanit() => $"{base.Tanit()} · {Brans} öğretmeni";
}

public class Personel(string ad, string soyad, int yas, string departman) : Kisi(ad, soyad, yas)
{
    public string Departman { get; } = departman;
    public override string Tur => "Personel";
    public override string Tanit() => $"{base.Tanit()} · {Departman} departmanında çalışıyor";
}

public class Hasta(string ad, string soyad, int yas, string tedaviBolumu) : Kisi(ad, soyad, yas)
{
    public string TedaviBolumu { get; } = tedaviBolumu;
    public override string Tur => "Hasta";
    public override string Tanit() => $"{base.Tanit()} · {TedaviBolumu} bölümünde tedavi görüyor";
}
