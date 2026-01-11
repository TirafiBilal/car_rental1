using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using cars; // <--- MAKE SURE THIS IS HERE

namespace cars.pages
{
    public partial class HistoriquePage : Page
    {
        private Utilisateur currentUser;

        public HistoriquePage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;
            LoadHistory();
        }

        private void LoadHistory()
        {
            List<Location> rentals = ServiceLocation.GetActiveRentals(currentUser);
            HistoryList.ItemsSource = rentals;
        }

        private void ListView_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta != 0)
            {
                HistoryScrollViewer.ScrollToVerticalOffset(HistoryScrollViewer.VerticalOffset - e.Delta);
                e.Handled = true;
            }
        }

        private void Nav_Back_Click(object sender, RoutedEventArgs e) { if (this.NavigationService.CanGoBack) this.NavigationService.GoBack(); }
        private void Nav_Home_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new categoriespage(currentUser));
        private void Nav_History_Click(object sender, RoutedEventArgs e) => LoadHistory();
        private void Nav_Logout_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new loginpage());

        // ================= BOTTOM SHEET LOGIC =================
        private void ShowTotal_Click(object sender, RoutedEventArgs e)
        {
            var rentals = ServiceLocation.GetActiveRentals(currentUser);
            if (rentals.Count == 0)
            {
                ModernMsg.Show("Aucune location à payer.", "Info", "info");
                return;
            }

            decimal total = rentals.Sum(r => r.DureeJours * r.Voiture.Categorie.PrixParJour);
            TotalPayText.Text = $"{total:N2} MAD";

            Storyboard sb = this.FindResource("SlideUpMenu") as Storyboard;
            sb?.Begin();
        }

        private void CloseOverlay_Click(object sender, RoutedEventArgs e)
        {
            Storyboard sb = this.FindResource("SlideDownMenu") as Storyboard;
            sb?.Begin();
        }

        // ================= RETURN LOGIC WITH CONFIRMATION =================

        private void ReturnAll_Click(object sender, RoutedEventArgs e)
        {
            var rentals = ServiceLocation.GetActiveRentals(currentUser);
            if (rentals.Count == 0) return;

            // CONFIRM
            bool confirm = ModernConfirmMsg.Show(
                "Êtes-vous sûr de vouloir retourner TOUTES les voitures ?",
                "Tout Retourner");

            if (!confirm) return;

            // ACTION
            foreach (var loc in rentals) ServiceLocation.Retourner(loc);

            LoadHistory();
            Storyboard sb = this.FindResource("SlideDownMenu") as Storyboard;
            sb?.Begin();

            ModernMsg.Show("Toutes les voitures ont été retournées avec succès !", "Terminé", "success");
        }

        private void ReturnCar_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Location loc = btn.Tag as Location;

            if (loc != null)
            {
                // CONFIRM
                bool confirm = ModernConfirmMsg.Show(
                    $"Voulez-vous vraiment retourner la {loc.Voiture.Modele} ?",
                    "Confirmer le retour");

                if (!confirm) return;

                // ACTION
                decimal prixTotal = ServiceLocation.Retourner(loc);
                ModernMsg.Show($"Voiture retournée avec succès.\nTotal à payer : {prixTotal} MAD", "Info", "success");
                LoadHistory();
            }
        }
    }
}