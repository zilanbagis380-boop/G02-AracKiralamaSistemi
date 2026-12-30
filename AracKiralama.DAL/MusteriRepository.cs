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
                SELECT MusteriId, AdSoyad, Telefon, EhliyetNo, EhliyetYili, EhliyetSonTarihi, ToplamHasarBorcu
                FROM Musteriler
                ORDER BY AdSoyad;";

            using var conn = VeritabaniBaglantisi.BaglantiAl();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                // Yıl boş veya hatalıysa içinde bulunulan yıl alınır; böylece 2 yıl kuralı yanlışlıkla geçilmez.
                int ehliyetYili = reader.IsDBNull(reader.GetOrdinal("EhliyetYili"))
                    ? DateTime.Today.Year
                    : Math.Clamp(reader.GetInt32("EhliyetYili"), 1970, DateTime.Today.Year);

                var musteri = new Musteri(
                    reader.GetInt32("MusteriId"),
                    reader.GetString("AdSoyad"),
                    reader.IsDBNull(reader.GetOrdinal("Telefon")) ? "-" : reader.GetString("Telefon"),
                    reader.IsDBNull(reader.GetOrdinal("EhliyetNo")) ? "-" : reader.GetString("EhliyetNo"),
                    reader.IsDBNull(reader.GetOrdinal("EhliyetSonTarihi")) ? new DateTime(1900, 1, 1) : reader.GetDateTime("EhliyetSonTarihi"))
                {
                    EhliyetVerilisTarihi = new DateTime(ehliyetYili, 1, 1)
                };

                if (!reader.IsDBNull(reader.GetOrdinal("ToplamHasarBorcu")))
                    musteri.HasarBedeliEkle(reader.GetDecimal("ToplamHasarBorcu"));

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
                    (AdSoyad, Telefon, EhliyetNo, EhliyetYili, EhliyetSonTarihi, ToplamHasarBorcu)
                VALUES
                    (@AdSoyad, @Telefon, @EhliyetNo, @EhliyetYili, @EhliyetSonTarihi, @ToplamHasarBorcu);";

            try
            {
                using var conn = VeritabaniBaglantisi.BaglantiAl();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@AdSoyad", musteri.AdSoyad);
                cmd.Parameters.AddWithValue("@Telefon", musteri.Telefon);
                cmd.Parameters.AddWithValue("@EhliyetNo", musteri.EhliyetNo);
                cmd.Parameters.AddWithValue("@EhliyetYili", musteri.EhliyetVerilisTarihi.Year);
                cmd.Parameters.AddWithValue("@EhliyetSonTarihi", musteri.EhliyetSonTarihi.Date);
                cmd.Parameters.AddWithValue("@ToplamHasarBorcu", musteri.ToplamHasarBorcu);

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
                SET AdSoyad = @AdSoyad,
                    Telefon = @Telefon,
                    EhliyetNo = @EhliyetNo,
                    EhliyetYili = @EhliyetYili,
                    EhliyetSonTarihi = @EhliyetSonTarihi
                WHERE MusteriId = @Id;";

            try
            {
                using var conn = VeritabaniBaglantisi.BaglantiAl();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", musteri.Id);
                cmd.Parameters.AddWithValue("@AdSoyad", musteri.AdSoyad);
                cmd.Parameters.AddWithValue("@Telefon", musteri.Telefon);
                cmd.Parameters.AddWithValue("@EhliyetNo", musteri.EhliyetNo);
                cmd.Parameters.AddWithValue("@EhliyetYili", musteri.EhliyetVerilisTarihi.Year);
                cmd.Parameters.AddWithValue("@EhliyetSonTarihi", musteri.EhliyetSonTarihi.Date);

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
            const string sql = "DELETE FROM Musteriler WHERE MusteriId = @Id;";

            try
            {
                using var conn = VeritabaniBaglantisi.BaglantiAl();
                conn.Open();

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);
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
                SET ToplamHasarBorcu = @Borc
                WHERE MusteriId = @Id;";

            using var conn = VeritabaniBaglantisi.BaglantiAl();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", musteriId);
            cmd.Parameters.AddWithValue("@Borc", yeniToplamBorc);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
