using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.Kalitim;

public class KalitimFormu : ProjeFormu
{
    private record KisiTuru(string Ad, string EkAlan, Func<string, string, int, string, Kisi> Olustur)
    {
        public override string ToString() => Ad;
    }

    private static readonly KisiTuru[] Turler =
    [
        new("Öğrenci", "Bölüm:", (a, s, y, e) => new Ogrenci(a, s, y, e)),
        new("Öğretmen", "Branş:", (a, s, y, e) => new Ogretmen(a, s, y, e)),
        new("Personel", "Departman:", (a, s, y, e) => new Personel(a, s, y, e)),
        new("Hasta", "Tedavi bölümü:", (a, s, y, e) => new Hasta(a, s, y, e)),
    ];

    private readonly List<Kisi> _kisiler = [];
    private readonly ComboBox _tur;
    private readonly TextBox _ad;
    private readonly TextBox _soyad;
    private readonly NumericUpDown _yas;
    private readonly TextBox _ekAlan;
    private readonly Label _ekAlanEtiketi;
    private readonly ListBox _liste;
    private readonly Label _durum;

    public KalitimFormu()
        : base("Kalıtım", "Öğrenci, öğretmen, personel ve hasta sınıfları ortak Kisi sınıfından türer. Liste, her nesnenin kendi Tanit() metodunu çağırır.")
    {
        _tur = Ui.Secim(220, Turler);
        _ad = Ui.MetinKutusu();
        _soyad = Ui.MetinKutusu();
        _yas = Ui.Sayi(0, 120, 20);
        _ekAlan = Ui.MetinKutusu();
        Ekle(Ui.Alan("Tür:", _tur));
        Ekle(Ui.Alan("Ad:", _ad));
        Ekle(Ui.Alan("Soyad:", _soyad));
        Ekle(Ui.Alan("Yaş:", _yas));
        var ekSatir = Ekle(Ui.Alan("", _ekAlan));
        _ekAlanEtiketi = (Label)ekSatir.Controls[0];

        AcceptButton = Ekle(Ui.Buton("Listeye Ekle", (_, _) => KisiEkle()));
        _durum = Ekle(Ui.Etiket(""));
        _liste = Ekle(Ui.Liste(560, 150));

        _tur.SelectedIndexChanged += (_, _) => _ekAlanEtiketi.Text = ((KisiTuru)_tur.SelectedItem!).EkAlan;
        _ekAlanEtiketi.Text = Turler[0].EkAlan;

        // Örnek kayıtlar
        _kisiler.Add(new Ogrenci("Ayşe", "Yılmaz", 20, "Bilgisayar Mühendisliği"));
        _kisiler.Add(new Ogretmen("Mehmet", "Kara", 41, "Matematik"));
        ListeyiYenile();
    }

    private void KisiEkle()
    {
        if (string.IsNullOrWhiteSpace(_ekAlan.Text))
        {
            Ui.Durum(_durum, $"{_ekAlanEtiketi.Text.TrimEnd(':')} alanını doldur.", basarili: false);
            return;
        }

        try
        {
            var tur = (KisiTuru)_tur.SelectedItem!;
            var kisi = tur.Olustur(_ad.Text, _soyad.Text, (int)_yas.Value, _ekAlan.Text.Trim());
            _kisiler.Add(kisi);
            ListeyiYenile();
            Ui.Durum(_durum, $"{kisi.AdSoyad} eklendi.");
            _ad.Clear();
            _soyad.Clear();
            _ekAlan.Clear();
            _ad.Focus();
        }
        catch (ArgumentException ex)
        {
            Ui.Durum(_durum, ex.Message, basarili: false);
        }
    }

    private void ListeyiYenile()
    {
        _liste.Items.Clear();
        foreach (var kisi in _kisiler)
            _liste.Items.Add($"[{kisi.Tur}] {kisi.Tanit()}");
    }
}
