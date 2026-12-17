using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SogukZincirUygulama
{
    public partial class frmGiris : Form
    {
        public frmGiris()
        {
            InitializeComponent();
            Tema.Uygula(this);
            lbl_Baslik.AutoSize = false;
            lbl_Baslik.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void frmGiris_Load(object sender, EventArgs e)
        {
            ActiveControl = txt_Sifre;
        }

        private void btn_Baglan_Click(object sender, EventArgs e)
        {
            uint port;
            if (!uint.TryParse(txt_Port.Text, out port))
            {
                frmMesaj.Goster("Port sayı olmalıdır.");
                return;
            }

            Veri.BaglantiAyarla(txt_Sunucu.Text, port, txt_Kullanici.Text, txt_Sifre.Text);

            try
            {
                Veri.Deger("SELECT COUNT(*) FROM sevkiyatlar");
            }
            catch (Exception hata)
            {
                frmMesaj.Goster("Bağlanılamadı: " + hata.Message);
                return;
            }

            Hide();
            frmAnaMenu menu = new frmAnaMenu();
            menu.ShowDialog();
            Close();
        }
    }
}
