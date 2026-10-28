namespace MiniProjeler.Ortak;

/// <summary>
/// Her mini projenin formu bundan türer: başlık, açıklama ve altında
/// kontrollerin alt alta eklendiği <see cref="Icerik"/> paneli.
/// </summary>
public class ProjeFormu : Form
{
    protected FlowLayoutPanel Icerik { get; }

    public ProjeFormu(string baslik, string aciklama)
    {
        Text = baslik;
        BackColor = Tema.Arkaplan;
        ForeColor = Tema.Metin;
        Font = Tema.Yazi();
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(28, 20, 28, 24);
        MinimumSize = new Size(420, 0);

        var duzen = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            Location = new Point(Padding.Left, Padding.Top),
        };
        duzen.Controls.Add(Ui.Etiket(baslik, 18, kalin: true));
        duzen.Controls.Add(Ui.Etiket(aciklama, renk: Tema.IkincilMetin, maksGenislik: 520));

        Icerik = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            Margin = new Padding(0, 12, 0, 0),
        };
        duzen.Controls.Add(Icerik);
        Controls.Add(duzen);
    }

    protected T Ekle<T>(T kontrol) where T : Control
    {
        Icerik.Controls.Add(kontrol);
        return kontrol;
    }
}
