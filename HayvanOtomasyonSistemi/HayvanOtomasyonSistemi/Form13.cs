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
    public partial class Form13 : Form
    {
        SqlConnection con = new SqlConnection(
     @"Data Source=localhost\SQLEXPRESS;
      Initial Catalog=BarinakZiyaretcileri;
      Integrated Security=True");

        public Form13()
        {
            InitializeComponent();
        }

        private void btnIlanVer_Click(object sender, EventArgs e)
        {
            Form14 ilanOlustur = new Form14();
            ilanOlustur.Show();
            this.Hide();
        }

        private void Form13_Load(object sender, EventArgs e)
        {
            IlanlariGetir();
        }

        private void IlanlariGetir()
        {
            flpIlanlar.Controls.Clear();

            SqlCommand cmd = new SqlCommand("SELECT * FROM KayipIlanlari", con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                // === KART PANEL ===
                Panel kart = new Panel();
                kart.Width = 250;
                kart.Height = 300;
                kart.BorderStyle = BorderStyle.FixedSingle;
                kart.Margin = new Padding(10);
                kart.BackColor = Color.White;

                // === FOTO ===
                PictureBox pic = new PictureBox();
                pic.Width = 230;
                pic.Height = 120;
                pic.Top = 10;
                pic.Left = 10;
                pic.SizeMode = PictureBoxSizeMode.StretchImage;

                if (dr["GorselYolu"] != DBNull.Value)
                    pic.ImageLocation = GorselYardimcisi.TamYol(dr["GorselYolu"].ToString());

                // === BİLGİ LABEL ===
                Label lbl = new Label();
                lbl.Left = 10;
                lbl.Top = 140;
                lbl.Width = 300;
                lbl.Height = 200;
                lbl.Font = new Font("Segoe UI", 8);
                lbl.Text =
                    "Adı: " + dr["HayvanAdi"] + "\n" +
                    "Türü: " + dr["Turu"] + "\n" +
                    "Yaşı: " + dr["Yas"] + "\n" +
                    "Rengi: " + dr["Renk"] + "\n" +
                    "Cinsiyeti: " + dr["Cinsiyet"] + "\n" +

                    "Kaybolduğu İl: " + dr["KaybolduguIl"] + "\n" +
                    "Kayıp Tarihi: " + Convert.ToDateTime(dr["KayipTarihi"]).ToShortDateString()+ "\n"+
                "Açıklama: " + dr["IlanAciklamasi"] ;



               // === KARTA EKLE ===
               kart.Controls.Add(pic);
                kart.Controls.Add(lbl);

                // === FLOWLAYOUT'A EKLE ===
                flpIlanlar.Controls.Add(kart);
            }

            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }
    }
}
