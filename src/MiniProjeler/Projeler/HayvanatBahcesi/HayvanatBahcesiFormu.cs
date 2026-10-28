using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.HayvanatBahcesi;

public class HayvanatBahcesiFormu : ProjeFormu
{
    private record HayvanTuru(string Ad, Func<string, int, Hayvan> Olustur)
    {
        public override string ToString() => Ad;
    }

    private static readonly HayvanTuru[] Turler =
    [
        new("Aslan", (a, y) => new Aslan(a, y)),
        new("Kaplan", (a, y) => new Kaplan(a, y)),
        new("Fil", (a, y) => new Fil(a, y)),
        new("Papağan", (a, y) => new Kus(a, y, ucabilir: true)),
        new("Penguen", (a, y) => new Kus(a, y, ucabilir: false)),
    ];

    private readonly List<Kafes> _kafesler = [new("Savana", 4), new("Orman", 3), new("Kuşhane", 5)];
    private readonly ComboBox _tur;
    private readonly TextBox _ad;
    private readonly NumericUpDown _yas;
    private readonly ComboBox _kafes;
    private readonly TreeView _agac;
    private readonly Label _durum;

    public HayvanatBahcesiFormu()
        : base("Hayvanat Bahçesi", "Hayvan soyut sınıf; Aslan ve Kaplan, Kedigiller üzerinden türer. Kafeslerin kapasitesi sınırlıdır.")
    {
        _tur = Ui.Secim(200, Turler);
        _ad = Ui.MetinKutusu(200);
        _yas = Ui.Sayi(0, 80, 3);
        _kafes = Ui.Secim(200, _kafesler.ToArray());
        Ekle(Ui.Alan("Tür:", _tur));
        Ekle(Ui.Alan("Ad:", _ad));
        Ekle(Ui.Alan("Yaş:", _yas));
        Ekle(Ui.Alan("Kafes:", _kafes));
        AcceptButton = Ekle(Ui.Buton("Hayvan Ekle", (_, _) => HayvanEkle()));
        _durum = Ekle(Ui.Etiket(""));
        _agac = Ekle(new TreeView { Size = new Size(600, 200), Font = Tema.Yazi(10), BorderStyle = BorderStyle.FixedSingle });

        _kafesler[0].Ekle(new Aslan("Simba", 5));
        _kafesler[1].Ekle(new Fil("Dumbo", 12));
        _kafesler[2].Ekle(new Kus("Maviş", 2, ucabilir: true));
        Yenile();
    }

    private void HayvanEkle()
    {
        var kafes = (Kafes)_kafes.SelectedItem!;
        try
        {
            var hayvan = ((HayvanTuru)_tur.SelectedItem!).Olustur(_ad.Text, (int)_yas.Value);
            kafes.Ekle(hayvan);
            Ui.Durum(_durum, $"{hayvan.Ad}, {kafes.Ad} kafesine eklendi.");
            _ad.Clear();
            Yenile();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Ui.Durum(_durum, ex.Message, basarili: false);
        }
    }

    private void Yenile()
    {
        int secili = _kafes.SelectedIndex;
        _kafes.Items.Clear();
        _kafes.Items.AddRange(_kafesler.ToArray());
        _kafes.SelectedIndex = secili;

        _agac.BeginUpdate();
        _agac.Nodes.Clear();
        foreach (var kafes in _kafesler)
        {
            var dugum = _agac.Nodes.Add(kafes.ToString());
            foreach (var hayvan in kafes.Hayvanlar)
                dugum.Nodes.Add(hayvan.ToString());
        }
        _agac.ExpandAll();
        _agac.EndUpdate();
    }
}
