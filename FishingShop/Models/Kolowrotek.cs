using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
   public class Kolowrotek : ProduktWedkarski
    {
        public string RodzajKolowrotka { get; set; }
        public int IloscLozysk { get; set; }
        public string Przelozenie { get; set; }
        public int Rozmiar { get; set; }

        public Kolowrotek(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
                            string rodzajKolowrotka, int iloscLozysk, string przelozenie, int rozmiar)
            : base(id, nazwa, cena, producent, iloscMagazynowa)
        {
            RodzajKolowrotka = rodzajKolowrotka;
            IloscLozysk = iloscLozysk;
            Przelozenie = przelozenie;
            Rozmiar = rozmiar;
        }

        public void WyswietlInformacjeKolowrotka()
        {
            WyswietlInformacje();
            Console.WriteLine($"Rodzaj kołowrotka: {RodzajKolowrotka}");
            Console.WriteLine($"Ilość łożysk: {IloscLozysk}");
            Console.WriteLine($"Przełożenie: {Przelozenie}");
            Console.WriteLine($"Rozmiar: {Rozmiar}");
        }
    }
}
