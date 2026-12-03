using Npgsql;

namespace LibraryAvtokombinat
{
    public class DatabaseConnection
    {
        private readonly string connectionString = "Host=localhost;Port=5432;Database=AvtokombinatDB;Username=postgres";

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }

        public bool CheckConnection()
        {
            try
            {
                using (NpgsqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public string GetConnectionString()
        {
            return connectionString;
        }
    }
}
