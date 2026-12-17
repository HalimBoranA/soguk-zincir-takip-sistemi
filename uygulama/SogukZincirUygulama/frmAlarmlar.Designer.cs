namespace SogukZincirUygulama
{
    partial class frmAlarmlar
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
            this.chk_Acik = new System.Windows.Forms.CheckBox();
            this.dgv_Alarm = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Alarm)).BeginInit();
            this.btn_Coz = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Location = new System.Drawing.Point(14, 8);
            this.lbl_Baslik.Size = new System.Drawing.Size(932, 52);
            this.lbl_Baslik.TabIndex = 0;
            this.lbl_Baslik.Text = "Alarmlar";
            this.lbl_Baslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Baslik.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.lbl_Baslik.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.chk_Acik.Name = "chk_Acik";
            this.chk_Acik.Location = new System.Drawing.Point(20, 74);
            this.chk_Acik.Size = new System.Drawing.Size(260, 24);
            this.chk_Acik.TabIndex = 1;
            this.chk_Acik.Text = "Sadece açık alarmlar";
            this.chk_Acik.Checked = true;
            this.chk_Acik.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_Acik.CheckedChanged += new System.EventHandler(this.chk_Acik_CheckedChanged);
            this.dgv_Alarm.Name = "dgv_Alarm";
            this.dgv_Alarm.Location = new System.Drawing.Point(20, 106);
            this.dgv_Alarm.Size = new System.Drawing.Size(920, 360);
            this.dgv_Alarm.TabIndex = 2;
            this.dgv_Alarm.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.dgv_Alarm.AllowUserToAddRows = false;
            this.dgv_Alarm.AllowUserToDeleteRows = false;
            this.dgv_Alarm.AllowUserToResizeRows = false;
            this.dgv_Alarm.ReadOnly = true;
            this.dgv_Alarm.RowHeadersVisible = false;
            this.dgv_Alarm.MultiSelect = false;
            this.dgv_Alarm.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Alarm.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Alarm.BackgroundColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Alarm.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Alarm.RowTemplate.Height = 30;
            this.dgv_Alarm.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.dgv_Alarm.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.dgv_Alarm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Alarm.GridColor = System.Drawing.Color.FromArgb(42, 44, 42);
            this.dgv_Alarm.EnableHeadersVisualStyles = false;
            this.dgv_Alarm.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Alarm.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(146, 150, 146);
            this.dgv_Alarm.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(24, 25, 24);
            this.dgv_Alarm.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgv_Alarm.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_Alarm.ColumnHeadersHeight = 32;
            this.dgv_Alarm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Alarm.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(38, 40, 38);
            this.dgv_Alarm.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.btn_Coz.Name = "btn_Coz";
            this.btn_Coz.Location = new System.Drawing.Point(740, 480);
            this.btn_Coz.Size = new System.Drawing.Size(200, 42);
            this.btn_Coz.TabIndex = 3;
            this.btn_Coz.Text = "Çözüldü İşaretle";
            this.btn_Coz.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Coz.BackColor = System.Drawing.Color.FromArgb(62, 180, 100);
            this.btn_Coz.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.btn_Coz.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btn_Coz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Coz.FlatAppearance.BorderSize = 0;
            this.btn_Coz.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Coz.UseVisualStyleBackColor = false;
            this.btn_Coz.Click += new System.EventHandler(this.btn_Coz_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BackColor = System.Drawing.Color.FromArgb(14, 15, 14);
            this.ForeColor = System.Drawing.Color.FromArgb(236, 237, 236);
            this.Controls.Add(this.lbl_Baslik);
            this.Controls.Add(this.chk_Acik);
            this.Controls.Add(this.dgv_Alarm);
            this.Controls.Add(this.btn_Coz);
            this.Name = "frmAlarmlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soğuk Zincir - Alarmlar";
            this.MinimumSize = new System.Drawing.Size(960, 540);
            this.Load += new System.EventHandler(this.frmAlarmlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Alarm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.CheckBox chk_Acik;
        private System.Windows.Forms.DataGridView dgv_Alarm;
        private System.Windows.Forms.Button btn_Coz;
    }
}
