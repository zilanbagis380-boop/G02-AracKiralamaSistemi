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
                Server = "",
                Port = 30306,
                Database = "",
                UserID = "",
                Password = "",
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
