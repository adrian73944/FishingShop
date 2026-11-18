using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public class Wedka : ProduktWedkarski
    {
        public string RodzajWedki { get; set; }
        public int DlugoscCm { get; set; }
        public int CiezarMinG { get; set; }
        public int CiezarMaxG { get; set; }

        public Wedka(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
                     string rodzajWedki, int dlugoscCm, int ciezarMinG, int ciezarMaxG)
            : base(id, nazwa, cena, producent, iloscMagazynowa)
        {
            RodzajWedki = rodzajWedki;
            DlugoscCm = dlugoscCm;
            CiezarMinG = ciezarMinG;
            CiezarMaxG = ciezarMaxG;
        }
        public void WyswietlInformacjeWedki()
        {
            WyswietlInformacje();
            Console.WriteLine($"Rodzaj wędki: {RodzajWedki}");
            Console.WriteLine($"Długość (cm): {DlugoscCm}");
            Console.WriteLine($"Ciężar min (g): {CiezarMinG}");
            Console.WriteLine($"Ciężar max (g): {CiezarMaxG}");
        }
    }
}
