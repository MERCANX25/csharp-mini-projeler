namespace MiniProjeler.Projeler.Pansiyon;

public record Oda(int No, decimal GecelikUcret);

public record Rezervasyon(Oda Oda, string Misafir, DateOnly Giris, DateOnly Cikis)
{
    public int GeceSayisi => Cikis.DayNumber - Giris.DayNumber;
    public decimal Ucret => GeceSayisi * Oda.GecelikUcret;

    /// <summary>Çıkış günü başka bir misafirin giriş günü olabilir, bu çakışma sayılmaz.</summary>
    public bool CakisirMi(DateOnly giris, DateOnly cikis) => giris < Cikis && Giris < cikis;
}

public class PansiyonYonetimi
{
    private readonly List<Rezervasyon> _rezervasyonlar = [];

    public PansiyonYonetimi()
    {
        Odalar = Enumerable.Range(101, 9)
            .Select(no => new Oda(no, no >= 107 ? 1500m : 1000m))
            .ToList();
    }

    public IReadOnlyList<Oda> Odalar { get; }
    public IReadOnlyList<Rezervasyon> Rezervasyonlar => _rezervasyonlar;

    public bool MusaitMi(Oda oda, DateOnly giris, DateOnly cikis) =>
        !_rezervasyonlar.Any(r => r.Oda == oda && r.CakisirMi(giris, cikis));

    public Rezervasyon RezervasyonYap(Oda oda, string misafir, DateOnly giris, DateOnly cikis)
    {
        if (string.IsNullOrWhiteSpace(misafir))
            throw new ArgumentException("Misafir adı boş olamaz.");
        if (cikis <= giris)
            throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalı.");
        if (!MusaitMi(oda, giris, cikis))
            throw new InvalidOperationException($"{oda.No} numaralı oda bu tarihlerde dolu.");

        var rezervasyon = new Rezervasyon(oda, misafir.Trim(), giris, cikis);
        _rezervasyonlar.Add(rezervasyon);
        return rezervasyon;
    }
}
