using System.Text;
using AracKiralama.Entities;
using System;
using System.Collections.Generic;

namespace AracKiralama.DAL
{
    public class VeriDeposu
    {
        public List<Arac> Araclar { get; } = OrnekAraclar.ListeyiGetir();

        public List<Musteri> Musteriler { get; } = new List<Musteri>
        {
            new Musteri(1, "Ahmet Yılmaz", "0532 111 22 33", "B12345", DateTime.Today.AddYears(3)),
            new Musteri(2, "Ayşe Demir",   "0533 444 55 66", "B67890", DateTime.Today.AddDays(-10)), // Ehliyeti dolmuş (test için)
            new Musteri(3, "Mehmet Kaya",  "0535 777 88 99", "B54321", DateTime.Today.AddYears(1))
        };

        public List<Kiralama> Kiralamalar { get; } = new List<Kiralama>();
    }
}
