using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.KullaniciGirisi;

public class GirisFormu : ProjeFormu
{
    private readonly KullaniciDeposu _depo;
    private readonly TabControl _sekmeler;
    private readonly FlowLayoutPanel _hosgeldin;
    private readonly Label _hosgeldinMesaji;

    public GirisFormu() : this(new KullaniciDeposu(KullaniciDeposu.VarsayilanDosya))
    {
    }

    public GirisFormu(KullaniciDeposu depo)
        : base("Kullanıcı Girişi", $"Şifreler hash'lenerek saklanır, düz metin olarak hiçbir yerde durmaz. {KullaniciDeposu.EnFazlaHataliDeneme} hatalı denemede hesap kilitlenir.")
    {
        _depo = depo;
        _sekmeler = Ekle(new TabControl { Size = new Size(460, 290), Font = Tema.Yazi(10) });
        _sekmeler.TabPages.Add(GirisSekmesi());
        _sekmeler.TabPages.Add(KayitSekmesi());
        _sekmeler.TabPages.Add(SifreDegistirSekmesi());

        _hosgeldinMesaji = Ui.Etiket("", 14, kalin: true);
        _hosgeldin = Ekle(Ui.Dikey(_hosgeldinMesaji, Ui.Buton("Çıkış Yap", (_, _) => CikisYap(), birincil: false)));
        _hosgeldin.Visible = false;

        // Henüz kimse kayıtlı değilse kayıt sekmesiyle başla.
        if (_depo.KullaniciSayisi == 0)
            _sekmeler.SelectedIndex = 1;
    }

    private TabPage GirisSekmesi()
    {
        var ad = Ui.MetinKutusu();
        var sifre = Ui.MetinKutusu(sifre: true);
        var durum = Ui.Etiket("", maksGenislik: 380);
        var buton = Ui.Buton("Giriş Yap", (_, _) =>
        {
            switch (_depo.GirisYap(ad.Text, sifre.Text))
            {
                case GirisSonucu.Basarili:
                    sifre.Clear();
                    durum.Text = "";
                    GirisBasarili(ad.Text.Trim());
                    break;
                case GirisSonucu.HesapKilitli:
                    Ui.Durum(durum, "Çok fazla hatalı deneme, hesap kilitlendi.", basarili: false);
                    break;
                default:
                    int kalan = _depo.KalanHak(ad.Text);
                    Ui.Durum(durum, _depo.VarMi(ad.Text) ? $"Kullanıcı adı veya şifre hatalı. Kalan hak: {kalan}" : "Kullanıcı adı veya şifre hatalı.", basarili: false);
                    break;
            }
        });
        return Sekme("Giriş", buton, Ui.Alan("Kullanıcı adı:", ad), Ui.Alan("Şifre:", sifre), buton, durum);
    }

    private TabPage KayitSekmesi()
    {
        var ad = Ui.MetinKutusu();
        var sifre = Ui.MetinKutusu(sifre: true);
        var tekrar = Ui.MetinKutusu(sifre: true);
        var durum = Ui.Etiket($"Şifre en az {KullaniciDeposu.EnKisaSifre} karakter, harf ve rakam içermeli.", renk: Tema.IkincilMetin, maksGenislik: 380);
        var buton = Ui.Buton("Kayıt Ol", (_, _) =>
        {
            if (sifre.Text != tekrar.Text)
            {
                Ui.Durum(durum, "Şifreler eşleşmiyor.", basarili: false);
                return;
            }
            try
            {
                _depo.KayitOl(ad.Text, sifre.Text);
                Ui.Durum(durum, $"{ad.Text.Trim()} kaydedildi, şimdi giriş yapabilirsin.");
                sifre.Clear();
                tekrar.Clear();
            }
            catch (ArgumentException ex)
            {
                Ui.Durum(durum, ex.Message, basarili: false);
            }
        });
        return Sekme("Kayıt Ol", buton, Ui.Alan("Kullanıcı adı:", ad), Ui.Alan("Şifre:", sifre), Ui.Alan("Şifre tekrar:", tekrar), buton, durum);
    }

    private TabPage SifreDegistirSekmesi()
    {
        var ad = Ui.MetinKutusu();
        var eski = Ui.MetinKutusu(sifre: true);
        var yeni = Ui.MetinKutusu(sifre: true);
        var durum = Ui.Etiket("", maksGenislik: 380);
        var buton = Ui.Buton("Şifreyi Değiştir", (_, _) =>
        {
            try
            {
                _depo.SifreDegistir(ad.Text, eski.Text, yeni.Text);
                Ui.Durum(durum, "Şifre değiştirildi.");
                eski.Clear();
                yeni.Clear();
            }
            catch (Exception ex) when (ex is ArgumentException or UnauthorizedAccessException)
            {
                Ui.Durum(durum, ex.Message, basarili: false);
            }
        });
        return Sekme("Şifre Değiştir", buton, Ui.Alan("Kullanıcı adı:", ad), Ui.Alan("Mevcut şifre:", eski), Ui.Alan("Yeni şifre:", yeni), buton, durum);
    }

    private TabPage Sekme(string baslik, Button varsayilanButon, params Control[] kontroller)
    {
        var icerik = Ui.Dikey(kontroller);
        icerik.Location = new Point(16, 12);
        var sekme = new TabPage(baslik) { BackColor = Tema.Kart };
        sekme.Controls.Add(icerik);
        // Enter tuşu hangi sekmedeysek onun butonunu tetiklesin.
        sekme.Enter += (_, _) => AcceptButton = varsayilanButon;
        return sekme;
    }

    private void GirisBasarili(string kullaniciAdi)
    {
        _hosgeldinMesaji.Text = $"Hoş geldin, {kullaniciAdi}! 👋";
        _sekmeler.Visible = false;
        _hosgeldin.Visible = true;
    }

    private void CikisYap()
    {
        _hosgeldin.Visible = false;
        _sekmeler.Visible = true;
        _sekmeler.SelectedIndex = 0;
    }
}
