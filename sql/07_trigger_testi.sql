-- 7. adım: trigger testi (sunumda canlı gösterilebilir)
-- ROLLBACK sayesinde test ölçümleri kalıcı olmaz.

SET NAMES utf8mb4;
USE soguk_zincir;

START TRANSACTION;

-- 7 numaralı sevkiyatın izin verilen aralığı 2-4 derecedir.
INSERT INTO olcumler (sensor_id, sevkiyat_id, zaman, sicaklik) VALUES
    (1, 7, '2026-12-15 14:30', 3.0),   -- normal: alarm oluşmaz
    (1, 7, '2026-12-15 15:30', 9.5),   -- çok sıcak: alarm oluşur
    (1, 7, '2026-12-15 16:30', 0.5);   -- çok soğuk: alarm oluşur

-- Son iki ölçüm için otomatik oluşan alarmlar:
SELECT o.zaman, o.sicaklik, al.alarm_turu, al.aciklama
FROM olcumler o
LEFT JOIN alarmlar al ON al.olcum_id = o.olcum_id
WHERE o.sevkiyat_id = 7 AND o.zaman > '2026-12-15 13:00'
ORDER BY o.zaman;

ROLLBACK;

-- Hata testi: 4 numaralı sensör başka bir araca takılı olduğu için bu kayıt reddedilir.
-- Denemek için başındaki -- işaretini silip çalıştırın:
-- INSERT INTO olcumler (sensor_id, sevkiyat_id, zaman, sicaklik) VALUES (4, 7, '2026-12-15 17:30', 3.0);
