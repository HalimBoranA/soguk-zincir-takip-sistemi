using System.Data;
using MySql.Data.MySqlClient;

namespace SogukZincirUygulama
{
    public static class Veri
    {
        private static string baglantiCumlesi;

        public static void BaglantiAyarla(string sunucu, uint port, string kullanici, string sifre)
        {
            MySqlConnectionStringBuilder ayar = new MySqlConnectionStringBuilder();
            ayar.Server = sunucu;
            ayar.Port = port;
            ayar.UserID = kullanici;
            ayar.Password = sifre;
            ayar.Database = "soguk_zincir";
            ayar.CharacterSet = "utf8mb4";
            ayar.AllowPublicKeyRetrieval = true;
            baglantiCumlesi = ayar.ConnectionString;
        }

        private static MySqlCommand Komut(MySqlConnection baglanti, string sorgu, MySqlParameter[] degerler)
        {
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddRange(degerler);
            return komut;
        }

        public static DataTable Tablo(string sorgu, params MySqlParameter[] degerler)
        {
            using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
            {
                MySqlDataAdapter adaptor = new MySqlDataAdapter(Komut(baglanti, sorgu, degerler));
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        public static object Deger(string sorgu, params MySqlParameter[] degerler)
        {
            using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                return Komut(baglanti, sorgu, degerler).ExecuteScalar();
            }
        }

        public static void Calistir(string sorgu, params MySqlParameter[] degerler)
        {
            using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                Komut(baglanti, sorgu, degerler).ExecuteNonQuery();
            }
        }

        public static long Ekle(string sorgu, params MySqlParameter[] degerler)
        {
            using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                MySqlCommand komut = Komut(baglanti, sorgu, degerler);
                komut.ExecuteNonQuery();
                return komut.LastInsertedId;
            }
        }
    }
}
