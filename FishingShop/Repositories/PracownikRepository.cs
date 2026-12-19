using FishingShop.Data;
using FishingShop.Models;
using Microsoft.Data.SqlClient;

namespace FishingShop.Repositories
{
    public class PracownikRepository
    {
        public Pracownik? Zaloguj(string login, string haslo)
        {
            const string sql = @"
                SELECT ID, Imie, Nazwisko, Login, Haslo, TypPracownika
                FROM Pracownicy
                WHERE Login = @Login AND Haslo = @Haslo;";

            using var connection = DatabaseConnection.GetConnection();
            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Login", login);
            command.Parameters.AddWithValue("@Haslo", haslo);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                var typ = Enum.Parse<TypPracownika>(reader.GetString(5), ignoreCase: true);
                return new Pracownik(
                    id: reader.GetInt32(0),
                    imie: reader.GetString(1),
                    nazwisko: reader.GetString(2),
                    login: reader.GetString(3),
                    haslo: reader.GetString(4),
                    typPracownika: typ
                );
            }

            return null;
        }
    }
}