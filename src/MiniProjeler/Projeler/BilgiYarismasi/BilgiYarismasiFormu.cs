using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.BilgiYarismasi;

/// <summary>
/// Başlangıç ve soru ekranları aynı formda iki panel olarak durur;
/// biri gösterilirken diğeri gizlenir (sayfalar arası geçiş).
/// </summary>
public class BilgiYarismasiFormu : ProjeFormu
{
    private static readonly string[] Harfler = ["A", "B", "C", "D"];

    private Yarisma _yarisma = new(Yarisma.VarsayilanSorular);
    private readonly FlowLayoutPanel _baslangic;
    private readonly FlowLayoutPanel _soruEkrani;
    private readonly Label _baslangicMesaji;
    private readonly Label _ilerleme;
    private readonly Label _soruMetni;
    private readonly Button[] _siklar;
    private readonly Label _geriBildirim;

    public BilgiYarismasiFormu()
        : base("Bilgi Yarışması", $"{Yarisma.VarsayilanSorular.Count} soru, her doğru cevap {Yarisma.DogruPuani} puan.")
    {
        _baslangicMesaji = Ui.Etiket("Hazır olduğunda başla.", 11);
        _baslangic = Ekle(Ui.Dikey(_baslangicMesaji, Ui.Buton("Başla", (_, _) => Basla(), genislik: 160)));

        _ilerleme = Ui.Etiket("", kalin: true, renk: Tema.Vurgu);
        _soruMetni = Ui.Etiket("", 13, kalin: true, maksGenislik: 500);
        _siklar = new Button[Harfler.Length];
        var siklar = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Margin = new Padding(0, 8, 0, 8) };
        for (int i = 0; i < _siklar.Length; i++)
        {
            int sik = i;
            _siklar[i] = Ui.Buton("", (_, _) => Cevapla(sik), birincil: false, genislik: 240);
            _siklar[i].Height = 44;
            _siklar[i].TextAlign = ContentAlignment.MiddleLeft;
            siklar.Controls.Add(_siklar[i]);
        }
        _geriBildirim = Ui.Etiket("", 11);
        _soruEkrani = Ekle(Ui.Dikey(_ilerleme, _soruMetni, siklar, _geriBildirim));
        _soruEkrani.Visible = false;
    }

    private void Basla()
    {
        _yarisma = new Yarisma(Yarisma.VarsayilanSorular);
        _geriBildirim.Text = "";
        _baslangic.Visible = false;
        _soruEkrani.Visible = true;
        SoruyuGoster();
    }

    private void Cevapla(int sik)
    {
        var soru = _yarisma.MevcutSoru;
        if (_yarisma.Cevapla(sik))
            Ui.Durum(_geriBildirim, $"Doğru! Puan: {_yarisma.Puan}");
        else
            Ui.Durum(_geriBildirim, $"Yanlış. Doğru cevap: {Harfler[soru.DogruSik]}) {soru.Siklar[soru.DogruSik]}", basarili: false);

        if (_yarisma.BittiMi)
            Bitir();
        else
            SoruyuGoster();
    }

    private void SoruyuGoster()
    {
        var soru = _yarisma.MevcutSoru;
        _ilerleme.Text = $"Soru {_yarisma.SiraNo + 1} / {_yarisma.SoruSayisi}   ·   Puan: {_yarisma.Puan}";
        _soruMetni.Text = soru.Metin;
        for (int i = 0; i < _siklar.Length; i++)
            _siklar[i].Text = $"{Harfler[i]})  {soru.Siklar[i]}";
    }

    private void Bitir()
    {
        _soruEkrani.Visible = false;
        _baslangic.Visible = true;
        _baslangicMesaji.Text = $"Yarışma bitti! {_yarisma.SoruSayisi} sorudan {_yarisma.DogruSayisi} doğru, toplam {_yarisma.Puan} puan.";
        _baslangic.Controls.OfType<Button>().Single().Text = "Tekrar Oyna";
    }
}
