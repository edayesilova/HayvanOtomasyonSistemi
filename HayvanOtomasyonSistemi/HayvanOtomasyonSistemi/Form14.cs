using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HayvanOtomasyonSistemi
{
    public partial class Form14 : Form
    {
        SqlConnection baglanti = new SqlConnection(
             @"Data Source=localhost\SQLEXPRESS;
      Initial Catalog=BarinakZiyaretcileri;
      Integrated Security=True"
);

        public string gorselYolu { get; private set; }

        public Form14()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string cinsiyet = "";

            if (radioButton2.Checked)
                cinsiyet = "Erkek";
            else if (radioButton1.Checked)
                cinsiyet = "Dişi";

            // Boş alan kontrolü
            if (textBox1.Text == "" || comboBox1.Text == "" || cinsiyet == "")
            {
                MessageBox.Show("Lütfen tüm zorunlu alanları doldurun.");
                return;
            }

            baglanti.Open();

            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO KayipIlanlari
        (HayvanAdi, Turu, Yas, Renk, Cinsiyet, KaybolduguIl,Ilce, KayipTarihi, IlanAciklamasi, GorselYolu)
        VALUES
        (@HayvanAdi, @Turu, @Yas, @Renk, @Cinsiyet, @KaybolduguIl,@Ilce, @KayipTarihi, @IlanAciklamasi, @GorselYolu)",
                baglanti);
            
            cmd.Parameters.AddWithValue("@HayvanAdi", textBox1.Text);
            cmd.Parameters.AddWithValue("@Turu", comboBox1.Text);
            cmd.Parameters.AddWithValue("@Yas", textBox2.Text);
            cmd.Parameters.AddWithValue("@Renk", textBox3.Text);
            cmd.Parameters.AddWithValue("@Cinsiyet", cinsiyet);
            cmd.Parameters.AddWithValue("@KaybolduguIl", comboBox2.Text);
            cmd.Parameters.AddWithValue("@Ilce", textBox4.Text);
            cmd.Parameters.AddWithValue("@KayipTarihi", dateTimePicker1.Value.Date);
            cmd.Parameters.AddWithValue("@IlanAciklamasi", richTextBox1.Text);
            cmd.Parameters.AddWithValue("@GorselYolu", gorselYolu);

            cmd.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("İlan başarıyla yayınlandı.");

            // İlanları gösteren forma geç
            Form13 frm = new Form13();
            frm.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
                gorselYolu = GorselYardimcisi.Kaydet(ofd.FileName); // ⭐ ASIL ÖNEMLİ SATIR
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form14_Load(object sender, EventArgs e)
        {
           

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form13 form13 = new Form13();
            form13.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

