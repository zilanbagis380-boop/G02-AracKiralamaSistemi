using System;
using System.Collections.Generic;
using System.Text;


namespace AracKiralama.Entities
{
    public sealed class KiralamaSonucu
    {
        public bool Basarili { get; }
        public string Mesaj { get; }
        public Kiralama? Kayit { get; }

        public KiralamaSonucu(bool basarili, string mesaj, Kiralama? kayit = null)
        {
            Basarili = basarili;
            Mesaj = mesaj;
            Kayit = kayit;
        }
    }
}
