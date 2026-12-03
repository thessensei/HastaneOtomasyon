using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace HastaneOtomasyon
{
    /// <summary>
    /// Taşınabilir SQLite veritabanı yönetim katmanı (veri erişim katmanı).
    ///
    /// Veritabanı dosyası (Hastane.db) uygulamanın yanında tek bir dosya olarak
    /// oluşturulur; böylece kurulum, yapılandırma veya veritabanı SUNUCUSU gerektirmez.
    /// Tüm randevu verileri bu dosyada kalıcı (persistent) olarak saklanır.
    /// </summary>
    internal static class VeritabaniYoneticisi
    {
        // Uygulamanın yanında tek dosyalık veritabanı -> tamamen taşınabilir (portable).
        private static readonly string VeritabaniDosyasi = "Hastane.db";
        private static readonly string BaglantiDizesi;

        static VeritabaniYoneticisi()
        {
            BaglantiDizesi = $"Data Source={VeritabaniDosyasi};Version=3;";
            Hazirla();
        }

        /// <summary>Veritabanı dosyasının tam yolunu döndürür (portability göstergesi).</summary>
        public static string VeritabaniYolu => Path.GetFullPath(VeritabaniDosyasi);

        /// <summary>Gerekli tabloyu yoksa oluşturur.</summary>
        public static void Hazirla()
        {
            using (var baglanti = new SQLiteConnection(BaglantiDizesi))
            {
                baglanti.Open();
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS Randevular (
                        Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                        Isim         TEXT    NOT NULL,
                        Soyisim      TEXT    NOT NULL,
                        Hastalik     TEXT    NOT NULL,
                        TcNo         INTEGER NOT NULL UNIQUE,
                        TelNo        INTEGER NOT NULL,
                        KayitTarihi  TEXT    NOT NULL
                    );";
                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }

        public static bool RandevuEkle(Randevu randevu)
        {
            try
            {
                using (var baglanti = new SQLiteConnection(BaglantiDizesi))
                {
                    baglanti.Open();
                    const string sql = @"
                        INSERT INTO Randevular (Isim, Soyisim, Hastalik, TcNo, TelNo, KayitTarihi)
                        VALUES (@Isim, @Soyisim, @Hastalik, @TcNo, @TelNo, @KayitTarihi);";
                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@Isim", randevu.Isim ?? string.Empty);
                        komut.Parameters.AddWithValue("@Soyisim", randevu.Soyisim ?? string.Empty);
                        komut.Parameters.AddWithValue("@Hastalik", randevu.Hastalık ?? string.Empty);
                        komut.Parameters.AddWithValue("@TcNo", randevu.TcNo);
                        komut.Parameters.AddWithValue("@TelNo", randevu.TelNo);
                        komut.Parameters.AddWithValue("@KayitTarihi", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        komut.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch
            {
                return false;
            }
        }

        public static Randevu RandevuAra(long tcNo)
        {
            try
            {
                using (var baglanti = new SQLiteConnection(BaglantiDizesi))
                {
                    baglanti.Open();
                    const string sql = "SELECT Id, Isim, Soyisim, Hastalik, TcNo, TelNo, KayitTarihi " +
                                       "FROM Randevular WHERE TcNo = @TcNo;";
                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@TcNo", tcNo);
                        using (var okuyucu = komut.ExecuteReader())
                        {
                            if (okuyucu.Read())
                                return SatirdanRandevu(okuyucu);
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        public static List<Randevu> TumRandevulariGetir()
        {
            var liste = new List<Randevu>();
            try
            {
                using (var baglanti = new SQLiteConnection(BaglantiDizesi))
                {
                    baglanti.Open();
                    const string sql = "SELECT Id, Isim, Soyisim, Hastalik, TcNo, TelNo, KayitTarihi " +
                                       "FROM Randevular ORDER BY KayitTarihi DESC;";
                    using (var komut = new SQLiteCommand(sql, baglanti))
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                            liste.Add(SatirdanRandevu(okuyucu));
                    }
                }
            }
            catch { }
            return liste;
        }

        public static bool RandevuSil(long tcNo)
        {
            try
            {
                using (var baglanti = new SQLiteConnection(BaglantiDizesi))
                {
                    baglanti.Open();
                    const string sql = "DELETE FROM Randevular WHERE TcNo = @TcNo;";
                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@TcNo", tcNo);
                        return komut.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        public static bool RandevuGuncelle(Randevu yeni, long eskiTcNo)
        {
            try
            {
                using (var baglanti = new SQLiteConnection(BaglantiDizesi))
                {
                    baglanti.Open();
                    const string sql = @"
                        UPDATE Randevular
                        SET Isim = @Isim, Soyisim = @Soyisim, Hastalik = @Hastalik,
                            TcNo = @TcNo, TelNo = @TelNo
                        WHERE TcNo = @EskiTcNo;";
                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@Isim", yeni.Isim ?? string.Empty);
                        komut.Parameters.AddWithValue("@Soyisim", yeni.Soyisim ?? string.Empty);
                        komut.Parameters.AddWithValue("@Hastalik", yeni.Hastalık ?? string.Empty);
                        komut.Parameters.AddWithValue("@TcNo", yeni.TcNo);
                        komut.Parameters.AddWithValue("@TelNo", yeni.TelNo);
                        komut.Parameters.AddWithValue("@EskiTcNo", eskiTcNo);
                        return komut.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch { return false; }
        }

        /// <summary>İsim, soyisim, hastalık veya TC üzerinden arama yapar.</summary>
        public static List<Randevu> Ara(string kelime)
        {
            if (string.IsNullOrWhiteSpace(kelime))
                return TumRandevulariGetir();

            var liste = new List<Randevu>();
            try
            {
                using (var baglanti = new SQLiteConnection(BaglantiDizesi))
                {
                    baglanti.Open();
                    const string sql = @"
                        SELECT Id, Isim, Soyisim, Hastalik, TcNo, TelNo, KayitTarihi
                        FROM Randevular
                        WHERE Isim LIKE @k OR Soyisim LIKE @k OR Hastalik LIKE @k OR TcNo LIKE @k
                        ORDER BY KayitTarihi DESC;";
                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@k", "%" + kelime + "%");
                        using (var okuyucu = komut.ExecuteReader())
                        {
                            while (okuyucu.Read())
                                liste.Add(SatirdanRandevu(okuyucu));
                        }
                    }
                }
            }
            catch { }
            return liste;
        }

        private static Randevu SatirdanRandevu(SQLiteDataReader okuyucu)
        {
            return new Randevu
            {
                Id = okuyucu.GetInt64(0),
                Isim = okuyucu.GetString(1),
                Soyisim = okuyucu.GetString(2),
                Hastalık = okuyucu.GetString(3),
                TcNo = okuyucu.GetInt64(4),
                TelNo = okuyucu.GetInt64(5),
                KayitTarihi = okuyucu.IsDBNull(6) ? string.Empty : okuyucu.GetString(6)
            };
        }
    }
}
