
using System.Text;

using MySqlConnector;
using System;
using System.Collections.Generic;

namespace AracKiralama.DAL
{
    public class MusteriRepository
    {
        public List<string> Listele()
        {
            var musteriler = new List<string>();

            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            string sorgu = "SELECT AdSoyad, Telefon, EhliyetNo FROM Musteriler";
            using var komut = new MySqlCommand(sorgu, baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                string satir = $"{okuyucu["AdSoyad"]} - {okuyucu["Telefon"]} (Ehliyet: {okuyucu["EhliyetNo"]})";
                musteriler.Add(satir);
            }

            return musteriler;
        }

        public void Ekle(string adSoyad, string telefon, string ehliyetNo)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            string sorgu = @"INSERT INTO Musteriler (AdSoyad, Telefon, EhliyetNo) 
                             VALUES (@adSoyad, @telefon, @ehliyetNo);";

            using var komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@adSoyad", adSoyad);
            komut.Parameters.AddWithValue("@telefon", telefon);
            komut.Parameters.AddWithValue("@ehliyetNo", ehliyetNo);

            komut.ExecuteNonQuery();
        }

        public void Sil(string ehliyetNo)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            string sorgu = "DELETE FROM Musteriler WHERE EhliyetNo = @ehliyetNo;";

            using var komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@ehliyetNo", ehliyetNo);

            komut.ExecuteNonQuery();
        }
    }
}

