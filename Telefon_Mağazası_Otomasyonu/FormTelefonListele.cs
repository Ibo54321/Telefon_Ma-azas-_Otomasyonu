using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TelefonMagazasiOtomasyonu;

namespace Telefon_Mağazası_Otomasyonu
{
    public partial class FormTelefonListele : Form
    {
        public FormTelefonListele()
        {
            InitializeComponent();
        }

        private void GridYenile()
        {
            dgvTelefonlar.DataSource = null;
            dgvTelefonlar.DataSource = TelefonVeriYoneticisi.VeriOku();

            // Sütun başlıklarını anlamlı ve temiz hale getirme 
            if (dgvTelefonlar.Columns["Id"] != null) dgvTelefonlar.Columns["Id"].HeaderText = "Barkod (ID)";
            if (dgvTelefonlar.Columns["Marka"] != null) dgvTelefonlar.Columns["Marka"].HeaderText = "Marka";
            if (dgvTelefonlar.Columns["Model"] != null) dgvTelefonlar.Columns["Model"].HeaderText = "Model";
            if (dgvTelefonlar.Columns["Hafiza"] != null) dgvTelefonlar.Columns["Hafiza"].HeaderText = "Hafıza Kapasitesi";
            if (dgvTelefonlar.Columns["StokAdedi"] != null) dgvTelefonlar.Columns["StokAdedi"].HeaderText = "Stok Durumu";

            if (dgvTelefonlar.Columns["Fiyat"] != null)
            {
                dgvTelefonlar.Columns["Fiyat"].HeaderText = "Satış Fiyatı";
                dgvTelefonlar.Columns["Fiyat"].DefaultCellStyle.Format = "#,0 'TL.'";
            }
        }


        private void FormTelefonListele_Load(object sender, EventArgs e)
        {
            GridYenile();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            // Arama kutusuna yazılan metni, Türkçe harf kurallarına göre küçük harfe çevir ve boşlukları temizle
            string aranan = txtArama.Text.ToLower(new System.Globalization.CultureInfo("tr-TR")).Trim();

            // Tüm güncel listeyi dosyadan oku
            List<Telefon> tumListe = TelefonVeriYoneticisi.VeriOku();

            // Eğer arama kutusu boşsa, tüm listeyi göster ve metottan çık
            if (string.IsNullOrWhiteSpace(aranan))
            {
                dgvTelefonlar.DataSource = tumListe;
                return;
            }

            // Gelişmiş Filtreleme: Barkod, Marka, Model ve Hafıza alanlarında aynı anda arama yapar
            var filtrelenmisListe = tumListe.FindAll(t =>
                (t.Id != null && t.Id.ToLower(new System.Globalization.CultureInfo("tr-TR")).Contains(aranan)) ||
                (t.Marka != null && t.Marka.ToLower(new System.Globalization.CultureInfo("tr-TR")).Contains(aranan)) ||
                (t.Model != null && t.Model.ToLower(new System.Globalization.CultureInfo("tr-TR")).Contains(aranan)) ||
                (t.Hafiza != null && t.Hafiza.ToLower(new System.Globalization.CultureInfo("tr-TR")).Contains(aranan))
            );

            dgvTelefonlar.DataSource = filtrelenmisListe;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvTelefonlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string secilenId = dgvTelefonlar.CurrentRow.Cells["Id"].Value.ToString();

            // Kullanıcıdan onay alma penceresi
            DialogResult onay = MessageBox.Show("Bu telefonu silmek istediğinize emin misiniz?", "Kayıt Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                List<Telefon> liste = TelefonVeriYoneticisi.VeriOku();
                liste.RemoveAll(t => t.Id == secilenId); // Eşleşen ürünü listeden sil

                TelefonVeriYoneticisi.VeriKaydet(liste); // Dosyayı güncelle
                GridYenile(); // Arayüzü yenile
                MessageBox.Show("Ürün başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvTelefonlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz ürünü seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Seçilen satırdaki verilerden yeni bir nesne oluştur
            Telefon secilenTel = new Telefon
            {
                Id = dgvTelefonlar.CurrentRow.Cells["Id"].Value.ToString(),
                Marka = dgvTelefonlar.CurrentRow.Cells["Marka"].Value.ToString(),
                Model = dgvTelefonlar.CurrentRow.Cells["Model"].Value.ToString(),
                Hafiza = dgvTelefonlar.CurrentRow.Cells["Hafiza"].Value?.ToString(),
                Fiyat = Convert.ToDouble(dgvTelefonlar.CurrentRow.Cells["Fiyat"].Value),
                StokAdedi = Convert.ToInt32(dgvTelefonlar.CurrentRow.Cells["StokAdedi"].Value)
            };

            // Nesneyi Güncelleme constructor'ı ile gönder ve modal pencere (ShowDialog) olarak aç
            FormTelefonEkle frmEkle = new FormTelefonEkle(secilenTel);
            frmEkle.ShowDialog();

            GridYenile(); // Güncelleme bittikten sonra tabloyu tazele
        }
    }
}
