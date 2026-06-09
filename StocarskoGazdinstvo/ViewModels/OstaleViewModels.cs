using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using StocarskoGazdinstvo.Helpers;
using StocarskoGazdinstvo.Models;
using StocarskoGazdinstvo.Services;

namespace StocarskoGazdinstvo.ViewModels.Tehnolog
{
    public class KontrolaViewModel : BaseViewModel
    {
        private ObservableCollection<Proizvod> _proizvodiNaCekanju = new();
        private ObservableCollection<Proizvod> _proizvodiZavrseni  = new();
        private Proizvod _selected;
        private string   _razlogOdbijanja, _greska, _selectedRazlog, _napomena;
        private int      _ocenaKvaliteta = 3;

        
        private int _ukupnoTestirano, _odobreno, _odbijeno;
        private double _ukupnoKg;

        public ObservableCollection<Proizvod> ProizvodiNaCekanju { get => _proizvodiNaCekanju; set => SetProperty(ref _proizvodiNaCekanju, value); }
        public ObservableCollection<Proizvod> ProizvodiZavrseni  { get => _proizvodiZavrseni;  set => SetProperty(ref _proizvodiZavrseni, value); }

        public Proizvod Selected
        {
            get => _selected;
            set { SetProperty(ref _selected, value);
                  OnPropertyChanged(nameof(MozeOdobriti));
                  OnPropertyChanged(nameof(MozeOdbiti));
                  OnPropertyChanged(nameof(SelectedNotNull)); }
        }

        public string RazlogOdbijanja { get => _razlogOdbijanja; set => SetProperty(ref _razlogOdbijanja, value); }
        public string Greska          { get => _greska;           set => SetProperty(ref _greska, value); }
        public string Napomena        { get => _napomena;         set => SetProperty(ref _napomena, value); }
        public string SelectedRazlog
        {
            get => _selectedRazlog;
            set { SetProperty(ref _selectedRazlog, value);
                  if (!string.IsNullOrEmpty(value) && value != "Drugi razlog...")
                      RazlogOdbijanja = value; }
        }
        public int OcenaKvaliteta
        {
            get => _ocenaKvaliteta;
            set { SetProperty(ref _ocenaKvaliteta, value); OnPropertyChanged(nameof(OcenaStars)); }
        }
        public string OcenaStars => OcenaKvaliteta switch
        {
            1 => "★☆☆☆☆  Los",
            2 => "★★☆☆☆  Ispod proseka",
            3 => "★★★☆☆  Prosecan",
            4 => "★★★★☆  Dobar",
            5 => "★★★★★  Odlican",
            _ => "—"
        };
        public string[] RazloziLista => RazloziOdbijanja.Lista;

        public bool MozeOdobriti  => Selected?.Status == ProizvodStatus.NaCekanju;
        public bool MozeOdbiti    => Selected?.Status == ProizvodStatus.NaCekanju;
        public bool SelectedNotNull => Selected != null;

        public int    UkupnoTestirano { get => _ukupnoTestirano; set => SetProperty(ref _ukupnoTestirano, value); }
        public int    Odobreno        { get => _odobreno;        set => SetProperty(ref _odobreno, value); }
        public int    Odbijeno        { get => _odbijeno;        set => SetProperty(ref _odbijeno, value); }
        public double UkupnoKg        { get => _ukupnoKg;        set => SetProperty(ref _ukupnoKg, value); }
        public string ProcOdobrenih   => UkupnoTestirano > 0 ? $"{(double)Odobreno/UkupnoTestirano*100:N0}%" : "—";

        public RelayCommand OdobriCommand { get; }
        public RelayCommand OdbijCommand  { get; }

        public KontrolaViewModel()
        {
            OdobriCommand = new RelayCommand(Odobri, _ => MozeOdobriti);
            OdbijCommand  = new RelayCommand(Odbij,  _ => MozeOdbiti);
            Ucitaj();
        }

        private void Ucitaj()
        {
            var svi = DataService.Instance.GetProizvodi();
            ProizvodiNaCekanju = new ObservableCollection<Proizvod>(
                svi.Where(p => p.Status == ProizvodStatus.NaCekanju));
            ProizvodiZavrseni  = new ObservableCollection<Proizvod>(
                svi.Where(p => p.Status != ProizvodStatus.NaCekanju)
                   .OrderByDescending(p => p.DatumTestiranja));

            var ovajMesec = svi.Where(p => p.DatumTestiranja.HasValue
                && p.DatumTestiranja.Value.Month == System.DateTime.Now.Month
                && p.DatumTestiranja.Value.Year  == System.DateTime.Now.Year).ToList();
            UkupnoTestirano = ovajMesec.Count;
            Odobreno        = ovajMesec.Count(p => p.Status == ProizvodStatus.Odobren);
            Odbijeno        = ovajMesec.Count(p => p.Status == ProizvodStatus.Odbijen);
            UkupnoKg        = ovajMesec.Where(p => p.Status == ProizvodStatus.Odobren).Sum(p => p.KolicinaKg);
            OnPropertyChanged(nameof(ProcOdobrenih));
        }

        private void Odobri(object _)
        {
            if (Selected == null) return;
            Selected.Status          = ProizvodStatus.Odobren;
            Selected.DatumTestiranja = System.DateTime.Now;
            Selected.OcenaKvaliteta  = OcenaKvaliteta;
            Selected.Napomena        = Napomena;
            DataService.Instance.UpdateProizvod(Selected);
            var naziv = Selected.Naziv;
            OcenaKvaliteta = 3; Napomena = null;
            Ucitaj();
            MessageBox.Show($"Proizvod odobren!\n{naziv}\nOcena: {OcenaStars}",
                "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Odbij(object _)
        {
            Greska = null;
            if (Selected == null) return;
            if (string.IsNullOrWhiteSpace(RazlogOdbijanja))
            { Greska = "Izaberite ili unesite razlog odbijanja."; return; }
            Selected.Status          = ProizvodStatus.Odbijen;
            Selected.RazlogOdbijanja = RazlogOdbijanja;
            Selected.DatumTestiranja = System.DateTime.Now;
            Selected.OcenaKvaliteta  = 1;
            DataService.Instance.UpdateProizvod(Selected);
            RazlogOdbijanja = SelectedRazlog = Greska = null;
            Ucitaj();
            MessageBox.Show("Proizvod odbijen.", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}

namespace StocarskoGazdinstvo.ViewModels.Prodavac
{
    public class RadnjaViewModel : BaseViewModel
    {
        private ObservableCollection<ZaliheProizvoda> _zalihe;
        private bool _radnjaOtvorena;
        private string? _filterTekst;
        private System.Collections.Generic.List<ZaliheProizvoda> _sveZalihe = new();

        public ObservableCollection<ZaliheProizvoda> Zalihe { get => _zalihe; set => SetProperty(ref _zalihe, value); }

        public string? FilterTekst
        {
            get => _filterTekst;
            set { SetProperty(ref _filterTekst, value); FilterZalihe(); }
        }

        private void FilterZalihe()
        {
            var filtered = _sveZalihe.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(FilterTekst))
                filtered = filtered.Where(z => z.NazivProizvoda?.Contains(FilterTekst,
                    System.StringComparison.OrdinalIgnoreCase) ?? false);
            Zalihe = new ObservableCollection<ZaliheProizvoda>(filtered);
            OnPropertyChanged(nameof(BrojKritičnih));
        }
        public bool RadnjaOtvorena { get => _radnjaOtvorena; set { SetProperty(ref _radnjaOtvorena, value); OnPropertyChanged(nameof(StatusText)); OnPropertyChanged(nameof(StatusColor)); } }
        public string StatusText  => RadnjaOtvorena ? "OTVORENO" : "ZATVORENO";
        public string StatusColor => RadnjaOtvorena ? "#27AE60" : "#E74C3C";
        public int BrojKritičnih  => Zalihe?.Count(z => z.TrebaDopuna) ?? 0;

        public RelayCommand OtvoriCommand  { get; }
        public RelayCommand ZatvoriCommand { get; }

        public RadnjaViewModel()
        {
            OtvoriCommand  = new RelayCommand(_ => { RadnjaOtvorena = true; });
            ZatvoriCommand = new RelayCommand(_ => { RadnjaOtvorena = false; });
            Ucitaj();
        }

        private void Ucitaj() => Zalihe = new ObservableCollection<ZaliheProizvoda>(DataService.Instance.GetZalihe());
    }

    
    public class ZahteviViewModel : BaseViewModel
    {
        private ObservableCollection<ZahtevZaDopunu> _zahtevi;
        private ObservableCollection<ZaliheProizvoda> _zalihe;
        private ZaliheProizvoda? _selectedZalihe;
        private string? _napomena, _greska, _adresaDostave;
        private double _trazenaKolicina;

        public ObservableCollection<ZahtevZaDopunu> Zahtevi   { get => _zahtevi;        set => SetProperty(ref _zahtevi, value); }
        public ObservableCollection<ZaliheProizvoda> Zalihe   { get => _zalihe;         set => SetProperty(ref _zalihe, value); }
        public ZaliheProizvoda? SelectedZalihe                 { get => _selectedZalihe; set => SetProperty(ref _selectedZalihe, value); }
        public string? Napomena       { get => _napomena;       set => SetProperty(ref _napomena, value); }
        public string? Greska         { get => _greska;         set => SetProperty(ref _greska, value); }
        public string? AdresaDostave  { get => _adresaDostave;  set => SetProperty(ref _adresaDostave, value); }
        public double TrazenaKolicina { get => _trazenaKolicina; set => SetProperty(ref _trazenaKolicina, value); }

        public RelayCommand PodnestiCommand { get; }

        public ZahteviViewModel()
        {
            PodnestiCommand = new RelayCommand(Podnesti);
            Zalihe = new ObservableCollection<ZaliheProizvoda>(DataService.Instance.GetZalihe());
            Ucitaj();
        }

        private void Ucitaj() => Zahtevi = new ObservableCollection<ZahtevZaDopunu>(
            DataService.Instance.GetZahtevi().OrderByDescending(z => z.DatumKreiranja));

        private void Podnesti(object? _)
        {
            Greska = null;
            if (SelectedZalihe == null || TrazenaKolicina <= 0)
            { Greska = "Izaberite proizvod i unesite traženu količinu."; return; }
            if (string.IsNullOrWhiteSpace(AdresaDostave))
            { Greska = "Unesite adresu dostave."; return; }

            var z = new ZahtevZaDopunu
            {
                NazivProizvoda  = SelectedZalihe.NazivProizvoda,
                TrazenaKolicina = TrazenaKolicina,
                Napomena        = $"{Napomena} | Adresa: {AdresaDostave}",
                Status          = ZahtevStatus.NaCekanju,
                KreiraoKorisnik = AuthService.Instance.CurrentUser?.Username
            };
            DataService.Instance.AddZahtev(z);
            TrazenaKolicina = 0; Napomena = Greska = AdresaDostave = string.Empty;
            Ucitaj();
            MessageBox.Show("Zahtev za dopunu podnet! Admin ce odobriti i vozac ce dobiti rutu.",
                "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

}

namespace StocarskoGazdinstvo.ViewModels.Admin
{
    using StocarskoGazdinstvo.Models;
    using StocarskoGazdinstvo.Services;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Windows;
    
    public class ZahteviAdminViewModel : BaseViewModel
    {
        private ObservableCollection<ZahtevZaDopunu> _zahtevi;
        private ObservableCollection<Vozilo>         _vozila;
        private ZahtevZaDopunu? _selected;
        private Vozilo?         _selectedVozilo;
        private string?         _greska;

        public ObservableCollection<ZahtevZaDopunu> Zahtevi { get => _zahtevi; set => SetProperty(ref _zahtevi, value); }
        public ObservableCollection<Vozilo>         Vozila  { get => _vozila;  set => SetProperty(ref _vozila, value); }

        public ZahtevZaDopunu? Selected
        {
            get => _selected;
            set { SetProperty(ref _selected, value);
                  OnPropertyChanged(nameof(MozeOdobriti));
                  OnPropertyChanged(nameof(MozeOdbiti)); }
        }
        public Vozilo?  SelectedVozilo { get => _selectedVozilo; set => SetProperty(ref _selectedVozilo, value); }
        public string?  Greska         { get => _greska;          set => SetProperty(ref _greska, value); }
        public bool     MozeOdobriti   => Selected?.Status == ZahtevStatus.NaCekanju;
        public bool     MozeOdbiti     => Selected?.Status == ZahtevStatus.NaCekanju;

        
        public int BrojNaCekanju => DataService.Instance.GetZahtevi()
            .Count(z => z.Status == ZahtevStatus.NaCekanju);

        public RelayCommand OdobriCommand { get; }
        public RelayCommand OdbijCommand  { get; }

        public ZahteviAdminViewModel()
        {
            OdobriCommand = new RelayCommand(Odobri, _ => MozeOdobriti);
            OdbijCommand  = new RelayCommand(Odbij,  _ => MozeOdbiti);
            Vozila  = new ObservableCollection<Vozilo>(DataService.Instance.GetVozila()
                .Where(v => v.Status == VoziloStatus.Dostupno));
            Ucitaj();
        }

        private void Ucitaj()
        {
            Zahtevi = new ObservableCollection<ZahtevZaDopunu>(
                DataService.Instance.GetZahtevi().OrderByDescending(z => z.DatumKreiranja));
            OnPropertyChanged(nameof(BrojNaCekanju));
        }

        private void Odobri(object? _)
        {
            Greska = null;
            if (Selected == null) return;
            if (SelectedVozilo == null)
            { Greska = "Izaberite vozilo koje ce isporuciti robu."; return; }

            
            var napomena = Selected.Napomena ?? "";
            var adresa   = "Radnja - Prodavnica";
            if (napomena.Contains("Adresa:"))
            {
                var idx = napomena.IndexOf("Adresa:");
                adresa  = napomena.Substring(idx + 7).Trim();
            }

            
            Selected.Status = ZahtevStatus.Odobren;
            DataService.Instance.UpdateZahtev(Selected);

            
            var isporuka = new Isporuka
            {
                Adresa         = adresa,
                NazivPrimaoca  = $"Prodavac - {Selected.NazivProizvoda}",
                Status         = IsporukaStatus.Planirana,
                PlaniraniDatum = System.DateTime.Today.AddDays(1),
                VoziloId       = SelectedVozilo.Id,
                VoziloOznaka   = SelectedVozilo.RegistarskaOznaka,
                Napomena       = $"Zahtev za dopunu: {Selected.NazivProizvoda} x{Selected.TrazenaKolicina}"
            };
            DataService.Instance.AddIsporuka(isporuka);

            Ucitaj();
            MessageBox.Show(
                $"Zahtev odobren!\nIsporuka kreirana za vozaca ({SelectedVozilo.RegistarskaOznaka}).\nVozac ce videti rutu u svojoj listi.",
                "Odobreno", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Odbij(object? _)
        {
            if (Selected == null) return;
            Selected.Status = ZahtevStatus.Odbijen;
            DataService.Instance.UpdateZahtev(Selected);
            Ucitaj();
            MessageBox.Show("Zahtev odbijen.", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}

namespace StocarskoGazdinstvo.ViewModels.Vozac
{
    public class IsporukeViewModel : BaseViewModel
    {
        private ObservableCollection<Isporuka> _isporuke;
        private Isporuka _selected;
        private string _greska;

        public ObservableCollection<Isporuka> Isporuke { get => _isporuke; set => SetProperty(ref _isporuke, value); }
        public Isporuka Selected
        {
            get => _selected;
            set { SetProperty(ref _selected, value); OnPropertyChanged(nameof(MozePotvrdititi)); OnPropertyChanged(nameof(SelectedNotNull)); }
        }
        public string Greska   { get => _greska; set => SetProperty(ref _greska, value); }
        public bool MozePotvrdititi  => Selected?.Status == IsporukaStatus.UToku || Selected?.Status == IsporukaStatus.Planirana;
        public bool SelectedNotNull  => Selected != null;

        public RelayCommand PotvrdtiCommand { get; }
        public RelayCommand KreniCommand    { get; }
        public RelayCommand OsveziCommand   { get; }

        public IsporukeViewModel()
        {
            PotvrdtiCommand = new RelayCommand(Potvrditi, _ => MozePotvrdititi);
            KreniCommand    = new RelayCommand(Kreni, _ => Selected?.Status == IsporukaStatus.Planirana);
            OsveziCommand   = new RelayCommand(_ => Ucitaj());
            Ucitaj();
        }

        private void Ucitaj() => Isporuke = new ObservableCollection<Isporuka>(DataService.Instance.GetIsporuke().OrderBy(i => i.PlaniraniDatum));

        private void Kreni(object? _)
        {
            if (Selected == null) return;
            Selected.Status = IsporukaStatus.UToku;
            DataService.Instance.UpdateIsporuka(Selected);
            Ucitaj();
        }

        private void Potvrditi(object? _)
        {
            if (Selected == null) return;
            Selected.Status = IsporukaStatus.Isporucena;
            DataService.Instance.UpdateIsporuka(Selected);
            Ucitaj();
            MessageBox.Show("Dostava potvrdjena!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class VozilaViewModel : BaseViewModel
    {
        private ObservableCollection<Vozilo> _vozila = new();
        private Vozilo _selectedVozilo;
        private string _kolicinaNaftStr = "";
        private double _kolicinaNafte = 0;

        public ObservableCollection<Vozilo> Vozila { get => _vozila; set => SetProperty(ref _vozila, value); }

        public Vozilo SelectedVozilo
        {
            get => _selectedVozilo;
            set { SetProperty(ref _selectedVozilo, value); OnPropertyChanged(nameof(IzabranoVozilo)); }
        }
        public bool IzabranoVozilo => SelectedVozilo != null;

        public string KolicinaNaftStr
        {
            get => _kolicinaNaftStr;
            set
            {
                SetProperty(ref _kolicinaNaftStr, value);
                var clean = (value ?? "").Replace(",", ".");
                double.TryParse(clean, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out _kolicinaNafte);
            }
        }

        public RelayCommand DopuniGorivoCommand  { get; }
        public RelayCommand PrijaviKvarCommand   { get; }
        public RelayCommand PrikazKvaraCommand   { get; }
        public RelayCommand SelectVoziloCommand  { get; }
        public RelayCommand RefreshCommand       { get; }

        public event System.Action<Vozilo> KvarRequested;
        public event System.Action<Vozilo> KvarPrikazRequested;

        public VozilaViewModel()
        {
            DopuniGorivoCommand = new RelayCommand(DopuniGorivo);
            PrijaviKvarCommand  = new RelayCommand(PrijaviKvar);
            PrikazKvaraCommand  = new RelayCommand(PrikazKvara);
            SelectVoziloCommand = new RelayCommand(v => { SelectedVozilo = v as Vozilo; });
            RefreshCommand      = new RelayCommand(_ => Ucitaj());
            Ucitaj();
        }

        private void Ucitaj()
        {
            var lista = DataService.Instance.GetVozila();
            Vozila = new ObservableCollection<Vozilo>(lista);
            
            if (SelectedVozilo == null && lista.Count > 0)
                SelectedVozilo = lista[0];
            else if (SelectedVozilo != null)
                SelectedVozilo = lista.FirstOrDefault(v => v.Id == SelectedVozilo.Id) ?? (lista.Count > 0 ? lista[0] : null);
        }

        private void DopuniGorivo(object parameter)
        {
            var v = parameter as Vozilo ?? SelectedVozilo;
            if (v == null) return;
            if (_kolicinaNafte <= 0)
            {
                MessageBox.Show("Unesite kolicinu goriva u litarima.", "Greska",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            v.GorivoLitara = System.Math.Min(v.GorivoLitara + _kolicinaNafte, v.MaxGorivo);
            DataService.Instance.UpdateVozilo(v);
            KolicinaNaftStr = "";
            _kolicinaNafte = 0;
            Ucitaj();
            MessageBox.Show(
                $"Gorivo dopunjeno!\nVozilo: {v.RegistarskaOznaka}\nNa stanju: {v.GorivoLitara:N1} / {v.MaxGorivo} L",
                "Dopuna goriva", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void PrijaviKvar(object parameter)
        {
            var v = parameter as Vozilo ?? SelectedVozilo;
            if (v == null) return;
            KvarRequested?.Invoke(v);
        }

        private void PrikazKvara(object parameter)
        {
            var v = parameter as Vozilo ?? SelectedVozilo;
            if (v == null) return;
            KvarPrikazRequested?.Invoke(v);
        }
    }
}
