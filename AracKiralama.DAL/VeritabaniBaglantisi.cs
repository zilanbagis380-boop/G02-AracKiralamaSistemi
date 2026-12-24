using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace AracKiralama.DAL
{
    
       
    
        public static class VeritabaniBaglantisi
        {
            private static readonly string ConnectionString =
                "Server=172.21.54.250;Port=30306;Database=db_132530039;Uid=132530039;Pwd=Deneme123!;Default Command Timeout=30;";

            public static MySqlConnection BaglantiAl()
            {
                return new MySqlConnection(ConnectionString);
            }

            public static bool BaglantiyiSina()
            {
                using var baglanti = BaglantiAl();
                baglanti.Open();
                return true;
            }
        }
    }



