namespace Telefon_Mağazası_Otomasyonu
{
    partial class FormTelefonListele
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtArama = new TextBox();
            dgvTelefonlar = new DataGridView();
            btnSil = new Button();
            btnGuncelle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTelefonlar).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(233, 48);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(104, 21);
            label1.TabIndex = 0;
            label1.Text = "Arama Yap : ";
            // 
            // txtArama
            // 
            txtArama.Location = new Point(368, 45);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(168, 29);
            txtArama.TabIndex = 1;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // dgvTelefonlar
            // 
            dgvTelefonlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTelefonlar.Location = new Point(44, 126);
            dgvTelefonlar.Name = "dgvTelefonlar";
            dgvTelefonlar.Size = new Size(706, 304);
            dgvTelefonlar.TabIndex = 2;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(43, 473);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(136, 62);
            btnSil.TabIndex = 3;
            btnSil.Text = "SiL";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(614, 473);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(136, 62);
            btnGuncelle.TabIndex = 4;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // FormTelefonListele
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(796, 568);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(dgvTelefonlar);
            Controls.Add(txtArama);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FormTelefonListele";
            Text = "Telefon Listesi / Düzenle";
            Load += FormTelefonListele_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTelefonlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtArama;
        private DataGridView dgvTelefonlar;
        private Button btnSil;
        private Button btnGuncelle;
    }
}