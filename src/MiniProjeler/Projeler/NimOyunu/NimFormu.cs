using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.NimOyunu;

public class NimFormu : ProjeFormu
{
    private readonly Random _rastgele = new();
    private Nim _oyun = new();
    private readonly FlowLayoutPanel _taslar;
    private readonly Button _birAl;
    private readonly Button _ikiAl;
    private readonly Label _durum;

    public NimFormu()
        : base("Nim Oyunu", $"Masada {Nim.BaslangicTasi} taş var. Sırayla 1 ya da 2 taş alınır; son taşı alan kazanır. Sen başlıyorsun.")
    {
        _taslar = Ekle(new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 8, 0, 8) });

        _birAl = Ui.Buton("1 taş al", (_, _) => OyuncuHamlesi(1));
        _ikiAl = Ui.Buton("2 taş al", (_, _) => OyuncuHamlesi(2));
        Ekle(Ui.Satir(_birAl, _ikiAl, Ui.Buton("Yeni Oyun", (_, _) => YeniOyun(), birincil: false)));

        _durum = Ekle(Ui.Etiket("", 11, maksGenislik: 520));
        YeniOyun();
    }

    private void YeniOyun()
    {
        _oyun = new Nim();
        Guncelle("Sıra sende.");
    }

    private void OyuncuHamlesi(int adet)
    {
        _oyun.Al(adet);
        if (_oyun.BittiMi)
        {
            Guncelle("Son taşı sen aldın, kazandın! 🎉", Tema.Basari);
            return;
        }

        int hamle = _oyun.BilgisayarHamlesi(_rastgele);
        _oyun.Al(hamle);
        if (_oyun.BittiMi)
            Guncelle($"Bilgisayar {hamle} taş aldı ve son taşı alarak kazandı.", Tema.Hata);
        else
            Guncelle($"Bilgisayar {hamle} taş aldı. Sıra sende.");
    }

    private void Guncelle(string mesaj, Color? renk = null)
    {
        _taslar.Controls.Clear();
        for (int i = 0; i < Nim.BaslangicTasi; i++)
        {
            _taslar.Controls.Add(new Label
            {
                Text = "●",
                Font = Tema.Yazi(26),
                AutoSize = true,
                ForeColor = i < _oyun.Kalan ? Tema.Vurgu : Tema.Kenarlik,
                Margin = new Padding(0),
            });
        }

        _durum.Text = $"{mesaj}\nKalan taş: {_oyun.Kalan}";
        _durum.ForeColor = renk ?? Tema.Metin;
        _birAl.Enabled = !_oyun.BittiMi;
        _ikiAl.Enabled = !_oyun.BittiMi && _oyun.Kalan >= 2;
    }
}
