-- 2. adım: görünüm (view) ve tetikleyiciler (trigger)
-- Örnek verilerden ÖNCE çalıştırılmalıdır, çünkü alarmları trigger oluşturur.

SET NAMES utf8mb4;
USE soguk_zincir;

-- Her sevkiyatın izin verilen sıcaklık aralığı.
-- Birden fazla ürün türü varsa hepsine uyan ortak aralık alınır:
-- alt sınırların en büyüğü, üst sınırların en küçüğü.
CREATE OR REPLACE VIEW sevkiyat_sinirlari AS
SELECT su.sevkiyat_id,
       MAX(t.min_sicaklik) AS alt_sinir,
       MIN(t.max_sicaklik) AS ust_sinir
FROM sevkiyat_urunleri su
JOIN urunler u      ON u.urun_id = su.urun_id
JOIN urun_turleri t ON t.tur_id  = u.tur_id
GROUP BY su.sevkiyat_id;

DROP TRIGGER IF EXISTS olcumler_before_insert;
DROP TRIGGER IF EXISTS olcumler_after_insert;

DELIMITER //

-- Sensör, sevkiyatı taşıyan araca takılı değilse ölçümü reddeder.
CREATE TRIGGER olcumler_before_insert
BEFORE INSERT ON olcumler
FOR EACH ROW
BEGIN
    DECLARE sensor_araci   INT;
    DECLARE sevkiyat_araci INT;

    SELECT arac_id INTO sensor_araci   FROM sensorler   WHERE sensor_id   = NEW.sensor_id;
    SELECT arac_id INTO sevkiyat_araci FROM sevkiyatlar WHERE sevkiyat_id = NEW.sevkiyat_id;

    IF sensor_araci <> sevkiyat_araci THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Sensör bu sevkiyatın aracına ait değil.';
    END IF;
END//

-- Ölçüm izin verilen aralığın dışındaysa otomatik alarm oluşturur.
CREATE TRIGGER olcumler_after_insert
AFTER INSERT ON olcumler
FOR EACH ROW
BEGIN
    DECLARE alt_deger DECIMAL(4,1);
    DECLARE ust_deger DECIMAL(4,1);

    SELECT alt_sinir, ust_sinir INTO alt_deger, ust_deger
    FROM sevkiyat_sinirlari
    WHERE sevkiyat_id = NEW.sevkiyat_id;

    IF NEW.sicaklik > ust_deger THEN
        INSERT INTO alarmlar (olcum_id, alarm_turu, aciklama)
        VALUES (NEW.olcum_id, 'Yüksek Sıcaklık',
                CONCAT('Ölçülen: ', NEW.sicaklik, ' / Üst sınır: ', ust_deger));
    ELSEIF NEW.sicaklik < alt_deger THEN
        INSERT INTO alarmlar (olcum_id, alarm_turu, aciklama)
        VALUES (NEW.olcum_id, 'Düşük Sıcaklık',
                CONCAT('Ölçülen: ', NEW.sicaklik, ' / Alt sınır: ', alt_deger));
    END IF;
END//

DELIMITER ;
