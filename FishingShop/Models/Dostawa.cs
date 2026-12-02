using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace FishingShop.Models
{
    public class Dostawa
    {
        public int ID { get; set; }
        private string _numerFaktury = string.Empty;
        public string NumerFaktury { get { return _numerFaktury; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Numer faktury nie może być pusty!"); else _numerFaktury = value; } }
        public DateTime DataDostawy { get; set; }
        public int DostawcaID { get; set; }
        public Dostawca Dostawca { get; set; }
        public int PracownikID { get; set; }
        public Pracownik Pracownik { get; set; }
        public List<PozycjaDostawy> PozycjeDostawy { get; set; } = new List<PozycjaDostawy>();

        public Dostawa(int id, string numerFaktury, Dostawca dostawca, Pracownik pracownik, DateTime? dataDostawy = null)
        {
            if (dostawca == null)
                throw new ArgumentNullException(nameof(dostawca), "Dostawca nie może być pusty.");
            if (pracownik == null)
                throw new ArgumentNullException(nameof(pracownik), "Pracownik nie może być pusty.");
            ID = id;
            NumerFaktury = numerFaktury;
            DataDostawy = dataDostawy ?? DateTime.Now;
            Dostawca = dostawca;
            DostawcaID = dostawca.ID;
            Pracownik = pracownik;
            PracownikID = pracownik.ID;
        }

        public void DodajPozycje(ProduktWedkarski produkt, int ilosc, decimal cenaNetto)
        {
            if (produkt == null)
                throw new ArgumentNullException(nameof(produkt), "Produkt nie może być pusty.");
            if (ilosc <= 0)
                throw new ArgumentException("Ilość musi być liczbą dodatnią!");
            if (cenaNetto <= 0)
                throw new ArgumentException("Cena netto musi być większa od zera!");
            
            var istniejaca = PozycjeDostawy.FirstOrDefault(p => p.ProduktID == produkt.ID);
            if(istniejaca != null)
            {
                istniejaca.Ilosc += ilosc;
                istniejaca.CenaNetto = cenaNetto;
            }
            else
            {
                int noweID = PozycjeDostawy.Count + 1;
                PozycjeDostawy.Add(new PozycjaDostawy(noweID, ID, produkt, ilosc, cenaNetto));
            }
        }
        public decimal ObliczWartoscDostawy()
        {
            return PozycjeDostawy.Sum(p => p.ObliczWartoscPozycji());
        }
        public override string ToString()
        {
            var pozycjeInfo = PozycjeDostawy.Count > 0
                ? string.Join("\n", PozycjeDostawy.Select(p => p.ToString()))
                : "Brak pozycji w dostawie";

            return $"Dostawa ID: {ID}, Dokument PZ: {NumerFaktury}, Data: {DataDostawy:dd.MM.yyyy HH:mm}\n" +
                   $"Dostawca: {Dostawca}\n" +
                   $"Przyjął: {Pracownik}\n" +
                   $"Pozycje dostawy:\n{pozycjeInfo}\n" +
                   $"Wartość całkowita netto: {ObliczWartoscDostawy():C}";
        }
    }
}
