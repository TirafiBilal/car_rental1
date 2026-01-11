using System.Windows;

namespace cars
{
    public partial class ModernMsg : Window
    {
        public ModernMsg(string message, string title, string iconType)
        {
            InitializeComponent();
            MessageText.Text = message;
            TitleText.Text = title;

            // Set icon based on type
            switch (iconType.ToLower())
            {
                case "error": IconText.Text = "❌"; break;
                case "success": IconText.Text = "✅"; break;
                case "warning": IconText.Text = "⚠️"; break;
                default: IconText.Text = "ℹ️"; break;
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // STATIC HELPER METHOD (This allows ModernMsg.Show(...) to work)
        public static void Show(string msg, string title = "Info", string type = "info")
        {
            ModernMsg box = new ModernMsg(msg, title, type);
            box.ShowDialog();
        }
    }
}