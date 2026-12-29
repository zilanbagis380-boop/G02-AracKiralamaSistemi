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
            return MusterileriListele();
        }

        public List<Musteri> MusterileriListele()
        {
            var liste = new List<Musteri>();
            const string sql = @"
                SELECT id, ad_soyad, telefon, ehliyet_no, ehliyet_son_tarihi, ehliyet_verilis_tarihi, toplam_hasar_borcu
                FROM Musteriler
                ORDER BY ad_soyad;";

            using var conn = VeritabaniBaglantisi.BaglantiAl();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var musteri = new Musteri(
                    reader.GetInt32("id"),
                    reader.GetString("ad_soyad"),
                    reader.IsDBNull(reader.GetOrdinal("telefon")) ? "-" : reader.GetString("telefon"),
                    reader.IsDBNull(reader.GetOrdinal("ehliyet_no")) ? "-" : reader.GetString("ehliyet_no"),
                    reader.IsDBNull(reader.GetOrdinal("ehliyet_son_tarihi")) ? DateTime.Today.AddYears(1) : reader.GetDateTime("ehliyet_son_tarihi"));

                if (!reader.IsDBNull(reader.GetOrdinal("ehliyet_verilis_tarihi")))
                    musteri.EhliyetVerilisTarihi = reader.GetDateTime("ehliyet_verilis_tarihi");

                if (!reader.IsDBNull(reader.GetOrdinal("toplam_hasar_borcu")))
                    musteri.HasarBedeliEkle(reader.GetDecimal("toplam_hasar_borcu"));

                liste.Add(musteri);
            }

            return liste;
        }

        public bool Ekle(Musteri musteri)
        {
            return MusteriEkle(musteri, out _);
        }

        public bool MusteriEkle(Musteri musteri, out string hata)
        {
            hata = string.Empty;
            const string sql = @"
                INSERT INTO Musteriler
                    (ad_soyad, telefon, ehliyet_no, ehliyet_son_tarihi, ehliyet_verilis_tarihi, toplam_hasar_borcu)
                VALUES
                    (@adSoyad, @telefon, @ehliyetNo, @ehliyetSonTarihi, @ehliyetVerilisTarihi, @hasarBorcu);";

            try
            {
                using var conn = VeritabaniBaglantisi.BaglantiAl();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
                cmd.Parameters.AddWithValue("@telefon", musteri.Telefon);
                cmd.Parameters.AddWithValue("@ehliyetNo", musteri.EhliyetNo);
                cmd.Parameters.AddWithValue("@ehliyetSonTarihi", musteri.EhliyetSonTarihi.Date);
                cmd.Parameters.AddWithValue("@ehliyetVerilisTarihi", musteri.EhliyetVerilisTarihi.Date);
                cmd.Parameters.AddWithValue("@hasarBorcu", musteri.ToplamHasarBorcu);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                hata = "Bu ehliyet numarası zaten kayıtlı.";
                return false;
            }
        }

        public bool Guncelle(Musteri musteri)
        {
            return MusteriGuncelle(musteri, out _);
        }

        public bool MusteriGuncelle(Musteri musteri, out string hata)
        {
            hata = string.Empty;
            const string sql = @"
                UPDATE Musteriler
                SET ad_soyad = @adSoyad,
                    telefon = @telefon,
                    ehliyet_no = @ehliyetNo,
                    ehliyet_son_tarihi = @ehliyetSonTarihi,
                    ehliyet_verilis_tarihi = @ehliyetVerilisTarihi
                WHERE id = @id;";

            try
            {
                using var conn = VeritabaniBaglantisi.BaglantiAl();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", musteri.Id);
                cmd.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
                cmd.Parameters.AddWithValue("@telefon", musteri.Telefon);
                cmd.Parameters.AddWithValue("@ehliyetNo", musteri.EhliyetNo);
                cmd.Parameters.AddWithValue("@ehliyetSonTarihi", musteri.EhliyetSonTarihi.Date);
                cmd.Parameters.AddWithValue("@ehliyetVerilisTarihi", musteri.EhliyetVerilisTarihi.Date);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                hata = "Bu ehliyet numarası başka bir müşteride kayıtlı.";
                return false;
            }
        }

        public bool Sil(int id)
        {
            return MusteriSil(id, out _);
        }

        public bool MusteriSil(int id, out string hata)
        {
            hata = string.Empty;
            const string sql = "DELETE FROM Musteriler WHERE id = @id;";

            try
            {
                using var conn = VeritabaniBaglantisi.BaglantiAl();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                hata = "Bu müşteriye ait kiralama kaydı bulunduğu için silinemez.";
                return false;
            }
        }

        public bool HasarBorcuGuncelle(int musteriId, decimal yeniToplamBorc)
        {
            const string sql = @"
                UPDATE Musteriler
                SET toplam_hasar_borcu = @borc
                WHERE id = @id;";

            using var conn = VeritabaniBaglantisi.BaglantiAl();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", musteriId);
            cmd.Parameters.AddWithValue("@borc", yeniToplamBorc);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
