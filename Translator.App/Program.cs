namespace Translator.App;

/// <summary>Uygulamanın giriş noktası.</summary>
internal static class Program
{
    /// <summary>
    /// Uygulamayı başlatır. Argümansız normal açılır; <c>--ekran-goruntusu</c> /
    /// <c>--ekran-goruntusu-hata</c> argümanları yalnızca otomatik ekran görüntüsü içindir.
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        // Yakalanmamış arayüz hataları uygulamayı kapatmasın; kullanıcıya Türkçe bilgi verilsin.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show("Beklenmeyen bir hata oluştu, ancak uygulama çalışmaya devam ediyor.\n\n" + e.Exception.Message,
                "YMH219 Çevirmen", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        var form = new AnaForm();
        EkranGoruntusuModu.Baglan(args, form);
        Application.Run(form);
        return Environment.ExitCode;
    }
}
