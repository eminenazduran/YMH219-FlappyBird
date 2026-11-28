using System.Windows.Forms;

namespace FlappyBirdGame;

internal static class Program
{
    /// <summary>
    /// Uygulamanın ana giriş noktası.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Beklenmeyen çalışma zamanı hatalarını yakalayarak uygulamanın kontrollü çalışmasını sağla
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, eventArgs) =>
        {
            MessageBox.Show(
                $"Beklenmeyen bir hata oluştu:\n{eventArgs.Exception.Message}",
                "Flappy Bird - Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        };

        Application.Run(new Form1());
    }
}
