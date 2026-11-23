using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
   public class Kolowrotek : ProduktWedkarski
    {
        private int _iloscLozysk;
        public int IloscLozysk { get { return _iloscLozysk; } set { if (value <= 0) throw new ArgumentException("Ilość łożysk musi być liczbą dodatnią!!!"); else _iloscLozysk = value; } }
        public string Przelozenie { get; set; }
        private int _rozmiar;
        public int Rozmiar { get { return _rozmiar; } set { if (value <= 0) throw new ArgumentException("Rozmiar musi być liczbą dodatnią!!!"); else _rozmiar = value; } }

        public Kolowrotek(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
            int iloscLozysk, string przelozenie, int rozmiar, TypPolowu metodaPolowu)
            : base(id, nazwa, cena, producent, iloscMagazynowa, metodaPolowu)
        {
            IloscLozysk = iloscLozysk;
            Przelozenie = przelozenie;
            Rozmiar = rozmiar;
        }

        public override string PobierzSpecyfikacje()
        {
            return $"Ilość łożysk: {IloscLozysk}, Przełożenie: {Przelozenie}, Rozmiar: {Rozmiar}, Metoda połowu: {MetodaPolowu}";
        }
       
    }
}
