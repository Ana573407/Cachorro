using System.Data.SqlClient;

namespace PETDesafio.Data
{
    public static class PetDb
    {
        public static string ConnectionString = @"Server=localhost\SQLEXPRESS;Database=Cachorro;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}

