using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SogukZincirUygulama
{
    public partial class frmGenel : Form
    {
        public frmGenel()
        {
            InitializeComponent();
            Tema.Uygula(this);
            lbl_Baslik.AutoSize = false;
            lbl_Baslik.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void frmGenel_Load(object sender, EventArgs e)
        {
            try
            {
                lbl_Toplam.Text = Veri.Deger("SELECT COUNT(*) FROM sevkiyatlar").ToString();
                lbl_Yolda.Text = Veri.Deger("SELECT COUNT(*) FROM sevkiyatlar WHERE durum = 'Yolda'").ToString();
                lbl_Alarm.Text = Veri.Deger("SELECT COUNT(*) FROM alarmlar WHERE cozuldu_mu = FALSE").ToString();
                lbl_Sensor.Text = Veri.Deger("SELECT COUNT(*) FROM sensorler WHERE aktif_mi = TRUE").ToString();
                lbl_Yolda.ForeColor = Color.FromArgb(62, 180, 100);
                if (lbl_Alarm.Text != "0")
                {
                    lbl_Alarm.ForeColor = Color.FromArgb(230, 100, 100);
                }

                dgv_Son.DataSource = Veri.Tablo(
                    "SELECT o.zaman AS `Zaman`, o.sevkiyat_id AS `Sevkiyat`, al.alarm_turu AS `Tür`, "
                    + "al.aciklama AS `Açıklama`, IF(al.cozuldu_mu, 'Çözüldü', 'Açık') AS `Durum` "
                    + "FROM alarmlar al JOIN olcumler o ON o.olcum_id = al.olcum_id ORDER BY o.zaman DESC LIMIT 8");
                dgv_Son.Columns["Açıklama"].FillWeight = 250;
            }
            catch (Exception hata)
            {
                frmMesaj.Goster("Veritabanı hatası: " + hata.Message);
            }
        }
    }
}
