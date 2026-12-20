using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace HayvanOtomasyonSistemi
{
    public partial class Form4 : Form
    {
        private readonly int _hayvanId;

        
        private readonly string _connStr =
            @"Server=localhost\SQLEXPRESS;Database=BarinakZiyaretcileri;Trusted_Connection=True;";

        public Form4(int hayvanId)
        {
            InitializeComponent();
            _hayvanId = hayvanId;
        }

        public Form4()
        {
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            HayvanBilgileriniGetir(_hayvanId);
        }

        private void HayvanBilgileriniGetir(int id)
        {
            const string sql = @"
SELECT Id, Irk, Yas, Aciklama, GorselYolu,
       AsiDurumu, Kisirlastirma, SaglikDurumu, Cinsiyet, Kilo
FROM BarinakZiyaretcileri.dbo.Hayvanlar
WHERE Id = @id;";

            using (SqlConnection con = new SqlConnection(_connStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        MessageBox.Show("Bu ID ile hayvan bulunamadı.");
                        return;
                    }

                    
                    labelIrk.Text = SafeToString(dr, "Irk");
                    labelYas.Text = SafeToString(dr, "Yas");
                    labelAciklama.Text = SafeToString(dr, "Aciklama");

                    
                    labelAsi.Text = SafeToString(dr, "AsiDurumu");
                    labelSaglik.Text = SafeToString(dr, "SaglikDurumu");
                    labelCinsiyet.Text = SafeToString(dr, "Cinsiyet");
                    labelKilo.Text = SafeToString(dr, "Kilo");

                    
                    labelKisir.Text = SafeToBoolText(dr, "Kisirlastirma");

                    
                    string fileName = SafeToString(dr, "GorselYolu"); // british.jpeg vs.
                    string fullPath = GorselYardimcisi.TamYol(fileName);

                    if (!string.IsNullOrWhiteSpace(fileName) && File.Exists(fullPath))
                    {
                        pictureBoxHayvan.ImageLocation = fullPath;
                        pictureBoxHayvan.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    else
                    {
                        pictureBoxHayvan.Image = null;
                    }
                }
            }
        }

        private string SafeToString(SqlDataReader dr, string col)
        {
            try
            {
                object v = dr[col];
                return v == DBNull.Value ? "-" : v.ToString();
            }
            catch
            {
                return "-"; 
            }
        }

        private string SafeToBoolText(SqlDataReader dr, string col)
        {
            try
            {
                object v = dr[col];
                if (v == DBNull.Value) return "-";
                return Convert.ToBoolean(v) ? "EVET" : "HAYIR";
            }
            catch
            {
                return "-";
            }
        }
        private void labelIrk_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBoxHayvan_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
          
        
            Form5 frm = new Form5(); 
            frm.Show();
            this.Hide();
        

    }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }
    }
}
