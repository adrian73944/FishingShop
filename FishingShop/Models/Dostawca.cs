using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public class Dostawca
    {
        public int ID { get; set; }
        private string _nazwaFirmy = string.Empty;
        public string NazwaFirmy { get { return _nazwaFirmy; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nazwa firmy nie może być pusta."); _nazwaFirmy = value; } }
        private string _adres = string.Empty;
        public string Adres { get { return _adres; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Adres nie może być pusty."); _adres = value; } }
        private string NIP = string.Empty;
        public string Nip { get { return NIP; } set { if (string.IsNullOrWhiteSpace(value) || !System.Text.RegularExpressions.Regex.IsMatch(value, @"^\d{10}$")) throw new ArgumentException("Nieprawidłowy numer NIP."); NIP = value; } }
        private string? _telefon = string.Empty;
        public string? Telefon { get { return _telefon; } set { if (!string.IsNullOrWhiteSpace(value) || !System.Text.RegularExpressions.Regex.IsMatch(value, @"^\+?\d{9,15}$")) throw new ArgumentException("Nieprawidłowy numer telefonu."); _telefon = value; } }
        private string? _email = string.Empty;
        public string? Email { get { return _email; } set { if (!string.IsNullOrWhiteSpace(value) || !System.Text.RegularExpressions.Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) throw new ArgumentException("Nieprawidłowy adres e-mail."); _email = value; } }

        public Dostawca(int id, string nazwaFirmy, string adres, string nip, string? telefon = null, string? email = null)
        {
            ID = id;
            NazwaFirmy = nazwaFirmy;
            Adres = adres;
            Nip = nip;
            Telefon = telefon;
            Email = email;
        }
        public override string ToString()
        {
            return $"Dostawca: {NazwaFirmy}, Adres: {Adres}, NIP: {Nip}, Telefon: {Telefon ?? "brak"}, Email: {Email ?? "brak"}";
        }
    }
}
