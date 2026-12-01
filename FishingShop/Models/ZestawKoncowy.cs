using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public enum ZestawKoncowyTyp
    {
        Haczyki,
        Kotwiczki,
        Splawik,
        Ciezarek,
        KoszykZanetowy,
        GlowkaJigowa
    }
    public class ZestawKoncowy : ProduktWedkarski
    {
        public string? Rozmiar { get; set; }
        public double? WagaG { get; set; }
        public int Ilosc { get; set; }
        public ZestawKoncowyTyp TypZestawu { get; set; }

        public ZestawKoncowy(int id, string nazwa, decimal cena, string producent, int iloscMagazynowa,
            ZestawKoncowyTyp typZestawu, TypPolowu metodaPolowu, int ilosc = 1,
            string? rozmiar = null, double? wagaG = null)
                : base(id, nazwa, cena, producent, iloscMagazynowa, metodaPolowu)
        {
            Rozmiar = rozmiar;
            WagaG = wagaG;
            Ilosc = ilosc;
            TypZestawu = typZestawu;
        }

        public override string PobierzSpecyfikacje()
        {
            var szczegoly = new List<string> { $"Rodzaj: {TypZestawu}" };

            if (!string.IsNullOrWhiteSpace(Rozmiar))
                szczegoly.Add($"Rozmiar: {Rozmiar}");

            if (WagaG.HasValue)
                szczegoly.Add($"Waga: {WagaG} g");

            szczegoly.Add($"Opakowanie: {Ilosc} szt.");

            return string.Join(", ", szczegoly);
        }
    }
}
