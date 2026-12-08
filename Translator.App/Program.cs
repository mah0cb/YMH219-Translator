namespace Translator.App;

/// <summary>Uygulamanın giriş noktası.</summary>
internal static class Program
{
    /// <summary>Uygulamayı başlatır.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Yakalanmamış arayüz hataları uygulamayı kapatmasın; kullanıcıya Türkçe bilgi verilsin.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show("Beklenmeyen bir hata oluştu, ancak uygulama çalışmaya devam ediyor.\n\n" + e.Exception.Message,
                "YMH219 Çevirmen", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        Application.Run(new AnaForm());
    }
}
