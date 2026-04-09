using App1.Baza;
using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Text;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.
namespace App1
{
    public partial class App : Application
    {
        private Window? _window;

        public App()
        {
            this.InitializeComponent();
        }
        public static class Ustawienia
        {
            //public const string SciezkaDB = "Data Source=baza.db";
            public const string SciezkaDB = "Data Source=C:\\Users\\pc\\source\\repos\\App1\\bin\\baza.db";
        }
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            // 1️⃣ Inicjalizacja bazy danych
            Konstruktor.Init(); // <- tworzy plik bazy, tabele i admina

            // 2️⃣ Utworzenie i pokazanie okna logowania
            _window = new OknoLogowania();
            _window.Activate();
        }
    }
}
