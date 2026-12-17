namespace SogukZincirUygulama
{
    partial class frmRaporlar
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
            this.lbl_Sec = new System.Windows.Forms.Label();
            this.cmb_Rapor = new System.Windows.Forms.ComboBox();
            this.dgv_Rapor = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Rapor)).BeginInit();
            this.SuspendLayout();
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Location = new System.Drawing.Point(14, 8);
            this.lbl_Baslik.Size = new System.Drawing.Size(932, 52);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Raporlar";
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Baslik.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lbl_Sec.Name = "lbl_Sec";
            this.lbl_Sec.Location = new System.Drawing.Point(20, 78);
            this.lbl_Sec.Size = new System.Drawing.Size(100, 20);
            this.lbl_Sec.TabIndex = 1;
            this.lbl_Sec.Text = "Rapor seçiniz";
            this.cmb_Rapor.Name = "cmb_Rapor";
            this.cmb_Rapor.Location = new System.Drawing.Point(130, 75);
            this.cmb_Rapor.Size = new System.Drawing.Size(420, 25);
            this.cmb_Rapor.TabIndex = 2;
            this.cmb_Rapor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Rapor.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.cmb_Rapor.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.cmb_Rapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_Rapor.SelectedIndexChanged += new System.EventHandler(this.cmb_Rapor_SelectedIndexChanged);
            this.dgv_Rapor.Name = "dgv_Rapor";
            this.dgv_Rapor.Location = new System.Drawing.Point(20, 116);
            this.dgv_Rapor.Size = new System.Drawing.Size(920, 404);
            this.dgv_Rapor.TabIndex = 3;
            this.dgv_Rapor.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.dgv_Rapor.AllowUserToAddRows = false;
            this.dgv_Rapor.AllowUserToDeleteRows = false;
            this.dgv_Rapor.AllowUserToResizeRows = false;
            this.dgv_Rapor.ReadOnly = true;
            this.dgv_Rapor.RowHeadersVisible = false;
            this.dgv_Rapor.MultiSelect = false;
            this.dgv_Rapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Rapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Rapor.BackgroundColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Rapor.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Rapor.RowTemplate.Height = 30;
            this.dgv_Rapor.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Rapor.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.dgv_Rapor.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Rapor.GridColor = System.Drawing.Color.FromArgb(42, 44, 42);
            this.dgv_Rapor.EnableHeadersVisualStyles = false;
            this.dgv_Rapor.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Rapor.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.dgv_Rapor.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Rapor.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgv_Rapor.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_Rapor.ColumnHeadersHeight = 32;
            this.dgv_Rapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Rapor.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(38, 40, 38);
            this.dgv_Rapor.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.Controls.Add(this.lbl_Baslik);
            this.Controls.Add(this.lbl_Sec);
            this.Controls.Add(this.cmb_Rapor);
            this.Controls.Add(this.dgv_Rapor);
            this.Name = "frmRaporlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soğuk Zincir - Raporlar";
            this.MinimumSize = new System.Drawing.Size(960, 540);
            this.Load += new System.EventHandler(this.frmRaporlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Rapor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.Label lbl_Sec;
        private System.Windows.Forms.ComboBox cmb_Rapor;
        private System.Windows.Forms.DataGridView dgv_Rapor;
    }
}
