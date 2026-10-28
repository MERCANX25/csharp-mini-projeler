namespace MiniProjeler.Ortak;

/// <summary>Tüm formlarda kullanılan renkler ve yazı tipleri.</summary>
public static class Tema
{
    public static readonly Color Arkaplan = Color.FromArgb(248, 250, 252);
    public static readonly Color Kart = Color.White;
    public static readonly Color Kenarlik = Color.FromArgb(226, 232, 240);
    public static readonly Color Metin = Color.FromArgb(30, 41, 59);
    public static readonly Color IkincilMetin = Color.FromArgb(100, 116, 139);
    public static readonly Color Vurgu = Color.FromArgb(79, 70, 229);
    public static readonly Color VurguAcik = Color.FromArgb(238, 242, 255);
    public static readonly Color Basari = Color.FromArgb(22, 163, 74);
    public static readonly Color Hata = Color.FromArgb(220, 38, 38);

    public static Font Yazi(float boyut = 10, FontStyle stil = FontStyle.Regular) => new("Segoe UI", boyut, stil);

    public static Font Emoji(float boyut) => new("Segoe UI Emoji", boyut);
}
