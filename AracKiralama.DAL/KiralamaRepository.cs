using System;
using System.Collections.Generic;
using AracKiralama.Entities;
using MySqlConnector;

namespace AracKiralama.DAL
{
    public class KiralamaRepository
    {
        public List<Kiralama> Listele()
        {
            var kiralamalar = new List<Kiralama>();
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = @"SELECT KiralamaId, AracId, MusteriId, BaslangicTarihi, BitisTarihi,
                                        GunlukUcret, ToplamUcret, HasarSeviyesi, HasarBedeli, AktifMi
                                 FROM Kiralamalar
                                 ORDER BY KiralamaId;";

            using var komut = new MySqlCommand(sql, baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                var kiralama = Kiralama.VeritabanindanOlustur(
                    okuyucu.GetInt32(0),
                    okuyucu.GetInt32(1),
                    okuyucu.GetInt32(2),
                    okuyucu.GetDateTime(3),
                    okuyucu.IsDBNull(4) ? null : okuyucu.GetDateTime(4),
                    okuyucu.GetDecimal(5),
                    okuyucu.IsDBNull(6) ? 0m : okuyucu.GetDecimal(6),
                    (HasarSeviyesi)okuyucu.GetInt32(7),
                    okuyucu.GetDecimal(8),
                    okuyucu.GetBoolean(9));

                kiralamalar.Add(kiralama);
            }

            return kiralamalar;
        }

        /// <summary>
        /// Aracı kirada yapar ve kiralama kaydını ekler (tek transaction).
        /// Araç artık müsait değilse 0 döner.
        /// </summary>
        public int Ekle(int aracId, int musteriId, DateTime baslangicTarihi, DateTime bitisTarihi, decimal gunlukUcret, decimal tahminiToplam)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();
            using var islem = baglanti.BeginTransaction();

            const string aracSql = "UPDATE Araclar SET MusaitMi = 0 WHERE AracId = @aracId AND MusaitMi = 1;";
            using var aracKomut = new MySqlCommand(aracSql, baglanti, islem);
            aracKomut.Parameters.AddWithValue("@aracId", aracId);

            if (aracKomut.ExecuteNonQuery() != 1)
            {
                islem.Rollback();
                return 0;
            }

            const string sql = @"INSERT INTO Kiralamalar
                                 (AracId, MusteriId, BaslangicTarihi, BitisTarihi, GunlukUcret, ToplamUcret, HasarSeviyesi, HasarBedeli, AktifMi)
                                 VALUES (@aracId, @musteriId, @baslangicTarihi, @bitisTarihi, @gunlukUcret, @toplamUcret, 0, 0, 1);";

            using var komut = new MySqlCommand(sql, baglanti, islem);
            komut.Parameters.AddWithValue("@aracId", aracId);
            komut.Parameters.AddWithValue("@musteriId", musteriId);
            komut.Parameters.AddWithValue("@baslangicTarihi", baslangicTarihi);
            komut.Parameters.AddWithValue("@bitisTarihi", bitisTarihi);
            komut.Parameters.AddWithValue("@gunlukUcret", gunlukUcret);
            komut.Parameters.AddWithValue("@toplamUcret", tahminiToplam);

            komut.ExecuteNonQuery();
            int yeniId = (int)komut.LastInsertedId;

            islem.Commit();
            return yeniId;
        }

        /// <summary>
        /// Kiralamayı kapatır, aracı müsait yapar ve hasar borcunu müşteriye ekler (tek transaction).
        /// Kiralama zaten kapatılmışsa false döner.
        /// </summary>
        public bool TeslimAlGuncelle(int kiralamaId, int aracId, int musteriId, DateTime bitisTarihi, decimal toplamUcret, HasarSeviyesi hasarSeviyesi, decimal hasarBedeli)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();
            using var islem = baglanti.BeginTransaction();

            const string sql = @"UPDATE Kiralamalar
                                 SET BitisTarihi = @bitisTarihi,
                                     ToplamUcret = @toplamUcret,
                                     HasarSeviyesi = @hasarSeviyesi,
                                     HasarBedeli = @hasarBedeli,
                                     AktifMi = 0
                                 WHERE KiralamaId = @kiralamaId AND AktifMi = 1;";

            using var komut = new MySqlCommand(sql, baglanti, islem);
            komut.Parameters.AddWithValue("@bitisTarihi", bitisTarihi);
            komut.Parameters.AddWithValue("@toplamUcret", toplamUcret);
            komut.Parameters.AddWithValue("@hasarSeviyesi", (int)hasarSeviyesi);
            komut.Parameters.AddWithValue("@hasarBedeli", hasarBedeli);
            komut.Parameters.AddWithValue("@kiralamaId", kiralamaId);

            if (komut.ExecuteNonQuery() != 1)
            {
                islem.Rollback();
                return false;
            }

            const string aracSql = "UPDATE Araclar SET MusaitMi = 1 WHERE AracId = @aracId;";
            using var aracKomut = new MySqlCommand(aracSql, baglanti, islem);
            aracKomut.Parameters.AddWithValue("@aracId", aracId);
            aracKomut.ExecuteNonQuery();

            if (hasarBedeli > 0)
            {
                const string borcSql = @"UPDATE Musteriler
                                         SET ToplamHasarBorcu = COALESCE(ToplamHasarBorcu, 0) + @hasarBedeli
                                         WHERE MusteriId = @musteriId;";
                using var borcKomut = new MySqlCommand(borcSql, baglanti, islem);
                borcKomut.Parameters.AddWithValue("@hasarBedeli", hasarBedeli);
                borcKomut.Parameters.AddWithValue("@musteriId", musteriId);
                borcKomut.ExecuteNonQuery();
            }

            islem.Commit();
            return true;
        }
    }
}
