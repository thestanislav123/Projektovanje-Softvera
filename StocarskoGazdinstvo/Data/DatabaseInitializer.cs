using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using StocarskoGazdinstvo.Models;

namespace StocarskoGazdinstvo.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize(AppDbContext db)
        {
            
            MigrateDatabase(db);

            
            if (!db.Users.Any()) SeedUsers(db);
            if (!db.Kosnice.Any()) SeedKosnice(db);
            if (!db.Vozila.Any()) SeedVozila(db);
            if (!db.Zalihe.Any()) SeedZalihe(db);
            if (!db.Finansije.Any()) SeedFinansije(db);
        }

        private static void MigrateDatabase(AppDbContext db)
        {
            
            db.Database.EnsureCreated();

            
            var conn = db.Database.GetDbConnection();
            conn.Open();

            AddColumnIfMissing(conn, "Kosnice",   "VrstaMeda",        "TEXT");
            AddColumnIfMissing(conn, "Kosnice",   "KolicinaMedaKg",   "REAL DEFAULT 0");
            AddColumnIfMissing(conn, "Kosnice",   "Poslednjaberba",   "TEXT");
            AddColumnIfMissing(conn, "Vozila",    "GorivoLitara",     "REAL DEFAULT 0");
            AddColumnIfMissing(conn, "Vozila",    "MaxGorivo",        "REAL DEFAULT 80");
            AddColumnIfMissing(conn, "Vozila",    "KvarOpis",         "TEXT");
            AddColumnIfMissing(conn, "Proizvodi", "OcenaKvaliteta",   "INTEGER DEFAULT 0");
            AddColumnIfMissing(conn, "Proizvodi", "Napomena",         "TEXT");
            AddColumnIfMissing(conn, "Proizvodi", "PoslatKosnicaId",  "INTEGER DEFAULT 0");
            AddColumnIfMissing(conn, "Proizvodi", "PoslatKosnicaOznaka", "TEXT");

            conn.Close();
        }

        private static void AddColumnIfMissing(
            System.Data.Common.DbConnection conn, string table, string column, string type)
        {
            try
            {
                
                using var checkCmd = conn.CreateCommand();
                checkCmd.CommandText = $"SELECT COUNT(*) FROM pragma_table_info('{table}') WHERE name='{column}'";
                var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;

                if (!exists)
                {
                    using var addCmd = conn.CreateCommand();
                    addCmd.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {type}";
                    addCmd.ExecuteNonQuery();
                    System.Diagnostics.Debug.WriteLine($"Dodana kolona: {table}.{column}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MigrateColumn greska {table}.{column}: {ex.Message}");
            }
        }

        private static void SeedUsers(AppDbContext db)
        {
            db.Users.AddRange(
                new User { Username="admin",    PasswordHash=StocarskoGazdinstvo.Services.AuthService.HashPassword("Admin123!"),    FullName="Administrator",    Role=UserRole.Administrator, IsActive=true },
                new User { Username="pcelar",   PasswordHash=StocarskoGazdinstvo.Services.AuthService.HashPassword("Pcelar123!"),   FullName="Ana Petrovic",     Role=UserRole.Pcelar,        IsActive=true },
                new User { Username="tehnolog", PasswordHash=StocarskoGazdinstvo.Services.AuthService.HashPassword("Tehnolog123!"), FullName="Marko Nikolic",    Role=UserRole.Tehnolog,      IsActive=true },
                new User { Username="prodavac", PasswordHash=StocarskoGazdinstvo.Services.AuthService.HashPassword("Prodavac123!"), FullName="Jelena Jovanovic", Role=UserRole.Prodavac,      IsActive=true },
                new User { Username="vozac",    PasswordHash=StocarskoGazdinstvo.Services.AuthService.HashPassword("Vozac1234!"),   FullName="Dragan Djordjevic",Role=UserRole.Vozac,         IsActive=true }
            );
            db.SaveChanges();
        }

        private static void SeedKosnice(AppDbContext db)
        {
            db.Kosnice.AddRange(
                new Kosnica { Oznaka="K-001", Status=KosnicaStatus.Aktivna,   ZdravstvenoStanje="Dobro",          Lokacija="Livada Sever", PrisustvoPcela=true,  DatumDodavanja=DateTime.Now.AddMonths(-6), VrstaMeda="Bagremov",  KolicinaMedaKg=12.5, Poslednjaberba=DateTime.Now.AddDays(-15) },
                new Kosnica { Oznaka="K-002", Status=KosnicaStatus.Aktivna,   ZdravstvenoStanje="Odlicno",        Lokacija="Livada Sever", PrisustvoPcela=true,  DatumDodavanja=DateTime.Now.AddMonths(-5), VrstaMeda="Livadski",  KolicinaMedaKg=8.0,  Poslednjaberba=DateTime.Now.AddDays(-20) },
                new Kosnica { Oznaka="K-003", Status=KosnicaStatus.Bolesna,   ZdravstvenoStanje="Lose - tretman", Lokacija="Suma Jug",     PrisustvoPcela=true,  DatumDodavanja=DateTime.Now.AddMonths(-8), VrstaMeda="—",         KolicinaMedaKg=0 },
                new Kosnica { Oznaka="K-004", Status=KosnicaStatus.Neaktivna, ZdravstvenoStanje="N/A",            Lokacija="Skladiste",    PrisustvoPcela=false, DatumDodavanja=DateTime.Now.AddMonths(-2), VrstaMeda="—",         KolicinaMedaKg=0 }
            );
            db.SaveChanges();
        }

        private static void SeedVozila(AppDbContext db)
        {
            db.Vozila.AddRange(
                new Vozilo { RegistarskaOznaka="NS-123-AB", Marka="Volkswagen", Model="Transporter", Status=VoziloStatus.Dostupno, Registracija=DateTime.Now.AddMonths(-3), PotrošnjaGoriva=9.5, GorivoLitara=55, MaxGorivo=80, Napomena="Glavno dostavno vozilo" },
                new Vozilo { RegistarskaOznaka="NS-456-CD", Marka="Fiat",       Model="Ducato",      Status=VoziloStatus.Dostupno, Registracija=DateTime.Now.AddMonths(-8), PotrošnjaGoriva=8.2, GorivoLitara=30, MaxGorivo=70, Napomena="Rezervno vozilo" }
            );
            db.SaveChanges();
        }

        private static void SeedZalihe(AppDbContext db)
        {
            db.Zalihe.AddRange(
                new ZaliheProizvoda { NazivProizvoda="Bagremov med (950g)",      KolicinaNaSkladistu=30, MinimalnaKolicina=8,  JedinicaMere="kom", CenaPoJedinici=1200 },
                new ZaliheProizvoda { NazivProizvoda="Bagremov med (500g)",      KolicinaNaSkladistu=45, MinimalnaKolicina=10, JedinicaMere="kom", CenaPoJedinici=600  },
                new ZaliheProizvoda { NazivProizvoda="Lipov med (950g)",         KolicinaNaSkladistu=20, MinimalnaKolicina=6,  JedinicaMere="kom", CenaPoJedinici=1000 },
                new ZaliheProizvoda { NazivProizvoda="Lipov med (500g)",         KolicinaNaSkladistu=25, MinimalnaKolicina=8,  JedinicaMere="kom", CenaPoJedinici=500  },
                new ZaliheProizvoda { NazivProizvoda="Livadski med (950g)",      KolicinaNaSkladistu=18, MinimalnaKolicina=6,  JedinicaMere="kom", CenaPoJedinici=900  },
                new ZaliheProizvoda { NazivProizvoda="Livadski med (500g)",      KolicinaNaSkladistu=22, MinimalnaKolicina=8,  JedinicaMere="kom", CenaPoJedinici=450  },
                new ZaliheProizvoda { NazivProizvoda="Med uljane repice (950g)", KolicinaNaSkladistu=15, MinimalnaKolicina=5,  JedinicaMere="kom", CenaPoJedinici=900  },
                new ZaliheProizvoda { NazivProizvoda="Med uljane repice (500g)", KolicinaNaSkladistu=18, MinimalnaKolicina=6,  JedinicaMere="kom", CenaPoJedinici=450  },
                new ZaliheProizvoda { NazivProizvoda="Med sa sacem (950g)",      KolicinaNaSkladistu=10, MinimalnaKolicina=4,  JedinicaMere="kom", CenaPoJedinici=1500 },
                new ZaliheProizvoda { NazivProizvoda="Bombone sa propolisom",    KolicinaNaSkladistu=40, MinimalnaKolicina=10, JedinicaMere="kom", CenaPoJedinici=200  },
                new ZaliheProizvoda { NazivProizvoda="Bombone sa medom",         KolicinaNaSkladistu=35, MinimalnaKolicina=10, JedinicaMere="kom", CenaPoJedinici=150  },
                new ZaliheProizvoda { NazivProizvoda="Karamele sa polenom",      KolicinaNaSkladistu=28, MinimalnaKolicina=8,  JedinicaMere="kom", CenaPoJedinici=200  },
                new ZaliheProizvoda { NazivProizvoda="Propolis kapi",            KolicinaNaSkladistu=22, MinimalnaKolicina=6,  JedinicaMere="kom", CenaPoJedinici=300  },
                new ZaliheProizvoda { NazivProizvoda="Polen (200g)",             KolicinaNaSkladistu=16, MinimalnaKolicina=5,  JedinicaMere="kom", CenaPoJedinici=400  },
                new ZaliheProizvoda { NazivProizvoda="Polen (100g)",             KolicinaNaSkladistu=20, MinimalnaKolicina=6,  JedinicaMere="kom", CenaPoJedinici=200  },
                new ZaliheProizvoda { NazivProizvoda="Perga (10g)",              KolicinaNaSkladistu=3,  MinimalnaKolicina=5,  JedinicaMere="kom", CenaPoJedinici=600  }
            );
            db.SaveChanges();
        }

        private static void SeedFinansije(AppDbContext db)
        {
            db.Finansije.AddRange(
                new FinansijskaTransakcija { Datum=DateTime.Now.AddDays(-10), Vrsta=TransakcijaVrsta.Prihod,  Kategorija="Prodaja",   Opis="Prodaja meda - Jun",       Iznos=45000 },
                new FinansijskaTransakcija { Datum=DateTime.Now.AddDays(-8),  Vrsta=TransakcijaVrsta.Trosak,  Kategorija="Materijal", Opis="Nabavka saceva i staklenki",Iznos=8500  },
                new FinansijskaTransakcija { Datum=DateTime.Now.AddDays(-5),  Vrsta=TransakcijaVrsta.Prihod,  Kategorija="Prodaja",   Opis="Prodaja polena i perge",    Iznos=12000 },
                new FinansijskaTransakcija { Datum=DateTime.Now.AddDays(-3),  Vrsta=TransakcijaVrsta.Trosak,  Kategorija="Transport", Opis="Gorivo za vozila",          Iznos=3200  },
                new FinansijskaTransakcija { Datum=DateTime.Now.AddDays(-1),  Vrsta=TransakcijaVrsta.Prihod,  Kategorija="Prodaja",   Opis="Prodaja propolisa",         Iznos=10000 }
            );
            db.SaveChanges();
        }
    }
}
