using System.Text;
using MySqlConnector;
using System;
using System.Collections.Generic;

namespace AracKiralama.DAL
{
    public class KiralamaRepository
    {
        public List<string> Listele()
        {
            var kiralamalar = new List<string>();

            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            string sorgu = "SELECT AracId, MusteriId, BaslangicTarihi, BitisTarihi, ToplamUcret FROM Kiralamalar";
            using var komut = new MySqlCommand(sorgu, baglanti);
            using var okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                string satir = $"Araç #{okuyucu["AracId"]} | Müşteri #{okuyucu["MusteriId"]} | {Convert.ToDateTime(okuyucu["BaslangicTarihi"]):dd.MM.yyyy} - {Convert.ToDateTime(okuyucu["BitisTarihi"]):dd.MM.yyyy} ({okuyucu["ToplamUcret"]} TL)";
                kiralamalar.Add(satir);
            }

            return kiralamalar;
        }

        public void Ekle(int aracId, int musteriId, DateTime baslangicTarihi, DateTime bitisTarihi, decimal toplamUcret)
        {
            using var baglanti = VeritabaniBaglantisi.BaglantiAl();
            baglanti.Open();

            string sorgu = @"INSERT INTO Kiralamalar (AracId, MusteriId, BaslangicTarihi, BitisTarihi, ToplamUcret) 
                             VALUES (@aracId, @musteriId, @baslangicTarihi, @bitisTarihi, @toplamUcret);";

            using var komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@aracId", aracId);
            komut.Parameters.AddWithValue("@musteriId", musteriId);
            komut.Parameters.AddWithValue("@baslangicTarihi", baslangicTarihi);
            komut.Parameters.AddWithValue("@bitisTarihi", bitisTarihi);
            komut.Parameters.AddWithValue("@toplamUcret", toplamUcret);

            komut.ExecuteNonQuery();
        }
    }
}

