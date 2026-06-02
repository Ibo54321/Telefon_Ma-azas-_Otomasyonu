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
    public partial class FormTelefonEkle : Form
    {
        private bool guncellemeModu = false;

        public FormTelefonEkle()
        {
            InitializeComponent();
        }

        private void FormTelefonEkle_Load(object sender, EventArgs e)
        {
            // --- MARKA COMBOBOX ELEMENTLERİNİ KODLA EKLEME ---
            cmbMarka.Items.Clear(); // Önceden kalan veri varsa temizle
            cmbMarka.Items.Add("Apple");
            cmbMarka.Items.Add("Samsung");
            cmbMarka.Items.Add("Xiaomi");
            cmbMarka.Items.Add("Huawei");

            // --- HAFIZA COMBOBOX ELEMENTLERİNİ KODLA EKLEME ---
            cmbHafiza.Items.Clear();
            cmbHafiza.Items.Add("64GB");
            cmbHafiza.Items.Add("128GB");
            cmbHafiza.Items.Add("256GB");
            cmbHafiza.Items.Add("512GB");
            cmbHafiza.Items.Add("1TB");

            // Kullanıcın elle yazı yazmasını engellemek için stil ayarı (Kodla)
            cmbMarka.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHafiza.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public FormTelefonEkle(Telefon secilenTelefon)
        {
            InitializeComponent();
            guncellemeModu = true;

            // Seçilen telefonun bilgilerini kontrollere yükle
            txtId.Text = secilenTelefon.Id;
            txtId.ReadOnly = true; // Güncellemede benzersiz ID (Barkod) değiştirilemez
            cmbMarka.SelectedItem = secilenTelefon.Marka;
            txtModel.Text = secilenTelefon.Model;
            cmbHafiza.SelectedItem = secilenTelefon.Hafiza;
            txtFiyat.Text = secilenTelefon.Fiyat.ToString();
            txtStok.Text = secilenTelefon.StokAdedi.ToString();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            // Veri Doğrulama (Validation)
            if (string.IsNullOrWhiteSpace(txtId.Text)) { errorProvider1.SetError(txtId, "Barkod alanı boş bırakılamaz!"); return; }
            if (cmbMarka.SelectedIndex == -1) { errorProvider1.SetError(cmbMarka, "Lütfen bir marka seçiniz!"); return; }
            if (string.IsNullOrWhiteSpace(txtModel.Text)) { errorProvider1.SetError(txtModel, "Model alanı boş bırakılamaz!"); return; }
            if (cmbHafiza.SelectedIndex == -1) { errorProvider1.SetError(cmbHafiza, "Lütfen hafıza seçiniz!"); return; }

            if (!double.TryParse(txtFiyat.Text, out double fiyat)) { errorProvider1.SetError(txtFiyat, "Geçerli bir fiyat giriniz!"); return; }
            if (!int.TryParse(txtStok.Text, out int stok)) { errorProvider1.SetError(txtStok, "Geçerli bir stok adedi giriniz!"); return; }

            List<Telefon> liste = TelefonVeriYoneticisi.VeriOku();

            if (guncellemeModu)
            {
                int index = liste.FindIndex(t => t.Id == txtId.Text);
                if (index != -1)
                {
                    liste[index].Marka = cmbMarka.SelectedItem.ToString();
                    liste[index].Model = txtModel.Text;
                    liste[index].Hafiza = cmbHafiza.SelectedItem.ToString();
                    liste[index].Fiyat = fiyat;
                    liste[index].StokAdedi = stok;
                }
            }
            else
            {
                if (liste.Exists(t => t.Id == txtId.Text))
                {
                    MessageBox.Show("Bu barkod numarası zaten kayıtlı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Telefon yeniTel = new Telefon
                {
                    Id = txtId.Text,
                    Marka = cmbMarka.SelectedItem.ToString(),
                    Model = txtModel.Text,
                    Hafiza = cmbHafiza.SelectedItem.ToString(),
                    Fiyat = fiyat,
                    StokAdedi = stok
                };
                liste.Add(yeniTel);
            }

            TelefonVeriYoneticisi.VeriKaydet(liste);
            MessageBox.Show("İşlem başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
        

       
    }
}
