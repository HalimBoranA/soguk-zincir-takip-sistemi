-- 5. adım: rapor ekranları için karmaşık sorgular

SET NAMES utf8mb4;
USE soguk_zincir;

-- R1. Sıcaklık sınırı aşılan sevkiyatlar: kaç alarm var, kaçı hâlâ açık?
SELECT s.sevkiyat_id, a.plaka, sr.ad_soyad AS Surucu,
       COUNT(*)               AS AlarmSayisi,
       SUM(NOT al.cozuldu_mu) AS AcikAlarm
FROM alarmlar al
JOIN olcumler o    ON o.olcum_id    = al.olcum_id
JOIN sevkiyatlar s ON s.sevkiyat_id = o.sevkiyat_id
JOIN araclar a     ON a.arac_id     = s.arac_id
JOIN suruculer sr  ON sr.surucu_id  = s.surucu_id
GROUP BY s.sevkiyat_id, a.plaka, sr.ad_soyad
ORDER BY AlarmSayisi DESC, s.sevkiyat_id;

-- R2. Araçlara göre alarm sayısı. LEFT JOIN sayesinde alarmsız araçlar 0 ile görünür.
SELECT a.plaka, a.model, COUNT(al.alarm_id) AS AlarmSayisi
FROM araclar a
LEFT JOIN sevkiyatlar s ON s.arac_id     = a.arac_id
LEFT JOIN olcumler o    ON o.sevkiyat_id = s.sevkiyat_id
LEFT JOIN alarmlar al   ON al.olcum_id   = o.olcum_id
GROUP BY a.arac_id, a.plaka, a.model
ORDER BY AlarmSayisi DESC, a.plaka;

-- R3. Sürücülere göre sorunsuz teslim yüzdesi.
-- İçteki sorgu her teslimatın alarm sayısını, dıştaki sorgu sürücünün yüzdesini bulur.
SELECT sr.ad_soyad,
       COUNT(*)                                    AS Teslimat,
       SUM(t.alarm_sayisi = 0)                     AS Sorunsuz,
       ROUND(100 * SUM(t.alarm_sayisi = 0) / COUNT(*)) AS SorunsuzYuzde
FROM (
    SELECT s.sevkiyat_id, s.surucu_id, COUNT(al.alarm_id) AS alarm_sayisi
    FROM sevkiyatlar s
    LEFT JOIN olcumler o  ON o.sevkiyat_id = s.sevkiyat_id
    LEFT JOIN alarmlar al ON al.olcum_id   = o.olcum_id
    WHERE s.durum = 'Teslim Edildi'
    GROUP BY s.sevkiyat_id, s.surucu_id
) t
JOIN suruculer sr ON sr.surucu_id = t.surucu_id
GROUP BY sr.surucu_id, sr.ad_soyad
ORDER BY SorunsuzYuzde DESC, sr.ad_soyad;

-- R4. Aktif olduğu hâlde hiç veri göndermeyen veya
-- sistemdeki son ölçümden 3 gün önce susmuş sensörler.
SELECT sn.seri_no, a.plaka, MAX(o.zaman) AS SonOlcum
FROM sensorler sn
JOIN araclar a       ON a.arac_id   = sn.arac_id
LEFT JOIN olcumler o ON o.sensor_id = sn.sensor_id
WHERE sn.aktif_mi = TRUE
GROUP BY sn.sensor_id, sn.seri_no, a.plaka
HAVING MAX(o.zaman) IS NULL
    OR MAX(o.zaman) < (SELECT MAX(zaman) FROM olcumler) - INTERVAL 3 DAY;

-- R5. Birlikte taşınamayacak ürünler: ortak sıcaklık aralığı olmayan sevkiyatlar.
SELECT s.sevkiyat_id, s.durum, sl.alt_sinir, sl.ust_sinir,
       GROUP_CONCAT(u.urun_adi ORDER BY u.urun_adi SEPARATOR ', ') AS Urunler
FROM sevkiyatlar s
JOIN sevkiyat_sinirlari sl ON sl.sevkiyat_id = s.sevkiyat_id
JOIN sevkiyat_urunleri su  ON su.sevkiyat_id = s.sevkiyat_id
JOIN urunler u             ON u.urun_id      = su.urun_id
WHERE sl.alt_sinir > sl.ust_sinir
GROUP BY s.sevkiyat_id, s.durum, sl.alt_sinir, sl.ust_sinir;

-- R6. Güzergâhlara göre sevkiyat ve alarm sayısı (depolar tablosuna iki kez bağlanır).
SELECT c.sehir AS Cikis, v.sehir AS Varis,
       COUNT(DISTINCT s.sevkiyat_id) AS SevkiyatSayisi,
       COUNT(al.alarm_id)            AS AlarmSayisi
FROM sevkiyatlar s
JOIN depolar c        ON c.depo_id     = s.cikis_depo_id
JOIN depolar v        ON v.depo_id     = s.varis_depo_id
LEFT JOIN olcumler o  ON o.sevkiyat_id = s.sevkiyat_id
LEFT JOIN alarmlar al ON al.olcum_id   = o.olcum_id
GROUP BY c.sehir, v.sehir
ORDER BY AlarmSayisi DESC, Cikis, Varis;

-- R7. Ortalamadan uzun sevkiyatlar (alt sorgu; henüz yola çıkmayanlar sayılmaz).
SELECT sevkiyat_id, mesafe_km
FROM sevkiyatlar
WHERE mesafe_km > (SELECT AVG(mesafe_km) FROM sevkiyatlar WHERE mesafe_km > 0)
ORDER BY mesafe_km DESC, sevkiyat_id;

-- R8. Her sevkiyatın en son ölçümü.
-- ROW_NUMBER her sevkiyatın ölçümlerini yeniden eskiye numaralar, 1 numara en sonuncudur.
SELECT sevkiyat_id, zaman, sicaklik
FROM (
    SELECT sevkiyat_id, zaman, sicaklik,
           ROW_NUMBER() OVER (PARTITION BY sevkiyat_id ORDER BY zaman DESC, olcum_id DESC) AS sira
    FROM olcumler
) t
WHERE sira = 1;
