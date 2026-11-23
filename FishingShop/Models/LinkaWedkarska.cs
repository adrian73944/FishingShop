using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public enum TypLinki
    {
        Zylka,
        Plecionka,
        Fluorocarbon,
        Przypon
    }
    public class LinkaWedkarska : ProduktWedkarski
    {
        private int _wytrzymaloscKg;
        public int WytrzymaloscKg { get { return _wytrzymaloscKg; } set { if (value <= 0) throw new ArgumentException("Wytrzymałość musi być liczbą dodatnią!!!"); else _wytrzymaloscKg = value; } }
        private double _srednicaMm;
        public double SrednicaMm { get { return _srednicaMm; } set { if (value <= 0) throw new ArgumentException("Średnica musi być liczbą dodatnią!!!"); else _srednicaMm = value; } }
        private int _dlugoscM;
        public int DlugoscM { get { return _dlugoscM; } set { if (value <= 0) throw new ArgumentException("Długość musi być liczbą dodatnią!!!"); else _dlugoscM = value; } }
        public TypLinki RodzajLinki { get; set; }

        public LinkaWedkarska(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
            int wytrzymaloscKg, double srednicaMm, int dlugoscM, TypLinki rodzajLinki, TypPolowu metodaPolowu)
            : base(id, nazwa, cena, producent, iloscMagazynowa, metodaPolowu)
        {
            WytrzymaloscKg = wytrzymaloscKg;
            SrednicaMm = srednicaMm;
            DlugoscM = dlugoscM;
            RodzajLinki = rodzajLinki;
        }

        public override string PobierzSpecyfikacje()
        {
            return $"Wytrzymałość: {WytrzymaloscKg} kg, Średnica: {SrednicaMm} mm, Długość: {DlugoscM} m, Rodzaj linki: {RodzajLinki}, Metoda połowu: {MetodaPolowu}";
        }
    }
}
