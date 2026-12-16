SET NAMES utf8mb4;
USE soguk_zincir;

SELECT * FROM urunler;

SELECT urun_adi, birim FROM urunler;

SELECT depo_adi, sehir FROM depolar WHERE sehir = 'İstanbul';

SELECT sevkiyat_id, mesafe_km FROM sevkiyatlar WHERE mesafe_km > 450;

SELECT olcum_id, sevkiyat_id, sicaklik FROM olcumler WHERE sicaklik < 0;

SELECT sevkiyat_id, durum, mesafe_km
FROM sevkiyatlar
WHERE durum = 'Teslim Edildi' AND mesafe_km > 450;

SELECT sevkiyat_id, durum
FROM sevkiyatlar
WHERE durum = 'Yolda' OR durum = 'Hazırlanıyor';

SELECT ad_soyad, depo_id FROM suruculer WHERE depo_id <> 1 OR depo_id IS NULL;

SELECT sevkiyat_id, zaman, sicaklik FROM olcumler ORDER BY sicaklik ASC;

SELECT sevkiyat_id, mesafe_km FROM sevkiyatlar ORDER BY mesafe_km DESC;

SELECT COUNT(*) FROM sevkiyatlar;

SELECT SUM(mesafe_km) FROM sevkiyatlar;

SELECT AVG(TIMESTAMPDIFF(YEAR, dogum_tarihi, CURDATE())) FROM suruculer;

SELECT MIN(sicaklik), MAX(sicaklik) FROM olcumler;

SELECT sehir, COUNT(*) FROM depolar GROUP BY sehir;

SELECT surucu_id, SUM(mesafe_km) FROM sevkiyatlar GROUP BY surucu_id;

SELECT surucu_id, SUM(mesafe_km)
FROM sevkiyatlar
WHERE durum = 'Teslim Edildi'
GROUP BY surucu_id
HAVING SUM(mesafe_km) > 500;

SELECT tur_adi      AS 'Ürün Türü',
       min_sicaklik AS 'En Düşük Sıcaklık',
       max_sicaklik AS 'En Yüksek Sıcaklık'
FROM urun_turleri;

SELECT sevkiyat_id, yakit_litre, mesafe_km,
       ROUND(yakit_litre * 100 / NULLIF(mesafe_km, 0), 1) AS YakitTuketimi
FROM sevkiyatlar;

SELECT olcum_id, sicaklik FROM olcumler WHERE sicaklik BETWEEN 2 AND 5;

SELECT depo_adi, sehir FROM depolar WHERE sehir IN ('Ankara', 'İzmir', 'Bursa');

SELECT sevkiyat_id, zaman, sicaklik FROM olcumler ORDER BY sicaklik DESC LIMIT 5;

SELECT DISTINCT sehir FROM depolar;

SELECT ad_soyad FROM suruculer WHERE ad_soyad LIKE 'A%';

SELECT urun_adi FROM urunler WHERE urun_adi LIKE '%Aşısı';

SELECT urun_adi FROM urunler WHERE urun_adi LIKE '%süt%';

SELECT DISTINCT sehir FROM depolar WHERE sehir NOT LIKE '%a';

SELECT s.ad_soyad, d.depo_adi
FROM suruculer s
INNER JOIN depolar d ON d.depo_id = s.depo_id;

SELECT s.ad_soyad, d.depo_adi
FROM suruculer s
LEFT JOIN depolar d ON d.depo_id = s.depo_id;

SELECT s.ad_soyad, d.depo_adi
FROM suruculer s
RIGHT JOIN depolar d ON d.depo_id = s.depo_id;
