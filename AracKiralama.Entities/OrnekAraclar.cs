using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralama.Entities
{
 
     
public static class OrnekAraclar
    {
        public static List<Arac> ListeyiGetir()
        {
            return new List<Arac>
        {
            new Arac(1,  "16 ABC 101", "Toyota",     "Corolla",  1350m),
            new Arac(2,  "16 ABC 102", "Renault",    "Megane",   1100m),
            new Arac(3,  "16 ABC 103", "BMW",        "Active Tourer",  1150m),
            new Arac(4,  "16 ABC 104", "Hyundai",    "i20",      1200m),
            new Arac(5,  "16 ABC 105", "Volkswagen", "Golf",     1650m),
            new Arac(6,  "16 ABC 106", "Peugeot",    "308",      1550m),
            new Arac(7,  "16 ABC 107", "Opel",       "Corsa",    1250m),
            new Arac(8,  "16 ABC 108", "Ford",       "Focus",    1450m),
            new Arac(9,  "16 ABC 109", "Dacia",      "Duster",   1600m),
            new Arac(10, "16 ABC 110", "Nissan",     "Qashqai",  1950m),
            new Arac(11, "16 ABC 111", "Kia",        "Stonic",   1400m),
            new Arac(12, "16 ABC 112", "Honda",      "Civic",    1750m)
        };
        }
    }

}

