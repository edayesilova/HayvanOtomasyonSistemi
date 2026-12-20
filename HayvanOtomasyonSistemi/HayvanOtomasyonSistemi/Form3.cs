using System;
using System.ComponentModel;          // LicenseManager için
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HayvanOtomasyonSistemi  // <- kendi namespace'in neyse aynı olmalı
{
    public partial class Form3 : Form
    {
        // NOT: Kendi DB adına göre düzenle
        private readonly string connectionString =
           @"Server=localhost\SQLEXPRESS;Database=BarinakZiyaretcileri;Trusted_Connection=True;";

        // images klasörü bin\Debug (veya bin\Release) altına kopyalanmış olmalı
        private readonly string ImageRootPath =
            GorselYardimcisi.KlasorYolu;

        public Form3()
        {
            InitializeComponent();

            // Designer açılırken DB/IO çalıştırma -> tasarım çökmesin
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            // Panel ayarları
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = false;

            // Başlangıçta kedi listesini yükle
            rbKedi.Checked = true;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // İstersen burada da bırakabilirsin, constructor'da zaten yapıyoruz.
        }

        private void rbKedi_CheckedChanged(object sender, EventArgs e)
        {
            if (rbKedi.Checked)
                LoadAnimals("Kedi");   // DB’de ne yazıyorsa ona göre: "Kedi"
        }

        private void rbKopek_CheckedChanged(object sender, EventArgs e)
        {
            if (rbKopek.Checked)
                LoadAnimals("Kopek");  // DB’de "Köpek" ise "Köpek" yaz
        }

        private void LoadAnimals(string tur)
        {
            flowLayoutPanel1.Controls.Clear();

            // DEĞİŞTİR: tablo/kolon adların farklıysa düzelt
            string sql = @"
        SELECT 
            Id,
            Irk,
            GorselYolu
        FROM Hayvanlar
        WHERE TurDurumu = @tur";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@tur", tur);
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int hayvanId = Convert.ToInt32(dr["Id"]);
                            string ad = dr["Irk"].ToString();
                            string resim = dr["GorselYolu"].ToString();


                            string fullPath = BuildImagePath(resim);
                            Image img = LoadImageSafe(fullPath);

                            AddAnimalCard(hayvanId,ad, img);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenemedi: " + ex.Message);
            }
        }

        private string BuildImagePath(string dbPath)
        {
            if (string.IsNullOrWhiteSpace(dbPath))
                return "";

            // DB’den "images\kedi1.jpg" geliyorsa direkt base ile birleştir
            if (dbPath.StartsWith("images", StringComparison.OrdinalIgnoreCase))
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dbPath);

            // DB’den tam yol geldiyse (C:\...) direkt kullan
            if (Path.IsPathRooted(dbPath))
                return dbPath;

            // DB’den sadece "kedi1.jpg" geldiyse images klasörüne ekle
            return Path.Combine(ImageRootPath, dbPath);
        }

        // Image.FromFile dosyayı kilitleyebilir; bu yöntem kilitlemez
        private Image LoadImageSafe(string fullPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fullPath) || !File.Exists(fullPath))
                    return CreatePlaceholderImage();

                byte[] bytes = File.ReadAllBytes(fullPath);
                using (var ms = new MemoryStream(bytes))
                using (var tmp = Image.FromStream(ms))
                {
                    // tmp dispose edilince image bozulmasın diye clone
                    return new Bitmap(tmp);
                }
            }
            catch
            {
                return CreatePlaceholderImage();
            }
        }

        private Image CreatePlaceholderImage()
        {
            Bitmap bmp = new Bitmap(160, 160);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                g.DrawString("Resim Yok", new Font("Arial", 12), Brushes.Black, new PointF(30, 70));
            }
            return bmp;
        }

        private void AddAnimalCard(int id, string ad, Image foto)
        {
            Panel card = new Panel
            {
                Width = 180,
                Height = 220,
                Margin = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle,
                Tag=id,
               

            };

            PictureBox pb = new PictureBox
            {
                Width = 160,
                Height = 160,
                Left = 10,
                Top = 10,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = foto,
                Cursor = Cursors.Hand
            };

            Label lbl = new Label
            {
                Width = 180,
                Height = 30,
                Left = 0,
                Top = 175,
                TextAlign = ContentAlignment.MiddleCenter,
                Text = ad
            };

            // İstersen burada detay formuna geçiş yaptırırsın
            card.Click += Card_Click;
            pb.Click += Card_Click;
            lbl.Click += Card_Click;


            card.Controls.Add(pb);
            card.Controls.Add(lbl);

            flowLayoutPanel1.Controls.Add(card);
        }

        // Designer.cs içinde button2.Click bağlandıysa bu metot olmalı (yoksa hata verir)
        private void button2_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }
    
   
        private void Card_Click(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;
            Panel card = ctrl.Parent as Panel;

            if (card == null || card.Tag == null)
            {
                MessageBox.Show("Kart ID bulunamadı");
                return;
            }

            int hayvanId = Convert.ToInt32(card.Tag);

            Form4 frm = new Form4(hayvanId);
            frm.Show();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }


} 
