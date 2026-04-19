using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace App1.Ustawienia
{
    public sealed partial class Czcionka : Window
    {
        public Czcionka()
        {
            this.InitializeComponent();

            // 🔥 bezpieczny odczyt aktualnej czcionki
            double currentFont = 14;

            if (Application.Current.Resources.TryGetValue("BaseFontSize", out var value) &&
                value is double size)
            {
                currentFont = size;
            }

            cmbFontSize.SelectedItem = currentFont.ToString();
        }

        private void Zastosuj_Click(object sender, RoutedEventArgs e)
        {
            if (cmbFontSize.SelectedItem is string selected &&
                double.TryParse(selected, out double fontSize))
            {
                // 🔥 1. ustaw font globalny
                App.UstawRozmiarCzcionki(fontSize);

                // 🔥 2. przelicz zoom (bazowy font = 14)
                double zoom = fontSize / 14.0;
                App.Zoom = zoom;

                // 🔥 3. zastosuj zoom do głównego okna
                if (App.MainWindow is MainWindow mw)
                {
                    mw.ApplyZoom(zoom);
                }
            }

            this.Close();
        }
    }
}