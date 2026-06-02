using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace TelefonMagazasiOtomasyonu
{
    // Dosya işlemlerini (Okuma, Yazma) yönetecek yardımcı sınıf
    public class TelefonVeriYoneticisi
    {
        // Verilerin kaydedileceği txt dosyasının adı
        private static string dosyaYolu = "telefonlar.txt";

        // TXT dosyasındaki verileri okuyup List<Telefon> olarak geri döndüren metot
        public static List<Telefon> VeriOku()
        {
            List<Telefon> liste = new List<Telefon>();

            // Dosya yoksa boş liste döndür
            if (!File.Exists(dosyaYolu)) return liste;

            try
            {
                string[] satirlar = File.ReadAllLines(dosyaYolu);
                foreach (var satir in satirlar)
                {
                    if (string.IsNullOrWhiteSpace(satir)) continue;

                    // Satırı noktalı virgüle göre parçala
                    string[] alanlar = satir.Split(';');

                    if (alanlar.Length == 6)
                    {
                        liste.Add(new Telefon
                        {
                            Id = alanlar[0],
                            Marka = alanlar[1],
                            Model = alanlar[2],
                            Hafiza = alanlar[3],
                            Fiyat = Convert.ToDouble(alanlar[4]),
                            StokAdedi = Convert.ToInt32(alanlar[5])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya okuma hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return liste;
        }

        // List<Telefon> yapısındaki güncel verileri TXT dosyasına yazan metot
        public static void VeriKaydet(List<Telefon> liste)
        {
            try
            {
                List<string> satirlar = new List<string>();
                foreach (var tel in liste)
                {
                    // Verileri aralarına noktalı virgül koyarak birleştir
                    string satir = $"{tel.Id};{tel.Marka};{tel.Model};{tel.Hafiza};{tel.Fiyat};{tel.StokAdedi}";
                    satirlar.Add(satir);
                }
                // Dosyayı tamamen güncelle (Üzerine yaz)
                File.WriteAllLines(dosyaYolu, satirlar);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}