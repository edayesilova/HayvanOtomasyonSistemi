using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using HayvanOtomasyonSistemi;

namespace HayvanOtomasyonSistemi
{
    public partial class Form7 : Form
    {


        decimal? secilenTekTutar = null;
        decimal? secilenAylikTutar = null;



        public Form7()
        {
            InitializeComponent();
        }

        // ===== TUTAR BUTONLARI =====

        private void btn500_Click(object sender, EventArgs e)
        {
            secilenTekTutar = 500;
            txtDiger.Clear();
        }

        private void btn1000_Click(object sender, EventArgs e)
        {
            secilenTekTutar = 1000;
            txtDiger.Clear();
        }

        private void btn1500_Click(object sender, EventArgs e)
        {
            secilenTekTutar = 1500;
            txtDiger.Clear();
        }
        private void btn300_Click(object sender, EventArgs e)
        {
            secilenAylikTutar = 300;
            txtDigerr.Clear();
        }

        private void btn400_Click(object sender, EventArgs e)
        {
            secilenAylikTutar = 400;
            txtDigerr.Clear();
        }

        private void btnn500_Click(object sender, EventArgs e)
        {
            secilenAylikTutar = 500;
            txtDigerr.Clear();
        }


        // ===== DİĞER TEXTBOX (SADECE RAKAM) =====

        private void txtDiger_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void txtDigerr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }


        
        
           
           private void btnDevam_Click(object sender, EventArgs e)
        {
            // SADECE Tek Seferlik tab
            if (tabControl1.SelectedIndex != 0)
                return;

            // 1️⃣ Önce textbox kontrol (öncelik textbox)
            if (!string.IsNullOrWhiteSpace(txtDiger.Text))
            {
                if (!decimal.TryParse(txtDiger.Text, out decimal tutar) || tutar <= 0)
                {
                    MessageBox.Show("Lütfen geçerli bir bağış tutarı giriniz.");
                    return;
                }

                BagisContext.SecilenTutar = tutar;
                BagisContext.BagisTipi = "Tek Seferlik";

                Form8 frm = new Form8();
                frm.Show();
                this.Hide();
                return;
            }

            // 2️⃣ Sonra butonla seçilen tutar
            if (secilenTekTutar.HasValue)
            {
                BagisContext.SecilenTutar = secilenTekTutar.Value;
                BagisContext.BagisTipi = "Tek Seferlik";

                Form8 frm = new Form8();
                frm.Show();
                this.Hide();
                return;
            }

            // 3️⃣ Hiçbiri yoksa
            MessageBox.Show("Lütfen bir bağış miktarı seçiniz veya giriniz.");
        }

        

        

        

        
        
         
           
         
           private void btnDevamm_Click(object sender, EventArgs e)
        {
            // 1️⃣ TextBox (öncelik)
            if (!string.IsNullOrWhiteSpace(txtDigerr.Text))
            {
                if (!decimal.TryParse(txtDigerr.Text, out decimal tutar) || tutar <= 0)
                {
                    MessageBox.Show("Lütfen geçerli bir bağış tutarı giriniz.");
                    return;
                }

                BagisContext.SecilenTutar = tutar;
                BagisContext.BagisTipi = "Aylık";

                Form8 frm = new Form8();
                frm.Show();
                this.Hide();
                return;
            }

            // 2️⃣ Aylık buton seçimi
            if (secilenAylikTutar.HasValue)
            {
                BagisContext.SecilenTutar = secilenAylikTutar.Value;
                BagisContext.BagisTipi = "Aylık";

                Form8 frm = new Form8();
                frm.Show();
                this.Hide();
                return;
            }

            // 3️⃣ Hiçbir şey seçilmediyse
            MessageBox.Show("Lütfen bir bağış miktarı seçiniz veya giriniz.");
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }
    }


}


























