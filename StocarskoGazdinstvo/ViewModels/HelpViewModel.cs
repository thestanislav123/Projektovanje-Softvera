using System.Collections.ObjectModel;
using System.Linq;
using StocarskoGazdinstvo.Helpers;
using StocarskoGazdinstvo.Models;
using StocarskoGazdinstvo.Services;

namespace StocarskoGazdinstvo.ViewModels
{
    public class HelpSekcija
    {
        public string Ikona    { get; set; } = "";
        public string Naslov   { get; set; } = "";
        public string Opis     { get; set; } = "";
        public ObservableCollection<HelpKorak> Koraci { get; set; } = new();
    }

    public class HelpKorak
    {
        public string Broj  { get; set; } = "";
        public string Tekst { get; set; } = "";
    }

    public class HelpViewModel : BaseViewModel
    {
        private ObservableCollection<HelpSekcija> _sekcije = new();
        private HelpSekcija? _selectedSekcija;
        private string _searchText = "";

        public ObservableCollection<HelpSekcija> Sekcije
        {
            get => _sekcije;
            set => SetProperty(ref _sekcije, value);
        }

        public HelpSekcija? SelectedSekcija
        {
            get => _selectedSekcija;
            set => SetProperty(ref _selectedSekcija, value);
        }

        public string SearchText
        {
            get => _searchText;
            set { SetProperty(ref _searchText, value); Filter(); }
        }

        public string KorisnikIme   => AuthService.Instance.CurrentUser?.FullName ?? "";
        public string KorisnikUloga => AuthService.Instance.CurrentUser?.Role.ToString() ?? "";

        public RelayCommand IzaberiCommand { get; }

        private System.Collections.Generic.List<HelpSekcija> _sve = new();

        public HelpViewModel()
        {
            IzaberiCommand = new RelayCommand(o => SelectedSekcija = o as HelpSekcija);
            UcitajSadrzaj();
        }

        private void UcitajSadrzaj()
        {
            var uloga = AuthService.Instance.CurrentUser?.Role;

            _sve = new System.Collections.Generic.List<HelpSekcija>();

            
            _sve.Add(new HelpSekcija
            {
                Ikona  = "🔐",
                Naslov = "Prijava i bezbednost",
                Opis   = "Kako se prijaviti, promeniti lozinku i zaštititi nalog.",
                Koraci = new()
                {
                    new() { Broj="1", Tekst="Unesite korisničko ime i lozinku na Login ekranu." },
                    new() { Broj="2", Tekst="Kliknite 👁 pored polja za lozinku ako želite da vidite šta kucate." },
                    new() { Broj="3", Tekst="Ako je Caps Lock upaljen, pojaviće se upozorenje ispod polja za lozinku." },
                    new() { Broj="4", Tekst="Lozinka mora imati: min 8 znakova, 1 veliko slovo, 1 broj, 1 specijalni znak (!@#$...)." },
                    new() { Broj="5", Tekst="Ako unesete pogrešne podatke, dugme se menja u 'Pokušaj ponovo'." },
                    new() { Broj="6", Tekst="Za odjavu, kliknite '⬅ Odjavi se' na dnu leve trake." },
                }
            });

            _sve.Add(new HelpSekcija
            {
                Ikona  = "🧭",
                Naslov = "Navigacija",
                Opis   = "Kako se kretati kroz aplikaciju.",
                Koraci = new()
                {
                    new() { Broj="1", Tekst="Leva traka prikazuje samo opcije koje su dostupne vašoj ulozi." },
                    new() { Broj="2", Tekst="Kliknite na bilo koji stavku u levoj traci da otvorite ekran." },
                    new() { Broj="3", Tekst="U gornjem levom uglu uvek piše vaše ime i uloga." },
                    new() { Broj="4", Tekst="Svaki ekran ima tabelu (lista) i formu (unos podataka)." },
                    new() { Broj="5", Tekst="Tabele imaju horizontalni scrollbar ako ima više kolona." },
                }
            });

            
            if (uloga == UserRole.Administrator)
            {
                _sve.Add(new HelpSekcija
                {
                    Ikona  = "👥",
                    Naslov = "Upravljanje korisnicima",
                    Opis   = "Dodavanje, izmena i deaktivacija korisnika sistema.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Korisnici' u levoj traci." },
                        new() { Broj="2", Tekst="Tabela gore prikazuje sve korisnike. Kliknite na korisnika da ga izaberete." },
                        new() { Broj="3", Tekst="Koristite Search bar za brzo pronalaženje korisnika po imenu ili korisničkom imenu." },
                        new() { Broj="4", Tekst="Filter (desno od search bara) filtrira korisnike po ulozi." },
                        new() { Broj="5", Tekst="Forma ispod: unesite podatke i kliknite 'Dodaj korisnika'." },
                        new() { Broj="6", Tekst="Za izmenu: kliknite na korisnika u tabeli → kliknite 'Izmeni izabranog' → promenite → Sačuvaj." },
                        new() { Broj="7", Tekst="Lozinka pri izmeni: ostavite prazno ako ne menjate lozinku." },
                        new() { Broj="8", Tekst="Kliknite 👁 pored lozinke da vidite šta kucate." },
                        new() { Broj="9", Tekst="'Deaktiviraj izabranog' onemogućava korisnika bez brisanja." },
                    }
                });

                _sve.Add(new HelpSekcija
                {
                    Ikona  = "💰",
                    Naslov = "Finansije",
                    Opis   = "Evidencija prihoda i troškova gazdinstva.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Finansije' u levoj traci." },
                        new() { Broj="2", Tekst="Tri kartice gore prikazuju: ukupne prihode, troškove i bilans." },
                        new() { Broj="3", Tekst="Zeleni redovi = prihodi, crveni redovi = troškovi." },
                        new() { Broj="4", Tekst="Dupli klik na transakciju otvara digitalni račun." },
                        new() { Broj="5", Tekst="Search bar filtrira transakcije po opisu ili kategoriji." },
                        new() { Broj="6", Tekst="Nova transakcija: forma desno, izaberite vrstu (Prihod/Trošak), unesite iznos i opis." },
                    }
                });

                _sve.Add(new HelpSekcija
                {
                    Ikona  = "📦",
                    Naslov = "Zahtevi za dopunu robe",
                    Opis   = "Odobravanje zahteva prodavca i kreiranje dostave za vozača.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Zahtevi robe' u levoj traci." },
                        new() { Broj="2", Tekst="Žuti redovi = zahtevi na čekanju. Kliknite na zahtev." },
                        new() { Broj="3", Tekst="Desno: izaberite dostupno vozilo iz padajuće liste." },
                        new() { Broj="4", Tekst="Kliknite 'Odobri i pošalji vozaču' — automatski se kreira isporuka!" },
                        new() { Broj="5", Tekst="Vozač će odmah videti novu rutu u svom ekranu 'Isporuke'." },
                        new() { Broj="6", Tekst="'Odbij zahtev' ako zahtev nije validan." },
                    }
                });
            }

            
            if (uloga == UserRole.Pcelar)
            {
                _sve.Add(new HelpSekcija
                {
                    Ikona  = "🏠",
                    Naslov = "Upravljanje košnicama",
                    Opis   = "Dodavanje, izmena i brisanje košnica.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Košnice' u levoj traci." },
                        new() { Broj="2", Tekst="Tabela gore prikazuje sve košnice. Kliknite na košnicu za izmenu." },
                        new() { Broj="3", Tekst="Forma ispod: unesite oznaku i lokaciju (obavezno), ostalo po potrebi." },
                        new() { Broj="4", Tekst="Status: Aktivna / Neaktivna / Bolesna — odaberite iz padajuće liste." },
                        new() { Broj="5", Tekst="Označite 'Prisutne pčele' ako je roj u košnici." },
                        new() { Broj="6", Tekst="Kliknite 'Sačuvaj' za dodavanje ili 'Sačuvaj izmene' za ažuriranje." },
                        new() { Broj="7", Tekst="'Obriši izabranu' trajno uklanja košnicu iz sistema." },
                    }
                });

                _sve.Add(new HelpSekcija
                {
                    Ikona  = "🍯",
                    Naslov = "Evidencija berbe meda",
                    Opis   = "Unos podataka o ubranom medu.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Berba meda' u levoj traci." },
                        new() { Broj="2", Tekst="Forma desno: izaberite košnicu, tip meda i količinu." },
                        new() { Broj="3", Tekst="Tip meda možete izabrati iz liste ili ukucati ručno." },
                        new() { Broj="4", Tekst="Ukupno ubrano prikazuje se u žutoj kartici iznad tabele." },
                        new() { Broj="5", Tekst="Nakon berbe, proizvod automatski ide tehnologu na testiranje." },
                    }
                });

                _sve.Add(new HelpSekcija
                {
                    Ikona  = "📍",
                    Naslov = "Lokacija pčela",
                    Opis   = "Postavljanje i praćenje lokacija košnica.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Lokacija pčela' u levoj traci." },
                        new() { Broj="2", Tekst="Levo: kliknite na oblast (dugme boje) da vidite gradove." },
                        new() { Broj="3", Tekst="Search bar filtrira oblasti po imenu ili regionu." },
                        new() { Broj="4", Tekst="Desno: izaberite grad, košnicu i vozilo koje je prevozi." },
                        new() { Broj="5", Tekst="Kliknite 'Postavi lokaciju' — lokacija košnice se automatski ažurira." },
                        new() { Broj="6", Tekst="Tabela dole prikazuje SVE košnice i njihove trenutne lokacije." },
                        new() { Broj="7", Tekst="Zeleni red = aktivna, crveni = bolesna, sivi = neaktivna košnica." },
                    }
                });
            }

            
            if (uloga == UserRole.Tehnolog)
            {
                _sve.Add(new HelpSekcija
                {
                    Ikona  = "🔬",
                    Naslov = "Kontrola kvaliteta",
                    Opis   = "Testiranje i odobravanje proizvoda.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Kontrola' u levoj traci." },
                        new() { Broj="2", Tekst="Gornja tabela prikazuje proizvode NA ČEKANJU testiranja (žuta boja)." },
                        new() { Broj="3", Tekst="Kliknite na proizvod u gornjoj tabeli da ga izaberete za pregled." },
                        new() { Broj="4", Tekst="Desno vidite detalje izabranog proizvoda i kriterijume testiranja." },
                        new() { Broj="5", Tekst="'Odobri proizvod' — prolazi testiranje i ide na skladište." },
                        new() { Broj="6", Tekst="'Odbij proizvod' — unesite razlog odbijanja pa kliknite Odbij." },
                        new() { Broj="7", Tekst="Donja tabela prikazuje završena testiranja (zeleni = odobreni, crveni = odbijeni)." },
                    }
                });
            }

            
            if (uloga == UserRole.Prodavac)
            {
                _sve.Add(new HelpSekcija
                {
                    Ikona  = "🏪",
                    Naslov = "Stanje radnje",
                    Opis   = "Pregled zaliha i upravljanje radnjom.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Radnja' u levoj traci." },
                        new() { Broj="2", Tekst="Dugmad 'Otvori' i 'Zatvori' menjaju status radnje." },
                        new() { Broj="3", Tekst="Kartice proizvoda prikazuju sliku, količinu na stanju i cenu." },
                        new() { Broj="4", Tekst="Crveni badge 'POTREBNA DOPUNA' znači da je zaliha ispod minimuma." },
                        new() { Broj="5", Tekst="Broj crvenih kartica vidi se u upozorenju na vrhu ekrana." },
                    }
                });

                _sve.Add(new HelpSekcija
                {
                    Ikona  = "📤",
                    Naslov = "Zahtevi za dopunu",
                    Opis   = "Slanje zahteva adminu za novu robu.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Zahtevi' u levoj traci." },
                        new() { Broj="2", Tekst="Lista levo prikazuje samo proizvode ispod minimalne zalihe." },
                        new() { Broj="3", Tekst="Izaberite proizvod, unesite traženu količinu i ADRESU DOSTAVE." },
                        new() { Broj="4", Tekst="Kliknite 'Podnesi zahtev' — admin će ga videti i odobriti." },
                        new() { Broj="5", Tekst="Tok: Vi podnesete → Admin odobri i dodeli vozilo → Vozač dostavlja." },
                        new() { Broj="6", Tekst="Status zahteva menja se: Na čekanju → Odobren / Odbijen." },
                    }
                });
            }

            
            if (uloga == UserRole.Vozac)
            {
                _sve.Add(new HelpSekcija
                {
                    Ikona  = "🚚",
                    Naslov = "Isporuke",
                    Opis   = "Pregled i potvrda dostava.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Isporuke' u levoj traci." },
                        new() { Broj="2", Tekst="Tabela prikazuje sve isporuke sortirane po datumu." },
                        new() { Broj="3", Tekst="Plavi redovi = isporuke U TOKU. To su vaše aktivne rute." },
                        new() { Broj="4", Tekst="Kliknite na isporuku pa kliknite 'Potvrdi dostavu' kada je roba isporučena." },
                        new() { Broj="5", Tekst="Nove isporuke dodaje admin kada odobri zahtev prodavca." },
                        new() { Broj="6", Tekst="Zeleni redovi = već isporučeno." },
                    }
                });

                _sve.Add(new HelpSekcija
                {
                    Ikona  = "🚗",
                    Naslov = "Vozila",
                    Opis   = "Upravljanje vozilima i rutama.",
                    Koraci = new()
                    {
                        new() { Broj="1", Tekst="Idite na 'Vozila' u levoj traci." },
                        new() { Broj="2", Tekst="Svako vozilo prikazano je kao kartica sa slikom i registarskom oznakom." },
                        new() { Broj="3", Tekst="Zelena traka = Dostupno, Plava = U toku, Narandžasta = Servis, Crvena = Neispravno." },
                        new() { Broj="4", Tekst="Kliknite '▶ Kreni' da označite vozilo kao U TOKU pre polaska na rutu." },
                        new() { Broj="5", Tekst="Kliknite '⏹ Završi' kada se vratite da oslobodite vozilo." },
                    }
                });
            }

            
            _sve.Add(new HelpSekcija
            {
                Ikona  = "❓",
                Naslov = "Česta pitanja i problemi",
                Opis   = "Rešenja za najčešće situacije.",
                Koraci = new()
                {
                    new() { Broj="Q", Tekst="Ne mogu da se ulogujem → Proverite Caps Lock i pokušajte ponovo. Kontaktirajte admina ako problem traje." },
                    new() { Broj="Q", Tekst="Ne vidim neke opcije u meniju → Svaka uloga ima drugačiji meni. Kontaktirajte admina za prava pristupa." },
                    new() { Broj="Q", Tekst="Podaci se ne čuvaju → Proverite da li ste popunili sva obavezna polja (označena su greškom u crvenom)." },
                    new() { Broj="Q", Tekst="Tabela se ne osvežava → Idite na drugi ekran pa se vratite." },
                    new() { Broj="Q", Tekst="Vozač ne vidi isporuku → Admin mora prvo da odobri zahtev prodavca i dodeli vozilo." },
                }
            });

            _sve.Add(new HelpSekcija
            {
                Ikona  = "📞",
                Naslov = "Kontakt i podrška",
                Opis   = "Kako dobiti pomoć.",
                Koraci = new()
                {
                    new() { Broj="•", Tekst="Za probleme sa nalogom: obratite se administratoru sistema." },
                    new() { Broj="•", Tekst="Administrator može resetovati lozinku i promeniti vašu ulogu." },
                    new() { Broj="•", Tekst="Sve aktivnosti u sistemu se čuvaju u bazi podataka." },
                    new() { Broj="•", Tekst="Aplikacija: Stočarsko Gazdinstvo v1.0" },
                }
            });

            Sekcije = new ObservableCollection<HelpSekcija>(_sve);
            if (Sekcije.Count > 0)
                SelectedSekcija = Sekcije[0];
        }

        private void Filter()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Sekcije = new ObservableCollection<HelpSekcija>(_sve);
            }
            else
            {
                var q = SearchText.ToLower();
                Sekcije = new ObservableCollection<HelpSekcija>(
                    _sve.Where(s =>
                        s.Naslov.ToLower().Contains(q) ||
                        s.Opis.ToLower().Contains(q) ||
                        s.Koraci.Any(k => k.Tekst.ToLower().Contains(q)))
                );
            }
            if (Sekcije.Count > 0 && (SelectedSekcija == null || !Sekcije.Contains(SelectedSekcija)))
                SelectedSekcija = Sekcije[0];
        }
    }
}
