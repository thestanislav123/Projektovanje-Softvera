using System.Collections.Generic;

namespace StocarskoGazdinstvo.Models
{
    public class Grad
    {
        public string Naziv { get; set; } = "";
        public string Region { get; set; } = "";
    }

    public static class SrbijaGradovi
    {
        public static Dictionary<string, List<Grad>> PoRegionima = new()
        {
            ["Severnobačka"] = new() {
                new(){Naziv="Subotica"}, new(){Naziv="Palić"}, new(){Naziv="Bajmok"},
                new(){Naziv="Čantavir"}, new(){Naziv="Bačka Topola"}, new(){Naziv="Mali Iđoš"},
                new(){Naziv="Kelebija"}, new(){Naziv="Tavankut"}
            },
            ["Zapadnobačka"] = new() {
                new(){Naziv="Sombor"}, new(){Naziv="Apatin"}, new(){Naziv="Odžaci"},
                new(){Naziv="Kula"}, new(){Naziv="Bač"}, new(){Naziv="Vrbas"},
                new(){Naziv="Sivac"}, new(){Naziv="Sonta"}
            },
            ["Južnobačka"] = new() {
                new(){Naziv="Novi Sad"}, new(){Naziv="Bačka Palanka"}, new(){Naziv="Bečej"},
                new(){Naziv="Temerin"}, new(){Naziv="Žabalj"}, new(){Naziv="Srbobran"},
                new(){Naziv="Bač"}, new(){Naziv="Titel"}, new(){Naziv="Vrbas"},
                new(){Naziv="Futog"}, new(){Naziv="Petrovaradin"}, new(){Naziv="Sremska Kamenica"}
            },
            ["Severnobanatska"] = new() {
                new(){Naziv="Kikinda"}, new(){Naziv="Kanjiža"}, new(){Naziv="Senta"},
                new(){Naziv="Ada"}, new(){Naziv="Novi Kneževac"}, new(){Naziv="Čoka"},
                new(){Naziv="Mokrin"}
            },
            ["Srednjobanatska"] = new() {
                new(){Naziv="Zrenjanin"}, new(){Naziv="Žitište"}, new(){Naziv="Nova Crnja"},
                new(){Naziv="Sečanj"}, new(){Naziv="Novi Bečej"}, new(){Naziv="Plandište"},
                new(){Naziv="Melenci"}, new(){Naziv="Elemir"}
            },
            ["Južnobanatska"] = new() {
                new(){Naziv="Pančevo"}, new(){Naziv="Vršac"}, new(){Naziv="Bela Crkva"},
                new(){Naziv="Alibunar"}, new(){Naziv="Opovo"}, new(){Naziv="Kovačica"},
                new(){Naziv="Kovin"}, new(){Naziv="Banatski Karlovac"}, new(){Naziv="Crepaja"}
            },
            ["Sremska"] = new() {
                new(){Naziv="Sremska Mitrovica"}, new(){Naziv="Ruma"}, new(){Naziv="Stara Pazova"},
                new(){Naziv="Šid"}, new(){Naziv="Inđija"}, new(){Naziv="Irig"},
                new(){Naziv="Pećinci"}, new(){Naziv="Novi Banovci"}, new(){Naziv="Sremski Karlovci"},
                new(){Naziv="Martinci"}, new(){Naziv="Laćarak"}
            },
            ["Mačvanska"] = new() {
                new(){Naziv="Šabac"}, new(){Naziv="Bogatic"}, new(){Naziv="Krupanj"},
                new(){Naziv="Ljubovija"}, new(){Naziv="Loznica"}, new(){Naziv="Mali Zvornik"},
                new(){Naziv="Vladimirci"}, new(){Naziv="Korenita"}
            },
            ["Kolubarska"] = new() {
                new(){Naziv="Valjevo"}, new(){Naziv="Lajkovac"}, new(){Naziv="Ljig"},
                new(){Naziv="Mionica"}, new(){Naziv="Osečina"}, new(){Naziv="Ub"},
                new(){Naziv="Lazarevac"}, new(){Naziv="Bogatić"}
            },
            ["Beogradska"] = new() {
                new(){Naziv="Beograd - Centar"}, new(){Naziv="Zemun"}, new(){Naziv="Novi Beograd"},
                new(){Naziv="Voždovac"}, new(){Naziv="Rakovica"}, new(){Naziv="Čukarica"},
                new(){Naziv="Palilula"}, new(){Naziv="Zvezdara"}, new(){Naziv="Grocka"},
                new(){Naziv="Mladenovac"}, new(){Naziv="Obrenovac"}, new(){Naziv="Sopot"},
                new(){Naziv="Barajevo"}, new(){Naziv="Surčin"}
            },
            ["Podunavska"] = new() {
                new(){Naziv="Smederevo"}, new(){Naziv="Smederevska Palanka"}, new(){Naziv="Velika Plana"},
                new(){Naziv="Požarevac"}, new(){Naziv="Kovin"}, new(){Naziv="Malo Crniće"}
            },
            ["Braničevska"] = new() {
                new(){Naziv="Požarevac"}, new(){Naziv="Veliko Gradište"}, new(){Naziv="Golubac"},
                new(){Naziv="Žabari"}, new(){Naziv="Žagubica"}, new(){Naziv="Kučevo"},
                new(){Naziv="Petrovac na Mlavi"}, new(){Naziv="Ram"}
            },
            ["Šumadijska"] = new() {
                new(){Naziv="Kragujevac"}, new(){Naziv="Aranđelovac"}, new(){Naziv="Batočina"},
                new(){Naziv="Knić"}, new(){Naziv="Lapovo"}, new(){Naziv="Rača"},
                new(){Naziv="Topola"}, new(){Naziv="Orašac"}, new(){Naziv="Rudnik"}
            },
            ["Pomoravska"] = new() {
                new(){Naziv="Jagodina"}, new(){Naziv="Ćuprija"}, new(){Naziv="Despotovac"},
                new(){Naziv="Paraćin"}, new(){Naziv="Rekovac"}, new(){Naziv="Svilajnac"},
                new(){Naziv="Svetozarevo"}, new(){Naziv="Manojlovce"}
            },
            ["Borska"] = new() {
                new(){Naziv="Bor"}, new(){Naziv="Kladovo"}, new(){Naziv="Majdanpek"},
                new(){Naziv="Negotin"}, new(){Naziv="Zaječar"}, new(){Naziv="Knjaževac"}
            },
            ["Zaječarska"] = new() {
                new(){Naziv="Zaječar"}, new(){Naziv="Boljevac"}, new(){Naziv="Knjaževac"},
                new(){Naziv="Sokobanja"}, new(){Naziv="Gamzigrad"}, new(){Naziv="Rgotina"}
            },
            ["Nišavska"] = new() {
                new(){Naziv="Niš"}, new(){Naziv="Aleksinac"}, new(){Naziv="Doljevac"},
                new(){Naziv="Gadžin Han"}, new(){Naziv="Merošina"}, new(){Naziv="Ražanj"},
                new(){Naziv="Svrljig"}, new(){Naziv="Nišku Banja"}
            },
            ["Toplička"] = new() {
                new(){Naziv="Prokuplje"}, new(){Naziv="Blace"}, new(){Naziv="Kuršumlija"},
                new(){Naziv="Žitorađa"}, new(){Naziv="Đunis"}, new(){Naziv="Donja Toponica"}
            },
            ["Jablanička"] = new() {
                new(){Naziv="Leskovac"}, new(){Naziv="Bojnik"}, new(){Naziv="Crna Trava"},
                new(){Naziv="Lebane"}, new(){Naziv="Medveđa"}, new(){Naziv="Vlasotince"},
                new(){Naziv="Grdelica"}, new(){Naziv="Vučje"}
            },
            ["Pčinjska"] = new() {
                new(){Naziv="Vranje"}, new(){Naziv="Bosilegrad"}, new(){Naziv="Bujanovac"},
                new(){Naziv="Preševo"}, new(){Naziv="Surdulica"}, new(){Naziv="Trgovište"},
                new(){Naziv="Vladičin Han"}, new(){Naziv="Vlasina"}
            },
            ["Pirotska"] = new() {
                new(){Naziv="Pirot"}, new(){Naziv="Babušnica"}, new(){Naziv="Bela Palanka"},
                new(){Naziv="Dimitrovgrad"}, new(){Naziv="Temska"}, new(){Naziv="Staničenje"}
            },
            ["Rasinska"] = new() {
                new(){Naziv="Kruševac"}, new(){Naziv="Aleksandrovac"}, new(){Naziv="Brus"},
                new(){Naziv="Ćićevac"}, new(){Naziv="Trstenik"}, new(){Naziv="Varvarin"},
                new(){Naziv="Vrnjačka Banja"}, new(){Naziv="Stopanja"}
            },
            ["Raška"] = new() {
                new(){Naziv="Novi Pazar"}, new(){Naziv="Ivanjica"}, new(){Naziv="Kraljevo"},
                new(){Naziv="Raška"}, new(){Naziv="Tutin"}, new(){Naziv="Vrnjačka Banja"},
                new(){Naziv="Kopaonik"}, new(){Naziv="Studenica"}, new(){Naziv="Biljanovac"}
            },
            ["Moravička"] = new() {
                new(){Naziv="Čačak"}, new(){Naziv="Gornji Milanovac"}, new(){Naziv="Ivanjica"},
                new(){Naziv="Lučani"}, new(){Naziv="Kablar"}, new(){Naziv="Mrčajevci"}
            },
            ["Zlatiborska"] = new() {
                new(){Naziv="Užice"}, new(){Naziv="Arilje"}, new(){Naziv="Bajina Bašta"},
                new(){Naziv="Čajetina"}, new(){Naziv="Kosjerić"}, new(){Naziv="Nova Varoš"},
                new(){Naziv="Priboj"}, new(){Naziv="Prijepolje"}, new(){Naziv="Sjenica"},
                new(){Naziv="Zlatibor"}, new(){Naziv="Tara"}, new(){Naziv="Mokra Gora"}
            },
            ["Kosovska"] = new() {
                new(){Naziv="Priština"}, new(){Naziv="Prizren"}, new(){Naziv="Peć"},
                new(){Naziv="Mitrovica"}, new(){Naziv="Gnjilane"}, new(){Naziv="Uroševac"},
                new(){Naziv="Đakovica"}, new(){Naziv="Leposavić"}
            },
        };
    }
}
