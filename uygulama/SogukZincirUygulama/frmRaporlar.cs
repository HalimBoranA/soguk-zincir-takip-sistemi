using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SogukZincirUygulama
{
    public partial class frmRaporlar : Form
    {
        public frmRaporlar()
        {
            InitializeComponent();
            Tema.Uygula(this);
            lbl_Baslik.AutoSize = false;
            lbl_Baslik.TextAlign = ContentAlignment.MiddleLeft;
        }

        private readonly string[] sorgular =
        {
            @"SELECT s.sevkiyat_id, a.plaka, sr.ad_soyad AS Surucu, COUNT(*) AS AlarmSayisi, SUM(NOT al.cozuldu_mu) AS AcikAlarm FROM alarmlar al JOIN olcumler o ON o.olcum_id=al.olcum_id JOIN sevkiyatlar s ON s.sevkiyat_id=o.sevkiyat_id JOIN araclar a ON a.arac_id=s.arac_id JOIN suruculer sr ON sr.surucu_id=s.surucu_id GROUP BY s.sevkiyat_id, a.plaka, sr.ad_soyad ORDER BY AlarmSayisi DESC, s.sevkiyat_id",
            @"select a.plaka, a.model, COUNT(al.alarm_id) as AlarmSayisi from araclar a left join sevkiyatlar s on s.arac_id=a.arac_id left join olcumler o on o.sevkiyat_id=s.sevkiyat_id left join alarmlar al on al.olcum_id = o.olcum_id group by a.arac_id,a.plaka,a.model order by AlarmSayisi desc, a.plaka",
            @"SELECT sr.ad_soyad, COUNT(*) AS Teslimat, SUM(t.alarm_sayisi=0) AS Sorunsuz, ROUND(100 * SUM(t.alarm_sayisi = 0) / COUNT(*)) AS SorunsuzYuzde FROM ( SELECT s.sevkiyat_id, s.surucu_id,COUNT(al.alarm_id) AS alarm_sayisi FROM sevkiyatlar s LEFT JOIN olcumler o ON o.sevkiyat_id=s.sevkiyat_id LEFT JOIN alarmlar al ON al.olcum_id=o.olcum_id WHERE s.durum = 'Teslim Edildi' GROUP BY s.sevkiyat_id, s.surucu_id ) t JOIN suruculer sr ON sr.surucu_id=t.surucu_id GROUP BY sr.surucu_id, sr.ad_soyad ORDER BY SorunsuzYuzde DESC,sr.ad_soyad",
            @"SELECT sn.seri_no, a.plaka,MAX(o.zaman) AS SonOlcum FROM sensorler sn JOIN araclar a ON a.arac_id=sn.arac_id LEFT JOIN olcumler o ON o.sensor_id=sn.sensor_id WHERE sn.aktif_mi=TRUE GROUP BY sn.sensor_id, sn.seri_no,a.plaka HAVING MAX(o.zaman) IS NULL OR MAX(o.zaman) < (SELECT MAX(zaman) FROM olcumler) - INTERVAL 3 DAY",
            @"select s.sevkiyat_id,s.durum,sl.alt_sinir, sl.ust_sinir, GROUP_CONCAT(u.urun_adi order by u.urun_adi SEPARATOR ', ') as Urunler from sevkiyatlar s join sevkiyat_sinirlari sl on sl.sevkiyat_id = s.sevkiyat_id join sevkiyat_urunleri su on su.sevkiyat_id=s.sevkiyat_id join urunler u on u.urun_id=su.urun_id where sl.alt_sinir > sl.ust_sinir group by s.sevkiyat_id, s.durum, sl.alt_sinir, sl.ust_sinir",
            @"select c.sehir as Cikis, v.sehir as Varis, COUNT(distinct s.sevkiyat_id) as SevkiyatSayisi, COUNT(al.alarm_id) as AlarmSayisi from sevkiyatlar s join depolar c on c.depo_id = s.cikis_depo_id join depolar v on v.depo_id=s.varis_depo_id left join olcumler o on o.sevkiyat_id = s.sevkiyat_id left join alarmlar al on al.olcum_id = o.olcum_id group by c.sehir, v.sehir order by AlarmSayisi desc,Cikis, Varis",
            @"select sevkiyat_id, mesafe_km from sevkiyatlar where mesafe_km > (select AVG(mesafe_km) from sevkiyatlar where mesafe_km > 0) order by mesafe_km desc, sevkiyat_id",
            @"select sevkiyat_id, zaman, sicaklik from ( select sevkiyat_id, zaman, sicaklik, ROW_NUMBER() OVER (PARTITION by sevkiyat_id order by zaman desc, olcum_id desc) as sira from olcumler ) t where sira = 1"
        };

        private void frmRaporlar_Load(object sender, EventArgs e)
        {
            cmb_Rapor.Items.AddRange(new object[]
            {
                "Alarmlı sevkiyatlar",
                "Araçlara göre alarmlar",
                "Sürücülerin sorunsuz teslim yüzdesi",
                "Veri göndermeyen sensörler",
                "Birlikte taşınamayacak ürünler",
                "Güzergâh raporu",
                "Ortalamadan uzun sevkiyatlar",
                "Her sevkiyatın son ölçümü"
            });
            cmb_Rapor.SelectedIndex = 0;
        }

        private void cmb_Rapor_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                dgv_Rapor.DataSource = Veri.Tablo(sorgular[cmb_Rapor.SelectedIndex]);
            }
            catch (Exception hata)
            {
                frmMesaj.Goster("Veritabanı hatası: " + hata.Message);
            }
        }
    }
}
