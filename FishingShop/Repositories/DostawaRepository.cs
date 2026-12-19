using FishingShop.Data;
using FishingShop.Models;
using Microsoft.Data.SqlClient;
using System;

namespace FishingShop.Repositories
{
    public class DostawaRepository
    {
        public int Dodaj(Dostawa dostawa)
        {
            if (dostawa.PozycjeDostawy.Count == 0)
                throw new InvalidOperationException("Nie można zapisać dostawy bez pozycji.");

            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string sqlDost = @"
                    INSERT INTO Dostawy (NumerFaktury, DataDostawy, DostawcaID, PracownikID)
                    OUTPUT INSERTED.ID
                    VALUES (@NumerFaktury, @DataDostawy, @DostawcaID, @PracownikID);";

                int noweId;
                using (var cmdDost = new SqlCommand(sqlDost, connection, transaction))
                {
                    cmdDost.Parameters.AddWithValue("@NumerFaktury", dostawa.NumerFaktury);
                    cmdDost.Parameters.AddWithValue("@DataDostawy", dostawa.DataDostawy);
                    cmdDost.Parameters.AddWithValue("@DostawcaID", dostawa.DostawcaID);
                    cmdDost.Parameters.AddWithValue("@PracownikID", dostawa.PracownikID);

                    noweId = (int)cmdDost.ExecuteScalar()!;
                }

                const string sqlPoz = @"
                    INSERT INTO PozycjeDostaw (DostawaID, ProduktID, Ilosc, CenaNetto)
                    VALUES (@DostawaID, @ProduktID, @Ilosc, @CenaNetto);";

                const string sqlStan = @"
                    UPDATE Produkty
                    SET IloscMagazynowa = IloscMagazynowa + @Ilosc
                    WHERE ID = @ProduktID;";

                foreach (var poz in dostawa.PozycjeDostawy)
                {
                    using (var cmdPoz = new SqlCommand(sqlPoz, connection, transaction))
                    {
                        cmdPoz.Parameters.AddWithValue("@DostawaID", noweId);
                        cmdPoz.Parameters.AddWithValue("@ProduktID", poz.ProduktID);
                        cmdPoz.Parameters.AddWithValue("@Ilosc", poz.Ilosc);
                        cmdPoz.Parameters.AddWithValue("@CenaNetto", poz.CenaNetto);
                        cmdPoz.ExecuteNonQuery();
                    }

                    using (var cmdStan = new SqlCommand(sqlStan, connection, transaction))
                    {
                        cmdStan.Parameters.AddWithValue("@ProduktID", poz.ProduktID);
                        cmdStan.Parameters.AddWithValue("@Ilosc", poz.Ilosc);
                        cmdStan.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
                dostawa.ID = noweId;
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