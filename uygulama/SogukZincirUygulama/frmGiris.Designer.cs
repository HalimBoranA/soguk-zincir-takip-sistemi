namespace SogukZincirUygulama
{
    partial class frmGiris
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lbl_Baslik = new System.Windows.Forms.Label();
            this.lbl_Aciklama = new System.Windows.Forms.Label();
            this.lbl_Sunucu = new System.Windows.Forms.Label();
            this.txt_Sunucu = new System.Windows.Forms.TextBox();
            this.lbl_Port = new System.Windows.Forms.Label();
            this.txt_Port = new System.Windows.Forms.TextBox();
            this.lbl_Kullanici = new System.Windows.Forms.Label();
            this.txt_Kullanici = new System.Windows.Forms.TextBox();
            this.lbl_Sifre = new System.Windows.Forms.Label();
            this.txt_Sifre = new System.Windows.Forms.TextBox();
            this.btn_Baglan = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Location = new System.Drawing.Point(14, 8);
            this.lbl_Baslik.Size = new System.Drawing.Size(392, 52);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Soğuk Zincir Takip Sistemi";
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Baslik.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lbl_Aciklama.Name = "lbl_Aciklama";
            this.lbl_Aciklama.Location = new System.Drawing.Point(40, 78);
            this.lbl_Aciklama.Size = new System.Drawing.Size(340, 20);
            this.lbl_Aciklama.TabIndex = 1;
            this.lbl_Aciklama.Text = "MySQL bağlantı bilgilerini giriniz.";
            this.lbl_Aciklama.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.lbl_Sunucu.Name = "lbl_Sunucu";
            this.lbl_Sunucu.Location = new System.Drawing.Point(40, 112);
            this.lbl_Sunucu.Size = new System.Drawing.Size(200, 20);
            this.lbl_Sunucu.TabIndex = 2;
            this.lbl_Sunucu.Text = "Sunucu";
            this.txt_Sunucu.Name = "txt_Sunucu";
            this.txt_Sunucu.Location = new System.Drawing.Point(40, 134);
            this.txt_Sunucu.Size = new System.Drawing.Size(230, 25);
            this.txt_Sunucu.TabIndex = 3;
            this.txt_Sunucu.Text = "localhost";
            this.txt_Sunucu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Sunucu.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.txt_Sunucu.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Port.Name = "lbl_Port";
            this.lbl_Port.Location = new System.Drawing.Point(285, 112);
            this.lbl_Port.Size = new System.Drawing.Size(80, 20);
            this.lbl_Port.TabIndex = 4;
            this.lbl_Port.Text = "Port";
            this.txt_Port.Name = "txt_Port";
            this.txt_Port.Location = new System.Drawing.Point(285, 134);
            this.txt_Port.Size = new System.Drawing.Size(95, 25);
            this.txt_Port.TabIndex = 5;
            this.txt_Port.Text = "3307";
            this.txt_Port.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Port.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.txt_Port.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Kullanici.Name = "lbl_Kullanici";
            this.lbl_Kullanici.Location = new System.Drawing.Point(40, 172);
            this.lbl_Kullanici.Size = new System.Drawing.Size(200, 20);
            this.lbl_Kullanici.TabIndex = 6;
            this.lbl_Kullanici.Text = "Kullanıcı adı";
            this.txt_Kullanici.Name = "txt_Kullanici";
            this.txt_Kullanici.Location = new System.Drawing.Point(40, 194);
            this.txt_Kullanici.Size = new System.Drawing.Size(340, 25);
            this.txt_Kullanici.TabIndex = 7;
            this.txt_Kullanici.Text = "root";
            this.txt_Kullanici.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Kullanici.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.txt_Kullanici.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Sifre.Name = "lbl_Sifre";
            this.lbl_Sifre.Location = new System.Drawing.Point(40, 232);
            this.lbl_Sifre.Size = new System.Drawing.Size(200, 20);
            this.lbl_Sifre.TabIndex = 8;
            this.lbl_Sifre.Text = "Şifre";
            this.txt_Sifre.Name = "txt_Sifre";
            this.txt_Sifre.Location = new System.Drawing.Point(40, 254);
            this.txt_Sifre.Size = new System.Drawing.Size(340, 25);
            this.txt_Sifre.TabIndex = 0;
            this.txt_Sifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Sifre.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.txt_Sifre.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.txt_Sifre.UseSystemPasswordChar = true;
            this.btn_Baglan.Name = "btn_Baglan";
            this.btn_Baglan.Location = new System.Drawing.Point(40, 308);
            this.btn_Baglan.Size = new System.Drawing.Size(340, 46);
            this.btn_Baglan.TabIndex = 10;
            this.btn_Baglan.Text = "Bağlan";
            this.btn_Baglan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Baglan.BackColor = System.Drawing.Color.FromArgb(38, 40, 38);
            this.btn_Baglan.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.btn_Baglan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Baglan.FlatAppearance.BorderSize = 0;
            this.btn_Baglan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Baglan.UseVisualStyleBackColor = false;
            this.btn_Baglan.Click += new System.EventHandler(this.btn_Baglan_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 400);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.Controls.Add(this.lbl_Baslik);
            this.Controls.Add(this.lbl_Aciklama);
            this.Controls.Add(this.lbl_Sunucu);
            this.Controls.Add(this.txt_Sunucu);
            this.Controls.Add(this.lbl_Port);
            this.Controls.Add(this.txt_Port);
            this.Controls.Add(this.lbl_Kullanici);
            this.Controls.Add(this.txt_Kullanici);
            this.Controls.Add(this.lbl_Sifre);
            this.Controls.Add(this.txt_Sifre);
            this.Controls.Add(this.btn_Baglan);
            this.Name = "frmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soğuk Zincir - Giriş";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AcceptButton = this.btn_Baglan;
            this.Load += new System.EventHandler(this.frmGiris_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.Label lbl_Aciklama;
        private System.Windows.Forms.Label lbl_Sunucu;
        private System.Windows.Forms.TextBox txt_Sunucu;
        private System.Windows.Forms.Label lbl_Port;
        private System.Windows.Forms.TextBox txt_Port;
        private System.Windows.Forms.Label lbl_Kullanici;
        private System.Windows.Forms.TextBox txt_Kullanici;
        private System.Windows.Forms.Label lbl_Sifre;
        private System.Windows.Forms.TextBox txt_Sifre;
        private System.Windows.Forms.Button btn_Baglan;
    }
}
