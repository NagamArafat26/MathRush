namespace Matematik_koşusu_oyunu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Veritabani.TablolariOlustur();
            Application.Run(new LoginForm());
        }
    }
}