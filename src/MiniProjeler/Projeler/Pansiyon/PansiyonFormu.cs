using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.Pansiyon;

public class PansiyonFormu : ProjeFormu
{
    private static readonly Color MusaitRenk = Color.FromArgb(220, 252, 231);
    private static readonly Color DoluRenk = Color.FromArgb(254, 226, 226);

    private readonly PansiyonYonetimi _pansiyon = new();
    private readonly DateTimePicker _giris;
    private readonly DateTimePicker _cikis;
    private readonly TextBox _misafir;
    private readonly FlowLayoutPanel _odalar;
    private readonly Label _ozet;
    private readonly ListBox _liste;
    private Oda? _seciliOda;

    public PansiyonFormu()
        : base("Pansiyon", "Tarihleri seç; yeşil odalar müsait, kırmızılar dolu. Ücret gece sayısına göre hesaplanır.")
    {
        var bugun = DateTime.Today;
        _giris = new DateTimePicker { Value = bugun, Width = 150, Format = DateTimePickerFormat.Short, Font = Tema.Yazi(10) };
        _cikis = new DateTimePicker { Value = bugun.AddDays(2), Width = 150, Format = DateTimePickerFormat.Short, Font = Tema.Yazi(10) };
        Ekle(Ui.Satir(Ui.Etiket("Giriş:", renk: Tema.IkincilMetin), _giris, Ui.Etiket("Çıkış:", renk: Tema.IkincilMetin), _cikis));

        _odalar = Ekle(new FlowLayoutPanel { Size = new Size(540, 112), Margin = new Padding(0, 8, 0, 4) });
        _misafir = Ui.MetinKutusu(220, "Misafir adı soyadı");
        var rezervasyonButonu = Ui.Buton("Rezervasyon Yap", (_, _) => RezervasyonYap());
        Ekle(Ui.Satir(_misafir, rezervasyonButonu));
        AcceptButton = rezervasyonButonu;
        _ozet = Ekle(Ui.Etiket("", 11, maksGenislik: 540));
        Ekle(Ui.Etiket("Rezervasyonlar", kalin: true));
        _liste = Ekle(Ui.Liste(540, 110));

        _giris.ValueChanged += (_, _) => Yenile();
        _cikis.ValueChanged += (_, _) => Yenile();

        var giris = DateOnly.FromDateTime(bugun);
        _pansiyon.RezervasyonYap(_pansiyon.Odalar[1], "Elif Şahin", giris, giris.AddDays(3));
        _pansiyon.RezervasyonYap(_pansiyon.Odalar[6], "Can Öztürk", giris.AddDays(1), giris.AddDays(4));
        Yenile();
    }

    private DateOnly Giris => DateOnly.FromDateTime(_giris.Value);
    private DateOnly Cikis => DateOnly.FromDateTime(_cikis.Value);

    private void RezervasyonYap()
    {
        if (_seciliOda is null)
        {
            Ui.Durum(_ozet, "Önce müsait bir oda seç.", basarili: false);
            return;
        }
        try
        {
            var r = _pansiyon.RezervasyonYap(_seciliOda, _misafir.Text, Giris, Cikis);
            _seciliOda = null;
            _misafir.Clear();
            Yenile();
            Ui.Durum(_ozet, $"{r.Misafir} için {r.Oda.No} numaralı oda ayrıldı: {r.GeceSayisi} gece, {r.Ucret:N0} ₺.");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Ui.Durum(_ozet, ex.Message, basarili: false);
        }
    }

    private void Yenile()
    {
        bool gecerli = Cikis > Giris;
        _odalar.Controls.Clear();
        foreach (var oda in _pansiyon.Odalar)
        {
            bool musait = gecerli && _pansiyon.MusaitMi(oda, Giris, Cikis);
            if (!musait && oda == _seciliOda)
                _seciliOda = null;

            var buton = Ui.Buton($"{oda.No}\n{oda.GecelikUcret:N0} ₺", (_, _) => { _seciliOda = oda; Yenile(); }, birincil: false, genislik: 82);
            buton.Height = 50;
            buton.Font = Tema.Yazi(9, FontStyle.Bold);
            buton.Enabled = musait;
            buton.BackColor = oda == _seciliOda ? Tema.Vurgu : musait ? MusaitRenk : DoluRenk;
            buton.ForeColor = oda == _seciliOda ? Color.White : Tema.Metin;
            _odalar.Controls.Add(buton);
        }

        if (!gecerli)
            Ui.Durum(_ozet, "Çıkış tarihi giriş tarihinden sonra olmalı.", basarili: false);
        else if (_seciliOda is Oda oda)
        {
            int gece = Cikis.DayNumber - Giris.DayNumber;
            _ozet.Text = $"Seçilen oda: {oda.No} · {gece} gece × {oda.GecelikUcret:N0} ₺ = {gece * oda.GecelikUcret:N0} ₺";
            _ozet.ForeColor = Tema.Metin;
        }
        else
        {
            _ozet.Text = "Bir oda seç.";
            _ozet.ForeColor = Tema.IkincilMetin;
        }

        _liste.Items.Clear();
        foreach (var r in _pansiyon.Rezervasyonlar.OrderBy(r => r.Giris))
            _liste.Items.Add($"Oda {r.Oda.No}  ·  {r.Misafir}  ·  {r.Giris:dd.MM} → {r.Cikis:dd.MM}  ·  {r.GeceSayisi} gece  ·  {r.Ucret:N0} ₺");
    }
}
