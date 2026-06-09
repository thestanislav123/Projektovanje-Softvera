using System.Windows;
using System.Windows.Input;
using StocarskoGazdinstvo.Helpers;
using StocarskoGazdinstvo.Services;
using StocarskoGazdinstvo.Views;

namespace StocarskoGazdinstvo.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username;
        private string _errorMessage;
        private bool _isLoading;
        private bool _isCapsLockOn;
        private bool _hasError;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                SetProperty(ref _errorMessage, value);
                HasError = !string.IsNullOrEmpty(value);
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        
        public bool IsCapsLockOn
        {
            get => _isCapsLockOn;
            set => SetProperty(ref _isCapsLockOn, value);
        }

        
        public bool HasError
        {
            get => _hasError;
            set => SetProperty(ref _hasError, value);
        }

        public RelayCommand LoginCommand { get; }
        public RelayCommand CheckCapsLockCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(ExecuteLogin);
            CheckCapsLockCommand = new RelayCommand(CheckCapsLock);
        }

        
        public void CheckCapsLock(object _)
        {
            IsCapsLockOn = Keyboard.IsKeyToggled(Key.CapsLock);
        }

        private void ExecuteLogin(object parameter)
        {
            var passwordBox = parameter as System.Windows.Controls.PasswordBox;
            var password = passwordBox?.Password ?? string.Empty;

            ErrorMessage = null;
            IsLoading = true;

            var (success, message) = AuthService.Instance.Login(Username?.Trim(), password);

            IsLoading = false;

            if (!success)
            {
                ErrorMessage = message;
                return;
            }

            var mainWindow = new MainWindow();
            mainWindow.Show();
            Application.Current.Windows[0]?.Close();
        }
    }
}
