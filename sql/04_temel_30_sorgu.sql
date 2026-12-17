SET NAMES utf8mb4;
USE soguk_zincir;

select * from urunler;
select urun_adi, birim from urunler;

select depo_adi, sehir from depolar where sehir = 'İstanbul';

select sevkiyat_id, mesafe_km from sevkiyatlar where mesafe_km > 450;
select olcum_id, sevkiyat_id,sicaklik from olcumler where sicaklik < 0;

select sevkiyat_id, durum, mesafe_km
    from sevkiyatlar where durum='Teslim Edildi' and mesafe_km > 450;

select sevkiyat_id, durum from sevkiyatlar
where durum = 'Yolda' or durum = 'Hazırlanıyor';
select ad_soyad, depo_id from suruculer where depo_id <> 1 or depo_id is null;

SELECT sevkiyat_id, zaman,sicaklik FROM olcumler ORDER BY sicaklik ASC;
select sevkiyat_id, mesafe_km from sevkiyatlar order by mesafe_km desc;
select COUNT(*) from sevkiyatlar;

select SUM(mesafe_km) from sevkiyatlar;

select AVG(TIMESTAMPDIFF(YEAR,dogum_tarihi, CURDATE())) from suruculer;

SELECT MIN(sicaklik), MAX(sicaklik) FROM olcumler;

SELECT sehir, COUNT(*) FROM depolar GROUP BY sehir;

select surucu_id, SUM(mesafe_km) from sevkiyatlar group by surucu_id;

select surucu_id,SUM(mesafe_km)
    from sevkiyatlar
    where durum='Teslim Edildi'
group by surucu_id
having SUM(mesafe_km) > 500;
SELECT tur_adi AS 'Ürün Türü', min_sicaklik AS 'En Düşük Sıcaklık',
    max_sicaklik AS 'En Yüksek Sıcaklık'
    FROM urun_turleri;

select sevkiyat_id,yakit_litre, mesafe_km,
ROUND(yakit_litre * 100 / NULLIF(mesafe_km, 0), 1) as YakitTuketimi
    from sevkiyatlar;
select olcum_id, sicaklik from olcumler where sicaklik between 2 and 5;

select depo_adi, sehir from depolar where sehir in ('Ankara', 'İzmir', 'Bursa');

select sevkiyat_id, zaman, sicaklik from olcumler order by sicaklik desc limit 5;
select distinct sehir from depolar;
select ad_soyad from suruculer where ad_soyad like 'A%';
select urun_adi from urunler where urun_adi like '%Aşısı';

SELECT urun_adi FROM urunler WHERE urun_adi LIKE '%süt%';
select distinct sehir from depolar where sehir not like '%a';

select s.ad_soyad, d.depo_adi from suruculer s
  inner join depolar d on d.depo_id = s.depo_id;
select s.ad_soyad,d.depo_adi
    from suruculer s left join depolar d on d.depo_id=s.depo_id;
select s.ad_soyad, d.depo_adi
    from suruculer s
    right join depolar d on d.depo_id = s.depo_id;
