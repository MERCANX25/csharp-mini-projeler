using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.SayiTahmin;

public class SayiTahminFormu : ProjeFormu
{
    private readonly TahminOyunu _oyun = new();
    private readonly NumericUpDown _tahmin;
    private readonly Button _kontrol;
    private readonly Button _yeniOyun;
    private readonly Label _durum;
    private readonly Label _kalanHak;

    public SayiTahminFormu()
        : base("Sayı Tahmin", $"{TahminOyunu.EnKucuk} ile {TahminOyunu.EnBuyuk} arasında bir sayı tuttum. {TahminOyunu.BaslangicHakki} hakta bulabilir misin?")
    {
        _tahmin = Ui.Sayi(TahminOyunu.EnKucuk, TahminOyunu.EnBuyuk, TahminOyunu.EnKucuk, 90);
        _kontrol = Ui.Buton("Tahmin Et", (_, _) => TahminEt());
        _yeniOyun = Ui.Buton("Yeni Oyun", (_, _) => YeniOyun(), birincil: false);
        Ekle(Ui.Satir(_tahmin, _kontrol, _yeniOyun));

        _durum = Ekle(Ui.Etiket("", 11));
        _kalanHak = Ekle(Ui.Etiket("", kalin: true, renk: Tema.IkincilMetin));
        EkraniGuncelle("Yeni oyun başladı. Bol şans!");
    }

    private void TahminEt()
    {
        if (_oyun.BittiMi)
            return;

        int tahmin = (int)_tahmin.Value;
        var sonuc = _oyun.TahminEt(tahmin);
        string mesaj = sonuc switch
        {
            TahminSonucu.Dogru => $"Tebrikler! Tuttuğum sayı {tahmin} idi.",
            TahminSonucu.DahaBuyuk => $"{tahmin} değil, daha büyük bir sayı dene.",
            TahminSonucu.DahaKucuk => $"{tahmin} değil, daha küçük bir sayı dene.",
            _ => $"Hakkın bitti. Tuttuğum sayı {_oyun.GizliSayi} idi.",
        };
        EkraniGuncelle(mesaj);
        _durum.ForeColor = sonuc switch
        {
            TahminSonucu.Dogru => Tema.Basari,
            TahminSonucu.HakBitti => Tema.Hata,
            _ => Tema.Metin,
        };
        _tahmin.Focus();
        _tahmin.Select(0, _tahmin.Text.Length);
    }

    private void YeniOyun()
    {
        _oyun.YeniOyun();
        EkraniGuncelle("Yeni oyun başladı. Bol şans!");
        _tahmin.Focus();
    }

    private void EkraniGuncelle(string mesaj)
    {
        _durum.Text = mesaj;
        _durum.ForeColor = Tema.Metin;
        _kalanHak.Text = $"Kalan hak: {_oyun.KalanHak}";
        _kontrol.Enabled = !_oyun.BittiMi;
        AcceptButton = _oyun.BittiMi ? _yeniOyun : _kontrol;
    }
}
