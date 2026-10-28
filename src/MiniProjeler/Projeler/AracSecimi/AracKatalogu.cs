namespace MiniProjeler.Projeler.AracSecimi;

public record AracModeli(string Marka, string[] Motorlar, string[] Renkler);

/// <summary>Markaya göre sunulan motor ve renk seçenekleri.</summary>
public static class AracKatalogu
{
    public static IReadOnlyList<AracModeli> Modeller { get; } =
    [
        // Örnek veriler; gerçek katalogla birebir aynı olması amaçlanmadı.
        new("Togg", ["Elektrik · Arkadan İtiş", "Elektrik · Dört Çeker"], ["Beyaz", "Bakır", "Lacivert"]),
        new("BMW", ["Benzin", "Dizel", "Hibrit"], ["Beyaz", "Siyah", "Mavi"]),
        new("Renault", ["Benzin", "Dizel", "Hibrit"], ["Beyaz", "Kırmızı", "Gri"]),
    ];

    public static AracModeli Bul(string marka) =>
        Modeller.FirstOrDefault(m => m.Marka == marka) ?? throw new ArgumentException($"Bilinmeyen marka: {marka}", nameof(marka));

    public static string Ozet(string marka, string motor, string renk)
    {
        var model = Bul(marka);
        if (!model.Motorlar.Contains(motor))
            throw new ArgumentException($"{marka} için {motor} motor seçeneği yok.", nameof(motor));
        if (!model.Renkler.Contains(renk))
            throw new ArgumentException($"{marka} için {renk} renk seçeneği yok.", nameof(renk));
        return $"{marka} · {motor} · {renk}";
    }
}
