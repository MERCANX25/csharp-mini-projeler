namespace MiniProjeler;

internal static class Program
{
    /// <summary>
    /// Varsayılan olarak ana menüyü açar. "--proje &lt;anahtar&gt;" ile tek bir proje
    /// doğrudan açılabilir (ör. dotnet run -- --proje nim).
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        int i = Array.IndexOf(args, "--proje");
        var proje = i >= 0 && i + 1 < args.Length
            ? ProjeListesi.Tumu.FirstOrDefault(p => p.Anahtar == args[i + 1])
            : null;

        Application.Run(proje?.Olustur() ?? new AnaMenu());
    }
}
