-- 3. adım: örnek veriler (tamamı hayalîdir)
-- alarmlar tablosuna elle kayıt eklenmez; alarmları trigger oluşturur.

SET NAMES utf8mb4;
USE soguk_zincir;

INSERT INTO urun_turleri (tur_id, tur_adi, min_sicaklik, max_sicaklik) VALUES
    (1, 'Aşı',                  2.0,   8.0),
    (2, 'Soğuk Zincir İlacı',   2.0,   8.0),
    (3, 'Süt Ürünü',            0.0,   4.0),
    (4, 'Dondurulmuş Gıda',   -25.0, -18.0),
    (5, 'Taze Meyve',           4.0,  10.0);

INSERT INTO urunler (urun_id, urun_adi, birim, tur_id) VALUES
    (1, 'Grip Aşısı',        'kutu',  1),
    (2, 'Hepatit B Aşısı',   'kutu',  1),
    (3, 'İnsülin',           'kutu',  2),
    (4, 'Günlük Süt',        'litre', 3),
    (5, 'Ayran',             'litre', 3),
    (6, 'Dondurulmuş Balık', 'kg',    4),
    (7, 'Dondurma',          'kg',    4),
    (8, 'Çilek',             'kg',    5),
    (9, 'Sütlü Tatlı',       'kg',    3);

INSERT INTO depolar (depo_id, depo_adi, sehir) VALUES
    (1, 'Tuzla Depo',     'İstanbul'),
    (2, 'Ostim Depo',     'Ankara'),
    (3, 'Bornova Depo',   'İzmir'),
    (4, 'Nilüfer Depo',   'Bursa'),
    (5, 'Muratpaşa Depo', 'Antalya'),
    (6, 'Hadımköy Depo',  'İstanbul');

INSERT INTO araclar (arac_id, plaka, model) VALUES
    (1, '34 SZT 101', 'Ford Transit'),
    (2, '34 SZT 102', 'Mercedes Sprinter'),
    (3, '06 SZT 103', 'Fiat Ducato'),
    (4, '07 SZT 104', 'Iveco Daily'),
    (5, '06 SZT 105', 'Ford Transit');

-- Derya Koç henüz bir depoya atanmadı (NULL ve LEFT JOIN örneği için).
-- Nilüfer ve Hadımköy depolarının sürücüsü yok (RIGHT JOIN örneği için).
INSERT INTO suruculer (surucu_id, ad_soyad, telefon, dogum_tarihi, depo_id) VALUES
    (1, 'Ali Yıldız',  '0500 000 00 01', '1985-03-14', 1),
    (2, 'Ayşe Demir',  '0500 000 00 02', '1992-07-22', 1),
    (3, 'Murat Şahin', '0500 000 00 03', '1979-11-05', 2),
    (4, 'Elif Çelik',  '0500 000 00 04', '1990-01-30', 5),
    (5, 'Can Öztürk',  '0500 000 00 05', '1998-09-18', 3),
    (6, 'Derya Koç',   '0500 000 00 06', '2001-05-09', NULL);

INSERT INTO sensorler (sensor_id, seri_no, aktif_mi, arac_id) VALUES
    (1, 'SNS-1001', TRUE,  1),
    (2, 'SNS-1002', TRUE,  1),
    (3, 'SNS-1003', TRUE,  2),
    (4, 'SNS-1004', TRUE,  3),
    (5, 'SNS-1005', TRUE,  4),
    (6, 'SNS-1006', FALSE, 4),
    (7, 'SNS-1007', TRUE,  5);

INSERT INTO sevkiyatlar
    (sevkiyat_id, arac_id, surucu_id, cikis_depo_id, varis_depo_id,
     cikis_zamani, varis_zamani, mesafe_km, yakit_litre, durum) VALUES
    (1, 1, 1, 1, 2, '2026-12-08 08:00', '2026-12-08 14:00', 450, 54, 'Teslim Edildi'),
    (2, 2, 2, 1, 3, '2026-12-08 09:00', '2026-12-08 16:00', 480, 62, 'Teslim Edildi'),
    (3, 3, 3, 2, 4, '2026-12-09 07:00', '2026-12-09 12:00', 390, 44, 'Teslim Edildi'),
    (4, 1, 1, 3, 1, '2026-12-10 08:00', '2026-12-10 14:00', 480, 57, 'Teslim Edildi'),
    (5, 4, 4, 5, 1, '2026-12-10 06:00', '2026-12-10 15:00', 700, 84, 'Teslim Edildi'),
    (6, 2, 5, 1, 3, '2026-12-12 09:00', '2026-12-12 16:00', 480, 60, 'Teslim Edildi'),
    (7, 1, 2, 1, 4, '2026-12-15 10:00', NULL,                95, 12, 'Yolda'),
    (8, 5, 3, 2, 3, '2026-12-17 08:00', NULL,                 0,  0, 'Hazırlanıyor');

-- 7 numaralı sevkiyatta aşı (2-8) ve süt (0-4) birlikte: ortak aralık 2-4.
-- 8 numaralı sevkiyatta aşı ve dondurma birlikte: ortak aralık YOK (bilerek eklendi).
INSERT INTO sevkiyat_urunleri (sevkiyat_id, urun_id, miktar) VALUES
    (1, 1, 200), (1, 2, 150),
    (2, 6, 800),
    (3, 4, 1000), (3, 5, 250),
    (4, 1, 100), (4, 3, 300),
    (5, 8, 600),
    (6, 6, 400), (6, 7, 350),
    (7, 2, 120), (7, 4, 500),
    (8, 1, 80),  (8, 7, 200);

INSERT INTO olcumler (sensor_id, sevkiyat_id, zaman, sicaklik) VALUES
    -- 1: aşı, sorunsuz
    (1, 1, '2026-12-08 08:30',   4.1), (1, 1, '2026-12-08 10:30',   4.6),
    (2, 1, '2026-12-08 10:30',   5.0), (1, 1, '2026-12-08 12:30',   5.2),
    -- 2: dondurulmuş gıda, soğutucu arızası
    (3, 2, '2026-12-08 09:30', -20.5), (3, 2, '2026-12-08 11:30', -17.2),
    (3, 2, '2026-12-08 13:30', -14.8), (3, 2, '2026-12-08 15:30', -18.6),
    -- 3: süt ürünü, kısa süreli ısınma
    (4, 3, '2026-12-09 07:30',   2.4), (4, 3, '2026-12-09 09:30',   4.9),
    (4, 3, '2026-12-09 11:30',   3.1),
    -- 4: aşı ve insülin, donma riski
    (1, 4, '2026-12-10 08:30',   3.0), (1, 4, '2026-12-10 10:30',   1.2),
    (2, 4, '2026-12-10 10:30',   2.3), (1, 4, '2026-12-10 12:30',   3.8),
    -- 5: çilek, sorunsuz
    (5, 5, '2026-12-10 06:30',   6.0), (5, 5, '2026-12-10 10:30',   7.4),
    (5, 5, '2026-12-10 14:30',   6.8),
    -- 6: dondurulmuş gıda, teslimata yakın ısınma
    (3, 6, '2026-12-12 09:30', -21.0), (3, 6, '2026-12-12 12:30', -19.4),
    (3, 6, '2026-12-12 15:30', -17.5),
    -- 7: aşı ve süt, hâlâ yolda
    (1, 7, '2026-12-15 10:30',   3.2), (2, 7, '2026-12-15 10:30',   3.5),
    (1, 7, '2026-12-15 12:30',   4.7), (2, 7, '2026-12-15 12:30',   3.9);

-- 2 ve 3 numaralı sevkiyatların alarmları incelenip kapatıldı.
UPDATE alarmlar a
JOIN olcumler o ON o.olcum_id = a.olcum_id
SET a.cozuldu_mu = TRUE
WHERE o.sevkiyat_id IN (2, 3);
