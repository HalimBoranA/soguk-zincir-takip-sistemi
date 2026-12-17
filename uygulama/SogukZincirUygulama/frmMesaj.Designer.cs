namespace SogukZincirUygulama
{
    partial class frmMesaj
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
            this.lbl_Mesaj = new System.Windows.Forms.Label();
            this.btn_Tamam = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Location = new System.Drawing.Point(14, 8);
            this.lbl_Baslik.Size = new System.Drawing.Size(392, 52);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Uyarı";
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Baslik.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lbl_Mesaj.Name = "lbl_Mesaj";
            this.lbl_Mesaj.Location = new System.Drawing.Point(30, 76);
            this.lbl_Mesaj.Size = new System.Drawing.Size(360, 92);
            this.lbl_Mesaj.TabIndex = 1;
            this.lbl_Mesaj.Text = "";
            this.lbl_Mesaj.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btn_Tamam.Name = "btn_Tamam";
            this.btn_Tamam.Location = new System.Drawing.Point(270, 180);
            this.btn_Tamam.Size = new System.Drawing.Size(120, 40);
            this.btn_Tamam.TabIndex = 2;
            this.btn_Tamam.Text = "Tamam";
            this.btn_Tamam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Tamam.BackColor = System.Drawing.Color.FromArgb(38, 40, 38);
            this.btn_Tamam.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.btn_Tamam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Tamam.FlatAppearance.BorderSize = 0;
            this.btn_Tamam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Tamam.UseVisualStyleBackColor = false;
            this.btn_Tamam.Click += new System.EventHandler(this.btn_Tamam_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 240);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.Controls.Add(this.lbl_Baslik);
            this.Controls.Add(this.lbl_Mesaj);
            this.Controls.Add(this.btn_Tamam);
            this.Name = "frmMesaj";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soğuk Zincir - Uyarı";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AcceptButton = this.btn_Tamam;
            this.Load += new System.EventHandler(this.frmMesaj_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.Label lbl_Mesaj;
        private System.Windows.Forms.Button btn_Tamam;
    }
}
