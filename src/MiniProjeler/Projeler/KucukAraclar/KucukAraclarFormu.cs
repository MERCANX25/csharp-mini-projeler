using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.KucukAraclar;

/// <summary>İlk derslerdeki küçük alıştırmalar, her biri ayrı bir sekmede.</summary>
public class KucukAraclarFormu : ProjeFormu
{
    public KucukAraclarFormu()
        : base("Küçük Araçlar", "Tek/çift kontrolü, Fibonacci serisi, metni tersine çevirme ve sayaç.")
    {
        var sekmeler = Ekle(new TabControl { Size = new Size(500, 320), Font = Tema.Yazi(10) });
        sekmeler.TabPages.Add(Sekme("Tek / Çift", TekCiftSekmesi()));
        sekmeler.TabPages.Add(Sekme("Fibonacci", FibonacciSekmesi()));
        sekmeler.TabPages.Add(Sekme("Ters Metin", TersMetinSekmesi()));
        sekmeler.TabPages.Add(Sekme("Sayaç", SayacSekmesi()));
    }

    private static TabPage Sekme(string baslik, params Control[] kontroller)
    {
        var icerik = Ui.Dikey(kontroller);
        icerik.Location = new Point(16, 16);
        var sekme = new TabPage(baslik) { BackColor = Tema.Kart };
        sekme.Controls.Add(icerik);
        return sekme;
    }

    private static Control[] TekCiftSekmesi()
    {
        var sayi = Ui.Sayi(-1_000_000, 1_000_000, 7, 140);
        var sonuc = Ui.Etiket("", 14, kalin: true);
        void Guncelle() => sonuc.Text = $"{sayi.Value} bir {(Araclar.CiftMi((long)sayi.Value) ? "çift" : "tek")} sayıdır.";
        sayi.ValueChanged += (_, _) => Guncelle();
        Guncelle();
        return [Ui.Alan("Sayı:", sayi, 60), sonuc];
    }

    private static Control[] FibonacciSekmesi()
    {
        var adet = Ui.Sayi(1, 90, 10, 80);
        var liste = Ui.Liste(440, 190);
        void Guncelle()
        {
            liste.BeginUpdate();
            liste.Items.Clear();
            int sira = 1;
            foreach (var terim in Araclar.Fibonacci((int)adet.Value))
                liste.Items.Add($"{sira++,3}.  {terim:N0}");
            liste.EndUpdate();
        }
        adet.ValueChanged += (_, _) => Guncelle();
        Guncelle();
        return [Ui.Alan("Terim sayısı:", adet), liste];
    }

    private static Control[] TersMetinSekmesi()
    {
        var giris = Ui.MetinKutusu(440, "Bir kelime ya da cümle yaz");
        var ters = Ui.Etiket("", 14, kalin: true, maksGenislik: 440);
        var palindrom = Ui.Etiket("", renk: Tema.Basari);
        giris.TextChanged += (_, _) =>
        {
            ters.Text = Araclar.TersCevir(giris.Text);
            palindrom.Text = Araclar.PalindromMu(giris.Text) ? "Bu bir palindrom: tersten de aynı okunuyor!" : "";
        };
        giris.Text = "Ey Edip Adana'da pide ye";
        return [giris, Ui.Etiket("Tersi:", renk: Tema.IkincilMetin), ters, palindrom];
    }

    private static Control[] SayacSekmesi()
    {
        int deger = 0;
        var gosterge = Ui.Etiket("0", 32, kalin: true, renk: Tema.Vurgu);
        var miktar = Ui.Sayi(1, 100, 1, 80);
        void Ayarla(int yeniDeger)
        {
            deger = yeniDeger;
            gosterge.Text = deger.ToString();
        }
        return
        [
            gosterge,
            Ui.Alan("Adım:", miktar, 60),
            Ui.Satir(
                Ui.Buton("− Azalt", (_, _) => Ayarla(deger - (int)miktar.Value), birincil: false),
                Ui.Buton("+ Arttır", (_, _) => Ayarla(deger + (int)miktar.Value)),
                Ui.Buton("Sıfırla", (_, _) => Ayarla(0), birincil: false)),
        ];
    }
}
