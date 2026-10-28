using System.Globalization;
using System.Numerics;

namespace MiniProjeler.Projeler.KucukAraclar;

public static class Araclar
{
    public static bool CiftMi(long sayi) => sayi % 2 == 0;

    /// <summary>Fibonacci serisinin ilk <paramref name="adet"/> terimi: 1, 1, 2, 3, 5...</summary>
    public static IEnumerable<BigInteger> Fibonacci(int adet)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(adet);
        BigInteger onceki = 0, simdiki = 1;
        for (int i = 0; i < adet; i++)
        {
            yield return simdiki;
            (onceki, simdiki) = (simdiki, onceki + simdiki);
        }
    }

    /// <summary>
    /// Metni tersine çevirir. Karakterleri tek tek değil, harf birimleri (emoji,
    /// birleşik karakterler) halinde çevirir ki "👍🏽" gibi ifadeler bozulmasın.
    /// </summary>
    public static string TersCevir(string metin)
    {
        var parcalar = new List<string>();
        var gezgin = StringInfo.GetTextElementEnumerator(metin);
        while (gezgin.MoveNext())
            parcalar.Add(gezgin.GetTextElement());
        parcalar.Reverse();
        return string.Concat(parcalar);
    }

    /// <summary>Boşluk ve büyük/küçük harf farkı gözetmeden tersten de aynı okunuyor mu?</summary>
    public static bool PalindromMu(string metin)
    {
        var sade = new string(metin.Where(char.IsLetterOrDigit).ToArray()).ToLower(new CultureInfo("tr-TR"));
        return sade.Length > 0 && sade == TersCevir(sade);
    }
}
