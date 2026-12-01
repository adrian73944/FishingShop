using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public enum TypElektroniki
    {
        SygnalizatorBran,
        Centralka,
        SwingerHanger,
        LatarkaCzolowa,
        Echosonda,
        WagaElektroniczna
    }
    public class ElektronikaISygnalizacja : ProduktWedkarski
    {
        public string? Zasilanie { get; set; }
        public string? Wodoszczelnosc { get; set; }
        public TypElektroniki TypElektroniki { get; set; }

        public ElektronikaISygnalizacja(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
            TypElektroniki typElektroniki, TypPolowu metodaPolowu, string? zasilanie = null, string? wodoszczelnosc = null)
            : base(id, nazwa, cena, producent, iloscMagazynowa, metodaPolowu)
        {
            Zasilanie = zasilanie;
            Wodoszczelnosc = wodoszczelnosc;
            TypElektroniki = typElektroniki;
        }

        public override string PobierzSpecyfikacje()
        {
            var szczegoly = new List<string> { $"Rodzaj: {TypElektroniki}" };
            if (!string.IsNullOrWhiteSpace(Zasilanie))
                szczegoly.Add($"Zasilanie: {Zasilanie}");
            if (!string.IsNullOrWhiteSpace(Wodoszczelnosc))
                szczegoly.Add($"Wodoszczelność: {Wodoszczelnosc}");
            return string.Join(", ", szczegoly);
        }
    }
}
