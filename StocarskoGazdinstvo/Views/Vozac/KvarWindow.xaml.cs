using System.Windows;
using StocarskoGazdinstvo.Models;
using StocarskoGazdinstvo.Services;

namespace StocarskoGazdinstvo.Views.Vozac
{
    public partial class KvarWindow : Window
    {
        private readonly Vozilo _vozilo;
        private readonly bool _samoPregled;

        public KvarWindow(Vozilo vozilo, bool samoPregled = false)
        {
            InitializeComponent();
            _vozilo     = vozilo;
            _samoPregled = samoPregled;

            VoziloNaziv.Text = $"{vozilo.Marka} {vozilo.Model} — {vozilo.RegistarskaOznaka}";

            if (samoPregled && !string.IsNullOrEmpty(vozilo.KvarOpis))
            {
                
                KvarOpisText.Text    = vozilo.KvarOpis;
                PrikazKvara.Visibility  = Visibility.Visible;
                NoviKvarForma.Visibility = Visibility.Collapsed;
                BtnPrijavi.IsEnabled    = false;
                BtnPrijavi.Opacity      = 0.4;
                StatusInfo.Text = "Kvar je prijavljen. Kontaktirajte servis.";
            }
            else
            {
                
                PrikazKvara.Visibility   = Visibility.Collapsed;
                NoviKvarForma.Visibility = Visibility.Visible;
                StatusInfo.Text = "Opisite kvar i kliknite Prijavi.";
            }
        }

        private void BtnPrijavi_Click(object sender, RoutedEventArgs e)
        {
            var opis  = KvarOpisTB.Text?.Trim() ?? "";
            var vrsta = (VrstaKvaraCB.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Ostalo";

            if (string.IsNullOrEmpty(opis))
            {
                MessageBox.Show("Unesite opis kvara.", "Greska",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _vozilo.KvarOpis = $"[{vrsta}] {opis}";
            _vozilo.Status   = VoziloStatus.Servis;
            DataService.Instance.UpdateVozilo(_vozilo);

            MessageBox.Show(
                $"Kvar prijavljen za {_vozilo.RegistarskaOznaka}!\nStatus: Servis\nObavesti administratora.",
                "Kvar prijavljen", MessageBoxButton.OK, MessageBoxImage.Warning);

            DialogResult = true;
            Close();
        }

        private void BtnZatvori_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
