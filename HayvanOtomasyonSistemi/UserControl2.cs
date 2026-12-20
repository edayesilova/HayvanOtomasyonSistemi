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
    public partial class UserControl2 : UserControl
    {
        public UserControl2()
        {
            InitializeComponent();
        }

        private void UserControl2_Load(object sender, EventArgs e)
        {

        }
        public string Ad, Yas, Cinsiyet, Renk; // Kartın bilgileri

        private void HayvanKarti_Click(object sender, EventArgs e)
        {
            // Ana formdaki o gizli siyah paneli bul ve içini doldur
            Form anaForm = this.FindForm();

            // Panel içindeki Labelları bul (İsimlerine göre)
            anaForm.Controls["pnlDetay"].Controls["lblDetayAd"].Text = "ADI : " + this.Ad;
            anaForm.Controls["pnlDetay"].Controls["lblDetayYas"].Text = "YAŞI : " + this.Yas;

            // Paneli görünür yap
            anaForm.Controls["pnlDetay"].Visible = true;
            anaForm.Controls["pnlDetay"].BringToFront();
        }

    }
}
