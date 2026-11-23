using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public class PrzynetaZaneta : ProduktWedkarski
    {
        private string _rodzajPrzynety;
        public string RodzajPrzynety { get { return _rodzajPrzynety; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Rodzaj przynęty nie może być pusty!!!"); else _rodzajPrzynety = value; } }
        private double _wagaOpakowania;
        public double WagaOpakowania { get { return _wagaOpakowania; } set { if (value <= 0) throw new ArgumentException("Waga opakowania musi być liczbą dodatnią!!!"); else _wagaOpakowania = value; } }
        public string Smak { get; set; }

        public PrzynetaZaneta(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
            string rodzajPrzynety, double wagaOpakowania, string smak, TypPolowu metodaPolowu)
            : base(id, nazwa, cena, producent, iloscMagazynowa, metodaPolowu)
        {
            RodzajPrzynety = rodzajPrzynety;
            WagaOpakowania = wagaOpakowania;
            Smak = smak;
        }
        public override string PobierzSpecyfikacje()
        {
            return $"Rodzaj przynęty: {RodzajPrzynety}, Waga: {WagaOpakowania} g, Smak: {Smak}, Metoda połowu: {MetodaPolowu}";
        }
    }
}
