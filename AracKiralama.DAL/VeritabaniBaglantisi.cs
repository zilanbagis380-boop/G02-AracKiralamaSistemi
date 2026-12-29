using System;
using MySqlConnector;

namespace AracKiralama.DAL
{
    public static class VeritabaniBaglantisi
    {
        public static MySqlConnection BaglantiAl()
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = "172.21.54.250",
                Port = 30306,
                Database = "db_132530039",
                UserID = "132530039",
                Password = "Deneme123!",
                SslMode = MySqlSslMode.None,
                ConnectionTimeout = 5,
                DefaultCommandTimeout = 5
            };

            return new MySqlConnection(builder.ConnectionString);
        }

        public static bool BaglantiyiSina()
        {
            using var baglanti = BaglantiAl();
            baglanti.Open();
            return true;
        }
    }
}
