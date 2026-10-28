using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.AracKiralama;

public class AracKiralamaFormu : ProjeFormu
{
    private readonly KiralamaServisi _servis = new();
    private readonly ListView _araclar;
    private readonly ComboBox _musteri;
    private readonly ListBox _gecmis;
    private readonly Label _durum;

    public AracKiralamaFormu()
        : base("Araç Kiralama", "Araç ve müşteri ekle, listeden araç seçip kirala ya da iade al. Tüm hareketler geçmişte tutulur.")
    {
        var marka = Ui.MetinKutusu(120, "Marka");
        var model = Ui.MetinKutusu(120, "Model");
        var plaka = Ui.MetinKutusu(120, "Plaka");
        Ekle(Ui.Satir(marka, model, plaka, Ui.Buton("Araç Ekle", (_, _) => Dene(() =>
        {
            var arac = _servis.AracEkle(marka.Text, model.Text, plaka.Text);
            marka.Clear(); model.Clear(); plaka.Clear();
            return $"{arac} eklendi.";
        }), birincil: false)));

        var ad = Ui.MetinKutusu(120, "Ad");
        var soyad = Ui.MetinKutusu(120, "Soyad");
        Ekle(Ui.Satir(ad, soyad, Ui.Buton("Müşteri Ekle", (_, _) => Dene(() =>
        {
            var musteri = _servis.MusteriEkle(ad.Text, soyad.Text);
            ad.Clear(); soyad.Clear();
            return $"{musteri} müşteri olarak eklendi.";
        }), birincil: false)));

        _araclar = Ekle(new ListView
        {
            View = View.Details,
            FullRowSelect = true,
            MultiSelect = false,
            HideSelection = false,
            Size = new Size(540, 150),
            Font = Tema.Yazi(10),
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            Margin = new Padding(0, 8, 0, 4),
        });
        _araclar.Columns.Add("Plaka", 110);
        _araclar.Columns.Add("Marka", 140);
        _araclar.Columns.Add("Model", 150);
        _araclar.Columns.Add("Durum", 110);

        _musteri = Ui.Secim(200);
        Ekle(Ui.Satir(
            Ui.Etiket("Müşteri:", renk: Tema.IkincilMetin),
            _musteri,
            Ui.Buton("Kirala", (_, _) => Dene(Kirala)),
            Ui.Buton("İade Al", (_, _) => Dene(IadeAl), birincil: false)));

        _durum = Ekle(Ui.Etiket(""));
        Ekle(Ui.Etiket("Kiralama geçmişi", kalin: true));
        _gecmis = Ekle(Ui.Liste(540, 110));

        _servis.AracEkle("Fiat", "Egea", "34 ABC 123");
        _servis.AracEkle("Toyota", "Corolla", "06 XYZ 42");
        _servis.AracEkle("Renault", "Clio", "35 KLM 7");
        _servis.MusteriEkle("Ali", "Demir");
        _servis.MusteriEkle("Zeynep", "Kaya");
        _servis.Kirala(_servis.Araclar[1], _servis.Musteriler[0], DateTime.Now.AddDays(-2));
        Yenile();

        // İlk kutu odaklı açılırsa "Marka" ipucu görünmüyor; odağı listeye veriyoruz.
        Shown += (_, _) => ActiveControl = _araclar;
    }

    private Arac SeciliArac() =>
        _araclar.SelectedIndices.Count > 0
            ? _servis.Araclar[_araclar.SelectedIndices[0]]
            : throw new InvalidOperationException("Önce listeden bir araç seç.");

    private string Kirala()
    {
        var arac = SeciliArac();
        var musteri = _musteri.SelectedItem as Musteri ?? throw new InvalidOperationException("Önce müşteri ekle.");
        _servis.Kirala(arac, musteri, DateTime.Now);
        return $"{arac}, {musteri} adına kiralandı.";
    }

    private string IadeAl()
    {
        var arac = SeciliArac();
        _servis.IadeEt(arac, DateTime.Now);
        return $"{arac} iade alındı.";
    }

    /// <summary>İşlemi çalıştırır; hata olursa mesajı kırmızı gösterir.</summary>
    private void Dene(Func<string> islem)
    {
        try
        {
            Ui.Durum(_durum, islem());
            Yenile();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Ui.Durum(_durum, ex.Message, basarili: false);
        }
    }

    private void Yenile()
    {
        int secili = _araclar.SelectedIndices.Count > 0 ? _araclar.SelectedIndices[0] : -1;
        _araclar.Items.Clear();
        foreach (var a in _servis.Araclar)
        {
            var satir = new ListViewItem([a.Plaka, a.Marka, a.Model, a.KiradaMi ? "Kirada" : "Müsait"]);
            satir.UseItemStyleForSubItems = false;
            satir.SubItems[3].ForeColor = a.KiradaMi ? Tema.Hata : Tema.Basari;
            _araclar.Items.Add(satir);
        }
        if (secili >= 0)
            _araclar.Items[secili].Selected = true;

        var seciliMusteri = _musteri.SelectedItem;
        _musteri.Items.Clear();
        _musteri.Items.AddRange(_servis.Musteriler.ToArray());
        _musteri.SelectedItem = seciliMusteri ?? _servis.Musteriler.FirstOrDefault();
        if (_musteri.SelectedIndex < 0 && _musteri.Items.Count > 0)
            _musteri.SelectedIndex = _musteri.Items.Count - 1;

        _gecmis.Items.Clear();
        foreach (var k in _servis.Gecmis.Reverse())
        {
            string bitis = k.Bitis is DateTime b ? $"iade {b:dd.MM HH:mm}" : "devam ediyor";
            _gecmis.Items.Add($"{k.Baslangic:dd.MM HH:mm}  {k.Musteri}  →  {k.Arac}  ({bitis})");
        }
    }
}
