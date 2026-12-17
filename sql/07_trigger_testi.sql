set NAMES utf8mb4;
USE soguk_zincir;

START TRANSACTION;
insert into olcumler (sensor_id, sevkiyat_id, zaman,sicaklik) values
    (1, 7, '2026-12-15 14:30',3.0),
  (1, 7,'2026-12-15 15:30',9.5),
(1, 7,'2026-12-15 16:30',0.5);
select o.zaman, o.sicaklik, al.alarm_turu, al.aciklama
    from olcumler o
    left join alarmlar al on al.olcum_id=o.olcum_id
    where o.sevkiyat_id=7 and o.zaman > '2026-12-15 13:00'
    order by o.zaman;
ROLLBACK;
