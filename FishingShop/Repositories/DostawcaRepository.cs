using FishingShop.Data;
using FishingShop.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace FishingShop.Repositories
{
    public class DostawcaRepository
    {
        public List<Dostawca> PobierzWszystkich()
        {
            const string sql = @"
                SELECT ID, NazwaFirmy, Adres, Nip, Telefon, Email
                FROM Dostawcy
                ORDER BY NazwaFirmy;";

            var lista = new List<Dostawca>();
            using var connection = DatabaseConnection.GetConnection();
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var idxTel = reader.GetOrdinal("Telefon");
                var idxEmail = reader.GetOrdinal("Email");

                lista.Add(new Dostawca(
                    id: reader.GetInt32(reader.GetOrdinal("ID")),
                    nazwaFirmy: reader.GetString(reader.GetOrdinal("NazwaFirmy")),
                    adres: reader.GetString(reader.GetOrdinal("Adres")),
                    nip: reader.GetString(reader.GetOrdinal("Nip")),
                    telefon: reader.IsDBNull(idxTel) ? null : reader.GetString(idxTel),
                    email: reader.IsDBNull(idxEmail) ? null : reader.GetString(idxEmail)
                ));
            }

            return lista;
        }

        public int Dodaj(Dostawca dostawca)
        {
            const string sql = @"
                INSERT INTO Dostawcy (NazwaFirmy, Adres, Nip, Telefon, Email)
                OUTPUT INSERTED.ID
                VALUES (@NazwaFirmy, @Adres, @Nip, @Telefon, @Email);";

            using var connection = DatabaseConnection.GetConnection();
            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@NazwaFirmy", dostawca.NazwaFirmy);
            command.Parameters.AddWithValue("@Adres", dostawca.Adres);
            command.Parameters.AddWithValue("@Nip", dostawca.Nip);
            command.Parameters.AddWithValue("@Telefon",
                string.IsNullOrWhiteSpace(dostawca.Telefon) ? DBNull.Value : (object)dostawca.Telefon);
            command.Parameters.AddWithValue("@Email",
                string.IsNullOrWhiteSpace(dostawca.Email) ? DBNull.Value : (object)dostawca.Email);

            connection.Open();
            int noweId = (int)command.ExecuteScalar()!;
            dostawca.ID = noweId;
            return noweId;
        }
    }
}