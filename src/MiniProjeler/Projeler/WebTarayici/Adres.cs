namespace MiniProjeler.Projeler.WebTarayici;

public static class Adres
{
    public const string AnaSayfa = "https://www.google.com";

    /// <summary>
    /// Adres çubuğuna yazılanı gidilecek adrese çevirir: "google.com" → https://google.com,
    /// boşluk içeren ya da nokta içermeyen yazılar Google'da aranır.
    /// </summary>
    public static Uri Cozumle(string girdi)
    {
        string metin = girdi.Trim();
        if (metin.Length == 0)
            return new Uri(AnaSayfa);

        if (Uri.TryCreate(metin, UriKind.Absolute, out var tam) && (tam.Scheme == Uri.UriSchemeHttp || tam.Scheme == Uri.UriSchemeHttps))
            return tam;

        bool adresGibi = !metin.Contains(' ') && (metin.Contains('.') || metin.StartsWith("localhost", StringComparison.OrdinalIgnoreCase));
        if (adresGibi && Uri.TryCreate("https://" + metin, UriKind.Absolute, out var https))
            return https;

        return new Uri("https://www.google.com/search?q=" + Uri.EscapeDataString(metin));
    }
}
