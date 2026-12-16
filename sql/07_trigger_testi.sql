SET NAMES utf8mb4;
USE soguk_zincir;

START TRANSACTION;

INSERT INTO olcumler (sensor_id, sevkiyat_id, zaman, sicaklik) VALUES
    (1, 7, '2026-12-15 14:30', 3.0),
    (1, 7, '2026-12-15 15:30', 9.5),
    (1, 7, '2026-12-15 16:30', 0.5);

SELECT o.zaman, o.sicaklik, al.alarm_turu, al.aciklama
FROM olcumler o
LEFT JOIN alarmlar al ON al.olcum_id = o.olcum_id
WHERE o.sevkiyat_id = 7 AND o.zaman > '2026-12-15 13:00'
ORDER BY o.zaman;

ROLLBACK;
