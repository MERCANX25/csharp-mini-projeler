namespace MiniProjeler.Projeler.AtYarisi;

/// <summary>At yarışının kuralları; çizimden bağımsız, sadece konumları tutar.</summary>
public class Yaris
{
    public const int BitisMesafesi = 500;
    public const int EnAzAdim = 5;
    public const int EnFazlaAdim = 14;

    private readonly int[] _konumlar;

    public Yaris(int atSayisi = 3)
    {
        if (atSayisi < 2)
            throw new ArgumentOutOfRangeException(nameof(atSayisi));
        _konumlar = new int[atSayisi];
    }

    public int AtSayisi => _konumlar.Length;
    public IReadOnlyList<int> Konumlar => _konumlar;

    /// <summary>Kazanan atın sırası (0'dan başlar); yarış sürüyorsa null.</summary>
    public int? Kazanan { get; private set; }

    /// <summary>Şu an en önde olan at (eşitlikte numarası küçük olan).</summary>
    public int Lider => Array.IndexOf(_konumlar, _konumlar.Max());

    public void Ilerle(Random rastgele)
    {
        if (Kazanan is not null)
            return;

        for (int i = 0; i < _konumlar.Length; i++)
            _konumlar[i] = Math.Min(BitisMesafesi, _konumlar[i] + rastgele.Next(EnAzAdim, EnFazlaAdim + 1));

        // Aynı adımda birden fazla at bitişe ulaştıysa en ilerideki (yani lider) kazanır.
        if (_konumlar.Max() >= BitisMesafesi)
            Kazanan = Lider;
    }
}
