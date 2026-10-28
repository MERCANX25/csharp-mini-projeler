using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.AtYarisi;

public class AtYarisiFormu : ProjeFormu
{
    private const int SeritYuksekligi = 56;
    private const int AtGenisligi = 44;
    private static readonly Color[] SeritRenkleri = [Color.FromArgb(220, 252, 231), Color.FromArgb(254, 249, 195), Color.FromArgb(224, 242, 254)];

    private readonly Random _rastgele = new();
    private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 40 };
    private Yaris _yaris = new();
    private readonly Panel _pist;
    private readonly ComboBox _tahmin;
    private readonly Button _basla;
    private readonly Label _durum;

    public AtYarisiFormu()
        : base("At Yarışı", "Bir at seç ve yarışı başlat. Her adımda atlar rastgele hızlarla ilerler.")
    {
        _tahmin = Ui.Secim(120, "1. at", "2. at", "3. at");
        _basla = Ui.Buton("Başla", (_, _) => Basla());
        Ekle(Ui.Satir(Ui.Etiket("Tahminin:", renk: Tema.IkincilMetin), _tahmin, _basla));

        _pist = Ekle(new CizimPaneli
        {
            Size = new Size(Yaris.BitisMesafesi + AtGenisligi + 20, SeritYuksekligi * _yaris.AtSayisi),
            Margin = new Padding(0, 8, 0, 8),
        });
        _pist.Paint += PistiCiz;

        _durum = Ekle(Ui.Etiket("Atlar başlangıç çizgisinde.", 11));
        _zamanlayici.Tick += (_, _) => Adim();
        FormClosed += (_, _) => _zamanlayici.Dispose();
    }

    private void Basla()
    {
        _yaris = new Yaris();
        _basla.Enabled = false;
        _tahmin.Enabled = false;
        _durum.ForeColor = Tema.Metin;
        _zamanlayici.Start();
    }

    private void Adim()
    {
        _yaris.Ilerle(_rastgele);
        _pist.Invalidate();

        if (_yaris.Kazanan is int kazanan)
        {
            _zamanlayici.Stop();
            bool bildi = kazanan == _tahmin.SelectedIndex;
            Ui.Durum(_durum, $"{kazanan + 1}. at kazandı! " + (bildi ? "Tahminin doğru 🎉" : "Tahminin tutmadı."), bildi);
            _basla.Text = "Tekrar";
            _basla.Enabled = true;
            _tahmin.Enabled = true;
        }
        else
        {
            _durum.Text = $"Önde: {_yaris.Lider + 1}. at";
        }
    }

    private void PistiCiz(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        using var atYazisi = Tema.Emoji(24);
        using var numaraYazisi = Tema.Yazi(9, FontStyle.Bold);
        using var numaraFircasi = new SolidBrush(Tema.IkincilMetin);
        int bitisX = Yaris.BitisMesafesi + AtGenisligi;

        for (int i = 0; i < _yaris.AtSayisi; i++)
        {
            int y = i * SeritYuksekligi;
            using (var serit = new SolidBrush(SeritRenkleri[i % SeritRenkleri.Length]))
                g.FillRectangle(serit, 0, y, _pist.Width, SeritYuksekligi);
            g.DrawString($"{i + 1}", numaraYazisi, numaraFircasi, 4, y + 4);

            // Emoji at sola baktığı için yatay çevirerek çiziyoruz.
            var durum = g.Save();
            g.TranslateTransform(_yaris.Konumlar[i] + AtGenisligi + 10, y + 8);
            g.ScaleTransform(-1, 1);
            g.DrawString("🐎", atYazisi, Brushes.Black, 0, 0);
            g.Restore(durum);
        }

        using var bitisKalemi = new Pen(Tema.Hata, 3) { DashPattern = [2, 2] };
        g.DrawLine(bitisKalemi, bitisX, 0, bitisX, _pist.Height);
    }
}
