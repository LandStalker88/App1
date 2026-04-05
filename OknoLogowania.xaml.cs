using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using Windows.Graphics;
using Microsoft.UI.Windowing;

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

            using var polaczenie = new SqliteConnection("Data Source=baza.db");
            polaczenie.Open();
            var polecenie = new SqliteCommand(
                    "SELECT COUNT(*) FROM UZYTKOWNICY WHERE LOGIN=@login AND HashHaslo=@haslo",
                    polaczenie
                );
            {
                

                
                polecenie.Parameters.AddWithValue("@login", login);
                polecenie.Parameters.AddWithValue("@haslo", haslo);

                var wynik = polecenie.ExecuteScalar();
                long ilosc = Convert.ToInt64(wynik ?? 0);

                if (ilosc == 1)
                {
                    ZalogowanyUzytkownik.Login = login;
                    ZalogowanyUzytkownik.CzyAdmin = SprawdzCzyAdmin(login);

                    MainWindow glowneOkno = new();
                    glowneOkno.Activate();
                    this.Close();
                }
                else
                {
                    var dialog = new ContentDialog()
                    {
                        Title = "Błąd logowania",
                        Content = "Nieprawidłowy login lub hasło",
                        CloseButtonText = "OK"
                    };

                    await dialog.ShowAsync(); // ✅ użycie await
                }
            }
        }

        private static bool SprawdzCzyAdmin(string login)
        {
            using var polaczenie = new SqliteConnection("Data Source=baza.db");
            polaczenie.Open();

            var polecenie = new SqliteCommand(
                "SELECT ROLA FROM UZYTKOWNICY WHERE LOGIN=@login",
                polaczenie
            );
            polecenie.Parameters.AddWithValue("@login", login);

            var rola = polecenie.ExecuteScalar()?.ToString();
            return rola == "A";
        }
    }

    public static class ZalogowanyUzytkownik
    {
        public static string Login { get; set; } = string.Empty;
        public static bool CzyAdmin { get; set; } = false;
    }
}