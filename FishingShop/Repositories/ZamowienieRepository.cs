using FishingShop.Data;
using FishingShop.Models;
using Microsoft.Data.SqlClient;
using System;

namespace FishingShop.Repositories
{
    public class ZamowienieRepository
    {
        public int Dodaj(Zamowienie zamowienie)
        {
            if (zamowienie.PozycjeZamowienia.Count == 0)
                throw new InvalidOperationException("Nie można zapisać zamówienia bez pozycji.");

            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string sqlZam = @"
                    INSERT INTO Zamowienia (NumerParagonu, DataZamowienia, KlientID, PracownikID, Rabat)
                    OUTPUT INSERTED.ID
                    VALUES (@NumerParagonu, @DataZamowienia, @KlientID, @PracownikID, @Rabat);";

                int noweId;
                using (var cmdZam = new SqlCommand(sqlZam, connection, transaction))
                {
                    cmdZam.Parameters.AddWithValue("@NumerParagonu", zamowienie.NumerParagonu);
                    cmdZam.Parameters.AddWithValue("@DataZamowienia", zamowienie.DataZamowienia);
                    cmdZam.Parameters.AddWithValue("@KlientID",
                        zamowienie.KlientID.HasValue ? (object)zamowienie.KlientID.Value : DBNull.Value);
                    cmdZam.Parameters.AddWithValue("@PracownikID", zamowienie.PracownikID);
                    cmdZam.Parameters.AddWithValue("@Rabat", zamowienie.Rabat);

                    noweId = (int)cmdZam.ExecuteScalar()!;
                }

                const string sqlStan = @"
                    UPDATE Produkty
                    SET IloscMagazynowa = IloscMagazynowa - @Ilosc
                    WHERE ID = @ProduktID AND IloscMagazynowa >= @Ilosc;";

                const string sqlPoz = @"
                    INSERT INTO PozycjeZamowien (ZamowienieID, ProduktID, Ilosc, Cena)
                    VALUES (@ZamowienieID, @ProduktID, @Ilosc, @Cena);";

                foreach (var poz in zamowienie.PozycjeZamowienia)
                {
                    using (var cmdStan = new SqlCommand(sqlStan, connection, transaction))
                    {
                        cmdStan.Parameters.AddWithValue("@ProduktID", poz.ProduktID);
                        cmdStan.Parameters.AddWithValue("@Ilosc", poz.Ilosc);

                        int zmienione = cmdStan.ExecuteNonQuery();
                        if (zmienione == 0)
                            throw new InvalidOperationException($"Brak wystarczającej ilości produktu: {poz.Produkt.Nazwa}");
                    }

                    using (var cmdPoz = new SqlCommand(sqlPoz, connection, transaction))
                    {
                        cmdPoz.Parameters.AddWithValue("@ZamowienieID", noweId);
                        cmdPoz.Parameters.AddWithValue("@ProduktID", poz.ProduktID);
                        cmdPoz.Parameters.AddWithValue("@Ilosc", poz.Ilosc);
                        cmdPoz.Parameters.AddWithValue("@Cena", poz.Cena);
                        cmdPoz.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
                zamowienie.ID = noweId;
                return noweId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}