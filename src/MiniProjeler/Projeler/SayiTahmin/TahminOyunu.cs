namespace MiniProjeler.Projeler.SayiTahmin;

public enum TahminSonucu
{
    Dogru,
    DahaBuyuk,
    DahaKucuk,
    HakBitti,
}

/// <summary>
/// Oyunun kuralları. Arayüzden bağımsızdır; form yalnızca sonucu ekrana yazar.
/// </summary>
public class TahminOyunu
{
    public const int EnKucuk = 1;
    public const int EnBuyuk = 10;
    public const int BaslangicHakki = 3;

    private readonly Random _rastgele;

    public int GizliSayi { get; private set; }
    public int KalanHak { get; private set; }
    public bool BittiMi { get; private set; }

    public TahminOyunu(Random? rastgele = null)
    {
        _rastgele = rastgele ?? new Random();
        YeniOyun();
    }

    public void YeniOyun()
    {
        // Next'in üst sınırı dahil değildir, bu yüzden +1.
        GizliSayi = _rastgele.Next(EnKucuk, EnBuyuk + 1);
        KalanHak = BaslangicHakki;
        BittiMi = false;
    }

    public TahminSonucu TahminEt(int tahmin)
    {
        if (BittiMi)
            throw new InvalidOperationException("Oyun bitti, yeni oyun başlatın.");
        if (tahmin < EnKucuk || tahmin > EnBuyuk)
            throw new ArgumentOutOfRangeException(nameof(tahmin));

        if (tahmin == GizliSayi)
        {
            BittiMi = true;
            return TahminSonucu.Dogru;
        }

        KalanHak--;
        if (KalanHak == 0)
        {
            BittiMi = true;
            return TahminSonucu.HakBitti;
        }

        return tahmin < GizliSayi ? TahminSonucu.DahaBuyuk : TahminSonucu.DahaKucuk;
    }
}
