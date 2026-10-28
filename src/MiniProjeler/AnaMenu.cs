using MiniProjeler.Ortak;

namespace MiniProjeler;

/// <summary>Tüm mini projeleri kart olarak listeleyen açılış ekranı.</summary>
public class AnaMenu : Form
{
    private const int KartGenisligi = 270;
    private const int KartYuksekligi = 104;

    public AnaMenu()
    {
        Text = "C# Mini Projeler";
        BackColor = Tema.Arkaplan;
        Font = Tema.Yazi();
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(28, 20, 28, 28);

        var duzen = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            Location = new Point(Padding.Left, Padding.Top),
        };
        duzen.Controls.Add(Ui.Etiket("C# Mini Projeler", 20, kalin: true));
        duzen.Controls.Add(Ui.Etiket("Windows Forms ile yaptığım alıştırmalar. Açmak için bir karta tıkla.", renk: Tema.IkincilMetin));

        var izgara = new FlowLayoutPanel
        {
            AutoSize = true,
            MaximumSize = new Size((KartGenisligi + 12) * 3, 0),
            Margin = new Padding(0, 16, 0, 0),
        };
        foreach (var proje in ProjeListesi.Tumu)
            izgara.Controls.Add(KartOlustur(proje));
        duzen.Controls.Add(izgara);
        Controls.Add(duzen);
    }

    private Control KartOlustur(ProjeBilgisi proje)
    {
        var kart = new Panel
        {
            Size = new Size(KartGenisligi, KartYuksekligi),
            BackColor = Tema.Kart,
            Margin = new Padding(0, 0, 12, 12),
            Cursor = Cursors.Hand,
        };
        kart.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, kart.ClientRectangle, Tema.Kenarlik, ButtonBorderStyle.Solid);

        var simge = new Label
        {
            Text = proje.Simge,
            Font = Tema.Emoji(18),
            AutoSize = false,
            Size = new Size(44, 44),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
            Location = new Point(8, 10),
        };
        var ad = new Label
        {
            Text = proje.Ad,
            Font = Tema.Yazi(11, FontStyle.Bold),
            ForeColor = Tema.Metin,
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(56, 10),
        };
        var konu = new Label
        {
            Text = proje.Konu,
            Font = Tema.Yazi(8, FontStyle.Bold),
            ForeColor = Tema.Vurgu,
            BackColor = Tema.VurguAcik,
            AutoSize = true,
            Padding = new Padding(4, 1, 4, 1),
            Location = new Point(58, 34),
        };
        var aciklama = new Label
        {
            Text = proje.Aciklama,
            Font = Tema.Yazi(9),
            ForeColor = Tema.IkincilMetin,
            AutoSize = true,
            BackColor = Color.Transparent,
            MaximumSize = new Size(KartGenisligi - 66, 0),
            Location = new Point(56, 56),
        };
        kart.Controls.AddRange([simge, ad, konu, aciklama]);

        foreach (Control c in new Control[] { kart, simge, ad, konu, aciklama })
        {
            c.Click += (_, _) => Ac(proje);
            c.MouseEnter += (_, _) => kart.BackColor = Tema.VurguAcik;
            c.MouseLeave += (_, _) => kart.BackColor = Tema.Kart;
        }
        return kart;
    }

    private void Ac(ProjeBilgisi proje)
    {
        using var form = proje.Olustur();
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog(this);
    }
}
