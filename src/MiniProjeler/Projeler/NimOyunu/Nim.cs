namespace MiniProjeler.Projeler.NimOyunu;

public enum Oyuncu
{
    Insan,
    Bilgisayar,
}

/// <summary>
/// Masada taşlar var; oyuncular sırayla 1 ya da 2 taş alır. Son taşı alan kazanır.
/// </summary>
public class Nim
{
    public const int BaslangicTasi = 10;
    public const int EnFazlaAlinan = 2;

    public int Kalan { get; private set; } = BaslangicTasi;
    public Oyuncu Sira { get; private set; } = Oyuncu.Insan;
    public Oyuncu? Kazanan { get; private set; }
    public bool BittiMi => Kazanan is not null;

    public void Al(int adet)
    {
        if (BittiMi)
            throw new InvalidOperationException("Oyun bitti.");
        if (adet < 1 || adet > EnFazlaAlinan || adet > Kalan)
            throw new ArgumentOutOfRangeException(nameof(adet));

        Kalan -= adet;
        if (Kalan == 0)
            Kazanan = Sira;
        else
            Sira = Sira == Oyuncu.Insan ? Oyuncu.Bilgisayar : Oyuncu.Insan;
    }

    /// <summary>
    /// Kazanma stratejisi: rakibe 3'ün katı kadar taş bırakmak.
    /// Bu mümkün değilse rastgele oynar, böylece oyuncunun da şansı olur.
    /// </summary>
    public int BilgisayarHamlesi(Random rastgele)
    {
        int ideal = Kalan % (EnFazlaAlinan + 1);
        return ideal != 0 ? ideal : rastgele.Next(1, Math.Min(EnFazlaAlinan, Kalan) + 1);
    }
}
