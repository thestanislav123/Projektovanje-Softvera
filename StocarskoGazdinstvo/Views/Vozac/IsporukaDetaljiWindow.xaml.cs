using System.Windows;
using System.Windows.Media;
using StocarskoGazdinstvo.Models;
using StocarskoGazdinstvo.Services;

namespace StocarskoGazdinstvo.Views.Vozac
{
    public partial class IsporukaDetaljiWindow : Window
    {
        private readonly Isporuka _isporuka;

        public IsporukaDetaljiWindow(Isporuka isporuka)
        {
            InitializeComponent();
            _isporuka = isporuka;
            PopuniPodatke();
        }

        private void PopuniPodatke()
        {
            
            BrojIsporuke.Text  = $"Isporuka #{_isporuka.Id:D4}  ·  {_isporuka.PlaniraniDatum:dd.MM.yyyy}";

            
            switch (_isporuka.Status)
            {
                case IsporukaStatus.Planirana:
                    StatusBadge.Background = new SolidColorBrush(Color.FromRgb(255, 248, 225));
                    StatusText.Text        = "⏳ Planirana";
                    StatusText.Foreground  = new SolidColorBrush(Color.FromRgb(230, 120, 0));
                    break;
                case IsporukaStatus.UToku:
                    StatusBadge.Background = new SolidColorBrush(Color.FromRgb(227, 242, 253));
                    StatusText.Text        = "🔵 U toku";
                    StatusText.Foreground  = new SolidColorBrush(Color.FromRgb(21, 101, 192));
                    break;
                case IsporukaStatus.Isporucena:
                    StatusBadge.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233));
                    StatusText.Text        = "✅ Isporučena";
                    StatusText.Foreground  = new SolidColorBrush(Color.FromRgb(46, 125, 50));
                    BtnPotvrdii.IsEnabled  = false;
                    BtnPotvrdii.Opacity    = 0.5;
                    break;
            }

            
            PrimalacText.Text = _isporuka.NazivPrimaoca ?? "—";
            AdresaText.Text   = _isporuka.Adresa         ?? "—";

            
            VoziloText.Text = _isporuka.VoziloOznaka ?? "—";
            DatumText.Text  = _isporuka.PlaniraniDatum.ToString("dd.MM.yyyy");

            
            NapomenaText.Text = string.IsNullOrWhiteSpace(_isporuka.Napomena)
                ? "Bez napomene"
                : _isporuka.Napomena;

            
            FooterInfo.Text = _isporuka.Status == IsporukaStatus.Isporucena
                ? "Isporuka je već potvrđena."
                : "Označi checklist pre potvrde.";
        }

        private void BtnPotvrdii_Click(object sender, RoutedEventArgs e)
        {
            _isporuka.Status = IsporukaStatus.Isporucena;
            DataService.Instance.UpdateIsporuka(_isporuka);

            MessageBox.Show(
                $"Isporuka #{_isporuka.Id:D4} je uspešno potvrđena!\nPrimalac: {_isporuka.NazivPrimaoca}",
                "Dostava potvrđena", MessageBoxButton.OK, MessageBoxImage.Information);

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
