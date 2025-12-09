using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BasitCeviriUygulamasi
{
    public partial class Form1 : Form
    {
        // 1. Tercuman sınıfından bir nesne tanımlıyoruz.
        Tercuman benimTercumanim;
        public Form1()
        {
            InitializeComponent();
            InitializeComponent();
            // 2. Form açılırken tercümanı "new" diyerek yaratıyoruz.
            benimTercumanim = new Tercuman();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCevir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kelime: -" + txtKelime.Text + "-  Dil: -" + cmbDiller.Text + "-");
            // Kullanıcının girdiği verileri alalım
            string girilenKelime = txtKelime.Text;
            string secilenDil = cmbDiller.Text;

            // Basit bir hata kontrolü: Boş mu?
            if (string.IsNullOrEmpty(girilenKelime) || string.IsNullOrEmpty(secilenDil))
            {
                MessageBox.Show("Lütfen bir kelime yazın ve dil seçin.");
                return;
            }

            // 3. Tercuman nesnemize işi yaptırıyoruz (Metodu çağırıyoruz)
            string cevirisi = benimTercumanim.Cevir(girilenKelime, secilenDil);

            // 4. Sonucu ekrana yazdırıyoruz
            lblSonuc.Text = "Sonuç: " + cevirisi;
        }
    }
}
