using System.Data.SQLite;

namespace Matematik_koşusu_oyunu
{
    static class Veritabani
    {
        private static string _baglanti = "Data Source=" + Path.Combine(Application.StartupPath, "matematik.db");

        private static SQLiteConnection Ac()
        {
            SQLiteConnection baglanti = new SQLiteConnection(_baglanti);
            baglanti.Open();
            return baglanti;
        }

        // Tablolar yoksa oluşturur
        public static void TablolariOlustur()
        {
            using SQLiteConnection baglanti = Ac();
            string sql = "CREATE TABLE IF NOT EXISTS kullanicilar (ad TEXT PRIMARY KEY, sifre TEXT);" +
                         "CREATE TABLE IF NOT EXISTS skorlar (ad TEXT, puan INTEGER, sonuc TEXT, tarih TEXT);";
            using SQLiteCommand komut = new SQLiteCommand(sql, baglanti);
            komut.ExecuteNonQuery();
        }

        // ---------- Kullanıcılar ----------
        public static bool KullaniciVar(string ad)
        {
            using SQLiteConnection baglanti = Ac();
            using SQLiteCommand komut = new SQLiteCommand("SELECT COUNT(*) FROM kullanicilar WHERE ad = @ad", baglanti);
            komut.Parameters.AddWithValue("@ad", ad);
            return Convert.ToInt32(komut.ExecuteScalar()) > 0;
        }

        public static void KullaniciEkle(string ad, string sifre)
        {
            using SQLiteConnection baglanti = Ac();
            using SQLiteCommand komut = new SQLiteCommand("INSERT INTO kullanicilar (ad, sifre) VALUES (@ad, @sifre)", baglanti);
            komut.Parameters.AddWithValue("@ad", ad);
            komut.Parameters.AddWithValue("@sifre", sifre);
            komut.ExecuteNonQuery();
        }

        public static bool GirisDogru(string ad, string sifre)
        {
            using SQLiteConnection baglanti = Ac();
            using SQLiteCommand komut = new SQLiteCommand("SELECT COUNT(*) FROM kullanicilar WHERE ad = @ad AND sifre = @sifre", baglanti);
            komut.Parameters.AddWithValue("@ad", ad);
            komut.Parameters.AddWithValue("@sifre", sifre);
            return Convert.ToInt32(komut.ExecuteScalar()) > 0;
        }

        // ---------- Skorlar ----------
        public static void SkorKaydet(string ad, int puan, string sonuc)
        {
            using SQLiteConnection baglanti = Ac();
            using SQLiteCommand komut = new SQLiteCommand("INSERT INTO skorlar (ad, puan, sonuc, tarih) VALUES (@ad, @puan, @sonuc, @tarih)", baglanti);
            komut.Parameters.AddWithValue("@ad", ad);
            komut.Parameters.AddWithValue("@puan", puan);
            komut.Parameters.AddWithValue("@sonuc", sonuc);
            komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd.MM HH:mm"));
            komut.ExecuteNonQuery();
        }

        public static int EnIyiSkor(string ad)
        {
            using SQLiteConnection baglanti = Ac();
            using SQLiteCommand komut = new SQLiteCommand("SELECT COALESCE(MAX(puan), 0) FROM skorlar WHERE ad = @ad", baglanti);
            komut.Parameters.AddWithValue("@ad", ad);
            return Convert.ToInt32(komut.ExecuteScalar());
        }

        // Her satır: tarih, puan, sonuç. En yeni oyun en üstte.
        public static List<string[]> Skorlar(string ad)
        {
            List<string[]> liste = new List<string[]>();
            using SQLiteConnection baglanti = Ac();
            using SQLiteCommand komut = new SQLiteCommand("SELECT tarih, puan, sonuc FROM skorlar WHERE ad = @ad ORDER BY rowid DESC", baglanti);
            komut.Parameters.AddWithValue("@ad", ad);
            using SQLiteDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                string tarih = okuyucu["tarih"].ToString() ?? "";
                string puan = okuyucu["puan"].ToString() ?? "";
                string sonuc = okuyucu["sonuc"].ToString() ?? "";
                liste.Add(new string[] { tarih, puan, sonuc });
            }
            return liste;
        }
    }
}
