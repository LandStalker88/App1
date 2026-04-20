using App1.Slowniki.Kontrahenci;
using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using static App1.App;

namespace App1
{
    public sealed partial class Kontrahenci : Page, IZoomable
    {
        private double _zoom = 1.0;

        public void ApplyZoom(double zoom)
        {
            _zoom = zoom;

            ZoomContainer.Transform = new ScaleTransform
            {
                ScaleX = zoom,
                ScaleY = zoom
            };
        }
        public WidokKontrahentów VM { get; } = new WidokKontrahentów();

        public Kontrahenci()
        {
            this.InitializeComponent();
            this.DataContext = VM;

            WczytajDane();
        }

        private void Dodaj_Click(object _, RoutedEventArgs _2)
        {
            var window = new Window();
            window.Content = new DPS_Kontrahent(window);
            window.Activate();
        }

        private void Edytuj_Click(object _, RoutedEventArgs _2)
        {
            // możesz wykorzystać VM.WybranyKontrahent
        }

        private void Usun_Click(object _, RoutedEventArgs _2)
        {
            if (VM.WybranyKontrahent != null)
            {
                VM.Lista.Remove(VM.WybranyKontrahent);
            }
        }

        private void Odswiez_Click(object? _, RoutedEventArgs _2)
        {
            WczytajDane();
        }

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

            // ustaw pierwszy element jako wybrany
            if (VM.Lista.Count > 0)
            {
                VM.WybranyKontrahent = VM.Lista[0];
            }
        }
    }

    public class WidokKontrahentów : INotifyPropertyChanged
    {
        public ObservableCollection<Kontrahent> Lista { get; } = [];

        private Kontrahent? _wybranyKontrahent;
        public Kontrahent? WybranyKontrahent
        {
            get => _wybranyKontrahent;
            set
            {
                _wybranyKontrahent = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? nazwa = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwa));
        }
    }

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