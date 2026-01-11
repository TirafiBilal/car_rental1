using System.Windows;

namespace cars
{
    public partial class ModernConfirmMsg : Window
    {
        public ModernConfirmMsg(string message, string title)
        {
            InitializeComponent();
            MessageText.Text = message;
            TitleText.Text = title;
        }

        private void BtnYes_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true; // Returns TRUE
            this.Close();
        }

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false; // Returns FALSE
            this.Close();
        }

        // Helper Method
        public static bool Show(string msg, string title = "Confirmation")
        {
            ModernConfirmMsg box = new ModernConfirmMsg(msg, title);
            return box.ShowDialog() == true;
        }
    }
}