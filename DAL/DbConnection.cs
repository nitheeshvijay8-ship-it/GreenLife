using System.Data;
using MySqlConnector;

namespace GreenLife.DAL
{
    public static class DbConnection
    {
        // Remember to change User and Password if necessary!
        private static readonly string connectionString = "Server=localhost;Port=3306;Database=GreenLifeDB;Uid=root;Password=;SslMode=None;AllowPublicKeyRetrieval=True;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
