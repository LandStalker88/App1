using App1.Baza;
using Microsoft.UI.Xaml;
using System;

namespace App1
{
    public partial class App : Application
    {
        private Window? _window;

        // 🔥 GLOBALNE OKNO
        public static Window? MainWindow;

        public App()
        {
            this.InitializeComponent();
        }

        public static class Ustawienia
        {
            public const string SciezkaDB =
                "Data Source=C:\\Users\\pc\\source\\repos\\App1\\bin\\baza.db";
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            // 1️⃣ DB init
            Konstruktor.Init();

            // 2️⃣ login window
            _window = new OknoLogowania();

            // 🔥 ustaw globalne okno
            MainWindow = _window;

            // 3️⃣ show
            _window.Activate();
        }
    }
}