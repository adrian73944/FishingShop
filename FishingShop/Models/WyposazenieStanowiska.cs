using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public enum TypWyposazenia
    {
        Podbierak,
        PodporkaRodPod,
        TorbaPokrowiec,
        Pudlo,
        Siatka,
        Siedzisko
    }
    public class WyposazenieStanowiska : ProduktWedkarski
    {
        private string _material = string.Empty;
        public string Material { get { return _material; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Material musi byc podany!"); else _material = value; } }
        public string? Wymiary { get; set; }
        private double? _pojemnoscLitry;
        public double? PojemnoscLitry { get { return _pojemnoscLitry; } set { if(value <= 0) throw new ArgumentException("Pojemność musi być wartością dodatnią!"); else _pojemnoscLitry = value; } }
        public TypWyposazenia TypWyposazenia { get; set; }

        public WyposazenieStanowiska(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
            string material, TypWyposazenia typWyposazenia, TypPolowu metodaPolowu, string? wymiary = null, double? pojemnoscLitry = null)
            : base(id, nazwa, cena, producent, iloscMagazynowa, metodaPolowu)
        {
            Material = material;
            Wymiary = wymiary;
            PojemnoscLitry = pojemnoscLitry;
            TypWyposazenia = typWyposazenia;
        }

        public override string PobierzSpecyfikacje()
        {
            var szczegoly = new List<string>
            {
            $"Kategoria: {TypWyposazenia}",
            $"Materiał: {Material}"
            };

            if (!string.IsNullOrWhiteSpace(Wymiary))
                szczegoly.Add($"Wymiary: {Wymiary}");

            if (PojemnoscLitry.HasValue)
                szczegoly.Add($"Pojemność: {PojemnoscLitry} L");

            return string.Join(", ", szczegoly);
        }
    }
}
