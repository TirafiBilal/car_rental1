using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using cars; // <--- CRITICAL: THIS FIXES "ModernMsg does not exist"

namespace cars.pages
{
    public partial class categoriespage : Page
    {
        private Utilisateur currentUser;
        private int currentIndex = 0;
        private bool isAnimating = false;

        public categoriespage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;
            RefreshUI();
        }

        // ================= UI REFRESH LOGIC =================
        public void RefreshUI()
        {
            // 1. Update List
            if (currentIndex >= 0 && currentIndex < ServiceLocation.Categories.Count)
            {
                var currentCat = ServiceLocation.Categories[currentIndex];
                if (CarsListView != null)
                {
                    CarsListView.ItemsSource = currentCat.ListeVoitures;
                }
            }

            // 2. Manage Carousel Visibility (Eco / Classic / Premium)
            if (btnEco != null)
                btnEco.Visibility = (currentIndex == 0) ? Visibility.Visible : Visibility.Collapsed;

            if (btnClassic != null)
                btnClassic.Visibility = (currentIndex == 1) ? Visibility.Visible : Visibility.Collapsed;

            if (btnPremium != null)
                btnPremium.Visibility = (currentIndex == 2) ? Visibility.Visible : Visibility.Collapsed;

            // 3. Update Stock Counts
            if (ServiceLocation.Categories.Count >= 3)
            {
                if (ecoDispo != null)
                    ecoDispo.Text = $"Total : {ServiceLocation.Categories[0].Disponible} Véhicules";

                if (classicDispo != null)
                    classicDispo.Text = $"Total : {ServiceLocation.Categories[1].Disponible} Véhicules";

                if (premiumDispo != null)
                    premiumDispo.Text = $"Total : {ServiceLocation.Categories[2].Disponible} Véhicules";
            }
        }

        private void ListView_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (!e.Handled)
            {
                e.Handled = true;
                if (MainScrollViewer != null)
                {
                    MainScrollViewer.ScrollToVerticalOffset(MainScrollViewer.VerticalOffset - e.Delta);
                }
            }
        }

        // ================= CAROUSEL LOGIC =================
        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (isAnimating) return;
            int oldIndex = currentIndex; currentIndex++; if (currentIndex > 2) currentIndex = 0;
            AnimateTransition(oldIndex, currentIndex, true);
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            if (isAnimating) return;
            int oldIndex = currentIndex; currentIndex--; if (currentIndex < 0) currentIndex = 2;
            AnimateTransition(oldIndex, currentIndex, false);
        }

        private void AnimateTransition(int oldIndex, int newIndex, bool forward)
        {
            isAnimating = true;
            Button oldBtn = GetButtonByIndex(oldIndex);
            Button newBtn = GetButtonByIndex(newIndex);

            if (oldBtn == null || newBtn == null) return;

            TranslateTransform oldTrans = oldBtn.RenderTransform as TranslateTransform;
            TranslateTransform newTrans = newBtn.RenderTransform as TranslateTransform;

            if (oldTrans == null) { oldTrans = new TranslateTransform(); oldBtn.RenderTransform = oldTrans; }
            if (newTrans == null) { newTrans = new TranslateTransform(); newBtn.RenderTransform = newTrans; }

            double distance = 400;
            double oldEndPos = forward ? -distance : distance;
            double newStartPos = forward ? distance : -distance;

            DoubleAnimation slideOut = new DoubleAnimation(0, oldEndPos, TimeSpan.FromSeconds(0.4)) { EasingFunction = new QuarticEase { EasingMode = EasingMode.EaseIn } };
            DoubleAnimation fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.3));

            slideOut.Completed += (s, e) => { oldBtn.Visibility = Visibility.Collapsed; isAnimating = false; RefreshUI(); };

            oldTrans.BeginAnimation(TranslateTransform.XProperty, slideOut);
            oldBtn.BeginAnimation(UIElement.OpacityProperty, fadeOut);

            newBtn.Visibility = Visibility.Visible; newBtn.Opacity = 0; newTrans.X = newStartPos;

            DoubleAnimation slideIn = new DoubleAnimation(newStartPos, 0, TimeSpan.FromSeconds(0.4)) { EasingFunction = new QuarticEase { EasingMode = EasingMode.EaseOut } };
            DoubleAnimation fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.4));

            newTrans.BeginAnimation(TranslateTransform.XProperty, slideIn);
            newBtn.BeginAnimation(UIElement.OpacityProperty, fadeIn);
        }

        private Button GetButtonByIndex(int index) => index == 0 ? btnEco : (index == 1 ? btnClassic : btnPremium);

        // ================= CLICK HANDLERS =================
        private void Eco_Click(object sender, RoutedEventArgs e) => RefreshUI();
        private void Classic_Click(object sender, RoutedEventArgs e) => RefreshUI();
        private void Premium_Click(object sender, RoutedEventArgs e) => RefreshUI();

        // ================= NAVIGATION =================
        private void Nav_Back_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }

        private void Nav_Home_Click(object sender, RoutedEventArgs e)
        {
            RefreshUI();
        }

        private void Nav_History_Click(object sender, RoutedEventArgs e)
        {
            HistoriquePage historyPage = new HistoriquePage(currentUser);
            this.NavigationService.Navigate(historyPage);
        }

        private void Nav_Logout_Click(object sender, RoutedEventArgs e)
        {
            loginpage login = new loginpage();
            this.NavigationService.Navigate(login);
        }

        // ================= RENTAL LOGIC (Multiple allowed) =================
        private void RentSpecificCar_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Voiture selectedCar = btn.Tag as Voiture;

            if (selectedCar != null)
            {
                if (selectedCar.Disponible > 0)
                {
                    locationpage locPage = new locationpage(currentUser, selectedCar, this);
                    this.NavigationService.Navigate(locPage);
                }
                else
                {
                    // Now this works because "using cars;" is added at the top
                    ModernMsg.Show($"La {selectedCar.Modele} n'est plus disponible.", "Rupture de Stock", "warning");
                }
            }
        }
    }
}