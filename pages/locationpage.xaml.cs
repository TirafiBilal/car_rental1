using System;
using System.Windows;
using System.Windows.Controls;
using cars; // <--- MAKE SURE THIS IS HERE

namespace cars.pages
{
    public partial class locationpage : Page
    {
        private Utilisateur user;
        private Voiture selectedCar;
        private categoriespage parentPage;

        public locationpage(Utilisateur u, Voiture voiture, categoriespage parent)
        {
            InitializeComponent();
            user = u;
            selectedCar = voiture;
            parentPage = parent;

            catNom.Text = selectedCar.Modele.ToUpper();
            catPrix.Text = $"{selectedCar.Categorie.PrixParJour} MAD / jour";
        }

        private void Nav_Back_Click(object sender, RoutedEventArgs e) { if (this.NavigationService.CanGoBack) this.NavigationService.GoBack(); }
        private void Nav_Home_Click(object sender, RoutedEventArgs e) { if (this.NavigationService.CanGoBack) this.NavigationService.GoBack(); }
        private void Nav_History_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new HistoriquePage(user));
        private void Nav_Logout_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new loginpage());

        private void Louer_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(joursTextBox.Text, out int jours) || jours <= 0)
            {
                ModernMsg.Show("Veuillez entrer un nombre de jours valide.", "Erreur", "error");
                return;
            }

            // ASK FOR CONFIRMATION
            bool confirm = ModernConfirmMsg.Show(
                $"Voulez-vous vraiment louer la {selectedCar.Modele} pour {jours} jours ?",
                "Confirmer la location");

            if (!confirm) return;

            // PROCEED
            bool isRented = ServiceLocation.Louer(user, selectedCar, jours);

            if (isRented)
            {
                resultatText.Text = $"Succès ! {selectedCar.Modele} louée.";

                ModernMsg.Show(
                    $"Félicitations !\nVous avez loué la {selectedCar.Modele} pour {jours} jours.",
                    "Location Réussie",
                    "success");

                if (parentPage != null) parentPage.RefreshUI();
            }
        }
    }
}