namespace SogukZincirUygulama
{
    partial class frmGenel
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
            this.pnl_Toplam = new System.Windows.Forms.Panel();
            this.lbl_ToplamAd = new System.Windows.Forms.Label();
            this.lbl_Toplam = new System.Windows.Forms.Label();
            this.pnl_Yolda = new System.Windows.Forms.Panel();
            this.lbl_YoldaAd = new System.Windows.Forms.Label();
            this.lbl_Yolda = new System.Windows.Forms.Label();
            this.pnl_Alarm = new System.Windows.Forms.Panel();
            this.lbl_AlarmAd = new System.Windows.Forms.Label();
            this.lbl_Alarm = new System.Windows.Forms.Label();
            this.pnl_Sensor = new System.Windows.Forms.Panel();
            this.lbl_SensorAd = new System.Windows.Forms.Label();
            this.lbl_Sensor = new System.Windows.Forms.Label();
            this.lbl_Son = new System.Windows.Forms.Label();
            this.dgv_Son = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Son)).BeginInit();
            this.SuspendLayout();
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Location = new System.Drawing.Point(14, 8);
            this.lbl_Baslik.Size = new System.Drawing.Size(932, 52);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Ana Menü";
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Baslik.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.pnl_Toplam.Name = "pnl_Toplam";
            this.pnl_Toplam.Location = new System.Drawing.Point(20, 70);
            this.pnl_Toplam.Size = new System.Drawing.Size(455, 84);
            this.pnl_Toplam.TabIndex = 1;
            this.pnl_Toplam.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_ToplamAd.Name = "lbl_ToplamAd";
            this.lbl_ToplamAd.Location = new System.Drawing.Point(16, 14);
            this.lbl_ToplamAd.Size = new System.Drawing.Size(420, 20);
            this.lbl_ToplamAd.TabIndex = 2;
            this.lbl_ToplamAd.Text = "Toplam sevkiyat";
            this.lbl_ToplamAd.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_ToplamAd.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.lbl_Toplam.Name = "lbl_Toplam";
            this.lbl_Toplam.Location = new System.Drawing.Point(16, 40);
            this.lbl_Toplam.Size = new System.Drawing.Size(420, 30);
            this.lbl_Toplam.TabIndex = 3;
            this.lbl_Toplam.Text = "";
            this.lbl_Toplam.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Toplam.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.pnl_Yolda.Name = "pnl_Yolda";
            this.pnl_Yolda.Location = new System.Drawing.Point(485, 70);
            this.pnl_Yolda.Size = new System.Drawing.Size(455, 84);
            this.pnl_Yolda.TabIndex = 4;
            this.pnl_Yolda.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_YoldaAd.Name = "lbl_YoldaAd";
            this.lbl_YoldaAd.Location = new System.Drawing.Point(16, 14);
            this.lbl_YoldaAd.Size = new System.Drawing.Size(420, 20);
            this.lbl_YoldaAd.TabIndex = 5;
            this.lbl_YoldaAd.Text = "Yolda";
            this.lbl_YoldaAd.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_YoldaAd.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.lbl_Yolda.Name = "lbl_Yolda";
            this.lbl_Yolda.Location = new System.Drawing.Point(16, 40);
            this.lbl_Yolda.Size = new System.Drawing.Size(420, 30);
            this.lbl_Yolda.TabIndex = 6;
            this.lbl_Yolda.Text = "";
            this.lbl_Yolda.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Yolda.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.pnl_Alarm.Name = "pnl_Alarm";
            this.pnl_Alarm.Location = new System.Drawing.Point(20, 164);
            this.pnl_Alarm.Size = new System.Drawing.Size(455, 84);
            this.pnl_Alarm.TabIndex = 7;
            this.pnl_Alarm.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_AlarmAd.Name = "lbl_AlarmAd";
            this.lbl_AlarmAd.Location = new System.Drawing.Point(16, 14);
            this.lbl_AlarmAd.Size = new System.Drawing.Size(420, 20);
            this.lbl_AlarmAd.TabIndex = 8;
            this.lbl_AlarmAd.Text = "Açık alarm";
            this.lbl_AlarmAd.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_AlarmAd.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.lbl_Alarm.Name = "lbl_Alarm";
            this.lbl_Alarm.Location = new System.Drawing.Point(16, 40);
            this.lbl_Alarm.Size = new System.Drawing.Size(420, 30);
            this.lbl_Alarm.TabIndex = 9;
            this.lbl_Alarm.Text = "";
            this.lbl_Alarm.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Alarm.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.pnl_Sensor.Name = "pnl_Sensor";
            this.pnl_Sensor.Location = new System.Drawing.Point(485, 164);
            this.pnl_Sensor.Size = new System.Drawing.Size(455, 84);
            this.pnl_Sensor.TabIndex = 10;
            this.pnl_Sensor.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_SensorAd.Name = "lbl_SensorAd";
            this.lbl_SensorAd.Location = new System.Drawing.Point(16, 14);
            this.lbl_SensorAd.Size = new System.Drawing.Size(420, 20);
            this.lbl_SensorAd.TabIndex = 11;
            this.lbl_SensorAd.Text = "Aktif sensör";
            this.lbl_SensorAd.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_SensorAd.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.lbl_Sensor.Name = "lbl_Sensor";
            this.lbl_Sensor.Location = new System.Drawing.Point(16, 40);
            this.lbl_Sensor.Size = new System.Drawing.Size(420, 30);
            this.lbl_Sensor.TabIndex = 12;
            this.lbl_Sensor.Text = "";
            this.lbl_Sensor.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Sensor.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.lbl_Son.Name = "lbl_Son";
            this.lbl_Son.Location = new System.Drawing.Point(20, 270);
            this.lbl_Son.Size = new System.Drawing.Size(400, 24);
            this.lbl_Son.TabIndex = 13;
            this.lbl_Son.Text = "Son alarmlar";
            this.lbl_Son.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dgv_Son.Name = "dgv_Son";
            this.dgv_Son.Location = new System.Drawing.Point(20, 300);
            this.dgv_Son.Size = new System.Drawing.Size(920, 300);
            this.dgv_Son.TabIndex = 14;
            this.dgv_Son.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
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
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.Controls.Add(this.lbl_Baslik);
            this.Controls.Add(this.pnl_Toplam);
            this.pnl_Toplam.Controls.Add(this.lbl_ToplamAd);
            this.pnl_Toplam.Controls.Add(this.lbl_Toplam);
            this.Controls.Add(this.pnl_Yolda);
            this.pnl_Yolda.Controls.Add(this.lbl_YoldaAd);
            this.pnl_Yolda.Controls.Add(this.lbl_Yolda);
            this.Controls.Add(this.pnl_Alarm);
            this.pnl_Alarm.Controls.Add(this.lbl_AlarmAd);
            this.pnl_Alarm.Controls.Add(this.lbl_Alarm);
            this.Controls.Add(this.pnl_Sensor);
            this.pnl_Sensor.Controls.Add(this.lbl_SensorAd);
            this.pnl_Sensor.Controls.Add(this.lbl_Sensor);
            this.Controls.Add(this.lbl_Son);
            this.Controls.Add(this.dgv_Son);
            this.Name = "frmGenel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Menü";
            this.MinimumSize = new System.Drawing.Size(960, 620);
            this.Load += new System.EventHandler(this.frmGenel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Son)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.Panel pnl_Toplam;
        private System.Windows.Forms.Label lbl_ToplamAd;
        private System.Windows.Forms.Label lbl_Toplam;
        private System.Windows.Forms.Panel pnl_Yolda;
        private System.Windows.Forms.Label lbl_YoldaAd;
        private System.Windows.Forms.Label lbl_Yolda;
        private System.Windows.Forms.Panel pnl_Alarm;
        private System.Windows.Forms.Label lbl_AlarmAd;
        private System.Windows.Forms.Label lbl_Alarm;
        private System.Windows.Forms.Panel pnl_Sensor;
        private System.Windows.Forms.Label lbl_SensorAd;
        private System.Windows.Forms.Label lbl_Sensor;
        private System.Windows.Forms.Label lbl_Son;
        private System.Windows.Forms.DataGridView dgv_Son;
    }
}
