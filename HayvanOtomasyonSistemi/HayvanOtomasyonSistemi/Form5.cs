using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HayvanOtomasyonSistemi
{
    public partial class Form5 : Form

    {
        private const decimal MIN_GELIR = 15000m;
        private readonly string connectionString =
    @"Server=localhost\SQLEXPRESS;Database=BarinakZiyaretcileri;Trusted_Connection=True;";

        public Form5()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBox1.Text) || // Ad
                string.IsNullOrWhiteSpace(textBox2.Text) || // Soyad
                string.IsNullOrWhiteSpace(textBox3.Text) || // Tc
                string.IsNullOrWhiteSpace(textBox4.Text) || // Telefon
                string.IsNullOrWhiteSpace(textBox5.Text) || // Mail
                string.IsNullOrWhiteSpace(textBox6.Text) || // Adres
                string.IsNullOrWhiteSpace(textBox8.Text))   // Aylik Gelir
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı");
                return;

          
            }

           

            string ad = textBox1.Text.Trim();
            string soyad = textBox2.Text.Trim();
            string tc = textBox3.Text.Trim();
            string telefon = textBox4.Text.Trim();
            string mail = textBox5.Text.Trim();
            string adres = textBox6.Text.Trim();

            
            DateTime dogumTarihi = dtpDogumTarihi.Value.Date;
            int yas = YasHesapla(dogumTarihi);

            if (yas < 18)
            {
                MessageBox.Show("18 yaşından küçükler hayvan sahiplenemez!", "Uyarı");
                return;
            }

          
            string gelirText = textBox8.Text.Trim().Replace(".", "").Replace(",", "");
            if (!decimal.TryParse(gelirText, out decimal aylikGelir))
            {
                MessageBox.Show("Aylık gelir sayı olmalıdır (örn: 40000).", "Uyarı");
                return;
            }

            if (aylikGelir < MIN_GELIR)
            {
                MessageBox.Show($"Aylık gelir yetersiz. (Min: {MIN_GELIR})", "Uyarı");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                   
                    string dbAd, dbSoyad, dbTelefon;

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT Ad, Soyad, Telefon FROM Kullanicilar WHERE Tc=@tc", con))
                    {
                        cmd.Parameters.AddWithValue("@tc", tc);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                MessageBox.Show("Bu TC ile kayıt bulunamadı.", "Hata");
                                return;
                            }

                            dbAd = dr["Ad"].ToString().Trim();
                            dbSoyad = dr["Soyad"].ToString().Trim();
                            dbTelefon = dr["Telefon"].ToString().Trim();
                        }
                    }

                   
                    if (!string.Equals(dbAd, ad, StringComparison.OrdinalIgnoreCase) ||
                        !string.Equals(dbSoyad, soyad, StringComparison.OrdinalIgnoreCase) ||
                        !string.Equals(dbTelefon, telefon, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show(
                            "Girilen bilgiler kayıtlı bilgilerinizle uyuşmuyor.\nAd / Soyad / Telefon’u kontrol edin.",
                            "Hata");
                        return;
                    }

                   
                    using (SqlCommand up = new SqlCommand(@"
UPDATE Kullanicilar
SET Mail=@mail,
    Adres=@adres,
    DogumTarihi=@dogumTarihi,
    AylikGelir=@aylikGelir
WHERE Tc=@tc", con))
                    {
                        up.Parameters.Add("@mail", SqlDbType.NVarChar, 200).Value = mail;
                        up.Parameters.Add("@adres", SqlDbType.NVarChar, 300).Value = adres;
                        up.Parameters.Add("@dogumTarihi", SqlDbType.Date).Value = dogumTarihi;

                        var p = up.Parameters.Add("@aylikGelir", SqlDbType.Decimal);
                        p.Precision = 18;
                        p.Scale = 2;
                        p.Value = aylikGelir;

                        up.Parameters.Add("@tc", SqlDbType.NVarChar, 20).Value = tc;

                        up.ExecuteNonQuery();
                    }
                }

              
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata");


            }
            Form12 frm = new Form12();
            frm.Show();
            this.Hide();
        }





        private int YasHesapla(DateTime dogumTarihi)
        {
            int yas = DateTime.Now.Year - dogumTarihi.Year;

            if (dogumTarihi.Date > DateTime.Now.AddYears(-yas))
                yas--;

            return yas;
        }






    


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}



