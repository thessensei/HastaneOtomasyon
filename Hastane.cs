using System.Collections.Generic;

namespace HastaneOtomasyon
{
    /// <summary>
    /// İş mantığı (business) katmanı.
    /// Veri artık bellek içi listede TUTULMAZ; doğrudan SQLite veritabanı
    /// yönetim katmanına (VeritabaniYoneticisi) yönlendirilir. Böylece tüm
    /// randevular kalıcıdır ve uygulama yeniden açıldığında kaybolmaz.
    /// </summary>
    internal class Hastane
    {
        public bool RandevuEkle(Randevu randevu) => VeritabaniYoneticisi.RandevuEkle(randevu);

        public Randevu RandevuAra(long tcno) => VeritabaniYoneticisi.RandevuAra(tcno);

        public bool RandevuSil(long tcno) => VeritabaniYoneticisi.RandevuSil(tcno);

        public bool RandevuGuncelle(Randevu yeni, long eskiTcNo) =>
            VeritabaniYoneticisi.RandevuGuncelle(yeni, eskiTcNo);

        public List<Randevu> TumRandevulariGetir() => VeritabaniYoneticisi.TumRandevulariGetir();
    }
}
