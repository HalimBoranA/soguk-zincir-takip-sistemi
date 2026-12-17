set NAMES utf8mb4;
USE soguk_zincir;
CREATE or REPLACE VIEW sevkiyat_sinirlari as
    select su.sevkiyat_id,
    MAX(t.min_sicaklik) as alt_sinir, MIN(t.max_sicaklik) as ust_sinir
    from sevkiyat_urunleri su
    join urunler u on u.urun_id=su.urun_id
	join urun_turleri t on t.tur_id = u.tur_id
	group by su.sevkiyat_id;

DROP TRIGGER IF EXISTS olcumler_before_insert;
DROP TRIGGER IF EXISTS olcumler_after_insert;

DELIMITER //
CREATE TRIGGER olcumler_before_insert
BEFORE INSERT ON olcumler
    FOR EACH ROW
  BEGIN
DECLARE sensor_araci INT;
DECLARE sevkiyat_araci INT;
SELECT arac_id INTO sensor_araci FROM sensorler WHERE sensor_id=NEW.sensor_id;
select arac_id into sevkiyat_araci from sevkiyatlar where sevkiyat_id = NEW.sevkiyat_id;
IF sensor_araci <> sevkiyat_araci THEN
  SIGNAL SQLSTATE '45000'
    set MESSAGE_TEXT='Sensör bu sevkiyatın aracına ait değil.';
END IF;
END//

CREATE TRIGGER olcumler_after_insert
AFTER insert on olcumler
	FOR EACH ROW
    BEGIN
DECLARE alt_deger DECIMAL(4,1);
DECLARE ust_deger DECIMAL(4,1);
SELECT alt_sinir,ust_sinir INTO alt_deger, ust_deger
  FROM sevkiyat_sinirlari
WHERE sevkiyat_id=NEW.sevkiyat_id;

IF NEW.sicaklik > ust_deger THEN
    insert into alarmlar (olcum_id, alarm_turu, aciklama)
  values (NEW.olcum_id, 'Yüksek Sıcaklık',
	CONCAT('Ölçülen: ', NEW.sicaklik, ' / Üst sınır: ', ust_deger));
ELSEIF NEW.sicaklik < alt_deger THEN
  insert into alarmlar (olcum_id, alarm_turu,aciklama)
	values (NEW.olcum_id, 'Düşük Sıcaklık',
CONCAT('Ölçülen: ', NEW.sicaklik,' / Alt sınır: ',alt_deger));
END IF;
END//

DELIMITER ;
