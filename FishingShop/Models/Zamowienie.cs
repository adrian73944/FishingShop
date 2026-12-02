using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace FishingShop.Models
{
    public class Zamowienie
    {
        public int ID { get; set; }
        private string _numerParagonu = string.Empty;
        public string NumerParagonu { get { return _numerParagonu; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Numer paragonu nie może być pusty."); _numerParagonu = value; } }
        public DateTime DataZamowienia { get; set; } = DateTime.Now;
        public int? KlientID { get; set; }
        public Klient? Klient { get; set; }
        public int PracownikID { get; set; }
        public Pracownik Pracownik { get; set; }
        private decimal _rabat { get; set; }
        public decimal Rabat { get { return _rabat; } set { if (value < 0 || value > 1) throw new ArgumentException("Rabat musi być wartością między 0 a 1."); _rabat = value; } }
        public List<PozycjaZamowienia> PozycjeZamowienia { get; set; } = new List<PozycjaZamowienia>();

        public Zamowienie(int id, string numerParagonu, Pracownik pracownik, decimal? rabat = null, Klient? klient = null, DateTime? dataZamowienia = null)
        {
            if(pracownik == null)
                throw new ArgumentNullException(nameof(pracownik), "Pracownik nie może być pusty.");
            ID = id;
            NumerParagonu = numerParagonu;
            DataZamowienia = dataZamowienia ?? DateTime.Now;
            PracownikID = pracownik.ID;
            Pracownik = pracownik;
            Klient = klient;
            KlientID = klient?.ID;
            if(rabat.HasValue)
                Rabat = rabat.Value;
            else if (klient != null && klient.CzyAktywnyPZW && !string.IsNullOrWhiteSpace(klient.NumerKartyPZW))
            {
                Rabat = 0.1m;
            }
            else
            {
                Rabat = 0;
            }
        }
        public void DodajPozycje(ProduktWedkarski produkt, int ilosc)
        { 
            if (produkt == null)
                throw new ArgumentNullException(nameof(produkt), "Produkt nie może być pusty.");
            if (ilosc <= 0)
                throw new ArgumentException("Ilość musi być liczbą dodatnią.", nameof(ilosc));
            var istniejaca = PozycjeZamowienia.FirstOrDefault(p => p.ProduktID == produkt.ID);
            if(istniejaca != null)
            { 
                if(istniejaca.Ilosc + ilosc > produkt.IloscMagazynowa)
                    throw new ArgumentException("Ilość zamówiona przekracza ilość dostępnych produktów.");
                istniejaca.Ilosc += ilosc;
            }
            else
            {
                if(ilosc > produkt.IloscMagazynowa)
                    throw new ArgumentException("Ilość zamówiona przekracza ilość dostępnych produktów.");
                int noweID = PozycjeZamowienia.Count + 1;
                PozycjeZamowienia.Add(new PozycjaZamowienia(noweID, ID, produkt, ilosc));
            }
                
        }
        public decimal ObliczKwoteBrutto()
        {
            return PozycjeZamowienia.Sum(p => p.ObliczWartoscPozycji());
        }
        public decimal ObliczKwoteZaplaty()
        {
            decimal brutto = ObliczKwoteBrutto();
            return Math.Round(brutto * (1 - Rabat), 2);
        }
        public override string ToString()
        {
            var klientInfo = Klient != null ? Klient.ToString() : "Brak klienta";
            var pozycjeInfo = PozycjeZamowienia.Count > 0 ? string.Join("\n", PozycjeZamowienia.Select(p => p.ToString())) : "Brak pozycji w zamówieniu";
            return $"Zamówienie ID: {ID}, Numer paragonu: {NumerParagonu}, Data: {DataZamowienia}, Pracownik: {Pracownik}, Rabat: {Rabat:P}\n" +
                   $"Klient: {klientInfo}\n" +
                   $"Pozycje zamówienia:\n{pozycjeInfo}\n" +
                   $"Kwota brutto: {ObliczKwoteBrutto():C}, Kwota zapłaty: {ObliczKwoteZaplaty():C}";
        }   
    }
}
