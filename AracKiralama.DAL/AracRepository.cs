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

            // Kiradaki aracın müşteri bilgisi de okunur; yoksa uygulama yeniden açılınca boş kalır.
            const string sql = @"SELECT a.AracId, a.Plaka, a.Marka, a.Model, a.GunlukUcret, a.MusaitMi,
                                        (SELECT CONCAT(m.AdSoyad, ' (', COALESCE(m.EhliyetNo, '-'), ')')
                                         FROM Kiralamalar k
                                         INNER JOIN Musteriler m ON m.MusteriId = k.MusteriId
                                         WHERE k.AracId = a.AracId AND k.AktifMi = 1
                                         ORDER BY k.KiralamaId DESC
                                         LIMIT 1) AS AktifMusteri
                                 FROM Araclar a
                                 ORDER BY a.AracId;";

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
                if (!musaitMi)
                    arac.KirayaVer(okuyucu.IsDBNull(6) ? "Bilinmeyen müşteri" : okuyucu.GetString(6));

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

            // Kiradaki araç silinemez.
            const string sql = "DELETE FROM Araclar WHERE Plaka = @plaka AND MusaitMi = 1;";
            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@plaka", plaka.Trim().ToUpperInvariant());

            try
            {
                return komut.ExecuteNonQuery() == 1;
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                // Araca ait geçmiş kiralama kaydı var (foreign key).
                return false;
            }
        }
    }
}
