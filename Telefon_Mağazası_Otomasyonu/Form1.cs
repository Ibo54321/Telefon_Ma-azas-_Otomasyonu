namespace Telefon_Mağazası_Otomasyonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void yeniTelefonEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTelefonEkle frm = new FormTelefonEkle();
            frm.ShowDialog();
        }

        private void telefonListesiDüzenleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTelefonListele frm = new FormTelefonListele();
            frm.ShowDialog();
        }

        private void hakkındaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Telefon Mağazası Otomasyonu\n\nHazırlayan: İBRAHİM R S DALLOUL \nNumara: 230403271", "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
