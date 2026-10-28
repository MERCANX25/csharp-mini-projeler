using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.HesapMakinesi;

public class HesapMakinesiFormu : ProjeFormu
{
    private readonly NumericUpDown _sayi1;
    private readonly NumericUpDown _sayi2;
    private readonly Label _sonuc;

    public HesapMakinesiFormu()
        : base("Hesap Makinesi", "İki sayı gir ve bir işlem seç. Sıfıra bölme durumunda uyarı verir.")
    {
        _sayi1 = Ui.Sayi(-1_000_000, 1_000_000, 12, 150, ondalik: 2);
        _sayi2 = Ui.Sayi(-1_000_000, 1_000_000, 4, 150, ondalik: 2);
        Ekle(Ui.Alan("1. sayı:", _sayi1, 80));
        Ekle(Ui.Alan("2. sayı:", _sayi2, 80));

        var butonlar = Ui.Satir();
        foreach (var islem in Enum.GetValues<Islem>())
        {
            var buton = Ui.Buton(Hesap.Sembol(islem), (_, _) => Hesapla(islem), genislik: 56);
            buton.Font = Tema.Yazi(14, FontStyle.Bold);
            butonlar.Controls.Add(buton);
        }
        Ekle(butonlar);

        _sonuc = Ekle(Ui.Etiket("İşlem seç.", 16, kalin: true));
    }

    private void Hesapla(Islem islem)
    {
        string ifade = $"{_sayi1.Value:0.##} {Hesap.Sembol(islem)} {_sayi2.Value:0.##}";
        try
        {
            decimal sonuc = Hesap.Hesapla(_sayi1.Value, _sayi2.Value, islem);
            _sonuc.Text = $"{ifade} = {sonuc:0.####}";
            _sonuc.ForeColor = Tema.Metin;
        }
        catch (DivideByZeroException ex)
        {
            Ui.Durum(_sonuc, $"{ifade}: {ex.Message}", basarili: false);
        }
    }
}
