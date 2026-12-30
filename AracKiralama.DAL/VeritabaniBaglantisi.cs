using System;
using MySqlConnector;

namespace AracKiralama.DAL
{
    public static class VeritabaniBaglantisi
    {
        // Bağlantı bilgileri kodda tutulmaz, ortam değişkenlerinden okunur.
        public static MySqlConnection BaglantiAl()
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = Oku("ARAC_DB_SERVER", "localhost"),
                Port = uint.TryParse(Oku("ARAC_DB_PORT", "3306"), out uint port) ? port : 3306,
                Database = Oku("ARAC_DB_NAME"),
                UserID = Oku("ARAC_DB_USER"),
                Password = Oku("ARAC_DB_PASS", string.Empty),
                SslMode = MySqlSslMode.None,
                ConnectionTimeout = 5,
                DefaultCommandTimeout = 5
            };

            return new MySqlConnection(builder.ConnectionString);
        }

        public static bool BaglantiyiSina()
        {
            try
            {
                using var baglanti = BaglantiAl();
                baglanti.Open();
                return true;
            }
            catch (Exception ex) when (ex is MySqlException or InvalidOperationException)
            {
                return false;
            }
        }

        private static string Oku(string ad, string? varsayilan = null)
        {
            string? deger = Environment.GetEnvironmentVariable(ad);
            if (!string.IsNullOrWhiteSpace(deger))
                return deger;

            return varsayilan
                ?? throw new InvalidOperationException($"{ad} ortam değişkeni tanımlı değil.");
        }
    }
}
