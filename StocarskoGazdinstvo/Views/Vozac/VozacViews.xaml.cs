using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using StocarskoGazdinstvo.Models;
using StocarskoGazdinstvo.ViewModels.Vozac;

namespace StocarskoGazdinstvo.Views.Vozac
{
    public partial class IsporukeView : UserControl
    {
        public IsporukeView() { InitializeComponent(); }

        private void Isporuka_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGrid grid && grid.SelectedItem is Isporuka isporuka)
            {
                var prozor = new IsporukaDetaljiWindow(isporuka) { Owner = Window.GetWindow(this) };
                if (prozor.ShowDialog() == true)
                    if (DataContext is IsporukeViewModel vm) vm.OsveziCommand.Execute(null);
            }
        }
    }

    public partial class VozilaView : UserControl
    {
        public VozilaView()
        {
            InitializeComponent();
            Loaded += (s, e) => WireEvents();
        }

        private void WireEvents()
        {
            if (DataContext is VozilaViewModel vm)
            {
                vm.KvarRequested      += OnKvarRequested;
                vm.KvarPrikazRequested += OnKvarPrikazRequested;
            }
        }

        private void OnKvarRequested(Vozilo v)
        {
            var win = new KvarWindow(v, samoPregled: false) { Owner = Window.GetWindow(this) };
            if (win.ShowDialog() == true)
                if (DataContext is VozilaViewModel vm) vm.RefreshCommand.Execute(null);
        }

        private void OnKvarPrikazRequested(Vozilo v)
        {
            var win = new KvarWindow(v, samoPregled: true) { Owner = Window.GetWindow(this) };
            win.ShowDialog();
        }
    }
}
