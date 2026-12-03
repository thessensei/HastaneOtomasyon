using System;

namespace HastaneOtomasyon
{
    internal class Randevu
    {
        public long Id { get; set; }

        string isim, soyisim, hastalık;
        long tcno, telno;

        public Randevu(string isim, string soyisim, string hastalık, long tcno, long telno)
        {
            Isim = isim;
            Soyisim = soyisim;
            Hastalık = hastalık;
            TcNo = tcno;
            TelNo = telno;
        }

        public Randevu() { }

        public string Isim { get => isim; set => isim = value; }
        public string Soyisim { get => soyisim; set => soyisim = value; }
        public string Hastalık { get => hastalık; set => hastalık = value; }

        public long TcNo
        {
            get => tcno;
            set
            {
                // TC Kimlik Numarası 11 hanedir ve tamamen rakamlardan oluşur.
                if (value.ToString().Length == 11)
                    tcno = value;
                else
                    throw new Exception("TC Kimlik Numarası 11 haneli ve sadece rakamlardan oluşmalıdır!");
            }
        }

        public long TelNo
        {
            get => telno;
            set
            {
                // Telefon numarası 10 (05XX...) veya 11 (0 ile başlayan) haneli olabilir.
                int uzunluk = value.ToString().Length;
                if (uzunluk == 10 || uzunluk == 11)
                    telno = value;
                else
                    throw new Exception("Telefon Numarası 10 veya 11 haneli olmalıdır!");
            }
        }

        public string KayitTarihi { get; set; }
    }
}
