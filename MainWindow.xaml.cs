using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace App1
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Podpięcie zdarzenia zamykania zakładki
            MainTabView.TabCloseRequested += ZamykanieZakladek;
        }
        private void KsefZakup_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in MainTabView.TabItems.OfType<TabViewItem>())
            {
                if (item.Content is KsefZakup)
                {
                    MainTabView.SelectedItem = item;
                    return; // już istnieje → tylko przełącz
                }
            }
            var tab = new TabViewItem
            {
                Header = "KSeF Zakup",
                Content = new KsefZakup()
               
            };

            MainTabView.TabItems.Add(tab);
            MainTabView.SelectedItem = tab; // automatycznie przełącza na nową zakładkę
        }
        private void KsefSprzedaz_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in MainTabView.TabItems.OfType<TabViewItem>())
            {
                if (item.Content is KsefSprzedaz)
                {
                    MainTabView.SelectedItem = item;
                    return; // już istnieje → tylko przełącz
                }
            }
            var tab = new TabViewItem
            {
                Header = "KSeF Sprzedaż",
                Content = new KsefSprzedaz()

            };

            MainTabView.TabItems.Add(tab);
            MainTabView.SelectedItem = tab; // automatycznie przełącza na nową zakładkę
        }
        private void Kontrahenci_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in MainTabView.TabItems.OfType<TabViewItem>())
            {
                if (item.Content is Kontrahenci)
                {
                    MainTabView.SelectedItem = item;
                    return; // już istnieje → tylko przełącz
                }
            }
            var tab = new TabViewItem
            {
                Header = "Kontrahenci",
                Content = new Kontrahenci()

            };

            MainTabView.TabItems.Add(tab);
            MainTabView.SelectedItem = tab; // automatycznie przełącza na nową zakładkę
        }
        private void ZamykanieZakladek(TabView sender, TabViewTabCloseRequestedEventArgs args)
        {
            sender.TabItems.Remove(args.Item); // usuwa zakładkę
        }
    }
}
