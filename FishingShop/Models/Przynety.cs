using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public class Przynety : ProduktWedkarski
    {
        public string TypWedkowania { get; set; }
        public string RodzajPrzynety { get; set; }
        public int WagaG { get; set; }
        public int wymiaryCm { get; set; }
        public string Smak { get; set; }

        public Przynety(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
                        string typWedkowania, string rodzajPrzynety, int wagaG, int wymiaryCm, string smak)
            : base(id, nazwa, cena, producent, iloscMagazynowa)
        {
            TypWedkowania = typWedkowania;
            RodzajPrzynety = rodzajPrzynety;
            WagaG = wagaG;
            this.wymiaryCm = wymiaryCm;
            Smak = smak;
        }

        public void WyswietlInformacjePrzynety()
        {
            WyswietlInformacje();
            Console.WriteLine($"Typ wędkowania: {TypWedkowania}");
            Console.WriteLine($"Rodzaj przynęty: {RodzajPrzynety}");
            Console.WriteLine($"Waga (g): {WagaG}");
            Console.WriteLine($"Wymiary (cm): {wymiaryCm}");
            Console.WriteLine($"Smak: {Smak}");
        }


    }
}
