using App1.Baza;
using Microsoft.UI.Xaml;

namespace App1
{
    public partial class App : Application
    {
        // 🔥 aktualne główne okno aplikacji
        public static Window? MainWindow;

        // 🔥 ustawienia globalne UI
        public static double BaseFontSize = 14;
        public static double Zoom = 1.0;

        public App()
        {
            InitializeComponent();
        }

        public static class Ustawienia
        {
            public const string SciezkaDB =
                "Data Source=C:\\Users\\pc\\source\\repos\\App1\\bin\\baza.db";
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            // 🔥 inicjalizacja bazy
            Konstruktor.Init();

            // 🔥 start aplikacji = login window
            var login = new OknoLogowania();
            login.Activate();
        }

        // 🔥 ustawianie czcionki globalnej
        public static void UstawRozmiarCzcionki(double size)
        {
            BaseFontSize = size;
            Application.Current.Resources["BaseFontSize"] = size;
        }

        // 🔥 ustawianie zoomu UI
        public static void UstawZoom(double zoom)
        {
            Zoom = zoom;

            if (MainWindow is MainWindow mw)
            {
                mw.ApplyZoom(zoom);
            }
        }
        
    }
}