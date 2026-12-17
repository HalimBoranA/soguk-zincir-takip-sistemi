using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SogukZincirUygulama
{
    public partial class frmAlarmlar : Form
    {
        public frmAlarmlar()
        {
            InitializeComponent();
            Tema.Uygula(this);
            lbl_Baslik.AutoSize = false;
            lbl_Baslik.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void frmAlarmlar_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void chk_Acik_CheckedChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                string sorgu = "SELECT al.alarm_id AS `No`, o.sevkiyat_id AS `Sevkiyat`, o.zaman AS `Zaman`, "
                    + "al.alarm_turu AS `Tür`, al.aciklama AS `Açıklama`, "
                    + "IF(al.cozuldu_mu, 'Çözüldü', 'Açık') AS `Durum` "
                    + "FROM alarmlar al JOIN olcumler o ON o.olcum_id = al.olcum_id ";
                if (chk_Acik.Checked)
                {
                    sorgu += "WHERE al.cozuldu_mu = FALSE ";
                }
                dgv_Alarm.DataSource = Veri.Tablo(sorgu + "ORDER BY o.zaman DESC");
                dgv_Alarm.Columns["Açıklama"].FillWeight = 250;
            }
            catch (Exception hata)
            {
                frmMesaj.Goster("Veritabanı hatası: " + hata.Message);
            }
        }

        private void btn_Coz_Click(object sender, EventArgs e)
        {
            if (dgv_Alarm.CurrentRow == null)
            {
                frmMesaj.Goster("Listeden bir alarm seçiniz.");
                return;
            }

            Veri.Calistir("UPDATE alarmlar SET cozuldu_mu = TRUE WHERE alarm_id = @id",
                new MySqlParameter("@id", dgv_Alarm.CurrentRow.Cells["No"].Value));
            Listele();
        }
    }
}
