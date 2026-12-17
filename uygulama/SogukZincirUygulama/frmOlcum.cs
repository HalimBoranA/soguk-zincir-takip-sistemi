using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SogukZincirUygulama
{
    public partial class frmOlcum : Form
    {
        public frmOlcum()
        {
            InitializeComponent();
            Tema.Uygula(this);
            lbl_Baslik.AutoSize = false;
            lbl_Baslik.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void frmOlcum_Load(object sender, EventArgs e)
        {
            txt_Zaman.Text = DateTime.Now.ToString("ddMMyyyyHHmm");

            try
            {
                cmb_Sevkiyat.DisplayMember = "ad";
                cmb_Sevkiyat.ValueMember = "sevkiyat_id";
                cmb_Sevkiyat.DataSource = Veri.Tablo(
                    "SELECT s.sevkiyat_id, CONCAT(s.sevkiyat_id, ' - ', a.plaka, ' (', s.durum, ')') AS ad "
                    + "FROM sevkiyatlar s JOIN araclar a ON a.arac_id = s.arac_id "
                    + "ORDER BY s.durum = 'Yolda' DESC, s.sevkiyat_id");
            }
            catch (Exception hata)
            {
                frmMesaj.Goster("Veritabanı hatası: " + hata.Message);
            }
        }

        private void cmb_Sevkiyat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cmb_Sevkiyat.SelectedValue is int))
            {
                return;
            }

            int no = (int)cmb_Sevkiyat.SelectedValue;

            cmb_Sensor.DisplayMember = "seri_no";
            cmb_Sensor.ValueMember = "sensor_id";
            cmb_Sensor.DataSource = Veri.Tablo(
                "SELECT sn.sensor_id, sn.seri_no FROM sensorler sn "
                + "JOIN sevkiyatlar s ON s.arac_id = sn.arac_id "
                + "WHERE s.sevkiyat_id = @no AND sn.aktif_mi = TRUE",
                new MySqlParameter("@no", no));

            DataTable sinir = Veri.Tablo(
                "SELECT alt_sinir, ust_sinir FROM sevkiyat_sinirlari WHERE sevkiyat_id = @no",
                new MySqlParameter("@no", no));

            if (sinir.Rows.Count == 0)
            {
                lbl_Aralik.Text = "Bu sevkiyatta ürün yok.";
            }
            else
            {
                lbl_Aralik.Text = "İzin verilen aralık\r\n" + sinir.Rows[0]["alt_sinir"] + " °C  ile  "
                    + sinir.Rows[0]["ust_sinir"] + " °C";
            }

            lbl_Sonuc.Text = "";
            Listele(no);
        }

        private void Listele(int no)
        {
            dgv_Son.DataSource = Veri.Tablo(
                "SELECT o.zaman AS `Zaman`, sn.seri_no AS `Sensör`, o.sicaklik AS `Sıcaklık`, "
                + "IFNULL(al.alarm_turu, 'Normal') AS `Sonuç` "
                + "FROM olcumler o "
                + "JOIN sensorler sn ON sn.sensor_id = o.sensor_id "
                + "LEFT JOIN alarmlar al ON al.olcum_id = o.olcum_id "
                + "WHERE o.sevkiyat_id = @no ORDER BY o.zaman DESC, o.olcum_id DESC",
                new MySqlParameter("@no", no));
        }

        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            if (cmb_Sevkiyat.SelectedValue == null || cmb_Sensor.SelectedValue == null)
            {
                frmMesaj.Goster("Sevkiyat ve sensör seçiniz.");
                return;
            }

            int no = (int)cmb_Sevkiyat.SelectedValue;

            DateTime zaman;
            if (!DateTime.TryParseExact(txt_Zaman.Text, "dd.MM.yyyy HH:mm", new System.Globalization.CultureInfo("tr-TR"),
                System.Globalization.DateTimeStyles.None, out zaman))
            {
                frmMesaj.Goster("Ölçüm zamanını gün.ay.yıl saat:dakika olarak giriniz.");
                return;
            }

            try
            {
                long olcumNo = Veri.Ekle(
                    "INSERT INTO olcumler (sensor_id, sevkiyat_id, zaman, sicaklik) VALUES (@sensor, @no, @zaman, @sicaklik)",
                    new MySqlParameter("@sensor", cmb_Sensor.SelectedValue),
                    new MySqlParameter("@no", no),
                    new MySqlParameter("@zaman", zaman.ToString("yyyy-MM-dd HH:mm:00")),
                    new MySqlParameter("@sicaklik", num_Sicaklik.Value));

                object alarm = Veri.Deger(
                    "SELECT CONCAT(alarm_turu, '\n', aciklama) FROM alarmlar WHERE olcum_id = @id",
                    new MySqlParameter("@id", olcumNo));

                if (alarm == null)
                {
                    lbl_Sonuc.ForeColor = Color.FromArgb(62, 180, 100);
                    lbl_Sonuc.Text = "Kaydedildi. Sıcaklık normal.";
                }
                else
                {
                    lbl_Sonuc.ForeColor = Color.FromArgb(230, 100, 100);
                    lbl_Sonuc.Text = "ALARM OLUŞTU\r\n" + alarm;
                }

                Listele(no);
            }
            catch (MySqlException hata)
            {
                if (hata.Number == 1062)
                {
                    frmMesaj.Goster("Bu sensörün bu dakikada zaten bir ölçümü var.");
                }
                else
                {
                    frmMesaj.Goster("Kaydedilemedi: " + hata.Message);
                }
            }
        }
    }
}
