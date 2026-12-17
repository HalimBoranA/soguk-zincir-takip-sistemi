using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SogukZincirUygulama
{
    public partial class frmMesaj : Form
    {
        public frmMesaj()
        {
            InitializeComponent();
            Tema.Uygula(this);
            lbl_Baslik.AutoSize = false;
            lbl_Baslik.TextAlign = ContentAlignment.MiddleLeft;
        }

        public static void Goster(string mesaj)
        {
            using (frmMesaj pencere = new frmMesaj())
            {
                pencere.lbl_Mesaj.Text = mesaj;
                pencere.ShowDialog();
            }
        }

        private void frmMesaj_Load(object sender, EventArgs e)
        {
            ActiveControl = btn_Tamam;
        }

        private void btn_Tamam_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
