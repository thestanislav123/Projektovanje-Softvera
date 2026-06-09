using System.Windows;
using System.Windows.Media;
using StocarskoGazdinstvo.Models;

namespace StocarskoGazdinstvo.Views.Admin
{
    public partial class RacunWindow : Window
    {
        public RacunWindow(FinansijskaTransakcija t)
        {
            InitializeComponent();

            
            BrojRacuna.Text    = $"TRN-{t.Id:D6}";
            DatumText.Text     = t.Datum.ToString("dd.MM.yyyy");
            KategorijaText.Text = t.Kategorija ?? "-";
            VrstaText.Text     = t.Vrsta.ToString();
            OpisText.Text      = t.Opis ?? "-";
            IznosText.Text     = $"{t.Iznos:N0} RSD";
            FooterDatum.Text   = $"Generisano: {System.DateTime.Now:dd.MM.yyyy HH:mm}";

            
            if (t.Vrsta == TransakcijaVrsta.Prihod)
            {
                IznosBorder.Background = new SolidColorBrush(Color.FromRgb(27, 94, 32));
                VrstaText.Foreground   = new SolidColorBrush(Color.FromRgb(27, 94, 32));
            }
            else
            {
                IznosBorder.Background = new SolidColorBrush(Color.FromRgb(183, 28, 28));
                VrstaText.Foreground   = new SolidColorBrush(Color.FromRgb(183, 28, 28));
            }
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e) => Close();
    }
}
