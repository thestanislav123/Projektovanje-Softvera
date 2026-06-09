using System;

namespace StocarskoGazdinstvo.Models
{
    
    public enum KosnicaStatus { Aktivna, Neaktivna, Bolesna }

    public class Kosnica
    {
        public int Id { get; set; }
        public string? Oznaka { get; set; }
        public KosnicaStatus Status { get; set; }
        public string? ZdravstvenoStanje { get; set; }
        public string? Lokacija { get; set; }
        public bool PrisustvoPcela { get; set; }
        public DateTime DatumDodavanja { get; set; }
        public string? Napomena { get; set; }

        
        public string? VrstaMeda { get; set; } = "—";
        public double  KolicinaMedaKg { get; set; } = 0;
        public DateTime? Poslednjaberba { get; set; }
    }

    
    public class Proizvodnja
    {
        public int Id { get; set; }
        public int KosnicaId { get; set; }
        public string? KosnicaOznaka { get; set; }
        public string? TipMeda { get; set; }
        public double KolicinaKg { get; set; }
        public DateTime DatumBerbe { get; set; }
        public string? Napomena { get; set; }
    }

    
    public class Selidba
    {
        public int Id { get; set; }
        public int KosnicaId { get; set; }
        public string? KosnicaOznaka { get; set; }
        public string? NovaLokacija { get; set; }
        public DateTime DatumSelidbe { get; set; }
        public string? Status { get; set; }
    }

    
    public enum ProizvodStatus { NaCekanju, Odobren, Odbijen }

    public class Proizvod
    {
        public int Id { get; set; }
        public string? Naziv { get; set; }
        public string? TipProizvoda { get; set; }
        public double KolicinaKg { get; set; }
        public ProizvodStatus Status { get; set; }
        public DateTime? DatumTestiranja { get; set; }
        public string? RazlogOdbijanja { get; set; }
        public int OcenaKvaliteta { get; set; } = 0;
        public string? Napomena { get; set; }
        public int PoslatKosnicaId { get; set; } = 0; 
        public string? PoslatKosnicaOznaka { get; set; } 
    }

    public static class RazloziOdbijanja
    {
        public static readonly string[] Lista = new[]
        {
            "Previsoka vlaznost (>20%)",
            "Los miris / fermentacija",
            "Strane primese pronadjene",
            "Neodgovarajuca boja",
            "Ukus nije zadovoljavajuci",
            "Kristalizacija pre roka",
            "Nedovoljna zrelost meda",
            "Ostaci voska / necistoca",
            "Drugi razlog..."
        };
    }

    
    public class ZaliheProizvoda
    {
        public int Id { get; set; }
        public string? NazivProizvoda { get; set; }
        public double KolicinaNaSkladistu { get; set; }
        public double MinimalnaKolicina { get; set; }
        public string? JedinicaMere { get; set; }
        public double CenaPoJedinici { get; set; }
        public bool TrebaDopuna => KolicinaNaSkladistu <= MinimalnaKolicina;

        
        public string SlikaPath
        {
            get
            {
                var n = NazivProizvoda?.ToLower() ?? "";
                string R(string name) => $"pack://application:,,,/Resources/{name}.png";

                
                if (n.Contains("bagremov")  && n.Contains("950"))    return R("p_bagremov_950");
                if (n.Contains("bagremov")  && n.Contains("500"))    return R("p_bagremov_500");
                if (n.Contains("lipov")     && n.Contains("950"))    return R("p_lipov_950");
                if (n.Contains("lipov")     && n.Contains("500"))    return R("p_lipov_500");
                if (n.Contains("livadski")  && n.Contains("950"))    return R("p_livadski_950");
                if (n.Contains("livadski")  && n.Contains("500"))    return R("p_livadski_500");
                if (n.Contains("uljane")    && n.Contains("950"))    return R("p_uljane_950");
                if (n.Contains("uljane")    && n.Contains("500"))    return R("p_uljane_500");
                if (n.Contains("sacem") || (n.Contains("sa") && n.Contains("a") && n.Contains("em"))) return R("p_sacem_950");
                
                if (n.Contains("bombon") && n.Contains("propolis"))  return R("p_bombone_prop");
                if (n.Contains("bombon") && n.Contains("med"))       return R("p_bombone_med");
                if (n.Contains("karamel"))                            return R("p_karamele");
                if (n.Contains("propolis"))                           return R("p_propolis_kapi");
                if (n.Contains("polen") && n.Contains("200"))        return R("p_polen_200");
                if (n.Contains("polen") && n.Contains("100"))        return R("p_polen_100");
                if (n.Contains("perga"))                              return R("p_perga_10");
                
                if (n.Contains("med"))                                return R("p_bagremov_950");
                return R("p_propolis_kapi");
            }
        }
    }

    
    public enum ZahtevStatus { NaCekanju, Odobren, Odbijen }

    public class ZahtevZaDopunu
    {
        public int Id { get; set; }
        public string? NazivProizvoda { get; set; }
        public double TrazenaKolicina { get; set; }
        public string? Napomena { get; set; }
        public ZahtevStatus Status { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public string? KreiraoKorisnik { get; set; }
    }

    
    public enum IsporukaStatus { Planirana, UToku, Isporucena, Otkazana }

    public class Isporuka
    {
        public int Id { get; set; }
        public string? Adresa { get; set; }
        public string? NazivPrimaoca { get; set; }
        public IsporukaStatus Status { get; set; }
        public DateTime PlaniraniDatum { get; set; }
        public int? VoziloId { get; set; }
        public string? VoziloOznaka { get; set; }
        public string? Napomena { get; set; }
    }

    
    public enum VoziloStatus { Dostupno, UToku, Servis, Neispravno }

    public class Vozilo
    {
        public int Id { get; set; }
        public string? RegistarskaOznaka { get; set; }
        public string? Marka { get; set; }
        public string? Model { get; set; }
        public VoziloStatus Status { get; set; }
        public DateTime Registracija { get; set; }
        public double PotrošnjaGoriva { get; set; }
        public string? Napomena { get; set; }
        public double GorivoLitara { get; set; } = 0;
        public double MaxGorivo { get; set; } = 80;
        public string? KvarOpis { get; set; }
        public bool ImaKvar => Status == VoziloStatus.Servis || Status == VoziloStatus.Neispravno;
        public double GorivoProcenat => MaxGorivo > 0 ? (GorivoLitara / MaxGorivo) * 100 : 0;

        public string SlikaPath
        {
            get
            {
                var m = Marka?.ToLower() ?? "";
                if (m.Contains("volkswagen") || m.Contains("vw"))
                    return "pack://application:,,,/Resources/vw_real.png";
                return "pack://application:,,,/Resources/fiat_real.jpg";
            }
        }

        public string StatusBoja => Status switch
        {
            VoziloStatus.Dostupno   => "#27AE60",
            VoziloStatus.UToku      => "#2980B9",
            VoziloStatus.Servis     => "#E67E22",
            VoziloStatus.Neispravno => "#E74C3C",
            _ => "#999999"
        };

    }

    
    public enum TransakcijaVrsta { Prihod, Trosak }

    public class FinansijskaTransakcija
    {
        public int Id { get; set; }
        public TransakcijaVrsta Vrsta { get; set; }
        public decimal Iznos { get; set; }
        public string? Opis { get; set; }
        public DateTime Datum { get; set; }
        public string? Kategorija { get; set; }
    }
}
