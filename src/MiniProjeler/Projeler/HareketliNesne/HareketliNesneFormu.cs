using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.HareketliNesne;

public class HareketliNesneFormu : ProjeFormu
{
    private readonly CizimPaneli _alan;
    private readonly Label _nesne;
    private readonly Label _konum;

    public HareketliNesneFormu()
        : base("Ok Tuşlarıyla Hareket", "Dünyayı ok tuşlarıyla hareket ettir. Kenarlara geldiğinde dışarı çıkamaz.")
    {
        _alan = Ekle(new CizimPaneli { Size = new Size(480, 280), BorderStyle = BorderStyle.FixedSingle });
        _nesne = new Label { Text = "🌍", Font = Tema.Emoji(28), AutoSize = true, BackColor = Color.Transparent };
        _alan.Controls.Add(_nesne);
        _konum = Ekle(Ui.Etiket("", renk: Tema.IkincilMetin));

        KeyPreview = true;
        Shown += (_, _) =>
        {
            _nesne.Location = new Point((_alan.ClientSize.Width - _nesne.Width) / 2, (_alan.ClientSize.Height - _nesne.Height) / 2);
            KonumuYaz();
        };
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // Ok tuşları normalde odak değiştirir; burada hareket için yakalıyoruz.
        if (keyData is Keys.Left or Keys.Right or Keys.Up or Keys.Down)
        {
            _nesne.Location = Hareket.YeniKonum(_nesne.Location, keyData, _alan.ClientSize, _nesne.Size);
            KonumuYaz();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void KonumuYaz() => _konum.Text = $"Konum: X = {_nesne.Left}, Y = {_nesne.Top}";
}
