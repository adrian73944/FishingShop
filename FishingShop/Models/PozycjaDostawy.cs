using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public class PozycjaDostawy
    {
        public int ID { get; set; }
        public int DostawaID { get; set; }
        public int ProduktID { get; set; }
        public ProduktWedkarski Produkt { get; set; }
        private int _ilosc;
        public int Ilosc { get { return _ilosc; } set { if (value <= 0) throw new ArgumentException("Ilość musi być liczbą dodatnią!"); else _ilosc = value; } }
        private decimal _cenaNetto;
        public decimal CenaNetto { get { return _cenaNetto; } set { if (value <= 0) throw new ArgumentException("Cena netto musi być większa od zera!"); else _cenaNetto = value; } }

        public PozycjaDostawy(int id, int dostawaId, ProduktWedkarski produkt, int ilosc, decimal cenaNetto)
        {
            if (produkt == null)
                throw new ArgumentNullException(nameof(produkt), "Produkt nie może być pusty.");
            ID = id;
            DostawaID = dostawaId;
            Produkt = produkt;
            ProduktID = produkt.ID;
            Ilosc = ilosc;
            CenaNetto = cenaNetto;
        }
        public decimal ObliczWartoscPozycji()
        {
            return Ilosc * CenaNetto;
        }
        public override string ToString()
        {
            return $"{Produkt.Nazwa} x{Ilosc} ({CenaNetto:C}/szt.) = {ObliczWartoscPozycji():C}";
        }
    }
}
