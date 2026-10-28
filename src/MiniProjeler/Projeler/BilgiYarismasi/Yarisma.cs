namespace MiniProjeler.Projeler.BilgiYarismasi;

public record Soru(string Metin, string[] Siklar, int DogruSik);

public class Yarisma
{
    public const int DogruPuani = 10;

    private readonly IReadOnlyList<Soru> _sorular;

    public Yarisma(IReadOnlyList<Soru> sorular)
    {
        if (sorular.Count == 0)
            throw new ArgumentException("En az bir soru gerekli.", nameof(sorular));
        _sorular = sorular;
    }

    public int SoruSayisi => _sorular.Count;
    public int SiraNo { get; private set; }
    public int DogruSayisi { get; private set; }
    public int Puan => DogruSayisi * DogruPuani;
    public bool BittiMi => SiraNo >= _sorular.Count;
    public Soru MevcutSoru => BittiMi ? throw new InvalidOperationException("Yarışma bitti.") : _sorular[SiraNo];

    /// <summary>Cevabı değerlendirir ve sonraki soruya geçer. Doğruysa true döner.</summary>
    public bool Cevapla(int sik)
    {
        bool dogru = MevcutSoru.DogruSik == sik;
        if (dogru)
            DogruSayisi++;
        SiraNo++;
        return dogru;
    }

    public static IReadOnlyList<Soru> VarsayilanSorular { get; } =
    [
        new("C#'ta tam sayı tutan temel veri tipi hangisidir?", ["string", "int", "bool", "char"], 1),
        new("Bir sınıfın başka bir sınıftan özellik almasına ne denir?", ["Kapsülleme", "Kalıtım", "Döngü", "Dizi"], 1),
        new("Windows Forms'ta butona tıklanınca çalışan olay hangisidir?", ["Load", "TextChanged", "Click", "Tick"], 2),
        new("Aşağıdakilerden hangisi bir döngü değildir?", ["for", "while", "foreach", "switch"], 3),
        new("10 % 3 işleminin sonucu kaçtır?", ["1", "3", "0", "3,33"], 0),
        new("Türkiye'nin başkenti neresidir?", ["İstanbul", "İzmir", "Ankara", "Bursa"], 2),
        new("Bir byte kaç bitten oluşur?", ["4", "8", "16", "32"], 1),
        new("Soyut (abstract) bir sınıf için hangisi doğrudur?", ["new ile örneği oluşturulur", "Kalıtım alınamaz", "Doğrudan örneği oluşturulamaz", "Metot içeremez"], 2),
    ];
}
