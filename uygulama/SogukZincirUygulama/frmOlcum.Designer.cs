namespace SogukZincirUygulama
{
    partial class frmOlcum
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
            this.lbl_Sevkiyat = new System.Windows.Forms.Label();
            this.cmb_Sevkiyat = new System.Windows.Forms.ComboBox();
            this.lbl_Sensor = new System.Windows.Forms.Label();
            this.cmb_Sensor = new System.Windows.Forms.ComboBox();
            this.lbl_Sicaklik = new System.Windows.Forms.Label();
            this.num_Sicaklik = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.num_Sicaklik)).BeginInit();
            this.lbl_Zaman = new System.Windows.Forms.Label();
            this.txt_Zaman = new System.Windows.Forms.MaskedTextBox();
            this.btn_Kaydet = new System.Windows.Forms.Button();
            this.lbl_Aralik = new System.Windows.Forms.Label();
            this.lbl_Sonuc = new System.Windows.Forms.Label();
            this.dgv_Son = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Son)).BeginInit();
            this.SuspendLayout();
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Location = new System.Drawing.Point(14, 8);
            this.lbl_Baslik.Size = new System.Drawing.Size(732, 52);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Ölçüm Ekle";
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Baslik.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lbl_Sevkiyat.Name = "lbl_Sevkiyat";
            this.lbl_Sevkiyat.Location = new System.Drawing.Point(40, 82);
            this.lbl_Sevkiyat.Size = new System.Drawing.Size(200, 20);
            this.lbl_Sevkiyat.TabIndex = 1;
            this.lbl_Sevkiyat.Text = "Sevkiyat";
            this.cmb_Sevkiyat.Name = "cmb_Sevkiyat";
            this.cmb_Sevkiyat.Location = new System.Drawing.Point(40, 104);
            this.cmb_Sevkiyat.Size = new System.Drawing.Size(330, 25);
            this.cmb_Sevkiyat.TabIndex = 2;
            this.cmb_Sevkiyat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Sevkiyat.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.cmb_Sevkiyat.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.cmb_Sevkiyat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_Sevkiyat.SelectedIndexChanged += new System.EventHandler(this.cmb_Sevkiyat_SelectedIndexChanged);
            this.lbl_Sensor.Name = "lbl_Sensor";
            this.lbl_Sensor.Location = new System.Drawing.Point(40, 142);
            this.lbl_Sensor.Size = new System.Drawing.Size(200, 20);
            this.lbl_Sensor.TabIndex = 3;
            this.lbl_Sensor.Text = "Sensör";
            this.cmb_Sensor.Name = "cmb_Sensor";
            this.cmb_Sensor.Location = new System.Drawing.Point(40, 164);
            this.cmb_Sensor.Size = new System.Drawing.Size(330, 25);
            this.cmb_Sensor.TabIndex = 4;
            this.cmb_Sensor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Sensor.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.cmb_Sensor.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.cmb_Sensor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbl_Sicaklik.Name = "lbl_Sicaklik";
            this.lbl_Sicaklik.Location = new System.Drawing.Point(40, 202);
            this.lbl_Sicaklik.Size = new System.Drawing.Size(200, 20);
            this.lbl_Sicaklik.TabIndex = 5;
            this.lbl_Sicaklik.Text = "Sıcaklık (°C)";
            this.num_Sicaklik.Name = "num_Sicaklik";
            this.num_Sicaklik.Location = new System.Drawing.Point(40, 224);
            this.num_Sicaklik.Size = new System.Drawing.Size(150, 25);
            this.num_Sicaklik.TabIndex = 6;
            this.num_Sicaklik.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.num_Sicaklik.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.num_Sicaklik.DecimalPlaces = 1;
            this.num_Sicaklik.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.num_Sicaklik.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.num_Sicaklik.Minimum = new decimal(new int[] { 60, 0, 0, -2147483648 });
            this.lbl_Zaman.Name = "lbl_Zaman";
            this.lbl_Zaman.Location = new System.Drawing.Point(210, 202);
            this.lbl_Zaman.Size = new System.Drawing.Size(160, 20);
            this.lbl_Zaman.TabIndex = 7;
            this.lbl_Zaman.Text = "Ölçüm zamanı";
            this.txt_Zaman.Name = "txt_Zaman";
            this.txt_Zaman.Location = new System.Drawing.Point(210, 224);
            this.txt_Zaman.Size = new System.Drawing.Size(160, 25);
            this.txt_Zaman.TabIndex = 8;
            this.txt_Zaman.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Zaman.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.txt_Zaman.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.txt_Zaman.Mask = "00/00/0000 00:00";
            this.txt_Zaman.Culture = new System.Globalization.CultureInfo("tr-TR");
            this.btn_Kaydet.Name = "btn_Kaydet";
            this.btn_Kaydet.Location = new System.Drawing.Point(40, 272);
            this.btn_Kaydet.Size = new System.Drawing.Size(330, 46);
            this.btn_Kaydet.TabIndex = 9;
            this.btn_Kaydet.Text = "Ölçümü Kaydet";
            this.btn_Kaydet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Kaydet.BackColor = System.Drawing.Color.FromArgb(38, 40, 38);
            this.btn_Kaydet.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.btn_Kaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Kaydet.FlatAppearance.BorderSize = 0;
            this.btn_Kaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Kaydet.UseVisualStyleBackColor = false;
            this.btn_Kaydet.Click += new System.EventHandler(this.btn_Kaydet_Click);
            this.lbl_Aralik.Name = "lbl_Aralik";
            this.lbl_Aralik.Location = new System.Drawing.Point(400, 104);
            this.lbl_Aralik.Size = new System.Drawing.Size(320, 85);
            this.lbl_Aralik.TabIndex = 10;
            this.lbl_Aralik.Text = "";
            this.lbl_Aralik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Aralik.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_Aralik.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Sonuc.Name = "lbl_Sonuc";
            this.lbl_Sonuc.Location = new System.Drawing.Point(400, 224);
            this.lbl_Sonuc.Size = new System.Drawing.Size(320, 94);
            this.lbl_Sonuc.TabIndex = 11;
            this.lbl_Sonuc.Text = "";
            this.lbl_Sonuc.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dgv_Son.Name = "dgv_Son";
            this.dgv_Son.Location = new System.Drawing.Point(40, 340);
            this.dgv_Son.Size = new System.Drawing.Size(680, 155);
            this.dgv_Son.TabIndex = 12;
            this.dgv_Son.AllowUserToAddRows = false;
            this.dgv_Son.AllowUserToDeleteRows = false;
            this.dgv_Son.AllowUserToResizeRows = false;
            this.dgv_Son.ReadOnly = true;
            this.dgv_Son.RowHeadersVisible = false;
            this.dgv_Son.MultiSelect = false;
            this.dgv_Son.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Son.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Son.BackgroundColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Son.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Son.RowTemplate.Height = 30;
            this.dgv_Son.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Son.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.dgv_Son.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Son.GridColor = System.Drawing.Color.FromArgb(42, 44, 42);
            this.dgv_Son.EnableHeadersVisualStyles = false;
            this.dgv_Son.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Son.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.dgv_Son.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Son.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgv_Son.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_Son.ColumnHeadersHeight = 32;
            this.dgv_Son.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Son.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(38, 40, 38);
            this.dgv_Son.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.Controls.Add(this.lbl_Baslik);
            this.Controls.Add(this.lbl_Sevkiyat);
            this.Controls.Add(this.cmb_Sevkiyat);
            this.Controls.Add(this.lbl_Sensor);
            this.Controls.Add(this.cmb_Sensor);
            this.Controls.Add(this.lbl_Sicaklik);
            this.Controls.Add(this.num_Sicaklik);
            this.Controls.Add(this.lbl_Zaman);
            this.Controls.Add(this.txt_Zaman);
            this.Controls.Add(this.btn_Kaydet);
            this.Controls.Add(this.lbl_Aralik);
            this.Controls.Add(this.lbl_Sonuc);
            this.Controls.Add(this.dgv_Son);
            this.Name = "frmOlcum";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soğuk Zincir - Ölçüm Ekle";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Load += new System.EventHandler(this.frmOlcum_Load);
            ((System.ComponentModel.ISupportInitialize)(this.num_Sicaklik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Son)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.Label lbl_Sevkiyat;
        private System.Windows.Forms.ComboBox cmb_Sevkiyat;
        private System.Windows.Forms.Label lbl_Sensor;
        private System.Windows.Forms.ComboBox cmb_Sensor;
        private System.Windows.Forms.Label lbl_Sicaklik;
        private System.Windows.Forms.NumericUpDown num_Sicaklik;
        private System.Windows.Forms.Label lbl_Zaman;
        private System.Windows.Forms.MaskedTextBox txt_Zaman;
        private System.Windows.Forms.Button btn_Kaydet;
        private System.Windows.Forms.Label lbl_Aralik;
        private System.Windows.Forms.Label lbl_Sonuc;
        private System.Windows.Forms.DataGridView dgv_Son;
    }
}
