-- 6. adım: fonksiyon ve saklı yordam (stored procedure)

SET NAMES utf8mb4;
USE soguk_zincir;

DROP FUNCTION IF EXISTS yakit_tuketimi;
DROP PROCEDURE IF EXISTS sevkiyat_raporu;

DELIMITER //

-- 100 km'de yakılan litreyi hesaplar. Mesafe 0 ise NULL döner.
CREATE FUNCTION yakit_tuketimi(litre INT, km INT)
RETURNS DECIMAL(6,1)
DETERMINISTIC
NO SQL
BEGIN
    RETURN ROUND(litre * 100 / NULLIF(km, 0), 1);
END//

-- Numarası verilen sevkiyatın ölçümlerini ve varsa alarmlarını listeler.
CREATE PROCEDURE sevkiyat_raporu(IN p_sevkiyat_id INT)
BEGIN
    SELECT o.zaman, sn.seri_no, o.sicaklik, al.alarm_turu, al.aciklama
    FROM olcumler o
    JOIN sensorler sn     ON sn.sensor_id = o.sensor_id
    LEFT JOIN alarmlar al ON al.olcum_id  = o.olcum_id
    WHERE o.sevkiyat_id = p_sevkiyat_id
    ORDER BY o.zaman, sn.seri_no;
END//

DELIMITER ;

-- Kullanım örnekleri
SELECT sevkiyat_id, yakit_tuketimi(yakit_litre, mesafe_km) AS YakitTuketimi FROM sevkiyatlar;
CALL sevkiyat_raporu(2);
