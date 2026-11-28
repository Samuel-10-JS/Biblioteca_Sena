using Microsoft.Data.Sqlite;

namespace Biblioteca.Repositories
{
    public class DbConnectionFactory
    {
        private static readonly string ConnectionString = "Data Source=biblioteca.db";

        public static SqliteConnection CreateConnection()
        {
            return new SqliteConnection(ConnectionString);
        }
    }
}
