using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using StocarskoGazdinstvo.ViewModels;

namespace StocarskoGazdinstvo.Views
{
    public partial class LoginWindow : Window
    {
        private bool _showingPassword = false;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void ForgotPassword_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            MessageBox.Show(
                "Za resetovanje lozinke obratite se administratoru sistema.\n\n" +
                "Administrator može promeniti vašu lozinku u sekciji Korisnici.",
                "Zaboravljena lozinka",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.CheckCapsLock(null);
        }

        private void Window_Activated(object sender, System.EventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.CheckCapsLock(null);
        }

        
        private void ShowPassword_Click(object sender, RoutedEventArgs e)
        {
            _showingPassword = !_showingPassword;

            if (_showingPassword)
            {
                
                PasswordVisible.Text = PasswordBox.Password;
                PasswordVisible.Visibility = Visibility.Visible;
                PasswordBox.Visibility     = Visibility.Hidden;
                EyeIcon.Text = "🙈"; 
            }
            else
            {
                
                PasswordBox.Password   = PasswordVisible.Text;
                PasswordBox.Visibility = Visibility.Visible;
                PasswordVisible.Visibility = Visibility.Hidden;
                EyeIcon.Text = "👁"; 
                PasswordBox.Focus();
            }
        }

        
        private void PasswordVisible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_showingPassword)
                PasswordBox.Password = PasswordVisible.Text;
        }
    }
}
