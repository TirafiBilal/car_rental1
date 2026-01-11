using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace cars.pages
{
    public partial class loginpage : Page
    {
        public loginpage()
        {
            InitializeComponent();
        }

        private void SeConnecter_Click(object sender, RoutedEventArgs e)
        {
            string u = UserBox.Text;
            string p = PassBox.Password;

            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                ModernMsg.Show("Veuillez remplir tous les champs !", "Attention", "warning");
                return;
            }

            Utilisateur loggedInUser;
            bool success = UserService.AuthenticateUser(u, p, out loggedInUser);

            if (success)
            {
                this.NavigationService.Navigate(new categoriespage(loggedInUser));
            }
            else
            {
                ModernMsg.Show("Nom d'utilisateur ou mot de passe incorrect.", "Erreur Connexion", "error");
            }
        }

        private void GoToSignup_Click(object sender, RoutedEventArgs e)
        {
            DoubleAnimation slideOut = new DoubleAnimation { To = -800, Duration = TimeSpan.FromSeconds(0.4), EasingFunction = new PowerEase { Power = 5, EasingMode = EasingMode.EaseIn } };
            slideOut.Completed += (s, _) => { this.NavigationService.Navigate(new SignupPage()); };
            PageSlide.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slideOut);
        }
    }
}