using Microsoft.Data.SqlClient;

namespace FishingShop.Data
{
    public static class DatabaseConnection
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=FishingShopDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}