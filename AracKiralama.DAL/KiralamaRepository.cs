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

        public int Ekle(int aracId, int musteriId, DateTime baslangicTarihi, DateTime bitisTarihi, decimal gunlukUcret, decimal tahminiToplam)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = @"INSERT INTO Kiralamalar
                                 (AracId, MusteriId, BaslangicTarihi, BitisTarihi, GunlukUcret, ToplamUcret, HasarSeviyesi, HasarBedeli, AktifMi)
                                 VALUES (@aracId, @musteriId, @baslangicTarihi, @bitisTarihi, @gunlukUcret, @toplamUcret, 0, 0, 1);";

            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@aracId", aracId);
            komut.Parameters.AddWithValue("@musteriId", musteriId);
            komut.Parameters.AddWithValue("@baslangicTarihi", baslangicTarihi);
            komut.Parameters.AddWithValue("@bitisTarihi", bitisTarihi);
            komut.Parameters.AddWithValue("@gunlukUcret", gunlukUcret);
            komut.Parameters.AddWithValue("@toplamUcret", tahminiToplam);

            komut.ExecuteNonQuery();
            return (int)komut.LastInsertedId;
        }

        public bool TeslimAlGuncelle(int kiralamaId, DateTime bitisTarihi, decimal toplamUcret, HasarSeviyesi hasarSeviyesi, decimal hasarBedeli)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            const string sql = @"UPDATE Kiralamalar
                                 SET BitisTarihi = @bitisTarihi,
                                     ToplamUcret = @toplamUcret,
                                     HasarSeviyesi = @hasarSeviyesi,
                                     HasarBedeli = @hasarBedeli,
                                     AktifMi = 0
                                 WHERE KiralamaId = @kiralamaId;";

            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@bitisTarihi", bitisTarihi);
            komut.Parameters.AddWithValue("@toplamUcret", toplamUcret);
            komut.Parameters.AddWithValue("@hasarSeviyesi", (int)hasarSeviyesi);
            komut.Parameters.AddWithValue("@hasarBedeli", hasarBedeli);
            komut.Parameters.AddWithValue("@kiralamaId", kiralamaId);

            return komut.ExecuteNonQuery() == 1;
        }
    }
}
