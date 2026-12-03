using System;
using System.Windows.Forms;

namespace HastaneOtomasyon
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
            // Uygulama ilk açıldığında veritabanını (Hastane.db) hazırla.
            VeritabaniYoneticisi.Hazirla();
        }

        internal static Hastane hastane = new Hastane();

        private void button1_Click(object sender, EventArgs e)
        {
            var randevuİslemleri = new Randevuİslemleri();
            randevuİslemleri.Show();
            this.Hide();
        }
    }
}
