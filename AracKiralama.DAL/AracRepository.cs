using MySqlConnector;
using System;
using System.Collections.Generic;

namespace AracKiralama.DAL
{
    public class AracRepository
    {
        public List<string> Listele()
        {
            var araclar = new List<string>();

            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            string sorgu = "SELECT Plaka, Marka, Model, GunlukUcret FROM Araclar";
            using var komut = new MySqlCommand(sorgu, baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                string satir = $"{okuyucu["Plaka"]} - {okuyucu["Marka"]} {okuyucu["Model"]} ({okuyucu["GunlukUcret"]} TL)";
                araclar.Add(satir);
            }

            return araclar;
        }

        public void Ekle(string plaka, string marka, string model, decimal gunlukUcret)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            string sorgu = @"INSERT INTO Araclar (Plaka, Marka, Model, GunlukUcret) 
                             VALUES (@plaka, @marka, @model, @gunlukUcret);";

            using var komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@plaka", plaka);
            komut.Parameters.AddWithValue("@marka", marka);
            komut.Parameters.AddWithValue("@model", model);
            komut.Parameters.AddWithValue("@gunlukUcret", gunlukUcret);

            komut.ExecuteNonQuery();
        }

        public void Guncelle(string plaka, string marka, string model, decimal gunlukUcret)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            string sorgu = @"UPDATE Araclar 
                             SET Marka = @marka, 
                                 Model = @model, 
                                 GunlukUcret = @gunlukUcret 
                             WHERE Plaka = @plaka;";

            using var komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@plaka", plaka);
            komut.Parameters.AddWithValue("@marka", marka);
            komut.Parameters.AddWithValue("@model", model);
            komut.Parameters.AddWithValue("@gunlukUcret", gunlukUcret);

            komut.ExecuteNonQuery();
        }

        public void Sil(string plaka)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            string sorgu = "DELETE FROM Araclar WHERE Plaka = @plaka;";

            using var komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@plaka", plaka);

            komut.ExecuteNonQuery();
        }
    }
}
