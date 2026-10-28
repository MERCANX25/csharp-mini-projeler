namespace MiniProjeler.Ortak;

/// <summary>Sık yeniden çizilen alanlar için titremeyen (double buffered) panel.</summary>
public class CizimPaneli : Panel
{
    public CizimPaneli()
    {
        DoubleBuffered = true;
        BackColor = Tema.Kart;
    }
}
