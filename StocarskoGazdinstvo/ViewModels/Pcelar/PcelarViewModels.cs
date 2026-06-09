using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using StocarskoGazdinstvo.Helpers;
using StocarskoGazdinstvo.Models;
using StocarskoGazdinstvo.Services;

namespace StocarskoGazdinstvo.ViewModels.Pcelar
{
    
    public class KosniceViewModel : BaseViewModel
    {
        private ObservableCollection<Kosnica> _kosnice = new();
        private Kosnica? _selectedKosnica;
        private string? _oznaka, _lokacija, _zdravlje, _napomena, _greska;
        private KosnicaStatus _status = KosnicaStatus.Aktivna;
        private bool _prisustvoPcela = true;
        private bool _editMode;

        public ObservableCollection<Kosnica> Kosnice { get => _kosnice; set => SetProperty(ref _kosnice, value); }
        public Kosnica? SelectedKosnica
        {
            get => _selectedKosnica;
            set
            {
                SetProperty(ref _selectedKosnica, value);
                if (value != null) PopuniFormu(value);
                OnPropertyChanged(nameof(KosnicaIzabrana));
            }
        }
        public bool KosnicaIzabrana => SelectedKosnica != null;
        public string Oznaka       { get => _oznaka;    set => SetProperty(ref _oznaka, value); }
        public string Lokacija     { get => _lokacija;  set => SetProperty(ref _lokacija, value); }
        public string Zdravlje     { get => _zdravlje;  set => SetProperty(ref _zdravlje, value); }
        public string Napomena     { get => _napomena;  set => SetProperty(ref _napomena, value); }
        public string Greska       { get => _greska;    set => SetProperty(ref _greska, value); }
        public KosnicaStatus Status { get => _status;   set => SetProperty(ref _status, value); }
        public bool PrisustvoPcela { get => _prisustvoPcela; set => SetProperty(ref _prisustvoPcela, value); }
        public bool EditMode       { get => _editMode;  set { SetProperty(ref _editMode, value); OnPropertyChanged(nameof(DugmeText)); } }
        public string DugmeText    => EditMode ? "Sačuvaj izmene" : "Dodaj košnicu";
        public System.Array StatusList => System.Enum.GetValues(typeof(KosnicaStatus));

        public RelayCommand DodajCommand    { get; }
        public RelayCommand ObrisiCommand   { get; }
        public RelayCommand OdustaniCommand { get; }

        public KosniceViewModel()
        {
            DodajCommand    = new RelayCommand(Sacuvaj);
            ObrisiCommand   = new RelayCommand(Obrisi, _ => SelectedKosnica != null);
            OdustaniCommand = new RelayCommand(Odustani);
            Ucitaj();
        }

        private void Ucitaj() => Kosnice = new ObservableCollection<Kosnica>(DataService.Instance.GetKosnice());

        private void PopuniFormu(Kosnica k)
        {
            Oznaka = k.Oznaka; Lokacija = k.Lokacija;
            Zdravlje = k.ZdravstvenoStanje; Napomena = k.Napomena;
            Status = k.Status; PrisustvoPcela = k.PrisustvoPcela;
            EditMode = true;
        }

        private void Sacuvaj(object? _)
        {
            Greska = null;
            if (string.IsNullOrWhiteSpace(Oznaka) || string.IsNullOrWhiteSpace(Lokacija))
            { Greska = "Oznaka i lokacija su obavezna polja."; return; }

            if (EditMode && SelectedKosnica != null)
            {
                SelectedKosnica.Oznaka = Oznaka; SelectedKosnica.Lokacija = Lokacija;
                SelectedKosnica.ZdravstvenoStanje = Zdravlje; SelectedKosnica.Status = Status;
                SelectedKosnica.PrisustvoPcela = PrisustvoPcela; SelectedKosnica.Napomena = Napomena;
                DataService.Instance.UpdateKosnica(SelectedKosnica);
                MessageBox.Show("Košnica ažurirana!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                var k = new Kosnica { Oznaka=Oznaka, Lokacija=Lokacija, ZdravstvenoStanje=Zdravlje,
                    Status=Status, PrisustvoPcela=PrisustvoPcela, Napomena=Napomena };
                DataService.Instance.AddKosnica(k);
                MessageBox.Show("Košnica dodata!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            Odustani(null); Ucitaj();
        }

        private void Obrisi(object? _)
        {
            if (SelectedKosnica == null) return;
            if (MessageBox.Show($"Obrisati košnicu '{SelectedKosnica.Oznaka}'?", "Potvrda",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            { DataService.Instance.DeleteKosnica(SelectedKosnica.Id); Odustani(null); Ucitaj(); }
        }

        private void Odustani(object? _)
        {
            Oznaka = Lokacija = Zdravlje = Napomena = Greska = null;
            Status = KosnicaStatus.Aktivna; PrisustvoPcela = true;
            EditMode = false; SelectedKosnica = null;
        }
    }

    
    public class BerbaViewModel : BaseViewModel
    {
        private System.Collections.ObjectModel.ObservableCollection<Proizvodnja> _berbe = new();
        private System.Collections.ObjectModel.ObservableCollection<Kosnica>     _kosnice = new();
        private System.Collections.ObjectModel.ObservableCollection<Kosnica>     _stanjeKosnica = new();
        private Kosnica?  _izabranaKosnica;
        private Kosnica?  _selectedKosnica;
        private string?   _tipMeda, _napomena, _greska;
        private string    _kolicinaStr = "";
        private double    _kolicina;
        private System.DateTime _datum = System.DateTime.Today;

        public System.Collections.ObjectModel.ObservableCollection<Proizvodnja> Berbe          { get => _berbe;         set => SetProperty(ref _berbe, value); }
        public System.Collections.ObjectModel.ObservableCollection<Kosnica>     Kosnice        { get => _kosnice;       set => SetProperty(ref _kosnice, value); }
        public System.Collections.ObjectModel.ObservableCollection<Kosnica>     StanjeKosnica  { get => _stanjeKosnica; set => SetProperty(ref _stanjeKosnica, value); }

        public Kosnica? IzabranaKosnica { get => _izabranaKosnica; set => SetProperty(ref _izabranaKosnica, value); }
        public Kosnica? SelectedKosnica { get => _selectedKosnica; set => SetProperty(ref _selectedKosnica, value); }
        public string?  TipMeda   { get => _tipMeda;   set => SetProperty(ref _tipMeda, value); }
        public string?  Napomena  { get => _napomena;  set => SetProperty(ref _napomena, value); }
        public string?  Greska    { get => _greska;    set => SetProperty(ref _greska, value); }
        public string KolicinaStr
        {
            get => _kolicinaStr;
            set
            {
                SetProperty(ref _kolicinaStr, value);
                
                var clean = value?.Replace(",", ".").Trim() ?? "";
                if (double.TryParse(clean,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var d) && d > 0)
                    _kolicina = d;
                else
                    _kolicina = 0;
            }
        }
        public double Kolicina { get => _kolicina; set { _kolicina = value; } }
        public System.DateTime Datum { get => _datum;  set => SetProperty(ref _datum, value); }

        
        public double UkupnoKg    => Berbe?.Sum(b => b.KolicinaKg) ?? 0;
        public int    BrojAktivnih => DataService.Instance.GetKosnice().Count(k => k.Status == KosnicaStatus.Aktivna);
        public int    BerbaMesec   => Berbe?.Count(b => b.DatumBerbe.Month == System.DateTime.Now.Month
                                                     && b.DatumBerbe.Year  == System.DateTime.Now.Year) ?? 0;

        public RelayCommand DodajCommand            { get; }
        public RelayCommand PosaljiTehnologuCommand  { get; }
        public RelayCommand PovuciOdTehnologaCommand { get; }

        public BerbaViewModel()
        {
            DodajCommand            = new RelayCommand(Dodaj);
            PosaljiTehnologuCommand  = new RelayCommand(PosaljiTehnologu);
            PovuciOdTehnologaCommand = new RelayCommand(PovuciOdTehnologa);
            Ucitaj();
        }

        private void Ucitaj()
        {
            var sveKosnice = DataService.Instance.GetKosnice();
            Kosnice        = new System.Collections.ObjectModel.ObservableCollection<Kosnica>(
                sveKosnice.Where(k => k.Status == KosnicaStatus.Aktivna));
            StanjeKosnica  = new System.Collections.ObjectModel.ObservableCollection<Kosnica>(sveKosnice);
            Berbe          = new System.Collections.ObjectModel.ObservableCollection<Proizvodnja>(
                DataService.Instance.GetProizvodnja().OrderByDescending(b => b.DatumBerbe));
            OnPropertyChanged(nameof(UkupnoKg));
            OnPropertyChanged(nameof(BrojAktivnih));
            OnPropertyChanged(nameof(BerbaMesec));
        }

        private void PosaljiTehnologu(object? parameter)
        {
            var kosnica = parameter as Kosnica ?? SelectedKosnica;
            if (kosnica == null) return;

            if (kosnica.KolicinaMedaKg <= 0 || string.IsNullOrEmpty(kosnica.VrstaMeda) || kosnica.VrstaMeda == "—")
            {
                System.Windows.MessageBox.Show(
                    $"Kosnica {kosnica.Oznaka} nema evidentiranog meda.\nPre slanja dodaj berbu.",
                    "Nema meda", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            
            var vec = DataService.Instance.GetProizvodi()
                .Any(p => p.PoslatKosnicaId == kosnica.Id && p.Status == ProizvodStatus.NaCekanju);
            if (vec)
            {
                System.Windows.MessageBox.Show(
                    $"Serija iz kosnice {kosnica.Oznaka} je vec na cekanju kod tehnologa.",
                    "Vec poslato", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                return;
            }

            
            var potvrda = System.Windows.MessageBox.Show(
                $"Posalji tehnologu na testiranje?\n\n" +
                $"Kosnica: {kosnica.Oznaka}\n" +
                $"Vrsta meda: {kosnica.VrstaMeda}\n" +
                $"Kolicina: {kosnica.KolicinaMedaKg:N1} kg",
                "Potvrda slanja", System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (potvrda != System.Windows.MessageBoxResult.Yes) return;

            var prod = new Proizvod
            {
                Naziv               = $"{kosnica.VrstaMeda} — kosnica {kosnica.Oznaka}",
                TipProizvoda        = "Med",
                KolicinaKg          = kosnica.KolicinaMedaKg,
                Status              = ProizvodStatus.NaCekanju,
                PoslatKosnicaId     = kosnica.Id,
                PoslatKosnicaOznaka = kosnica.Oznaka
            };
            DataService.Instance.AddProizvod(prod);

            System.Windows.MessageBox.Show(
                $"Uspesno poslato tehnologu!\nKosnica {kosnica.Oznaka} — {kosnica.VrstaMeda} ({kosnica.KolicinaMedaKg:N1} kg)",
                "Poslato!", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            Ucitaj();
        }

        
        private void PovuciOdTehnologa(object? parameter)
        {
            var kosnica = parameter as Kosnica ?? SelectedKosnica;
            if (kosnica == null) return;

            var poslatProizvod = DataService.Instance.GetProizvodi()
                .FirstOrDefault(p => p.PoslatKosnicaId == kosnica.Id
                                  && p.Status == ProizvodStatus.NaCekanju);

            if (poslatProizvod == null)
            {
                System.Windows.MessageBox.Show(
                    $"Kosnica {kosnica.Oznaka} nema aktivnog zahteva kod tehnologa.",
                    "Info", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                return;
            }

            var potvrda = System.Windows.MessageBox.Show(
                $"Povuci zahtev od tehnologa?\n\nKosnica: {kosnica.Oznaka}\nProizvod: {poslatProizvod.Naziv}",
                "Povlacenje zahteva", System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (potvrda != System.Windows.MessageBoxResult.Yes) return;

            DataService.Instance.DeleteProizvod(poslatProizvod.Id);
            System.Windows.MessageBox.Show("Zahtev povucen.", "Info",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            Ucitaj();
        }

        private void Dodaj(object? _)
        {
            Greska = null;
            if (IzabranaKosnica == null)
            { Greska = "Izaberite košnicu."; return; }
            if (string.IsNullOrWhiteSpace(TipMeda))
            { Greska = "Izaberite vrstu meda."; return; }
            if (_kolicina <= 0 || string.IsNullOrWhiteSpace(KolicinaStr))
            { Greska = "Unesite ispravnu količinu (npr. 12.5)."; return; }

            
            var p = new Proizvodnja
            {
                KosnicaId     = IzabranaKosnica.Id,
                KosnicaOznaka = IzabranaKosnica.Oznaka,
                TipMeda       = TipMeda,
                KolicinaKg    = Kolicina,
                DatumBerbe    = Datum,
                Napomena      = Napomena
            };
            DataService.Instance.AddProizvodnja(p);

            
            IzabranaKosnica.VrstaMeda      = TipMeda;
            IzabranaKosnica.KolicinaMedaKg = (IzabranaKosnica.KolicinaMedaKg + Kolicina);
            IzabranaKosnica.Poslednjaberba = Datum;
            DataService.Instance.UpdateKosnica(IzabranaKosnica);

            
            var prod = new Proizvod
            {
                Naziv        = $"{TipMeda} — {Datum:dd.MM.yyyy}",
                TipProizvoda = "Med",
                KolicinaKg   = Kolicina,
                Status       = ProizvodStatus.NaCekanju
            };
            DataService.Instance.AddProizvod(prod);

            var poruka = $"Berba evidentirana!\nKosnica {IzabranaKosnica.Oznaka}: +{p.KolicinaKg:N1} kg {p.TipMeda}\nProizvod poslat tehnologu na testiranje.";
            TipMeda = Napomena = Greska = null;
            Kolicina = 0;
            KolicinaStr = "";
            Ucitaj();
            System.Windows.MessageBox.Show(poruka, "Uspeh",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
    }

    
    public class OblastModel
    {
        public string Naziv   { get; set; } = "";
        public string Region  { get; set; } = "";
        public string Boja    { get; set; } = "#555";
        public string[] Gradovi { get; set; } = [];
    }

    
    public class SelidbaViewModel : BaseViewModel
    {
        private System.Collections.ObjectModel.ObservableCollection<Selidba>   _selidbe = new();
        private System.Collections.ObjectModel.ObservableCollection<Kosnica>   _kosnice = new();
        private System.Collections.ObjectModel.ObservableCollection<Vozilo>    _vozila  = new();
        private System.Collections.ObjectModel.ObservableCollection<Grad>      _gradoviRegiona = new();
        private System.Collections.ObjectModel.ObservableCollection<OblastModel> _filterovaneOblasti = new();
        private System.Collections.Generic.List<OblastModel> _sveOblasti = new();

        private Kosnica?     _selectedKosnica;
        private Vozilo?      _selectedVozilo;
        private Grad?        _izabranGrad;
        private string?      _izabranRegion, _napomena, _greska, _oblastSearch;
        private bool         _regionIzabran;
        private System.DateTime _datum = System.DateTime.Today;

        public System.Collections.ObjectModel.ObservableCollection<Selidba>    Selidbe            { get => _selidbe;            set => SetProperty(ref _selidbe, value); }
        public System.Collections.ObjectModel.ObservableCollection<Kosnica>    SveKosniceSaLokacijom => new System.Collections.ObjectModel.ObservableCollection<Kosnica>(DataService.Instance.GetKosnice());
        public System.Collections.ObjectModel.ObservableCollection<Kosnica>    Kosnice            { get => _kosnice;            set => SetProperty(ref _kosnice, value); }
        public System.Collections.ObjectModel.ObservableCollection<Vozilo>     Vozila             { get => _vozila;             set => SetProperty(ref _vozila, value); }
        public System.Collections.ObjectModel.ObservableCollection<Grad>       GradoviRegiona     { get => _gradoviRegiona;     set => SetProperty(ref _gradoviRegiona, value); }
        public System.Collections.ObjectModel.ObservableCollection<OblastModel> FilterovaneOblasti { get => _filterovaneOblasti; set => SetProperty(ref _filterovaneOblasti, value); }

        public Kosnica?  SelectedKosnica  { get => _selectedKosnica; set => SetProperty(ref _selectedKosnica, value); }
        public Vozilo?   SelectedVozilo   { get => _selectedVozilo;  set => SetProperty(ref _selectedVozilo, value); }
        public Grad?     IzabranGrad      { get => _izabranGrad;     set => SetProperty(ref _izabranGrad, value); }
        public string?   IzabranRegion    { get => _izabranRegion;   set => SetProperty(ref _izabranRegion, value); }
        public string?   Napomena         { get => _napomena;        set => SetProperty(ref _napomena, value); }
        public string?   Greska           { get => _greska;          set => SetProperty(ref _greska, value); }
        public bool      RegionIzabran    { get => _regionIzabran;   set => SetProperty(ref _regionIzabran, value); }
        public System.DateTime Datum      { get => _datum;           set => SetProperty(ref _datum, value); }

        public string? OblastSearch
        {
            get => _oblastSearch;
            set { SetProperty(ref _oblastSearch, value); FilterOblasti(); }
        }

        public RelayCommand ZakaziCommand       { get; }
        public RelayCommand IzaberiOblastCommand { get; }

        public SelidbaViewModel()
        {
            ZakaziCommand        = new RelayCommand(Sacuvaj);
            IzaberiOblastCommand = new RelayCommand(IzaberiOblast);
            Kosnice = new System.Collections.ObjectModel.ObservableCollection<Kosnica>(DataService.Instance.GetKosnice());
            Vozila  = new System.Collections.ObjectModel.ObservableCollection<Vozilo>(DataService.Instance.GetVozila());
            UcitajOblasti();
            Ucitaj();
        }

        private void UcitajOblasti()
        {
            _sveOblasti = new System.Collections.Generic.List<OblastModel>
            {
                
                new() { Naziv="Severnobačka",   Region="Vojvodina", Boja="#388E3C", Gradovi=new[]{"Subotica","Palić","Bajmok","Čantavir","Bačka Topola","Mali Iđoš","Kelebija","Tavankut"} },
                new() { Naziv="Zapadnobačka",   Region="Vojvodina", Boja="#388E3C", Gradovi=new[]{"Sombor","Apatin","Odžaci","Kula","Vrbas","Bač","Sivac","Sonta"} },
                new() { Naziv="Južnobačka",     Region="Vojvodina", Boja="#43A047", Gradovi=new[]{"Novi Sad","Bačka Palanka","Bečej","Temerin","Žabalj","Srbobran","Futog","Petrovaradin","Sremska Kamenica"} },
                new() { Naziv="Severnobanatska",Region="Vojvodina", Boja="#F9A825", Gradovi=new[]{"Kikinda","Kanjiža","Senta","Ada","Novi Kneževac","Čoka","Mokrin"} },
                new() { Naziv="Srednjobanatska",Region="Vojvodina", Boja="#F9A825", Gradovi=new[]{"Zrenjanin","Žitište","Nova Crnja","Sečanj","Novi Bečej","Plandište","Melenci","Elemir"} },
                new() { Naziv="Južnobanatska",  Region="Vojvodina", Boja="#F57F17", Gradovi=new[]{"Pančevo","Vršac","Bela Crkva","Alibunar","Opovo","Kovačica","Kovin","Crepaja"} },
                new() { Naziv="Sremska",        Region="Vojvodina", Boja="#1565C0", Gradovi=new[]{"Sremska Mitrovica","Ruma","Stara Pazova","Šid","Inđija","Irig","Pećinci","Novi Banovci","Sremski Karlovci"} },
                
                new() { Naziv="Beogradska",     Region="Beograd",   Boja="#BF360C", Gradovi=new[]{"Beograd Centar","Zemun","Novi Beograd","Voždovac","Rakovica","Čukarica","Palilula","Zvezdara","Grocka","Mladenovac","Obrenovac","Surčin","Barajevo"} },
                
                new() { Naziv="Mačvanska",      Region="Zap. Srbija", Boja="#6A1B9A", Gradovi=new[]{"Šabac","Bogatić","Krupanj","Ljubovija","Loznica","Mali Zvornik","Vladimirci"} },
                new() { Naziv="Kolubarska",     Region="Zap. Srbija", Boja="#7B1FA2", Gradovi=new[]{"Valjevo","Lajkovac","Ljig","Mionica","Osečina","Ub","Lazarevac"} },
                new() { Naziv="Zlatiborska",    Region="Zap. Srbija", Boja="#00695C", Gradovi=new[]{"Užice","Arilje","Bajina Bašta","Čajetina","Kosjerić","Nova Varoš","Priboj","Prijepolje","Sjenica","Zlatibor","Tara","Mokra Gora"} },
                new() { Naziv="Moravička",      Region="Centr. Srbija", Boja="#00838F", Gradovi=new[]{"Čačak","Gornji Milanovac","Ivanjica","Lučani"} },
                new() { Naziv="Raška",          Region="Centr. Srbija", Boja="#00838F", Gradovi=new[]{"Novi Pazar","Ivanjica","Kraljevo","Raška","Tutin","Vrnjačka Banja","Kopaonik","Studenica"} },
                new() { Naziv="Rasinska",       Region="Centr. Srbija", Boja="#2E7D32", Gradovi=new[]{"Kruševac","Aleksandrovac","Brus","Ćićevac","Trstenik","Varvarin","Vrnjačka Banja"} },
                new() { Naziv="Šumadijska",     Region="Centr. Srbija", Boja="#5D4037", Gradovi=new[]{"Kragujevac","Aranđelovac","Batočina","Knić","Lapovo","Rača","Topola","Orašac"} },
                
                new() { Naziv="Podunavska",     Region="Ist. Srbija", Boja="#880E4F", Gradovi=new[]{"Smederevo","Smederevska Palanka","Velika Plana","Požarevac"} },
                new() { Naziv="Braničevska",    Region="Ist. Srbija", Boja="#880E4F", Gradovi=new[]{"Požarevac","Veliko Gradište","Golubac","Žabari","Žagubica","Kučevo","Petrovac na Mlavi"} },
                new() { Naziv="Pomoravska",     Region="Ist. Srbija", Boja="#4E342E", Gradovi=new[]{"Jagodina","Ćuprija","Despotovac","Paraćin","Rekovac","Svilajnac"} },
                new() { Naziv="Borska",         Region="Ist. Srbija", Boja="#37474F", Gradovi=new[]{"Bor","Kladovo","Majdanpek","Negotin"} },
                new() { Naziv="Zaječarska",     Region="Ist. Srbija", Boja="#455A64", Gradovi=new[]{"Zaječar","Boljevac","Knjaževac","Sokobanja","Gamzigrad"} },
                
                new() { Naziv="Nišavska",       Region="Juž. Srbija", Boja="#006064", Gradovi=new[]{"Niš","Aleksinac","Doljevac","Gadžin Han","Merošina","Ražanj","Svrljig","Niška Banja"} },
                new() { Naziv="Toplička",       Region="Juž. Srbija", Boja="#006064", Gradovi=new[]{"Prokuplje","Blace","Kuršumlija","Žitorađa"} },
                new() { Naziv="Pirotska",       Region="Juž. Srbija", Boja="#00796B", Gradovi=new[]{"Pirot","Babušnica","Bela Palanka","Dimitrovgrad","Temska"} },
                new() { Naziv="Jablanička",     Region="Juž. Srbija", Boja="#00796B", Gradovi=new[]{"Leskovac","Bojnik","Crna Trava","Lebane","Medveđa","Vlasotince","Grdelica"} },
                new() { Naziv="Pčinjska",       Region="Juž. Srbija", Boja="#004D40", Gradovi=new[]{"Vranje","Bosilegrad","Bujanovac","Preševo","Surdulica","Vladičin Han"} },
                new() { Naziv="Kosovska",       Region="Kosovo",      Boja="#757575", Gradovi=new[]{"Priština","Prizren","Peć","Mitrovica","Gnjilane","Uroševac","Đakovica"} },
            };
            FilterOblasti();
        }

        private void FilterOblasti()
        {
            var filtered = _sveOblasti.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(OblastSearch))
                filtered = filtered.Where(o =>
                    o.Naziv.Contains(OblastSearch, System.StringComparison.OrdinalIgnoreCase) ||
                    o.Region.Contains(OblastSearch, System.StringComparison.OrdinalIgnoreCase));
            FilterovaneOblasti = new System.Collections.ObjectModel.ObservableCollection<OblastModel>(filtered);
        }

        private void IzaberiOblast(object? parameter)
        {
            if (parameter is not OblastModel oblast) return;
            IzabranRegion = oblast.Naziv;
            RegionIzabran = true;
            IzabranGrad   = null;
            GradoviRegiona = new System.Collections.ObjectModel.ObservableCollection<Grad>(
                System.Array.ConvertAll(oblast.Gradovi, n => new Grad { Naziv = n, Region = oblast.Naziv }));
        }

        private void Ucitaj() =>
            Selidbe = new System.Collections.ObjectModel.ObservableCollection<Selidba>(
                DataService.Instance.GetSelidbe());

        private void Sacuvaj(object? _)
        {
            Greska = null;
            if (SelectedKosnica == null)
            { Greska = "Izaberite kosnicu."; return; }
            if (IzabranGrad == null || string.IsNullOrEmpty(IzabranGrad.Naziv))
            { Greska = "Izaberite oblast i grad."; return; }

            var lokacija = $"{IzabranGrad.Naziv} ({IzabranRegion})";
            var vozilo   = SelectedVozilo?.RegistarskaOznaka ?? "—";

            var s = new Selidba
            {
                KosnicaId     = SelectedKosnica.Id,
                KosnicaOznaka = SelectedKosnica.Oznaka,
                NovaLokacija  = lokacija,
                DatumSelidbe  = Datum,
                Status        = $"Odnesena | Vozilo: {vozilo}"
            };
            DataService.Instance.AddSelidba(s);
            SelectedKosnica.Lokacija = lokacija;
            DataService.Instance.UpdateKosnica(SelectedKosnica);

            Napomena = Greska = null;
            IzabranGrad = null;
            Ucitaj();
            System.Windows.MessageBox.Show(
                $"Kosnica {SelectedKosnica.Oznaka} odnesena u {lokacija}\nVozilo: {vozilo}",
                "Lokacija upisana", System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }
    }
}