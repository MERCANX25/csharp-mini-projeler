namespace MiniProjeler.Projeler.HayvanatBahcesi;

public abstract class Hayvan
{
    protected Hayvan(string ad, int yas)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Hayvanın adı boş olamaz.");
        if (yas < 0)
            throw new ArgumentException("Yaş negatif olamaz.");
        Ad = ad.Trim();
        Yas = yas;
    }

    public string Ad { get; }
    public int Yas { get; }

    public abstract string Tur { get; }
    public abstract string Simge { get; }
    public abstract string SesCikar();
    public abstract string OzelOzellik();

    public override string ToString() => $"{Simge} {Ad} ({Tur}, {Yas} yaş) · \"{SesCikar()}\" · {OzelOzellik()}";
}

/// <summary>Kedigillerin ortak özelliği: avcı olmaları. Aslan buradan türer.</summary>
public abstract class Kedigiller(string ad, int yas) : Hayvan(ad, yas)
{
    public override string OzelOzellik() => "Keskin pençeli bir avcı.";
}

public class Aslan(string ad, int yas) : Kedigiller(ad, yas)
{
    public override string Tur => "Aslan";
    public override string Simge => "🦁";
    public override string SesCikar() => "Kükrer";
}

public class Kaplan(string ad, int yas) : Kedigiller(ad, yas)
{
    public override string Tur => "Kaplan";
    public override string Simge => "🐯";
    public override string SesCikar() => "Hırlar";
}

public class Fil(string ad, int yas) : Hayvan(ad, yas)
{
    public override string Tur => "Fil";
    public override string Simge => "🐘";
    public override string SesCikar() => "Hortumuyla öter";
    public override string OzelOzellik() => "Hortumuyla su içer.";
}

public class Kus(string ad, int yas, bool ucabilir) : Hayvan(ad, yas)
{
    public bool Ucabilir { get; } = ucabilir;
    public override string Tur => Ucabilir ? "Kuş" : "Penguen";
    public override string Simge => Ucabilir ? "🦜" : "🐧";
    public override string SesCikar() => "Cik cik";
    public override string OzelOzellik() => Ucabilir ? "Uçabilir." : "Uçamaz ama iyi yüzer.";
}

public class Kafes(string ad, int kapasite)
{
    private readonly List<Hayvan> _hayvanlar = [];

    public string Ad { get; } = ad;
    public int Kapasite { get; } = kapasite;
    public IReadOnlyList<Hayvan> Hayvanlar => _hayvanlar;
    public bool DoluMu => _hayvanlar.Count >= Kapasite;

    public void Ekle(Hayvan hayvan)
    {
        if (DoluMu)
            throw new InvalidOperationException($"{Ad} dolu (kapasite {Kapasite}).");
        _hayvanlar.Add(hayvan);
    }

    public override string ToString() => $"{Ad} ({_hayvanlar.Count}/{Kapasite})";
}
