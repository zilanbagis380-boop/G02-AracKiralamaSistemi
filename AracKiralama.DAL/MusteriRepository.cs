using System;
using System.Collections.Generic;
using AracKiralama.Entities;
using MySqlConnector;

namespace AracKiralama.DAL
{
    public class MusteriRepository
    {
        public List<Musteri> Listele()
        {
            var musteriler = new List<Musteri>();
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = @"SELECT MusteriId, AdSoyad, Telefon, EhliyetYili, EhliyetNo, EhliyetSonTarihi, ToplamHasarBorcu
                                 FROM Musteriler
                                 ORDER BY MusteriId;";

            using var komut = new MySqlCommand(sql, baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                int id = okuyucu.GetInt32(0);
                string adSoyad = okuyucu.GetString(1);
                string telefon = okuyucu.IsDBNull(2) ? "-" : okuyucu.GetString(2);
                int ehliyetYili = okuyucu.GetInt32(3);
                string ehliyetNo = okuyucu.IsDBNull(4) ? "-" : okuyucu.GetString(4);
                DateTime ehliyetSon = okuyucu.IsDBNull(5)
                    ? DateTime.Today.AddYears(1)
                    : okuyucu.GetDateTime(5);
                decimal borc = okuyucu.GetDecimal(6);

                var musteri = new Musteri(id, adSoyad, telefon, ehliyetNo, ehliyetSon)
                {
                    EhliyetVerilisTarihi = new DateTime(ehliyetYili, 1, 1)
                };
                musteri.HasarBedeliEkle(borc);
                musteriler.Add(musteri);
            }

            return musteriler;
        }

        public bool Ekle(string adSoyad, string telefon, string ehliyetNo, DateTime ehliyetSonTarihi, int ehliyetYili)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = @"INSERT INTO Musteriler (AdSoyad, Telefon, EhliyetYili, EhliyetNo, EhliyetSonTarihi, ToplamHasarBorcu)
                                 VALUES (@adSoyad, @telefon, @ehliyetYili, @ehliyetNo, @ehliyetSonTarihi, 0);";

            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@adSoyad", adSoyad.Trim());
            komut.Parameters.AddWithValue("@telefon", telefon.Trim());
            komut.Parameters.AddWithValue("@ehliyetYili", ehliyetYili);
            komut.Parameters.AddWithValue("@ehliyetNo", ehliyetNo.Trim().ToUpperInvariant());
            komut.Parameters.AddWithValue("@ehliyetSonTarihi", ehliyetSonTarihi.Date);

            try
            {
                return komut.ExecuteNonQuery() == 1;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return false;
            }
        }

        public bool HasarBorcuGuncelle(int musteriId, decimal toplamBorc)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = "UPDATE Musteriler SET ToplamHasarBorcu = @borc WHERE MusteriId = @musteriId;";
            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@borc", toplamBorc);
            komut.Parameters.AddWithValue("@musteriId", musteriId);

            return komut.ExecuteNonQuery() == 1;
        }

        public bool Sil(string ehliyetNo)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = "DELETE FROM Musteriler WHERE EhliyetNo = @ehliyetNo;";
            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@ehliyetNo", ehliyetNo.Trim().ToUpperInvariant());

            return komut.ExecuteNonQuery() == 1;
        }
    }
}
