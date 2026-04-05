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


/*
namespace App1
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            Konstruktor.Init(); // <- baza i migracje gotowe
            _window = new MainWindow();
            _window.Activate();
        }
    }
    // ===== Baza danych =====
    public static class BazaDanych
    {
        

        public static void Inicjalizuj()
        {
            using var connection = new SqliteConnection("Data Source=baza.db");
            connection.Open();

            var cmd = connection.CreateCommand();

            // Tworzymy tabelę UZYTKOWNICY jeśli nie istnieje
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS UZYTKOWNICY (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    LOGIN TEXT NOT NULL,
                    HashHaslo TEXT NOT NULL,
                    ROLA TEXT
                );
            ";
            cmd.ExecuteNonQuery();

            // Dodanie konta admin przy pierwszym uruchomieniu
            string hashAdmin = HashujHaslo("admin"); // domyślne hasło: admin
            cmd.CommandText = @"
                INSERT OR IGNORE INTO UZYTKOWNICY (LOGIN, HashHaslo, ROLA)
                VALUES ('admin', @hash, 'A');
            ";
            cmd.Parameters.AddWithValue("@hash", hashAdmin);
            cmd.ExecuteNonQuery();
        }

        // Hashowanie hasła SHA256
        public static string HashujHaslo(string haslo)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(haslo);
            byte[] hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }
    }

    // ===== Użytkownik zalogowany =====
    public static class ZalogowanyUzytkownik
    {
        public static string Login { get; set; } = string.Empty;
        public static bool CzyAdmin { get; set; } = false;
    }
}
*/