using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.AracSecimi;

public class AracSecimiFormu : ProjeFormu
{
    private readonly ComboBox _marka;
    private readonly ComboBox _motor;
    private readonly ComboBox _renk;
    private readonly Label _ozet;

    public AracSecimiFormu()
        : base("Araç Yapılandırıcı", "Marka seçince motor ve renk seçenekleri o markaya göre değişir.")
    {
        _marka = Ui.Secim(260, AracKatalogu.Modeller.Select(m => (object)m.Marka).ToArray());
        _motor = Ui.Secim(260);
        _renk = Ui.Secim(260);
        Ekle(Ui.Alan("Marka:", _marka));
        Ekle(Ui.Alan("Motor:", _motor));
        Ekle(Ui.Alan("Renk:", _renk));
        _ozet = Ekle(Ui.Etiket("", 12, kalin: true, renk: Tema.Vurgu));

        _marka.SelectedIndexChanged += (_, _) => SecenekleriDoldur();
        _motor.SelectedIndexChanged += (_, _) => OzetiGuncelle();
        _renk.SelectedIndexChanged += (_, _) => OzetiGuncelle();
        SecenekleriDoldur();
    }

    private void SecenekleriDoldur()
    {
        var model = AracKatalogu.Bul((string)_marka.SelectedItem!);
        Doldur(_motor, model.Motorlar);
        Doldur(_renk, model.Renkler);
        OzetiGuncelle();
    }

    private static void Doldur(ComboBox kutu, string[] secenekler)
    {
        kutu.Items.Clear();
        kutu.Items.AddRange(secenekler);
        kutu.SelectedIndex = 0;
    }

    private void OzetiGuncelle()
    {
        if (_motor.SelectedItem is string motor && _renk.SelectedItem is string renk)
            _ozet.Text = "Seçiminiz: " + AracKatalogu.Ozet((string)_marka.SelectedItem!, motor, renk);
    }
}
