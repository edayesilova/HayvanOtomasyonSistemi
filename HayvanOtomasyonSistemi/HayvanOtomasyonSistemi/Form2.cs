using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace HayvanOtomasyonSistemi
{
    public partial class Form2 : Form
    {
        public static string kayitliKullaniciAdi;
        public static string kayitliSifre;
        public static string kayitliKullaniciTipi;
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        { 
        }


           private void button1_Click(object sender, EventArgs e)
        {
            
            string ad = textBox1.Text.Trim();
            string soyad = textBox2.Text.Trim();
            string kullaniciAdi = textBox3.Text.Trim();
            string sifre = textBox4.Text;
            string tc = textBox5.Text.Trim();
            string telefon = textBox6.Text.Trim();

            
            if (ad == "" || soyad == "" || kullaniciAdi == "" || sifre == "" || tc == "" || telefon == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString =
                @"Server=localhost\SQLEXPRESS;Database=BarinakZiyaretcileri;Trusted_Connection=True;";

            string sql = @"
        INSERT INTO dbo.Kullanicilar
        (Ad, Soyad, TC, Telefon, Mail, Adres, DogumTarihi, AylikGelir, KullaniciAdi, Sifre)
        VALUES
        (@Ad, @Soyad, @TC, @Telefon, NULL, NULL, NULL, NULL, @KullaniciAdi, @Sifre)";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Ad", ad);
                    cmd.Parameters.AddWithValue("@Soyad", soyad);
                    cmd.Parameters.AddWithValue("@TC", tc);
                    cmd.Parameters.AddWithValue("@Telefon", telefon);
                    cmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@Sifre", sifre);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                
                kayitliKullaniciAdi = kullaniciAdi;
                kayitliSifre = sifre;

                MessageBox.Show("Kayıt başarılı!", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form1 yeniform = new Form1();
                yeniform.Show();
                this.Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Hatası: " + ex.Message);
            }
        }

    






        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
