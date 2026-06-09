using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using StocarskoGazdinstvo.Models;
using StocarskoGazdinstvo.ViewModels.Admin;

namespace StocarskoGazdinstvo.Views.Admin
{
    public partial class KorisniciView : UserControl
    {
        private bool _showLozinka  = false;
        private bool _showPotvrdii = false;

        public KorisniciView() { InitializeComponent(); }

        private void ShowLozinka_Click(object sender, RoutedEventArgs e)
        {
            _showLozinka = !_showLozinka;
            if (_showLozinka)
            {
                LozinkaVisible.Text       = LozinkaPB.Password;
                LozinkaVisible.Visibility = Visibility.Visible;
                LozinkaPB.Visibility      = Visibility.Hidden;
                EyeLozinka.Text           = "🙈";
            }
            else
            {
                LozinkaPB.Password        = LozinkaVisible.Text;
                LozinkaPB.Visibility      = Visibility.Visible;
                LozinkaVisible.Visibility = Visibility.Hidden;
                EyeLozinka.Text           = "👁";
                LozinkaPB.Focus();
            }
        }

        private void LozinkaVisible_Changed(object sender, TextChangedEventArgs e)
        {
            if (_showLozinka)
            {
                LozinkaPB.Password = LozinkaVisible.Text;
                
                if (DataContext is StocarskoGazdinstvo.ViewModels.Admin.KorisniciViewModel vm2)
                    vm2.NovaLozinka = LozinkaVisible.Text;
            }
        }

        private void LozinkaPB_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            
            if (DataContext is StocarskoGazdinstvo.ViewModels.Admin.KorisniciViewModel vm2)
                vm2.NovaLozinka = LozinkaPB.Password;
        }

        private void ShowPotvrdii_Click(object sender, RoutedEventArgs e)
        {
            _showPotvrdii = !_showPotvrdii;
            if (_showPotvrdii)
            {
                PotvrdiVisible.Text       = PotvrdiPB.Password;
                PotvrdiVisible.Visibility = Visibility.Visible;
                PotvrdiPB.Visibility      = Visibility.Hidden;
                EyePotvrdii.Text          = "🙈";
            }
            else
            {
                PotvrdiPB.Password        = PotvrdiVisible.Text;
                PotvrdiPB.Visibility      = Visibility.Visible;
                PotvrdiVisible.Visibility = Visibility.Hidden;
                EyePotvrdii.Text          = "👁";
                PotvrdiPB.Focus();
            }
        }

        private void PotvrdiVisible_Changed(object sender, TextChangedEventArgs e)
        {
            if (_showPotvrdii) PotvrdiPB.Password = PotvrdiVisible.Text;
        }

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            if (_showLozinka)  LozinkaPB.Password = LozinkaVisible.Text;
            if (_showPotvrdii) PotvrdiPB.Password = PotvrdiVisible.Text;

            if (DataContext is KorisniciViewModel vm)
                vm.SacuvajCommand.Execute(new object[] { LozinkaPB, PotvrdiPB });
        }
    }

    public partial class FinansijeView : UserControl
    {
        public FinansijeView() { InitializeComponent(); }

        
        private void Transakcija_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGrid grid && grid.SelectedItem is FinansijskaTransakcija t)
            {
                var racun = new RacunWindow(t) { Owner = Window.GetWindow(this) };
                racun.ShowDialog();
            }
        }
    }

    public partial class ZahteviAdminView : UserControl
    {
        public ZahteviAdminView() { InitializeComponent(); }
    }
}
