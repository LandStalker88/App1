 
using Microsoft.Data.Sqlite;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Text;


namespace App1.Slowniki.Kontrahenci
{
    public sealed partial class DPS_Kontrahent : Page
    {
        private Window _window;
        public DPS_Kontrahent(Window window)
        {
            this.InitializeComponent();
            _window = window;
            DataZmianyBox.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }


        private void Zapisz_Click(object _, RoutedEventArgs _2)
        {
            using var polaczenie = new SqliteConnection(App.Ustawienia.SciezkaDB);
            polaczenie.Open();

            var cmd = polaczenie.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO kontrahenci
                (kodkon, datazmiany, nazwa, adres, nip, regon, pesel, vat, krs)
                VALUES
                (@kod, @data, @nazwa, @adres, @nip, @regon, @pesel, @vat, @krs)";

            cmd.Parameters.AddWithValue("@kod", int.TryParse(KodKonBox.Text, out var k) ? k : 0);
            cmd.Parameters.AddWithValue("@data", DataZmianyBox.Text);
            cmd.Parameters.AddWithValue("@nazwa", NazwaBox.Text);
            cmd.Parameters.AddWithValue("@adres", AdresBox.Text);
            cmd.Parameters.AddWithValue("@nip", NipBox.Text);
            cmd.Parameters.AddWithValue("@regon", RegonBox.Text);
            cmd.Parameters.AddWithValue("@pesel", PeselBox.Text);
            cmd.Parameters.AddWithValue("@vat", VatBox.Text);
            cmd.Parameters.AddWithValue("@krs", KrsBox.Text);

            cmd.ExecuteNonQuery();

            _window.Close();
        }

        private void Anuluj_Click(object _, RoutedEventArgs _2)
        {
            _window.Close();
        }
    }
}
 