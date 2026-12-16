-- 4. adım: 30 temel sorgu

SET NAMES utf8mb4;
USE soguk_zincir;

-- 1. Tablodaki bütün sütunları ve satırları listeler.
SELECT * FROM urunler;

-- 2. Yalnızca seçilen sütunları getirir.
SELECT urun_adi, birim FROM urunler;

-- 3. Eşitlik koşulu: İstanbul'daki depolar.
SELECT depo_adi, sehir FROM depolar WHERE sehir = 'İstanbul';

-- 4. Büyüktür: 450 km'den uzun sevkiyatlar.
SELECT sevkiyat_id, mesafe_km FROM sevkiyatlar WHERE mesafe_km > 450;

-- 5. Küçüktür: 0 derecenin altındaki ölçümler.
SELECT olcum_id, sevkiyat_id, sicaklik FROM olcumler WHERE sicaklik < 0;

-- 6. AND: teslim edilmiş VE 450 km'den uzun sevkiyatlar (iki koşul da doğru olmalı).
SELECT sevkiyat_id, durum, mesafe_km
FROM sevkiyatlar
WHERE durum = 'Teslim Edildi' AND mesafe_km > 450;

-- 7. OR: yolda VEYA hazırlanan sevkiyatlar (birinin doğru olması yeterli).
SELECT sevkiyat_id, durum
FROM sevkiyatlar
WHERE durum = 'Yolda' OR durum = 'Hazırlanıyor';

-- 8. Eşit değildir: 1 numaralı depoya bağlı olmayan sürücüler.
-- Deposu NULL olan sürücü <> ile gelmez, bu yüzden IS NULL ayrıca yazılır.
SELECT ad_soyad, depo_id FROM suruculer WHERE depo_id <> 1 OR depo_id IS NULL;

-- 9. Küçükten büyüğe sıralama: en soğuk ölçümden en sıcağa.
SELECT sevkiyat_id, zaman, sicaklik FROM olcumler ORDER BY sicaklik ASC;

-- 10. Büyükten küçüğe sıralama: en uzun sevkiyattan en kısaya.
SELECT sevkiyat_id, mesafe_km FROM sevkiyatlar ORDER BY mesafe_km DESC;

-- 11. COUNT: toplam sevkiyat sayısı.
SELECT COUNT(*) FROM sevkiyatlar;

-- 12. SUM: bütün sevkiyatlarda gidilen toplam yol.
SELECT SUM(mesafe_km) FROM sevkiyatlar;

-- 13. AVG: sürücülerin yaş ortalaması. Yaş, doğum tarihinden hesaplanır.
SELECT AVG(TIMESTAMPDIFF(YEAR, dogum_tarihi, CURDATE())) FROM suruculer;

-- 14. MIN ve MAX: ölçülen en düşük ve en yüksek sıcaklık.
SELECT MIN(sicaklik), MAX(sicaklik) FROM olcumler;

-- 15. GROUP BY ve COUNT: her şehirdeki depo sayısı.
SELECT sehir, COUNT(*) FROM depolar GROUP BY sehir;

-- 16. GROUP BY ve SUM: her sürücünün gittiği toplam yol.
SELECT surucu_id, SUM(mesafe_km) FROM sevkiyatlar GROUP BY surucu_id;

-- 17. WHERE satırları, HAVING grupları süzer.
-- Önce yalnızca teslim edilenler alınır, sonra toplamı 500 km'yi geçen sürücüler kalır.
SELECT surucu_id, SUM(mesafe_km)
FROM sevkiyatlar
WHERE durum = 'Teslim Edildi'
GROUP BY surucu_id
HAVING SUM(mesafe_km) > 500;

-- 18. AS: sonuç sütunlarına okunaklı başlık verir.
SELECT tur_adi      AS 'Ürün Türü',
       min_sicaklik AS 'En Düşük Sıcaklık',
       max_sicaklik AS 'En Yüksek Sıcaklık'
FROM urun_turleri;

-- 19. 100 km'de yakılan litre. Yola çıkmamış sevkiyatın mesafesi 0'dır;
-- NULLIF 0'ı NULL yaparak sıfıra bölünmeyi önler, sonuç da NULL olur.
SELECT sevkiyat_id, yakit_litre, mesafe_km,
       ROUND(yakit_litre * 100 / NULLIF(mesafe_km, 0), 1) AS YakitTuketimi
FROM sevkiyatlar;

-- 20. BETWEEN: 2 ile 5 derece arasındaki ölçümler (iki sınır da dahil).
SELECT olcum_id, sicaklik FROM olcumler WHERE sicaklik BETWEEN 2 AND 5;

-- 21. IN: şehri listedeki değerlerden biri olan depolar.
SELECT depo_adi, sehir FROM depolar WHERE sehir IN ('Ankara', 'İzmir', 'Bursa');

-- 22. LIMIT: en sıcak ilk 5 ölçüm.
SELECT sevkiyat_id, zaman, sicaklik FROM olcumler ORDER BY sicaklik DESC LIMIT 5;

-- 23. DISTINCT: tekrar eden şehir adlarını tekilleştirir.
SELECT DISTINCT sehir FROM depolar;

-- 24. LIKE 'A%': A ile başlayan sürücü adları.
SELECT ad_soyad FROM suruculer WHERE ad_soyad LIKE 'A%';

-- 25. LIKE '%Aşısı': "Aşısı" ile biten ürün adları.
SELECT urun_adi FROM urunler WHERE urun_adi LIKE '%Aşısı';

-- 26. LIKE '%süt%': içinde "süt" geçen ürün adları (büyük/küçük harf fark etmez).
SELECT urun_adi FROM urunler WHERE urun_adi LIKE '%süt%';

-- 27. NOT LIKE: "a" ile bitmeyen şehirler.
SELECT DISTINCT sehir FROM depolar WHERE sehir NOT LIKE '%a';

-- 28. INNER JOIN: yalnızca bir depoya bağlı olan sürücüler.
SELECT s.ad_soyad, d.depo_adi
FROM suruculer s
INNER JOIN depolar d ON d.depo_id = s.depo_id;

-- 29. LEFT JOIN: bütün sürücüler. Deposu olmayanın depo adı NULL görünür.
SELECT s.ad_soyad, d.depo_adi
FROM suruculer s
LEFT JOIN depolar d ON d.depo_id = s.depo_id;

-- 30. RIGHT JOIN: bütün depolar. Sürücüsü olmayan deponun sürücü adı NULL görünür.
SELECT s.ad_soyad, d.depo_adi
FROM suruculer s
RIGHT JOIN depolar d ON d.depo_id = s.depo_id;
