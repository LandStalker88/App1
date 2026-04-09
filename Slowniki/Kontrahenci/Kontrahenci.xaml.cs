
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using Microsoft.Data.Sqlite;

namespace App1
{
    public sealed partial class Kontrahenci : Page
    {
        // ViewModel po polsku – inicjalizacja inline
        public WidokKontrahentów VM { get; } = new WidokKontrahentów();

        public Kontrahenci()
        {
            this.InitializeComponent();

            // Ustawienie DataContext dla bindingu
            this.DataContext = VM;

            WczytajDane();
        }
        private void Dodaj_Click(object _, RoutedEventArgs _2)
        {
            // dodaj rekord do SQLite
        }

        private void Edytuj_Click(object _, RoutedEventArgs _2)
        {
            // edytuj zaznaczony rekord
        }

        private void Usun_Click(object _, RoutedEventArgs _2)
        {
            // usuń rekord
        }

        // Handler przycisku „Odśwież listę”
        private void Odswiez_Click(object? _, RoutedEventArgs _2)
        {
            WczytajDane();
        }

        // Metoda pobierająca dane z bazy
        private void WczytajDane()
        {
            VM.Lista.Clear();

            using var polaczenie = new SqliteConnection(App.Ustawienia.SciezkaDB);
            polaczenie.Open();

            var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = "SELECT * FROM kontrahenci";

            using var czytnik = polecenie.ExecuteReader();

            while (czytnik.Read())
            {
                VM.Lista.Add(new Kontrahent
                {
                    KodKon = czytnik.IsDBNull(0) ? 0 : czytnik.GetInt32(0),
                    DataZmiany = czytnik.IsDBNull(1) ? "" : czytnik.GetString(1),
                    Nazwa = czytnik.IsDBNull(2) ? "" : czytnik.GetString(2),
                    Adres = czytnik.IsDBNull(3) ? "" : czytnik.GetString(3),
                    Nip = czytnik.IsDBNull(4) ? "" : czytnik.GetString(4),
                    Regon = czytnik.IsDBNull(5) ? "" : czytnik.GetString(5),
                    Pesel = czytnik.IsDBNull(6) ? "" : czytnik.GetString(6),
                    Vat = czytnik.IsDBNull(7) ? "" : czytnik.GetString(7),
                    Krs = czytnik.IsDBNull(8) ? "" : czytnik.GetString(8)
                });
            }
        }
    }

    // ViewModel po polsku – kolekcja inicjalizowana inline
    public class WidokKontrahentów
    {
        public ObservableCollection<Kontrahent> Lista { get; } = [];
        public WidokKontrahentów()
        { }
    }

    // Model po polsku
    public class Kontrahent
    {
        public int KodKon { get; set; }
        public string DataZmiany { get; set; } = "";
        public string Nazwa { get; set; } = "";
        public string Adres { get; set; } = "";
        public string Nip { get; set; } = "";
        public string Regon { get; set; } = "";
        public string Pesel { get; set; } = "";
        public string Vat { get; set; } = "";
        public string Krs { get; set; } = "";
    }

}

 