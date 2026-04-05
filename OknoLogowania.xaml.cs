using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Text;

namespace App1
{
    public sealed partial class OknoLogowania : Window
    {
        public OknoLogowania()
        {
            this.InitializeComponent();
            // ustawienie rozmiaru okna
            this.ExtendsContentIntoTitleBar = false; // opcjonalnie
            this.Width = 400;
            this.Height = 250;
        }

        private void btnZaloguj_Click(object sender, RoutedEventArgs e)
        {
            string login = txtUzytkownik.Text.Trim();
            string haslo = txtHaslo.Password.Trim();

            using (var polaczenie = new SqliteConnection("Data Source=baza.db"))
            {
                polaczenie.Open();

                var polecenie = new SqliteCommand(
                    "SELECT COUNT(*) FROM UZYTKOWNICY WHERE LOGIN=@login AND HashHaslo=@haslo",
                    polaczenie
                );

                polecenie.Parameters.AddWithValue("@login", login);
                polecenie.Parameters.AddWithValue("@haslo", haslo);

                long ilosc = (long)polecenie.ExecuteScalar();

                if (ilosc == 1)
                {
                    // Zapisanie zalogowanego użytkownika
                    ZalogowanyUzytkownik.Login = login;
                    ZalogowanyUzytkownik.CzyAdmin = SprawdzCzyAdmin(login);

                    // Otwórz główne okno
                    MainWindow glowneOkno = new MainWindow();
                    glowneOkno.Activate();
                    this.Close(); // zamykamy okno logowania
                }
                else
                {
                    var dialog = new ContentDialog()
                    {
                        Title = "Błąd logowania",
                        Content = "Nieprawidłowy login lub hasło",
                        CloseButtonText = "OK"
                    };
                    dialog.ShowAsync();
                }
            }
        }

        private bool SprawdzCzyAdmin(string login)
        {
            using (var polaczenie = new SqliteConnection("Data Source=baza.db"))
            {
                polaczenie.Open();

                var polecenie = new SqliteCommand(
                    "SELECT ROLA FROM UZYTKOWNICY WHERE LOGIN=@login",
                    polaczenie
                );
                polecenie.Parameters.AddWithValue("@login", login);

                var rola = polecenie.ExecuteScalar()?.ToString();
                return rola == "AD"; // przyjmujemy, że "AD" = admin
            }
        }
    }

    public static class ZalogowanyUzytkownik
    {
        public static string Login { get; set; }
        public static bool CzyAdmin { get; set; }
    }
}