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
    public partial class Form1 : Form
    {
        private readonly string connectionString =
        @"Server=localhost\SQLEXPRESS;Database=BarinakZiyaretcileri;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

       



            private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = textBox1.Text.Trim();
            string sifre = textBox2.Text; // şifre boşluk dahil neyse onu alır

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen Kullanıcı Adı ve Şifre Giriniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql = @"SELECT COUNT(1)
                   FROM dbo.Kullanicilar
                   WHERE KullaniciAdi = @kadi AND Sifre = @sifre";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                con.Open();
                int varMi = (int)cmd.ExecuteScalar();

                if (varMi == 1)
                {
                    Form6 yeniform = new Form6();
                    yeniform.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı kayıtta değil veya bilgiler hatalı!", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


            



        


        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 yeniform = new Form2();
            yeniform.Show();
            this.Hide();

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
           
            if(checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

