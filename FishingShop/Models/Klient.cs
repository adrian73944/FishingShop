using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public class Klient
    {
        public int ID { get; set; }
        private string _imie =  string.Empty;
        public string Imie{ get { return _imie; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Imię nie może być puste."); _imie = value; } }
        private string _nazwisko = string.Empty;
        public string Nazwisko { get { return _nazwisko; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nazwisko nie może być puste."); _nazwisko = value; } }
        private string _telefon = string.Empty;
        public string Telefon { get { return _telefon; } set { if (string.IsNullOrWhiteSpace(value) && !System.Text.RegularExpressions.Regex.IsMatch(value, @"^\+?\d{9,15}$")) throw new ArgumentException("Nieprawidłowy numer telefonu."); _telefon = value; } }
        private string _email = string.Empty;
        public string Email { get { return _email; } set { if (string.IsNullOrWhiteSpace(value) && !System.Text.RegularExpressions.Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) throw new ArgumentException("Nieprawidłowy adres e-mail."); _email = value; } }
        public string? NumerKartyPZW { get; set; }
        public bool CzyAktywnyPZW { get; set; }

        public Klient(int id, string imie, string nazwisko, string telefon, string email, string? numerKartyPZW = null, bool czyAktywnyPZW = false)
        {
            ID = id;
            Imie = imie;
            Nazwisko = nazwisko;
            Telefon = telefon;
            Email = email;
            NumerKartyPZW = numerKartyPZW;
            CzyAktywnyPZW = czyAktywnyPZW;
        }
        public decimal ObliczRabat(decimal kwotaZakupu)
        {
            if (CzyAktywnyPZW)
            {
                return kwotaZakupu * 0.1m;
            }
            return 0;
        }
        public override string ToString()
        {
            return $"Klient: {Imie} {Nazwisko}, Telefon: {Telefon}, Email: {Email} {(CzyAktywnyPZW ? $"[PZW: {NumerKartyPZW} - rabat 10%]" : "[Klient detaliczny]")}" ;
        }
    }
}
