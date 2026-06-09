using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using StocarskoGazdinstvo.Helpers;
using StocarskoGazdinstvo.Models;
using StocarskoGazdinstvo.Services;

namespace StocarskoGazdinstvo.ViewModels.Admin
{
    public class KorisniciViewModel : BaseViewModel
    {
        private ObservableCollection<User> _korisnici;
        private System.Collections.Generic.List<User> _sviKorisnici;
        private User _selectedUser;
        private string _noviUsername, _noviFullName, _novaLozinka, _potvrdiLozinka, _porukaGreske, _searchText;
        private UserRole _novaUloga;
        private bool _editMode;
        private string _filterUloga = "Sve";

        public ObservableCollection<User> Korisnici { get => _korisnici; set => SetProperty(ref _korisnici, value); }

        public User SelectedUser
        {
            get => _selectedUser;
            set { SetProperty(ref _selectedUser, value); OnPropertyChanged(nameof(KorisnikIzabran)); }
        }

        public string NoviUsername   { get => _noviUsername;   set => SetProperty(ref _noviUsername, value); }
        public string NoviFullName   { get => _noviFullName;   set => SetProperty(ref _noviFullName, value); }
        public string NovaLozinka
        {
            get => _novaLozinka;
            set
            {
                SetProperty(ref _novaLozinka, value);
                OnPropertyChanged(nameof(PwMin8Chars));
                OnPropertyChanged(nameof(PwHasUpper));
                OnPropertyChanged(nameof(PwHasDigit));
                OnPropertyChanged(nameof(PwHasSpecial));
            }
        }
        public string PotvrdiLozinka { get => _potvrdiLozinka; set => SetProperty(ref _potvrdiLozinka, value); }

        
        public bool PwMin8Chars  => (NovaLozinka?.Length ?? 0) >= 8;
        public bool PwHasUpper   => NovaLozinka?.Any(char.IsUpper) ?? false;
        public bool PwHasDigit   => NovaLozinka?.Any(char.IsDigit) ?? false;
        public bool PwHasSpecial => NovaLozinka?.Any(c => "!@#$%^&*()_+-=[]{}|;:,.<>?".Contains(c)) ?? false;
        public string PorukaGreske   { get => _porukaGreske;   set => SetProperty(ref _porukaGreske, value); }
        public UserRole NovaUloga    { get => _novaUloga;      set => SetProperty(ref _novaUloga, value); }
        public bool KorisnikIzabran  => SelectedUser != null;

        public bool EditMode
        {
            get => _editMode;
            set { SetProperty(ref _editMode, value); OnPropertyChanged(nameof(NaslovForme)); OnPropertyChanged(nameof(DugmeTekst)); }
        }
        public string NaslovForme => EditMode ? "✏️  Izmeni korisnika" : "➕  Dodaj novog korisnika";
        public string DugmeTekst  => EditMode ? "💾  Sačuvaj izmene"   : "➕  Dodaj korisnika";

        private double _iznosOd = 0;
        private double _iznosDo = double.MaxValue;
        private string? _iznosOdStr, _iznosDoStr;

        public string SearchText
        {
            get => _searchText;
            set { SetProperty(ref _searchText, value); PrimeniFilter(); }
        }
        public string? IznosOdStr
        {
            get => _iznosOdStr;
            set { SetProperty(ref _iznosOdStr, value);
                  _iznosOd = double.TryParse(value?.Replace(",","."), System.Globalization.NumberStyles.Any,
                      System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : 0;
                  PrimeniFilter(); }
        }
        public string? IznosDoStr
        {
            get => _iznosDoStr;
            set { SetProperty(ref _iznosDoStr, value);
                  _iznosDo = double.TryParse(value?.Replace(",","."), System.Globalization.NumberStyles.Any,
                      System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : double.MaxValue;
                  PrimeniFilter(); }
        }
        public string FilterUloga
        {
            get => _filterUloga;
            set { SetProperty(ref _filterUloga, value); PrimeniFilter(); }
        }

        public string[] UlogeFilter => new[] { "Sve", "Administrator", "Pcelar", "Tehnolog", "Prodavac", "Vozac" };
        public System.Array UlogeList => System.Enum.GetValues(typeof(UserRole));

        public RelayCommand SacuvajCommand     { get; }
        public RelayCommand IzmeniCommand      { get; }
        public RelayCommand OdustaniCommand    { get; }
        public RelayCommand DeaktivirajCommand  { get; }
        public RelayCommand AktivirajCommand    { get; }
        public RelayCommand ObrisiCommand       { get; }

        public KorisniciViewModel()
        {
            SacuvajCommand     = new RelayCommand(Sacuvaj);
            IzmeniCommand      = new RelayCommand(UcitajZaIzmenu, _ => KorisnikIzabran);
            OdustaniCommand    = new RelayCommand(Odustani);
            DeaktivirajCommand  = new RelayCommand(Deaktiviraj,  _ => SelectedUser?.IsActive == true);
            AktivirajCommand    = new RelayCommand(Aktiviraj,    _ => SelectedUser?.IsActive == false);
            ObrisiCommand       = new RelayCommand(Obrisi,       _ => KorisnikIzabran);
            UcitajKorisnike();
        }

        private void UcitajKorisnike()
        {
            _sviKorisnici = DataService.Instance.GetUsers();
            PrimeniFilter();
        }

        private void PrimeniFilter()
        {
            if (_sviKorisnici == null) return;
            var f = _sviKorisnici.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(SearchText))
                f = f.Where(u => u.Username.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase)
                               || u.FullName.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase));
            if (FilterUloga != "Sve")
                f = f.Where(u => u.Role.ToString() == FilterUloga);
            Korisnici = new ObservableCollection<User>(f);
        }

        private void UcitajZaIzmenu(object _)
        {
            if (SelectedUser == null) return;
            NoviUsername   = SelectedUser.Username;
            NoviFullName   = SelectedUser.FullName;
            NovaUloga      = SelectedUser.Role;
            NovaLozinka    = string.Empty;
            PotvrdiLozinka = string.Empty;
            PorukaGreske   = null;
            EditMode       = true;
        }

        private void Sacuvaj(object parameter)
        {
            if (parameter is object[] pbs)
            {
                if (pbs[0] is PasswordBox pb1) NovaLozinka    = pb1.Password;
                if (pbs[1] is PasswordBox pb2) PotvrdiLozinka = pb2.Password;
            }

            PorukaGreske = null;

            if (string.IsNullOrWhiteSpace(NoviUsername) || string.IsNullOrWhiteSpace(NoviFullName))
            { PorukaGreske = "Korisničko ime i ime su obavezni."; return; }

            bool menjajLozinku = !string.IsNullOrWhiteSpace(NovaLozinka) || !EditMode;

            if (menjajLozinku)
            {
                if (string.IsNullOrWhiteSpace(NovaLozinka))
                { PorukaGreske = "Unesite lozinku."; return; }
                if (NovaLozinka != PotvrdiLozinka)
                { PorukaGreske = "Lozinke se ne podudaraju!"; return; }
                if (!AuthService.ValidatePassword(NovaLozinka, out var err))
                { PorukaGreske = err; return; }
            }

            if (EditMode && SelectedUser != null)
            {
                if (SelectedUser.Username != NoviUsername &&
                    DataService.Instance.GetUsers().Any(u => u.Username == NoviUsername))
                { PorukaGreske = "Korisničko ime već postoji."; return; }

                SelectedUser.Username = NoviUsername;
                SelectedUser.FullName = NoviFullName;
                SelectedUser.Role     = NovaUloga;
                if (menjajLozinku)
                    SelectedUser.PasswordHash = AuthService.HashPassword(NovaLozinka);
                DataService.Instance.UpdateUser(SelectedUser);
                MessageBox.Show("Korisnik izmenjen!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                if (DataService.Instance.GetUsers().Any(u => u.Username == NoviUsername))
                { PorukaGreske = "Korisničko ime već postoji."; return; }
                var user = new User(0, NoviUsername, AuthService.HashPassword(NovaLozinka), NoviFullName, NovaUloga);
                DataService.Instance.AddUser(user);
                MessageBox.Show("Korisnik dodat!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            Odustani(null);
            UcitajKorisnike();
        }

        private void Odustani(object _)
        {
            NoviUsername = NoviFullName = NovaLozinka = PotvrdiLozinka = string.Empty;
            PorukaGreske = null;
            EditMode     = false;
            SelectedUser = null;
        }

        private void Deaktiviraj(object _)
        {
            if (SelectedUser == null) return;
            if (MessageBox.Show($"Deaktivirati '{SelectedUser.FullName}'?", "Potvrda",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            { DataService.Instance.DeactivateUser(SelectedUser.Id); UcitajKorisnike(); }
        }

        private void Aktiviraj(object _)
        {
            if (SelectedUser == null) return;
            SelectedUser.IsActive = true;
            DataService.Instance.UpdateUser(SelectedUser);
            UcitajKorisnike();
            MessageBox.Show("Korisnik aktiviran!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Obrisi(object _)
        {
            if (SelectedUser == null) return;
            var res = MessageBox.Show(
                $"TRAJNO obrisati korisnika '{SelectedUser.Username}'?\nOva akcija se ne moze ponistiti!",
                "Brisanje korisnika", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res != MessageBoxResult.Yes) return;
            DataService.Instance.DeleteUser(SelectedUser.Id);
            SelectedUser = null;
            UcitajKorisnike();
            MessageBox.Show("Korisnik obrisan.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    
    public class FinansijeViewModel : BaseViewModel
    {
        private ObservableCollection<FinansijskaTransakcija> _transakcije;
        private System.Collections.Generic.List<FinansijskaTransakcija> _sveTransakcije;
        private decimal _ukupnoPrihodi, _ukupnoTroskovi;
        private string _noviOpis, _novaKategorija, _porukaGreske, _searchText;
        private decimal _noviIznos;
        private TransakcijaVrsta _novaVrsta;
        private System.DateTime _noviDatum = System.DateTime.Today;

        public ObservableCollection<FinansijskaTransakcija> Transakcije { get => _transakcije; set => SetProperty(ref _transakcije, value); }
        public decimal UkupnoPrihodi  { get => _ukupnoPrihodi;  set => SetProperty(ref _ukupnoPrihodi, value); }
        public decimal UkupnoTroskovi { get => _ukupnoTroskovi; set => SetProperty(ref _ukupnoTroskovi, value); }
        public decimal Bilans         => UkupnoPrihodi - UkupnoTroskovi;
        public bool    BilansPoztivan => Bilans >= 0;

        private double _iznosOd = 0;
        private double _iznosDo = double.MaxValue;
        private string? _iznosOdStr, _iznosDoStr;

        public string SearchText
        {
            get => _searchText;
            set { SetProperty(ref _searchText, value); PrimeniFilter(); }
        }
        public string? IznosOdStr
        {
            get => _iznosOdStr;
            set { SetProperty(ref _iznosOdStr, value);
                  _iznosOd = double.TryParse(value?.Replace(",","."), System.Globalization.NumberStyles.Any,
                      System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : 0;
                  PrimeniFilter(); }
        }
        public string? IznosDoStr
        {
            get => _iznosDoStr;
            set { SetProperty(ref _iznosDoStr, value);
                  _iznosDo = double.TryParse(value?.Replace(",","."), System.Globalization.NumberStyles.Any,
                      System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : double.MaxValue;
                  PrimeniFilter(); }
        }
        public string NoviOpis       { get => _noviOpis;       set => SetProperty(ref _noviOpis, value); }
        public string NovaKategorija { get => _novaKategorija; set => SetProperty(ref _novaKategorija, value); }
        public decimal NoviIznos     { get => _noviIznos;      set => SetProperty(ref _noviIznos, value); }
        public TransakcijaVrsta NovaVrsta { get => _novaVrsta; set => SetProperty(ref _novaVrsta, value); }
        public System.DateTime NoviDatum  { get => _noviDatum; set => SetProperty(ref _noviDatum, value); }
        public string PorukaGreske   { get => _porukaGreske;   set => SetProperty(ref _porukaGreske, value); }
        public System.Array VrsteList => System.Enum.GetValues(typeof(TransakcijaVrsta));

        public RelayCommand DodajTransakcijuCommand { get; }

        public FinansijeViewModel()
        {
            DodajTransakcijuCommand = new RelayCommand(DodajTransakciju);
            UcitajFinansije();
        }

        private void UcitajFinansije()
        {
            _sveTransakcije = DataService.Instance.GetFinansije().OrderByDescending(t => t.Datum).ToList();
            UkupnoPrihodi   = _sveTransakcije.Where(t => t.Vrsta == TransakcijaVrsta.Prihod).Sum(t => t.Iznos);
            UkupnoTroskovi  = _sveTransakcije.Where(t => t.Vrsta == TransakcijaVrsta.Trosak).Sum(t => t.Iznos);
            OnPropertyChanged(nameof(Bilans));
            OnPropertyChanged(nameof(BilansPoztivan));
            PrimeniFilter();
        }

        private void PrimeniFilter()
        {
            if (_sveTransakcije == null) return;
            var f = _sveTransakcije.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(SearchText))
                f = f.Where(t => (t.Opis?.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase) ?? false)
                               || (t.Kategorija?.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase) ?? false));
            
            f = f.Where(t => (double)t.Iznos >= _iznosOd && (double)t.Iznos <= _iznosDo);
            Transakcije = new ObservableCollection<FinansijskaTransakcija>(f);
        }

        private void DodajTransakciju(object _)
        {
            PorukaGreske = null;
            if (string.IsNullOrWhiteSpace(NoviOpis) || NoviIznos <= 0)
            { PorukaGreske = "Unesite opis i iznos veći od 0."; return; }

            DataService.Instance.AddTransakcija(new FinansijskaTransakcija
            {
                Vrsta = NovaVrsta, Iznos = NoviIznos, Opis = NoviOpis, Datum = NoviDatum,
                Kategorija = string.IsNullOrWhiteSpace(NovaKategorija) ? "Ostalo" : NovaKategorija
            });
            NoviOpis = NovaKategorija = string.Empty;
            NoviIznos = 0;
            NoviDatum = System.DateTime.Today;
            UcitajFinansije();
        }
    }
}
