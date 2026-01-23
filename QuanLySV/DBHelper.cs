using Microsoft.Data.SqlClient;

namespace QuanLyKho
{
    public class DBHelper
    {
        private static string connectionString =
            @"Server=.\SQL2019;Database=QLKho;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
