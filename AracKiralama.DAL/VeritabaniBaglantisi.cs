using System;
using MySqlConnector;

namespace AracKiralama.DAL
{
    public static class VeritabaniBaglantisi
    {
        public static MySqlConnection BaglantiAl()
        {
            string sunucu = Environment.GetEnvironmentVariable("ARAC_DB_SERVER") ?? "SUNUCU_ADRESİ";
            string portMetni = Environment.GetEnvironmentVariable("ARAC_DB_PORT") ?? "3306";
            uint port = uint.TryParse(portMetni, out uint p) ? p : 3306;
            string veritabani = Environment.GetEnvironmentVariable("ARAC_DB_NAME") ?? "VERITABANI_ADI";
            string kullanici = Environment.GetEnvironmentVariable("ARAC_DB_USER") ?? "KULLANICI_ADI";
            string parola = Environment.GetEnvironmentVariable("ARAC_DB_PASS") ?? "PAROLA";

            var ayar = new MySqlConnectionStringBuilder
            {
                Server = sunucu,
                Port = port,
                Database = veritabani,
                UserID = kullanici,
                Password = parola,
                SslMode = MySqlSslMode.None,
                ConnectionTimeout = 5,
                DefaultCommandTimeout = 5
            };

            return new MySqlConnection(ayar.ConnectionString);
        }

        public static bool BaglantiyiSina()
        {
            using var baglanti = BaglantiAl();
            baglanti.Open();
            return true;
        }
    }
}
