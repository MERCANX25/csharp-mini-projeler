namespace MiniProjeler.Ortak;

/// <summary>Kontrolleri tek tip görünümle oluşturan yardımcılar.</summary>
public static class Ui
{
    public static Label Etiket(string metin, float boyut = 10, bool kalin = false, Color? renk = null, int maksGenislik = 0) => new()
    {
        Text = metin,
        AutoSize = true,
        MaximumSize = new Size(maksGenislik, 0),
        Font = Tema.Yazi(boyut, kalin ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = renk ?? Tema.Metin,
        Margin = new Padding(0, 4, 0, 4),
    };

    public static Button Buton(string metin, EventHandler tiklama, bool birincil = true, int genislik = 0)
    {
        var buton = new Button
        {
            Text = metin,
            AutoSize = genislik == 0,
            Width = genislik == 0 ? 75 : genislik,
            Height = 36,
            Padding = new Padding(10, 0, 10, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = Tema.Yazi(10, birincil ? FontStyle.Bold : FontStyle.Regular),
            BackColor = birincil ? Tema.Vurgu : Tema.Kart,
            ForeColor = birincil ? Color.White : Tema.Metin,
            Margin = new Padding(0, 4, 8, 4),
        };
        buton.FlatAppearance.BorderSize = birincil ? 0 : 1;
        buton.FlatAppearance.BorderColor = Tema.Kenarlik;
        buton.Click += tiklama;
        return buton;
    }

    public static TextBox MetinKutusu(int genislik = 220, string ipucu = "", bool sifre = false) => new()
    {
        Width = genislik,
        PlaceholderText = ipucu,
        UseSystemPasswordChar = sifre,
        Font = Tema.Yazi(11),
        Margin = new Padding(0, 4, 8, 4),
    };

    public static NumericUpDown Sayi(decimal min, decimal max, decimal deger, int genislik = 100, int ondalik = 0) => new()
    {
        Minimum = min,
        Maximum = max,
        Value = deger,
        DecimalPlaces = ondalik,
        Width = genislik,
        Font = Tema.Yazi(11),
        TextAlign = HorizontalAlignment.Center,
        Margin = new Padding(0, 4, 8, 4),
    };

    public static ComboBox Secim(int genislik, params object[] secenekler)
    {
        var kutu = new ComboBox
        {
            Width = genislik,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Tema.Yazi(11),
            Margin = new Padding(0, 4, 8, 4),
        };
        kutu.Items.AddRange(secenekler);
        if (kutu.Items.Count > 0)
            kutu.SelectedIndex = 0;
        return kutu;
    }

    public static ListBox Liste(int genislik, int yukseklik) => new()
    {
        Width = genislik,
        Height = yukseklik,
        Font = Tema.Yazi(10),
        BorderStyle = BorderStyle.FixedSingle,
        IntegralHeight = false,
        HorizontalScrollbar = true,
        Margin = new Padding(0, 4, 0, 4),
    };

    /// <summary>Kontrolleri yan yana dizen satır.</summary>
    public static FlowLayoutPanel Satir(params Control[] kontroller)
    {
        var satir = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0),
        };
        foreach (var etiket in kontroller.OfType<Label>().Where(l => l.AutoSize))
            etiket.Margin = new Padding(0, 10, 8, 0); // 36 px yüksekliğindeki kutularla aynı hizaya gelsin
        satir.Controls.AddRange(kontroller);
        return satir;
    }

    /// <summary>Kontrolleri alt alta dizen panel.</summary>
    public static FlowLayoutPanel Dikey(params Control[] kontroller)
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.TopDown,
            Margin = new Padding(0),
        };
        panel.Controls.AddRange(kontroller);
        return panel;
    }

    /// <summary>Etiket + kontrol çifti, formlardaki alan satırları için.</summary>
    public static FlowLayoutPanel Alan(string etiket, Control kontrol, int etiketGenisligi = 110)
    {
        var yazi = Etiket(etiket, renk: Tema.IkincilMetin);
        yazi.AutoSize = false;
        yazi.Size = new Size(etiketGenisligi, kontrol.Height + 8);
        yazi.TextAlign = ContentAlignment.MiddleLeft;
        return Satir(yazi, kontrol);
    }

    public static void Durum(Label etiket, string mesaj, bool basarili = true)
    {
        etiket.Text = mesaj;
        etiket.ForeColor = basarili ? Tema.Basari : Tema.Hata;
    }
}
