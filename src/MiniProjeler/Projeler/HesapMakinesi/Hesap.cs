namespace MiniProjeler.Projeler.HesapMakinesi;

public enum Islem
{
    Topla,
    Cikar,
    Carp,
    Bol,
}

public static class Hesap
{
    public static string Sembol(Islem islem) => islem switch
    {
        Islem.Topla => "+",
        Islem.Cikar => "−",
        Islem.Carp => "×",
        Islem.Bol => "÷",
        _ => throw new ArgumentOutOfRangeException(nameof(islem)),
    };

    public static decimal Hesapla(decimal a, decimal b, Islem islem) => islem switch
    {
        Islem.Topla => a + b,
        Islem.Cikar => a - b,
        Islem.Carp => a * b,
        Islem.Bol => b == 0 ? throw new DivideByZeroException("Sıfıra bölünemez.") : a / b,
        _ => throw new ArgumentOutOfRangeException(nameof(islem)),
    };
}
