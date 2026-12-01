using System;
using System.Collections.Generic;
using System.Text;

namespace FishingShop.Models
{
    public enum TypPracownika
    {
        Sprzedawca,
        Magazynier,
        Kierownik
    }
    public class Pracownik
    {
        public int ID { get; set; }
        private string _imie = string.Empty;
        public string Imie { get { return _imie; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Imię nie może być puste."); _imie = value; } }
        private string _nazwisko = string.Empty;
        public string Nazwisko { get { return _nazwisko; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nazwisko nie może być puste."); _nazwisko = value; } }
        private string _login = string.Empty;
        public string Login { get { return _login; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Login nie może być pusty."); _login = value; } }
        private string _haslo = string.Empty;
        public string Haslo { get { return _haslo; } set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Hasło nie może być puste."); _haslo = value; } }
        public TypPracownika TypPracownika { get; set; }

        public Pracownik(int id, string imie, string nazwisko, string login, string haslo, TypPracownika typPracownika)
        {
            ID = id;
            Imie = imie;
            Nazwisko = nazwisko;
            Login = login;
            Haslo = haslo;
            TypPracownika = typPracownika;
        }

        public override string ToString()
        {
            return $"Pracownik: {Imie} {Nazwisko}, Login: {Login}, Typ: {TypPracownika}";
        }
    }
}
