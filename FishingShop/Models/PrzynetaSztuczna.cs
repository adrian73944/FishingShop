using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public class PrzynetaSztuczna : ProduktWedkarski
    {
        private string _rodzajPrzynety = string.Empty;
        public string RodzajPrzynety { get { return _rodzajPrzynety; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Rodzaj przynęty nie może być pusty!!!"); else _rodzajPrzynety = value; } }
        private double _wagaG;
        public double WagaG { get { return _wagaG; } set { if (value <= 0) throw new ArgumentException("Waga musi być liczbą dodatnią!!!"); else _wagaG = value; } }
        private double _wymiaryCm;
        public double WymiaryCm { get { return _wymiaryCm; } set { if (value <= 0) throw new ArgumentException("Wymiary muszą być liczbą dodatnią!!!"); else _wymiaryCm = value; } }
        private string _kolor = string.Empty;
        public string Kolor { get { return _kolor; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Kolor nie może być pusty!!!"); else _kolor = value; } }

        public PrzynetaSztuczna(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
            string rodzajPrzynety, double wagaG, double wymiaryCm, string kolor, TypPolowu metodaPolowu)
            : base(id, nazwa, cena, producent, iloscMagazynowa, metodaPolowu)
        {
            RodzajPrzynety = rodzajPrzynety;
            WagaG = wagaG;
            WymiaryCm = wymiaryCm;
            Kolor = kolor;
        }

        public override string PobierzSpecyfikacje()
        {
            return $"Rodzaj przynęty: {RodzajPrzynety}, Waga: {WagaG} g, Wymiary: {WymiaryCm} cm, Kolor: {Kolor}, Metoda połowu: {MetodaPolowu}";
        }

    }
}
