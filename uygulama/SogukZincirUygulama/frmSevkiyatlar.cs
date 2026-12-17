using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SogukZincirUygulama
{
    public partial class frmSevkiyatlar : Form
    {
        public frmSevkiyatlar()
        {
            InitializeComponent();
            Tema.Uygula(this);
            lbl_Baslik.AutoSize = false;
            lbl_Baslik.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void frmSevkiyatlar_Load(object sender, EventArgs e)
        {
            try
            {
                dgv_Sevkiyat.DataSource = Veri.Tablo(
                    "SELECT s.sevkiyat_id AS `No`, a.plaka AS `Plaka`, sr.ad_soyad AS `Sürücü`, "
                    + "CONCAT(c.sehir, ' - ', v.sehir) AS `Güzergâh`, s.cikis_zamani AS `Çıkış`, s.durum AS `Durum`, "
                    + "(SELECT COUNT(*) FROM alarmlar al JOIN olcumler o ON o.olcum_id = al.olcum_id "
                    + "WHERE o.sevkiyat_id = s.sevkiyat_id) AS `Alarm` "
                    + "FROM sevkiyatlar s "
                    + "JOIN araclar a ON a.arac_id = s.arac_id "
                    + "JOIN suruculer sr ON sr.surucu_id = s.surucu_id "
                    + "JOIN depolar c ON c.depo_id = s.cikis_depo_id "
                    + "JOIN depolar v ON v.depo_id = s.varis_depo_id "
                    + "ORDER BY s.sevkiyat_id");
            }
            catch (Exception hata)
            {
                frmMesaj.Goster("Veritabanı hatası: " + hata.Message);
            }
        }

        private void dgv_Sevkiyat_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_Sevkiyat.CurrentRow == null)
            {
                return;
            }

            object no = dgv_Sevkiyat.CurrentRow.Cells["No"].Value;
            lbl_Detay.Text = no + " numaralı sevkiyatın sıcaklık ölçümleri";
            dgv_Olcum.DataSource = Veri.Tablo(
                "SELECT o.zaman AS `Zaman`, sn.seri_no AS `Sensör`, o.sicaklik AS `Sıcaklık`, "
                + "IFNULL(al.alarm_turu, 'Normal') AS `Sonuç` "
                + "FROM olcumler o "
                + "JOIN sensorler sn ON sn.sensor_id = o.sensor_id "
                + "LEFT JOIN alarmlar al ON al.olcum_id = o.olcum_id "
                + "WHERE o.sevkiyat_id = @no ORDER BY o.zaman, sn.seri_no",
                new MySqlParameter("@no", no));
        }
    }
}
