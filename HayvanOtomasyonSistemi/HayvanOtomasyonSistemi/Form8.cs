using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;






namespace HayvanOtomasyonSistemi
{

    public partial class Form8 : Form
    {
        string connectionString =
    @"Server=localhost\SQLEXPRESS;Database=BarinakZiyaretcileri;Trusted_Connection=True;";

        public Form8()
        {
            InitializeComponent();
        }

        private void OnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void Kart_TextChanged(object sender, EventArgs e)
        {
            EnforceDigitsAndMax((TextBox)sender, 16);
            UpdatePayButtonState();
        }

        private void Cvv_TextChanged(object sender, EventArgs e)
        {
            EnforceDigitsAndMax((TextBox)sender, 3);
            UpdatePayButtonState();
        }

        private void EnforceDigitsAndMax(TextBox tb, int maxLen)
        {
            string digits = new string(tb.Text.Where(char.IsDigit).ToArray());
            if (digits.Length > maxLen) digits = digits.Substring(0, maxLen);

            if (tb.Text != digits)
            {
                int sel = tb.SelectionStart;
                tb.Text = digits;
                tb.SelectionStart = Math.Min(sel, tb.Text.Length);
            }
        }

        private void UpdatePayButtonState()
        {
            // Öde butonun adı button1 değilse, burayı kendi buton adına göre değiştir
            button1.Enabled = (textBox1.Text.Length == 16 && textBox3.Text.Length == 3);
        }

        public Form8(decimal value, string bagisTipi)
        {
            InitializeComponent();
            this.Load += Form8_Load;
           
        }
           private string OnlyDigits(string text)
{
    if (string.IsNullOrWhiteSpace(text))
        return "";

    return new string(text.Where(char.IsDigit).ToArray());
}

    

       
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
          


            decimal tutar = BagisContext.SecilenTutar;
            string bagisTipi = BagisContext.BagisTipi;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Bagislar (BagisTipi, Tutar, Tarih) VALUES (@tip, @tutar, @tarih)",
                    con);

                cmd.Parameters.AddWithValue("@tip", BagisContext.BagisTipi);
                cmd.Parameters.AddWithValue("@tutar", BagisContext.SecilenTutar);
                cmd.Parameters.AddWithValue("@tarih", DateTime.Now);

                cmd.ExecuteNonQuery();


                MessageBox.Show("Bağış başarıyla alınmıştır ❤️");
            }

            string kartNoDigits = OnlyDigits(textBox1.Text);  // Kart No
            string cvvDigits = OnlyDigits(textBox3.Text);  // CVV

            // 1) Hiç rakam girilmemişse (tıklamış olsa bile) -> boş uyarısı
            if (kartNoDigits.Length == 0 || cvvDigits.Length == 0)
            {
                MessageBox.Show("Lütfen boş alanları doldurunuz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }





        private void button2_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Hide();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
           
        }

            // örnek: label varsa
            // lblOzet.Text = $"{BagisState.Tur} - {BagisState.Tutar} TL";
        

    
    private void textBox1_Leave(object sender, EventArgs e)
        {
            string d = OnlyDigits(textBox1.Text);
            if (d.Length == 0) return;          // BOŞSA UYARMA
            if (d.Length != 16)
                MessageBox.Show("Kart numarası tam 16 haneli olmalıdır.");
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            string d = OnlyDigits(textBox3.Text);
            if (d.Length == 0) return;          // BOŞSA UYARMA
            if (d.Length != 3)
                MessageBox.Show("CVV tam 3 haneli olmalıdır.");
        }

        private void Form8_Load_1(object sender, EventArgs e)
        {
            textBox1.MaxLength = 16; // Kart No
            textBox3.MaxLength = 3;  // CVV

            // Event’leri garanti bağla (çift bağlanmayı da engelle)
            textBox1.KeyPress -= OnlyDigits_KeyPress;
            textBox3.KeyPress -= OnlyDigits_KeyPress;
            textBox1.KeyPress += OnlyDigits_KeyPress;
            textBox3.KeyPress += OnlyDigits_KeyPress;

            textBox1.TextChanged -= Kart_TextChanged;
            textBox3.TextChanged -= Cvv_TextChanged;
            textBox1.TextChanged += Kart_TextChanged;
            textBox3.TextChanged += Cvv_TextChanged;

            UpdatePayButtonState();
        }
    } }
