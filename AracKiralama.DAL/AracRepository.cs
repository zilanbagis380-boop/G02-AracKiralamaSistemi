using System;
using System.Collections.Generic;
using AracKiralama.Entities;
using MySqlConnector;

namespace AracKiralama.DAL
{
    public class AracRepository
    {
        public List<Arac> Listele()
        {
            var araclar = new List<Arac>();
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = @"SELECT AracId, Plaka, Marka, Model, GunlukUcret, MusaitMi
                                 FROM Araclar
                                 ORDER BY AracId;";

            using var komut = new MySqlCommand(sql, baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                int id = okuyucu.GetInt32(0);
                string plaka = okuyucu.GetString(1);
                string marka = okuyucu.GetString(2);
                string model = okuyucu.GetString(3);
                decimal ucret = okuyucu.GetDecimal(4);

                Arac arac = ucret >= 4000m
                    ? new LuksArac(id, plaka, marka, model, ucret)
                    : new EkonomiArac(id, plaka, marka, model, ucret);

                bool musaitMi = okuyucu.GetBoolean(5);
                arac.KiradaMi = !musaitMi;
                araclar.Add(arac);
            }

            return araclar;
        }

        public bool Ekle(string plaka, string marka, string model, decimal gunlukUcret)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = @"INSERT INTO Araclar (Plaka, Marka, Model, GunlukUcret, MusaitMi)
                                 VALUES (@plaka, @marka, @model, @gunlukUcret, 1);";

            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@plaka", plaka.Trim().ToUpperInvariant());
            komut.Parameters.AddWithValue("@marka", marka.Trim());
            komut.Parameters.AddWithValue("@model", model.Trim());
            komut.Parameters.AddWithValue("@gunlukUcret", gunlukUcret);

            try
            {
                return komut.ExecuteNonQuery() == 1;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return false;
            }
        }

        public bool MusaitlikGuncelle(int aracId, bool musaitMi)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = "UPDATE Araclar SET MusaitMi = @musaitMi WHERE AracId = @aracId;";
            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@musaitMi", musaitMi ? 1 : 0);
            komut.Parameters.AddWithValue("@aracId", aracId);

            return komut.ExecuteNonQuery() == 1;
        }

        public bool Guncelle(string plaka, string marka, string model, decimal gunlukUcret)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = @"UPDATE Araclar
                                 SET Marka = @marka, Model = @model, GunlukUcret = @gunlukUcret
                                 WHERE Plaka = @plaka;";

            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@plaka", plaka.Trim().ToUpperInvariant());
            komut.Parameters.AddWithValue("@marka", marka.Trim());
            komut.Parameters.AddWithValue("@model", model.Trim());
            komut.Parameters.AddWithValue("@gunlukUcret", gunlukUcret);

            return komut.ExecuteNonQuery() == 1;
        }

        public bool Sil(string plaka)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = "DELETE FROM Araclar WHERE Plaka = @plaka;";
            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@plaka", plaka.Trim().ToUpperInvariant());

            return komut.ExecuteNonQuery() == 1;
        }
    }
}
