namespace Translator.App;

/// <summary>Uygulamanın giriş noktası.</summary>
internal static class Program
{
    /// <summary>Uygulamayı başlatır.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new AnaForm());
    }
}
