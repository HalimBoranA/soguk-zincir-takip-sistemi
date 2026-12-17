using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SogukZincirUygulama
{
    public partial class frmAnaMenu : Form
    {
        public frmAnaMenu()
        {
            InitializeComponent();
            Tema.Uygula(this);
            lbl_Baslik.AutoSize = false;
            lbl_Baslik.TextAlign = ContentAlignment.MiddleLeft;
        }

        private Form sayfa;

        private void frmAnaMenu_Load(object sender, EventArgs e)
        {
            SayfaAc(new frmGenel(), btn_Genel);
        }

        private void SayfaAc(Form yeni, Button secili)
        {
            if (sayfa != null)
            {
                pnl_Icerik.Controls.Remove(sayfa);
                sayfa.Dispose();
            }

            foreach (Button dugme in new[] { btn_Genel, btn_Sevkiyatlar, btn_Olcum, btn_Alarmlar, btn_Raporlar })
            {
                dugme.BackColor = dugme == secili ? Color.FromArgb(38, 40, 38) : BackColor;
            }

            sayfa = yeni;
            yeni.TopLevel = false;
            yeni.FormBorderStyle = FormBorderStyle.None;
            yeni.MinimumSize = Size.Empty;
            yeni.Dock = DockStyle.Fill;
            pnl_Icerik.Controls.Add(yeni);
            yeni.Show();
        }

        private void btn_Genel_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmGenel(), btn_Genel);
        }

        private void btn_Sevkiyatlar_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmSevkiyatlar(), btn_Sevkiyatlar);
        }

        private void btn_Olcum_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmOlcum(), btn_Olcum);
        }

        private void btn_Alarmlar_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmAlarmlar(), btn_Alarmlar);
        }

        private void btn_Raporlar_Click(object sender, EventArgs e)
        {
            SayfaAc(new frmRaporlar(), btn_Raporlar);
        }

        private void btn_Cikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
