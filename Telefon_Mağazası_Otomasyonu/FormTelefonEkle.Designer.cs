namespace Telefon_Mağazası_Otomasyonu
{
    partial class FormTelefonEkle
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            errorProvider1 = new ErrorProvider(components);
            txtId = new TextBox();
            txtModel = new TextBox();
            txtFiyat = new TextBox();
            txtStok = new TextBox();
            cmbMarka = new ComboBox();
            cmbHafiza = new ComboBox();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 29);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(102, 21);
            label1.TabIndex = 0;
            label1.Text = "ID numara : ";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(75, 80);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(70, 21);
            label2.TabIndex = 1;
            label2.Text = "Marka : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(74, 131);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(71, 21);
            label3.TabIndex = 2;
            label3.Text = "Model : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 289);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(105, 21);
            label4.TabIndex = 5;
            label4.Text = "Stok Adedi : ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(86, 238);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(59, 21);
            label5.TabIndex = 4;
            label5.Text = "Fiyat : ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(75, 184);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(71, 21);
            label6.TabIndex = 3;
            label6.Text = "Hafiza : ";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // txtId
            // 
            txtId.Location = new Point(170, 26);
            txtId.Name = "txtId";
            txtId.Size = new Size(134, 29);
            txtId.TabIndex = 6;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(170, 131);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(134, 29);
            txtModel.TabIndex = 7;
            // 
            // txtFiyat
            // 
            txtFiyat.Location = new Point(170, 235);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(134, 29);
            txtFiyat.TabIndex = 8;
            // 
            // txtStok
            // 
            txtStok.Location = new Point(170, 286);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(134, 29);
            txtStok.TabIndex = 9;
            // 
            // cmbMarka
            // 
            cmbMarka.FormattingEnabled = true;
            cmbMarka.Location = new Point(170, 80);
            cmbMarka.Name = "cmbMarka";
            cmbMarka.Size = new Size(134, 29);
            cmbMarka.TabIndex = 10;
            // 
            // cmbHafiza
            // 
            cmbHafiza.FormattingEnabled = true;
            cmbHafiza.Location = new Point(170, 181);
            cmbHafiza.Name = "cmbHafiza";
            cmbHafiza.Size = new Size(134, 29);
            cmbHafiza.TabIndex = 11;
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKaydet.Location = new Point(380, 91);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(158, 142);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // FormTelefonEkle
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(587, 350);
            Controls.Add(btnKaydet);
            Controls.Add(cmbHafiza);
            Controls.Add(cmbMarka);
            Controls.Add(txtStok);
            Controls.Add(txtFiyat);
            Controls.Add(txtModel);
            Controls.Add(txtId);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FormTelefonEkle";
            Text = "Telefon Ekle / Güncelle";
            Load += FormTelefonEkle_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ErrorProvider errorProvider1;
        private TextBox txtStok;
        private TextBox txtFiyat;
        private TextBox txtModel;
        private TextBox txtId;
        private ComboBox cmbHafiza;
        private ComboBox cmbMarka;
        private Button btnKaydet;
    }
}