using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.AlisverisSepeti;

public class AlisverisSepetiFormu : ProjeFormu
{
    private record UrunTuru(string Ad, Func<string, decimal, Urun> Olustur)
    {
        public override string ToString() => Ad;
    }

    private static readonly UrunTuru[] Turler =
    [
        new("Gıda (%1)", (a, f) => new Gida(a, f)),
        new("Kitap (%10)", (a, f) => new Kitap(a, f)),
        new("Tekstil (%10)", (a, f) => new Tekstil(a, f)),
        new("Elektronik (%20)", (a, f) => new Elektronik(a, f)),
    ];

    private readonly Sepet _sepet = new();
    private readonly ComboBox _tur;
    private readonly TextBox _ad;
    private readonly NumericUpDown _fiyat;
    private readonly ListView _liste;
    private readonly Label _toplam;
    private readonly Label _durum;

    public AlisverisSepetiFormu()
        : base("Alışveriş Sepeti", "Her ürün türü KDV oranını kendisi hesaplar; sepet sadece Urun sınıfını tanır. (Oranlar örnektir.)")
    {
        _tur = Ui.Secim(180, Turler);
        _ad = Ui.MetinKutusu(180, "Ürün adı");
        _fiyat = Ui.Sayi(1, 1_000_000, 100, 110, ondalik: 2);
        Ekle(Ui.Satir(_tur, _ad, _fiyat));
        var ekleButonu = Ui.Buton("Sepete Ekle", (_, _) => UrunEkle());
        Ekle(Ui.Satir(ekleButonu, Ui.Buton("Seçileni Çıkar", (_, _) => SeciliyiCikar(), birincil: false)));
        AcceptButton = ekleButonu;
        _durum = Ekle(Ui.Etiket(""));

        _liste = Ekle(new ListView
        {
            View = View.Details,
            FullRowSelect = true,
            Size = new Size(520, 180),
            Font = Tema.Yazi(10),
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
        });
        _liste.Columns.Add("Ürün", 170);
        _liste.Columns.Add("Kategori", 100);
        _liste.Columns.Add("Fiyat", 80, HorizontalAlignment.Right);
        _liste.Columns.Add("KDV", 70, HorizontalAlignment.Right);
        _liste.Columns.Add("Toplam", 90, HorizontalAlignment.Right);

        _toplam = Ekle(Ui.Etiket("", 12, kalin: true));

        _sepet.Ekle(new Gida("Ekmek", 15));
        _sepet.Ekle(new Kitap("C# Programlama", 320));
        _sepet.Ekle(new Elektronik("Kulaklık", 1200));
        Yenile();
    }

    private void UrunEkle()
    {
        try
        {
            var tur = (UrunTuru)_tur.SelectedItem!;
            var urun = tur.Olustur(_ad.Text, _fiyat.Value);
            _sepet.Ekle(urun);
            Ui.Durum(_durum, $"{urun.Ad} sepete eklendi.");
            _ad.Clear();
            Yenile();
        }
        catch (ArgumentException ex)
        {
            Ui.Durum(_durum, ex.Message, basarili: false);
        }
    }

    private void SeciliyiCikar()
    {
        if (_liste.SelectedIndices.Count == 0)
        {
            Ui.Durum(_durum, "Önce listeden bir ürün seç.", basarili: false);
            return;
        }
        _sepet.Cikar(_liste.SelectedIndices[0]);
        Yenile();
    }

    private void Yenile()
    {
        _liste.Items.Clear();
        foreach (var u in _sepet.Urunler)
            _liste.Items.Add(new ListViewItem([u.Ad, u.Kategori, $"{u.Fiyat:N2}", $"{u.Kdv:N2}", $"{u.KdvliFiyat:N2}"]));

        _toplam.Text = $"Ara toplam: {_sepet.AraToplam:N2} ₺    KDV: {_sepet.KdvToplami:N2} ₺    Genel toplam: {_sepet.GenelToplam:N2} ₺";
    }
}
