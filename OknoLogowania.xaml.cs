using App1.Baza;
using Microsoft.Data.Sqlite;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using Windows.Graphics;

namespace App1
{
    public sealed partial class OknoLogowania : Window
    {
        public OknoLogowania()
        {
            this.InitializeComponent();

            // ustawienie rozmiaru okna w WinUI 3
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
            var appWindow = AppWindow.GetFromWindowId(windowId); // statycznie przez typ
            appWindow.Resize(new SizeInt32 { Width = 400, Height = 250 });
        }

        private async void Zaloguj_Click(object sender, RoutedEventArgs e)
        {
            string login = txtUzytkownik.Text.Trim();
            string haslo = txtHaslo.Password.Trim();

            using var polaczenie = new SqliteConnection(App.Ustawienia.SciezkaDB);
            polaczenie.Open();

            // pobieramy hash z bazy dla podanego loginu
            var polecenie = new SqliteCommand(
                "SELECT HashHaslo FROM UZYTKOWNICY WHERE LOGIN=@login",
                polaczenie
            );
            polecenie.Parameters.AddWithValue("@login", login);

            var hashZBazy = polecenie.ExecuteScalar()?.ToString();

            // porównanie hashy w formacie hex
            if (hashZBazy != null && hashZBazy.Equals(Konstruktor.HashHaslo(haslo), StringComparison.OrdinalIgnoreCase))
            {
                ZalogowanyUzytkownik.Login = login;
                ZalogowanyUzytkownik.CzyAdmin = SprawdzCzyAdmin(login);

                // otwieramy główne okno
                MainWindow glowneOkno = new();
                glowneOkno.Activate();

                this.Close(); // zamykamy okno logowania
            }
            else
            {
                var dialog = new ContentDialog()
                {
                    Title = "Błąd logowania",
                    Content = "Nieprawidłowy login lub hasło",
                    CloseButtonText = "OK",
                    XamlRoot = this.Content.XamlRoot // ✅ konieczne w WinUI 3
                };

                await dialog.ShowAsync();
            }
        }

        private static bool SprawdzCzyAdmin(string login)
        {
            using var polaczenie = new SqliteConnection(App.Ustawienia.SciezkaDB);
            polaczenie.Open();

            var polecenie = new SqliteCommand(
                "SELECT ROLA FROM UZYTKOWNICY WHERE LOGIN=@login",
                polaczenie
            );
            polecenie.Parameters.AddWithValue("@login", login);

            var rola = polecenie.ExecuteScalar()?.ToString();
            return rola == "A"; // zgodnie z tym, co dodaliśmy w Konstruktor.Init()
        }
    }

    public static class ZalogowanyUzytkownik
    {
        public static string Login { get; set; } = string.Empty;
        public static bool CzyAdmin { get; set; } = false;
    }

}