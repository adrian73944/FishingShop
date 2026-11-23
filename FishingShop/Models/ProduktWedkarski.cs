using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public enum TypPolowu
    {
        spinning,
        feeder,
        karpiarstwo,
        spławik,
        uniwersalne
    }

    public abstract class ProduktWedkarski
    {
        public int ID { get; set; } 
        public string Nazwa { get; set; }
        private decimal _cena;
        public decimal Cena { get { return _cena; } set { if (value <= 0) throw new ArgumentException("Cena musi być większa od zera!!!"); else _cena = value; } }
        public string Producent { get; set; }
        private int _iloscMagazynowa;
        public int IloscMagazynowa { get { return _iloscMagazynowa; } set { if (value < 0) throw new ArgumentException("Ilość magazynowa nie może być ujemna!!!"); else _iloscMagazynowa = value; } }
        public TypPolowu MetodaPolowu { get; set; }


        public ProduktWedkarski(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa, TypPolowu metodaPolowu)
        {
            ID = id;
            Nazwa = nazwa;
            Cena = cena;
            Producent = producent;
            IloscMagazynowa = iloscMagazynowa;
            MetodaPolowu = metodaPolowu;
        }

        public abstract string PobierzSpecyfikacje();
        public override string ToString()
        {
            return $"[{ID}] {Nazwa} ({Producent}) - {Cena:C} | Stan: {IloscMagazynowa} szt. | {PobierzSpecyfikacje()}";
        }

    }
}
