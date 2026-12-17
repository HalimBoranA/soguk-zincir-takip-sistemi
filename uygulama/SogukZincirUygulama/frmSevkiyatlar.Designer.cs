namespace SogukZincirUygulama
{
    partial class frmSevkiyatlar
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
            this.dgv_Sevkiyat = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Sevkiyat)).BeginInit();
            this.lbl_Detay = new System.Windows.Forms.Label();
            this.dgv_Olcum = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Olcum)).BeginInit();
            this.SuspendLayout();
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Location = new System.Drawing.Point(14, 8);
            this.lbl_Baslik.Size = new System.Drawing.Size(932, 52);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Sevkiyatlar";
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Baslik.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.dgv_Sevkiyat.Name = "dgv_Sevkiyat";
            this.dgv_Sevkiyat.Location = new System.Drawing.Point(20, 76);
            this.dgv_Sevkiyat.Size = new System.Drawing.Size(920, 282);
            this.dgv_Sevkiyat.TabIndex = 1;
            this.dgv_Sevkiyat.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.dgv_Sevkiyat.AllowUserToAddRows = false;
            this.dgv_Sevkiyat.AllowUserToDeleteRows = false;
            this.dgv_Sevkiyat.AllowUserToResizeRows = false;
            this.dgv_Sevkiyat.ReadOnly = true;
            this.dgv_Sevkiyat.RowHeadersVisible = false;
            this.dgv_Sevkiyat.MultiSelect = false;
            this.dgv_Sevkiyat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Sevkiyat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Sevkiyat.BackgroundColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Sevkiyat.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Sevkiyat.RowTemplate.Height = 30;
            this.dgv_Sevkiyat.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Sevkiyat.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.dgv_Sevkiyat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Sevkiyat.GridColor = System.Drawing.Color.FromArgb(42, 44, 42);
            this.dgv_Sevkiyat.EnableHeadersVisualStyles = false;
            this.dgv_Sevkiyat.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Sevkiyat.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.dgv_Sevkiyat.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Sevkiyat.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgv_Sevkiyat.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_Sevkiyat.ColumnHeadersHeight = 32;
            this.dgv_Sevkiyat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Sevkiyat.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(38, 40, 38);
            this.dgv_Sevkiyat.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.dgv_Sevkiyat.SelectionChanged += new System.EventHandler(this.dgv_Sevkiyat_SelectionChanged);
            this.lbl_Detay.Name = "lbl_Detay";
            this.lbl_Detay.Location = new System.Drawing.Point(20, 372);
            this.lbl_Detay.Size = new System.Drawing.Size(920, 24);
            this.lbl_Detay.TabIndex = 2;
            this.lbl_Detay.Text = "Sıcaklık ölçümleri";
            this.lbl_Detay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Detay.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.dgv_Olcum.Name = "dgv_Olcum";
            this.dgv_Olcum.Location = new System.Drawing.Point(20, 402);
            this.dgv_Olcum.Size = new System.Drawing.Size(920, 198);
            this.dgv_Olcum.TabIndex = 3;
            this.dgv_Olcum.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.dgv_Olcum.AllowUserToAddRows = false;
            this.dgv_Olcum.AllowUserToDeleteRows = false;
            this.dgv_Olcum.AllowUserToResizeRows = false;
            this.dgv_Olcum.ReadOnly = true;
            this.dgv_Olcum.RowHeadersVisible = false;
            this.dgv_Olcum.MultiSelect = false;
            this.dgv_Olcum.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Olcum.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Olcum.BackgroundColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Olcum.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Olcum.RowTemplate.Height = 30;
            this.dgv_Olcum.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Olcum.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.dgv_Olcum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Olcum.GridColor = System.Drawing.Color.FromArgb(42, 44, 42);
            this.dgv_Olcum.EnableHeadersVisualStyles = false;
            this.dgv_Olcum.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Olcum.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.dgv_Olcum.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Olcum.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgv_Olcum.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_Olcum.ColumnHeadersHeight = 32;
            this.dgv_Olcum.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Olcum.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(38, 40, 38);
            this.dgv_Olcum.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.Controls.Add(this.lbl_Baslik);
            this.Controls.Add(this.dgv_Sevkiyat);
            this.Controls.Add(this.lbl_Detay);
            this.Controls.Add(this.dgv_Olcum);
            this.Name = "frmSevkiyatlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soğuk Zincir - Sevkiyatlar";
            this.MinimumSize = new System.Drawing.Size(960, 620);
            this.Load += new System.EventHandler(this.frmSevkiyatlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Sevkiyat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Olcum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.DataGridView dgv_Sevkiyat;
        private System.Windows.Forms.Label lbl_Detay;
        private System.Windows.Forms.DataGridView dgv_Olcum;
    }
}
