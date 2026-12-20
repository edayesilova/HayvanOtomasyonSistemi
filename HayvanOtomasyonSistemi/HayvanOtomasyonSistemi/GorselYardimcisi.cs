using System;
using System.IO;
using System.Windows.Forms;

namespace HayvanOtomasyonSistemi
{
    /// <summary>
    /// Resimler programın yanındaki "Images" klasöründe tutulur.
    /// Veritabanına sadece dosya adı (ör. british.jpeg) kaydedilir,
    /// böylece proje başka bir bilgisayarda da çalışır.
    /// </summary>
    public static class GorselYardimcisi
    {
        public static string KlasorYolu =>
            Path.Combine(Application.StartupPath, "Images");

        // Veritabanındaki değeri tam dosya yoluna çevirir
        public static string TamYol(string dbDegeri)
        {
            if (string.IsNullOrWhiteSpace(dbDegeri))
                return "";
            if (Path.IsPathRooted(dbDegeri))
                return dbDegeri;
            return Path.Combine(KlasorYolu, dbDegeri);
        }

        // Seçilen resmi Images klasörüne kopyalar, yeni dosya adını döndürür
        public static string Kaydet(string kaynakDosya)
        {
            Directory.CreateDirectory(KlasorYolu);
            string yeniAd = Guid.NewGuid().ToString("N").Substring(0, 8)
                            + Path.GetExtension(kaynakDosya);
            File.Copy(kaynakDosya, Path.Combine(KlasorYolu, yeniAd), true);
            return yeniAd;
        }
    }
}
