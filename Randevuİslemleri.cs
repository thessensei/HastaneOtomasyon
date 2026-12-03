using System;
using System.Windows.Forms;

namespace HastaneOtomasyon
{
    public partial class Randevuİslemleri : Form
    {
        public Randevuİslemleri()
        {
            InitializeComponent();
            this.Load += Randevuİslemleri_Load;
        }

        private void Randevuİslemleri_Load(object sender, EventArgs e)
        {
            // Hastalık türlerini combobox'a yalnızca ilk açılışta doldur.
            if (comboBox1.Items.Count == 0)
            {
                comboBox1.Items.AddRange(new string[]
                {
                    "Kardiyoloji", "Dahiliye", "Ortopedi", "Nöroloji",
                    "Çocuk Sağlığı", "Genel Cerrahi", "Göz Hastalıkları", "Diş"
                });
            }

            // Veritabanındaki mevcut kayıtları listeleyerek aç (kalıcılık).
            ListeyiYenile();
        }

        /// <summary>Veritabanındaki tüm randevuları listView'e yansıtır.</summary>
        private void ListeyiYenile()
        {
            listView1.Items.Clear();
            var randevular = AnaForm.hastane.TumRandevulariGetir();
            foreach (var r in randevular)
            {
                var satir = new ListViewItem(new string[]
                {
                    r.Isim,
                    r.Soyisim,
                    r.Hastalık,
                    r.TelNo.ToString(),
                    r.TcNo.ToString()
                });
                // Arama/güncelleme/silme işlemlerinde güvenilir anahtar olarak TC'yi sakla.
                satir.Tag = r.TcNo;
                listView1.Items.Add(satir);
            }
            this.Text = $"Randevu İşlemleri — {randevular.Count} kayıt";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!VeriKontrolEt())
                return;

            long tcno = long.Parse(textBox4.Text.Trim());

            // Aynı TC ile birden fazla randevu olmasın (veritabanında UNIQUE kısıtı da var).
            if (AnaForm.hastane.RandevuAra(tcno) != null)
            {
                MessageBox.Show("Bu TC kimlik numarası ile zaten bir randevu oluşturulmuştur.");
                return;
            }

            try
            {
                var randevu = new Randevu(
                    textBox1.Text.Trim(),
                    textBox2.Text.Trim(),
                    comboBox1.Text,
                    tcno,
                    long.Parse(textBox5.Text.Trim())
                );

                if (AnaForm.hastane.RandevuEkle(randevu))
                {
                    MessageBox.Show("Randevu oluşturulmuştur.");
                    ListeyiYenile();
                    AlanlariTemizle();
                }
                else
                {
                    MessageBox.Show("Randevu eklenirken bir hata oluştu.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kaydı seçiniz.");
                return;
            }

            long tcno = (long)listView1.SelectedItems[0].Tag;
            var randevu = AnaForm.hastane.RandevuAra(tcno);
            if (randevu == null)
            {
                MessageBox.Show("Kayıt bulunamadı.");
                return;
            }

            var sonuc = MessageBox.Show(
                $"{randevu.Isim} {randevu.Soyisim} ({tcno}) randevusu silinsin mi?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                if (AnaForm.hastane.RandevuSil(tcno))
                {
                    MessageBox.Show("Randevu başarıyla silindi.");
                    ListeyiYenile();
                }
                else
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu.");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz kaydı seçiniz.");
                return;
            }

            if (!VeriKontrolEt())
                return;

            long eskiTcNo = (long)listView1.SelectedItems[0].Tag;

            try
            {
                var yeni = new Randevu(
                    textBox1.Text.Trim(),
                    textBox2.Text.Trim(),
                    comboBox1.Text,
                    long.Parse(textBox4.Text.Trim()),
                    long.Parse(textBox5.Text.Trim())
                );

                if (AnaForm.hastane.RandevuGuncelle(yeni, eskiTcNo))
                {
                    MessageBox.Show("Randevu başarıyla güncellendi.");
                    ListeyiYenile();
                }
                else
                {
                    MessageBox.Show("Güncelleme sırasında hata oluştu.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Randevuİslemleri_FormClosed(object sender, FormClosedEventArgs e)
        {
            var anaForm = new AnaForm();
            anaForm.Show();
            this.Hide();
        }

        public bool VeriKontrolEt()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Lütfen isminizi giriniz.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Lütfen soy isminizi giriniz.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Lütfen hastalık türü seçiniz.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text) ||
                textBox4.Text.Trim().Length != 11 ||
                !long.TryParse(textBox4.Text.Trim(), out _))
            {
                MessageBox.Show("TC kimlik numarası 11 haneli rakamlardan oluşmalıdır.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text) ||
                (textBox5.Text.Trim().Length != 10 && textBox5.Text.Trim().Length != 11) ||
                !long.TryParse(textBox5.Text.Trim(), out _))
            {
                MessageBox.Show("Telefon numarası 10 veya 11 haneli olmalıdır.");
                return false;
            }
            return true;
        }

        private void AlanlariTemizle()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            textBox4.Clear();
            textBox5.Clear();
        }
    }
}
