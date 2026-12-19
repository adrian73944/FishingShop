using FishingShop.Data;
using FishingShop.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace FishingShop.Repositories
{
    public class KlientRepository
    {
        public List<Klient> PobierzWszystkich()
        {
            const string sql = @"
                SELECT ID, Imie, Nazwisko, Telefon, Email, NumerKartyPZW, CzyAktywnyPZW
                FROM Klienci
                ORDER BY Nazwisko, Imie;";

            var lista = new List<Klient>();
            using var connection = DatabaseConnection.GetConnection();
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var idxPzw = reader.GetOrdinal("NumerKartyPZW");
                lista.Add(new Klient(
                    id: reader.GetInt32(reader.GetOrdinal("ID")),
                    imie: reader.GetString(reader.GetOrdinal("Imie")),
                    nazwisko: reader.GetString(reader.GetOrdinal("Nazwisko")),
                    telefon: reader.GetString(reader.GetOrdinal("Telefon")),
                    email: reader.GetString(reader.GetOrdinal("Email")),
                    numerKartyPZW: reader.IsDBNull(idxPzw) ? null : reader.GetString(idxPzw),
                    czyAktywnyPZW: reader.GetBoolean(reader.GetOrdinal("CzyAktywnyPZW"))
                ));
            }

            return lista;
        }

        public int Dodaj(Klient klient)
        {
            const string sql = @"
                INSERT INTO Klienci (Imie, Nazwisko, Telefon, Email, NumerKartyPZW, CzyAktywnyPZW)
                OUTPUT INSERTED.ID
                VALUES (@Imie, @Nazwisko, @Telefon, @Email, @NumerKartyPZW, @CzyAktywnyPZW);";

            using var connection = DatabaseConnection.GetConnection();
            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Imie", klient.Imie);
            command.Parameters.AddWithValue("@Nazwisko", klient.Nazwisko);
            command.Parameters.AddWithValue("@Telefon", klient.Telefon);
            command.Parameters.AddWithValue("@Email", klient.Email);
            command.Parameters.AddWithValue("@NumerKartyPZW",
                string.IsNullOrWhiteSpace(klient.NumerKartyPZW) ? DBNull.Value : (object)klient.NumerKartyPZW);
            command.Parameters.AddWithValue("@CzyAktywnyPZW", klient.CzyAktywnyPZW);

            connection.Open();
            int noweId = (int)command.ExecuteScalar()!;
            klient.ID = noweId;
            return noweId;
        }

        public void Aktualizuj(Klient klient)
        {
            const string sql = @"
                UPDATE Klienci
                SET Imie = @Imie,
                    Nazwisko = @Nazwisko,
                    Telefon = @Telefon,
                    Email = @Email,
                    NumerKartyPZW = @NumerKartyPZW,
                    CzyAktywnyPZW = @CzyAktywnyPZW
                WHERE ID = @ID;";

            using var connection = DatabaseConnection.GetConnection();
            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@ID", klient.ID);
            command.Parameters.AddWithValue("@Imie", klient.Imie);
            command.Parameters.AddWithValue("@Nazwisko", klient.Nazwisko);
            command.Parameters.AddWithValue("@Telefon", klient.Telefon);
            command.Parameters.AddWithValue("@Email", klient.Email);
            command.Parameters.AddWithValue("@NumerKartyPZW",
                string.IsNullOrWhiteSpace(klient.NumerKartyPZW) ? DBNull.Value : (object)klient.NumerKartyPZW);
            command.Parameters.AddWithValue("@CzyAktywnyPZW", klient.CzyAktywnyPZW);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Usun(int id)
        {
            const string sql = "DELETE FROM Klienci WHERE ID = @ID;";

            using var connection = DatabaseConnection.GetConnection();
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@ID", id);

            connection.Open();
            command.ExecuteNonQuery();
        }
    }
}