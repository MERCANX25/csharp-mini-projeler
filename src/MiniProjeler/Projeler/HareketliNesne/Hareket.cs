namespace MiniProjeler.Projeler.HareketliNesne;

public static class Hareket
{
    public const int Adim = 10;

    /// <summary>
    /// Ok tuşuna göre yeni konumu hesaplar; nesne alanın dışına çıkamaz.
    /// </summary>
    public static Point YeniKonum(Point konum, Keys tus, Size alan, Size nesne)
    {
        int x = konum.X, y = konum.Y;
        switch (tus)
        {
            case Keys.Left: x -= Adim; break;
            case Keys.Right: x += Adim; break;
            case Keys.Up: y -= Adim; break;
            case Keys.Down: y += Adim; break;
            default: return konum;
        }

        return new Point(
            Math.Clamp(x, 0, Math.Max(0, alan.Width - nesne.Width)),
            Math.Clamp(y, 0, Math.Max(0, alan.Height - nesne.Height)));
    }
}
