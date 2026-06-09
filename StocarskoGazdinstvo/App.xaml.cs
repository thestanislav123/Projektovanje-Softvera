using System.Windows;
using StocarskoGazdinstvo.Data;

namespace StocarskoGazdinstvo
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            
            DispatcherUnhandledException += (s, ex) =>
            {
                System.Windows.MessageBox.Show(
                    $"Doslo je do greske:\n{ex.Exception.Message}\n\nAplikacija ce nastaviti sa radom.",
                    "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
                ex.Handled = true;
            };

            
            using var db = new AppDbContext();
            DatabaseInitializer.Initialize(db);
        }
    }
}
