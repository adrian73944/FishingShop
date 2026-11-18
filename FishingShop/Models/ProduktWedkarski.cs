using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public abstract class ProduktWedkarski
    {
        public int ID { get; set; } 
        public string Nazwa { get; set; }
        private decimal Cena { get; set; }
        public string Producent { get; set; }
        private int IloscMagazynowa { get; set; }

        public ProduktWedkarski(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa)
        {
            ID = id;
            Nazwa = nazwa;
            Cena = cena;
            Producent = producent;
            IloscMagazynowa = iloscMagazynowa;
        }

        public void WyswietlInformacje()
        {
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Nazwa: {Nazwa}");
            Console.WriteLine($"Cena: {Cena:C}");
            Console.WriteLine($"Producent: {Producent}");
            Console.WriteLine($"Ilość magazynowa: {IloscMagazynowa}");
        }

    }
}
