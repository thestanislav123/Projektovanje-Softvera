using System.Windows;
using StocarskoGazdinstvo.Helpers;
using StocarskoGazdinstvo.Models;
using StocarskoGazdinstvo.Services;
using StocarskoGazdinstvo.ViewModels.Admin;
using StocarskoGazdinstvo.ViewModels.Pcelar;
using StocarskoGazdinstvo.ViewModels.Tehnolog;
using StocarskoGazdinstvo.ViewModels.Prodavac;
using StocarskoGazdinstvo.ViewModels.Vozac;
using StocarskoGazdinstvo.Views;

namespace StocarskoGazdinstvo.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;
        private string _activeMenu;

        public User CurrentUser => AuthService.Instance.CurrentUser;
        public string WelcomeText => CurrentUser?.FullName ?? string.Empty;
        public string RoleText => CurrentUser?.Role.ToString();

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string ActiveMenu
        {
            get => _activeMenu;
            set => SetProperty(ref _activeMenu, value);
        }

        
        public bool IsAdmin     => CurrentUser?.Role == UserRole.Administrator;
        public bool IsPcelar    => CurrentUser?.Role == UserRole.Pcelar;
        public bool IsTechnolog => CurrentUser?.Role == UserRole.Tehnolog;
        public bool IsProdavac  => CurrentUser?.Role == UserRole.Prodavac;
        public bool IsVozac     => CurrentUser?.Role == UserRole.Vozac;

        
        public RelayCommand NavigateCommand { get; }
        public RelayCommand LogoutCommand { get; }

        public MainViewModel()
        {
            NavigateCommand = new RelayCommand(Navigate);
            LogoutCommand = new RelayCommand(Logout);

            
            NavigateToDefault();
        }

        private void NavigateToDefault()
        {
            switch (CurrentUser?.Role)
            {
                case UserRole.Administrator: Navigate("Korisnici"); break;
                case UserRole.Pcelar:        Navigate("Kosnice");   break;
                case UserRole.Tehnolog:      Navigate("Kontrola");  break;
                case UserRole.Prodavac:      Navigate("Radnja");    break;
                case UserRole.Vozac:         Navigate("Isporuke");  break;
                default: break;
            }
        }

        private void Navigate(object parameter)
        {
            var page = parameter?.ToString();
            ActiveMenu = page;

            CurrentView = page switch
            {
                
                "Korisnici"  => new KorisniciViewModel(),
                "Finansije"  => new FinansijeViewModel(),
                "ZahteviAdmin" => new ZahteviAdminViewModel(),
                
                "Kosnice"    => new KosniceViewModel(),
                "Berba"      => new BerbaViewModel(),
                "Selidba"    => new SelidbaViewModel(),
                
                "Kontrola"   => new KontrolaViewModel(),
                
                "Radnja"     => new RadnjaViewModel(),
                "Zahtevi"    => new ZahteviViewModel(),
                
                "Isporuke"   => new IsporukeViewModel(),
                "Vozila"     => new VozilaViewModel(),
                "Help"       => new HelpViewModel(),
                _ => CurrentView
            };
        }

        private void Logout(object _)
        {
            AuthService.Instance.Logout();
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            Application.Current.Windows[0]?.Close();
        }
    }
}
