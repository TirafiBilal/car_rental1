using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace cars.pages
{
    public partial class SignupPage : Page
    {
        public SignupPage()
        {
            InitializeComponent();
        }

        private void Signup_Click(object sender, RoutedEventArgs e)
        {
            string u = RegUserBox.Text;
            string p = RegPassBox.Password;
            string t = RegPhoneBox.Text;

            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                ModernMsg.Show("Veuillez remplir tous les champs.", "Formulaire Incomplet", "warning");
                return;
            }

            try
            {
                bool created = UserService.RegisterUser(u, p, t);

                if (!created)
                {
                    ModernMsg.Show("Cet utilisateur existe déjà !", "Erreur Inscription", "error");
                    return;
                }

                ModernMsg.Show("Compte créé avec succès ! Connectez-vous.", "Bienvenue", "success");
                GoToLogin_Click(null, null);
            }
            catch (Exception ex)
            {
                ModernMsg.Show("Erreur: " + ex.Message, "Erreur Système", "error");
            }
        }

        private void GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            DoubleAnimation slideOut = new DoubleAnimation { To = 800, Duration = TimeSpan.FromSeconds(0.4), EasingFunction = new PowerEase { Power = 5, EasingMode = EasingMode.EaseIn } };
            slideOut.Completed += (s, _) => { this.NavigationService.Navigate(new loginpage()); };
            PageSlide.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slideOut);
        }
    }
}