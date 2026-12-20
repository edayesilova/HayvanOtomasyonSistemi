using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HayvanOtomasyonSistemi
{
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        private void Form12_Load(object sender, EventArgs e)
        {
           
        

        



        }
        private void MoveRadio(RadioButton rb, GroupBox gb)
        {
            // Eski konumu al
            Point screenPos = rb.PointToScreen(Point.Empty);
            Point newPos = gb.PointToClient(screenPos);

            // Taşı
            rb.Parent = gb;
            rb.Location = newPos;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Formdaki TÜM GroupBox'ları kontrol et
            foreach (GroupBox gb in this.Controls.OfType<GroupBox>())
            {
                // O GroupBox içinde işaretli RadioButton var mı?
                bool seciliVarMi = gb.Controls
                                     .OfType<RadioButton>()
                                     .Any(rb => rb.Checked);

                if (!seciliVarMi)
                {
                    MessageBox.Show(
                        "Lütfen tüm soruları cevaplayınız",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return; // ❌ işlem durur
                }
            }
                MessageBox.Show(
            "Başvurunuz verdiğiniz cevaplar doğrultusunda işleme alınmıştır.",
            "Bilgi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );

                Form6 form6 = new Form6();
                form6.Show();
                this.Hide();


            }
        

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
          
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        private void radioButton17_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton19_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox8_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void radioButton10_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton12_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

