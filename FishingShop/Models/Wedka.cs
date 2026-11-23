using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public class Wedka : ProduktWedkarski
    {
        public int DlugoscCm { get; set; }
        public int CiezarMinG { get; set; }
        public int CiezarMaxG { get; set; }
        public int IloscSekcji { get; set; }

        public Wedka(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
                      int dlugoscCm, int ciezarMinG, int ciezarMaxG, int iloscSekcji, TypPolowu metodaPolowu)
            : base(id, nazwa, cena, producent, iloscMagazynowa, metodaPolowu)
        {
            DlugoscCm = dlugoscCm;
            CiezarMinG = ciezarMinG;
            CiezarMaxG = ciezarMaxG;
            IloscSekcji = iloscSekcji;
        }
        public override string PobierzSpecyfikacje()
        {
            return $"Długość: {DlugoscCm} cm, Ciężar wyrzutowy: {CiezarMinG}-{CiezarMaxG} g, Ilość sekcji: {IloscSekcji}, Metoda połowu: {MetodaPolowu}";
        }
    }
}
