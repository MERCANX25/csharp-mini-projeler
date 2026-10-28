namespace MiniProjeler.Projeler.AracKiralama;

public class Arac(string marka, string model, string plaka)
{
    public string Marka { get; } = marka.Trim();
    public string Model { get; } = model.Trim();
    public string Plaka { get; } = KiralamaServisi.PlakaDuzenle(plaka);
    public bool KiradaMi { get; internal set; }

    public override string ToString() => $"{Marka} {Model} ({Plaka})";
}

public class Musteri(string ad, string soyad)
{
    public string Ad { get; } = ad.Trim();
    public string Soyad { get; } = soyad.Trim();

    public override string ToString() => $"{Ad} {Soyad}";
}

public class Kiralama(Arac arac, Musteri musteri, DateTime baslangic)
{
    public Arac Arac { get; } = arac;
    public Musteri Musteri { get; } = musteri;
    public DateTime Baslangic { get; } = baslangic;
    public DateTime? Bitis { get; internal set; }
    public bool AktifMi => Bitis is null;
}

public class KiralamaServisi
{
    private readonly List<Arac> _araclar = [];
    private readonly List<Musteri> _musteriler = [];
    private readonly List<Kiralama> _kiralamalar = [];

    public IReadOnlyList<Arac> Araclar => _araclar;
    public IReadOnlyList<Musteri> Musteriler => _musteriler;
    public IReadOnlyList<Kiralama> Gecmis => _kiralamalar;

    public static string PlakaDuzenle(string plaka) =>
        string.Join(' ', plaka.Trim().ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));

    public Arac AracEkle(string marka, string model, string plaka)
    {
        if (string.IsNullOrWhiteSpace(marka) || string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(plaka))
            throw new ArgumentException("Marka, model ve plaka zorunlu.");
        if (_araclar.Any(a => a.Plaka == PlakaDuzenle(plaka)))
            throw new ArgumentException($"{PlakaDuzenle(plaka)} plakalı araç zaten kayıtlı.");

        var arac = new Arac(marka, model, plaka);
        _araclar.Add(arac);
        return arac;
    }

    public Musteri MusteriEkle(string ad, string soyad)
    {
        if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
            throw new ArgumentException("Ad ve soyad zorunlu.");

        var musteri = new Musteri(ad, soyad);
        _musteriler.Add(musteri);
        return musteri;
    }

    public Kiralama Kirala(Arac arac, Musteri musteri, DateTime zaman)
    {
        if (arac.KiradaMi)
            throw new InvalidOperationException($"{arac} şu anda kirada.");

        var kiralama = new Kiralama(arac, musteri, zaman);
        arac.KiradaMi = true;
        _kiralamalar.Add(kiralama);
        return kiralama;
    }

    public void IadeEt(Arac arac, DateTime zaman)
    {
        var kiralama = _kiralamalar.SingleOrDefault(k => k.Arac == arac && k.AktifMi)
            ?? throw new InvalidOperationException($"{arac} kirada değil.");
        kiralama.Bitis = zaman;
        arac.KiradaMi = false;
    }
}
