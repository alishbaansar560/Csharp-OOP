using Oracle.ManagedDataAccess.Client;

namespace Project_final
{
    public static class Database
    {
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";

        public static OracleConnection GetConnection()
        {
            return new OracleConnection(connectionString);
        }
    }
}