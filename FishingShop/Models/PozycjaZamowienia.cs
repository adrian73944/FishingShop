using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public class PozycjaZamowienia
    {   
        public int ID { get; set; }
        public int ZamowienieID { get; set; }
        public int ProduktID { get; set; }
        public ProduktWedkarski Produkt { get; set; }
        private int _ilosc;
        public int Ilosc { get { return _ilosc; } set { if (value <= 0) throw new ArgumentException("Ilość musi być liczbą dodatnią!"); else _ilosc = value; } }
        private decimal _cena;
        public decimal Cena { get { return _cena; } set { if (value <= 0) throw new ArgumentException("Cena musi być większa od zera!"); else _cena = value; } }
        public PozycjaZamowienia(int id, int zamowienieId, ProduktWedkarski produkt, int ilosc, decimal? cena= null)
        {
            if (produkt == null)
                throw new ArgumentNullException(nameof(produkt), "Produkt nie może być pusty.");

            ID = id;
            ZamowienieID = zamowienieId;
            Produkt = produkt;
            ProduktID= produkt.ID;
            Ilosc = ilosc;
            Cena = cena ?? produkt.Cena;
        }

        public decimal ObliczWartoscPozycji()
        {
            return Ilosc * Cena;
        }

        public override string ToString()
        {
            return $"{Produkt.Nazwa} x{Ilosc} ({Cena:C}/szt.) = {ObliczWartoscPozycji():C}";
        }
    }
}
