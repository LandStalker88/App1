using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace App1.Kontrolki
{
    public sealed partial class PrzyciskiCrud : UserControl
    {
        public event RoutedEventHandler? KlikDodaj;
        public event RoutedEventHandler? KlikEdytuj;
        public event RoutedEventHandler? KlikUsun;

        public PrzyciskiCrud()
        {
            this.InitializeComponent();
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
            => KlikDodaj?.Invoke(sender, e);

        private void Edytuj_Click(object sender, RoutedEventArgs e)
            => KlikEdytuj?.Invoke(sender, e);

        private void Usun_Click(object sender, RoutedEventArgs e)
            => KlikUsun?.Invoke(sender, e);
    }
}