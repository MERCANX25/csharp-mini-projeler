using Microsoft.Web.WebView2.WinForms;
using MiniProjeler.Ortak;

namespace MiniProjeler.Projeler.WebTarayici;

/// <summary>
/// Eski WebBrowser kontrolü Internet Explorer motorunu kullanıyordu ve artık
/// çoğu siteyi açamıyor; bu yüzden Edge tabanlı WebView2 kullanılıyor.
/// </summary>
public class WebTarayiciFormu : ProjeFormu
{
    private readonly TextBox _adres;
    private readonly Button _geri;
    private readonly Button _ileri;
    private readonly WebView2 _tarayici;
    private readonly Label _durum;

    public WebTarayiciFormu()
        : base("Web Tarayıcı", "Adres yaz ya da arama yap. Geri, ileri, yenile ve ana sayfa düğmeleri çalışır.")
    {
        _geri = KucukButon("←", (_, _) => _tarayici!.GoBack());
        _ileri = KucukButon("→", (_, _) => _tarayici!.GoForward());
        var yenile = KucukButon("⟳", (_, _) => _tarayici!.Reload());
        var anaSayfa = KucukButon("⌂", (_, _) => Git(Adres.AnaSayfa));
        _adres = Ui.MetinKutusu(560, "Adres yaz ya da ara");
        var git = Ui.Buton("Git", (_, _) => Git(_adres.Text));
        AcceptButton = git;
        Ekle(Ui.Satir(_geri, _ileri, yenile, anaSayfa, _adres, git));

        _tarayici = Ekle(new WebView2 { Size = new Size(860, 480), Margin = new Padding(0, 8, 0, 4) });
        _durum = Ekle(Ui.Etiket("", renk: Tema.IkincilMetin));

        _tarayici.NavigationStarting += (_, e) => _durum.Text = "Yükleniyor: " + e.Uri;
        _tarayici.NavigationCompleted += (_, e) =>
        {
            _durum.Text = e.IsSuccess ? "Hazır" : $"Sayfa açılamadı ({e.WebErrorStatus})";
            ButonlariGuncelle();
        };
        _tarayici.SourceChanged += (_, _) => _adres.Text = _tarayici.Source?.ToString();
        Shown += async (_, _) => await Baslat();
    }

    private static Button KucukButon(string metin, EventHandler tiklama)
    {
        var buton = Ui.Buton(metin, tiklama, birincil: false, genislik: 40);
        buton.Font = Tema.Yazi(12);
        buton.Padding = Padding.Empty;
        return buton;
    }

    private async Task Baslat()
    {
        try
        {
            await _tarayici.EnsureCoreWebView2Async();
            Git(Adres.AnaSayfa);
        }
        catch (Exception ex) when (ex is Microsoft.Web.WebView2.Core.WebView2RuntimeNotFoundException)
        {
            Ui.Durum(_durum, "WebView2 Runtime bulunamadı. Microsoft'un sitesinden yükleyebilirsin.", basarili: false);
        }
        ButonlariGuncelle();
    }

    private void Git(string girdi)
    {
        if (_tarayici.CoreWebView2 is null)
            return;
        _tarayici.CoreWebView2.Navigate(Adres.Cozumle(girdi).ToString());
    }

    private void ButonlariGuncelle()
    {
        _geri.Enabled = _tarayici.CanGoBack;
        _ileri.Enabled = _tarayici.CanGoForward;
    }
}
