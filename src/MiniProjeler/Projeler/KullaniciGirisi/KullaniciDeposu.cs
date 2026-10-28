using System.Security.Cryptography;
using System.Text.Json;

namespace MiniProjeler.Projeler.KullaniciGirisi;

public enum GirisSonucu
{
    Basarili,
    HataliBilgi,
    HesapKilitli,
}

/// <summary>
/// Kullanıcıları bir JSON dosyasında saklar. Şifreler asla düz metin olarak
/// tutulmaz: her kullanıcı için rastgele tuz (salt) üretilir ve şifre
/// PBKDF2-SHA256 ile hash'lenir. Arka arkaya hatalı girişte hesap kilitlenir.
/// </summary>
public class KullaniciDeposu
{
    public const int EnFazlaHataliDeneme = 3;
    public const int EnKisaSifre = 8;
    private const int Tekrar = 100_000;
    private const int TuzUzunlugu = 16;
    private const int HashUzunlugu = 32;

    private sealed class Kayit
    {
        public required string Tuz { get; set; }
        public required string Hash { get; set; }
        public int HataliDeneme { get; set; }
    }

    private readonly string _dosya;
    private readonly Dictionary<string, Kayit> _kayitlar;

    public KullaniciDeposu(string dosya)
    {
        _dosya = dosya;
        _kayitlar = File.Exists(dosya)
            ? JsonSerializer.Deserialize<Dictionary<string, Kayit>>(File.ReadAllText(dosya)) ?? []
            : [];
    }

    public static string VarsayilanDosya => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MiniProjeler", "kullanicilar.json");

    public int KullaniciSayisi => _kayitlar.Count;

    public bool VarMi(string kullaniciAdi) => _kayitlar.ContainsKey(Anahtar(kullaniciAdi));

    public bool KilitliMi(string kullaniciAdi) =>
        _kayitlar.TryGetValue(Anahtar(kullaniciAdi), out var k) && k.HataliDeneme >= EnFazlaHataliDeneme;

    public int KalanHak(string kullaniciAdi) =>
        _kayitlar.TryGetValue(Anahtar(kullaniciAdi), out var k) ? Math.Max(0, EnFazlaHataliDeneme - k.HataliDeneme) : EnFazlaHataliDeneme;

    public void KayitOl(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi))
            throw new ArgumentException("Kullanıcı adı boş olamaz.");
        if (VarMi(kullaniciAdi))
            throw new ArgumentException("Bu kullanıcı adı alınmış.");
        SifreKurallariniKontrolEt(sifre);

        _kayitlar[Anahtar(kullaniciAdi)] = YeniKayit(sifre);
        Kaydet();
    }

    public GirisSonucu GirisYap(string kullaniciAdi, string sifre)
    {
        // Kullanıcı yoksa da aynı mesajı veriyoruz ki hangi adların kayıtlı olduğu anlaşılmasın.
        if (!_kayitlar.TryGetValue(Anahtar(kullaniciAdi), out var kayit))
            return GirisSonucu.HataliBilgi;
        if (kayit.HataliDeneme >= EnFazlaHataliDeneme)
            return GirisSonucu.HesapKilitli;

        if (SifreDogruMu(kayit, sifre))
        {
            kayit.HataliDeneme = 0;
            Kaydet();
            return GirisSonucu.Basarili;
        }

        kayit.HataliDeneme++;
        Kaydet();
        return kayit.HataliDeneme >= EnFazlaHataliDeneme ? GirisSonucu.HesapKilitli : GirisSonucu.HataliBilgi;
    }

    public void SifreDegistir(string kullaniciAdi, string eskiSifre, string yeniSifre)
    {
        if (GirisYap(kullaniciAdi, eskiSifre) != GirisSonucu.Basarili)
            throw new UnauthorizedAccessException("Mevcut şifre hatalı.");
        SifreKurallariniKontrolEt(yeniSifre);

        _kayitlar[Anahtar(kullaniciAdi)] = YeniKayit(yeniSifre);
        Kaydet();
    }

    public static void SifreKurallariniKontrolEt(string sifre)
    {
        if (sifre.Length < EnKisaSifre || !sifre.Any(char.IsDigit) || !sifre.Any(char.IsLetter))
            throw new ArgumentException($"Şifre en az {EnKisaSifre} karakter olmalı, harf ve rakam içermeli.");
    }

    private static string Anahtar(string kullaniciAdi) => kullaniciAdi.Trim().ToLowerInvariant();

    private static Kayit YeniKayit(string sifre)
    {
        byte[] tuz = RandomNumberGenerator.GetBytes(TuzUzunlugu);
        return new Kayit { Tuz = Convert.ToBase64String(tuz), Hash = Convert.ToBase64String(Hashle(sifre, tuz)) };
    }

    private static bool SifreDogruMu(Kayit kayit, string sifre)
    {
        byte[] beklenen = Convert.FromBase64String(kayit.Hash);
        byte[] gelen = Hashle(sifre, Convert.FromBase64String(kayit.Tuz));
        // Zamanlama saldırılarına karşı sabit süreli karşılaştırma.
        return CryptographicOperations.FixedTimeEquals(beklenen, gelen);
    }

    private static byte[] Hashle(string sifre, byte[] tuz) =>
        Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, HashUzunlugu);

    private void Kaydet()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_dosya))!);
        File.WriteAllText(_dosya, JsonSerializer.Serialize(_kayitlar, new JsonSerializerOptions { WriteIndented = true }));
    }
}
