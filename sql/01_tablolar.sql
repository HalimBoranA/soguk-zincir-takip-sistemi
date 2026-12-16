-- SOĞUK ZİNCİR TAKİP SİSTEMİ
-- 1. adım: veritabanı ve tablolar
-- DİKKAT: Tekrar çalıştırılırsa soguk_zincir veritabanını silip baştan kurar.

SET NAMES utf8mb4;

DROP DATABASE IF EXISTS soguk_zincir;
CREATE DATABASE soguk_zincir CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
USE soguk_zincir;

-- Sıcaklık sınırları ürüne değil ürün türüne bağlıdır (3NF).
CREATE TABLE urun_turleri (
    tur_id       INT AUTO_INCREMENT PRIMARY KEY,
    tur_adi      VARCHAR(50)  NOT NULL UNIQUE,
    min_sicaklik DECIMAL(4,1) NOT NULL,
    max_sicaklik DECIMAL(4,1) NOT NULL,
    CHECK (min_sicaklik < max_sicaklik)
);

CREATE TABLE urunler (
    urun_id  INT AUTO_INCREMENT PRIMARY KEY,
    urun_adi VARCHAR(100) NOT NULL UNIQUE,
    birim    VARCHAR(20)  NOT NULL,
    tur_id   INT          NOT NULL,
    FOREIGN KEY (tur_id) REFERENCES urun_turleri(tur_id)
);

CREATE TABLE depolar (
    depo_id  INT AUTO_INCREMENT PRIMARY KEY,
    depo_adi VARCHAR(100) NOT NULL UNIQUE,
    sehir    VARCHAR(50)  NOT NULL
);

CREATE TABLE araclar (
    arac_id INT AUTO_INCREMENT PRIMARY KEY,
    plaka   VARCHAR(15) NOT NULL UNIQUE,
    model   VARCHAR(50) NOT NULL
);

-- depo_id boş olabilir: yeni sürücü henüz bir depoya atanmamış olabilir.
-- Yaş saklanmaz, doğum tarihinden hesaplanır.
CREATE TABLE suruculer (
    surucu_id    INT AUTO_INCREMENT PRIMARY KEY,
    ad_soyad     VARCHAR(100) NOT NULL,
    telefon      VARCHAR(15)  NOT NULL UNIQUE,
    dogum_tarihi DATE         NOT NULL,
    depo_id      INT          NULL,
    FOREIGN KEY (depo_id) REFERENCES depolar(depo_id)
);

-- Bir araçta birden fazla sensör olabilir (1:N).
CREATE TABLE sensorler (
    sensor_id INT AUTO_INCREMENT PRIMARY KEY,
    seri_no   VARCHAR(20) NOT NULL UNIQUE,
    aktif_mi  BOOLEAN     NOT NULL DEFAULT TRUE,
    arac_id   INT         NOT NULL,
    FOREIGN KEY (arac_id) REFERENCES araclar(arac_id)
);

-- depolar tablosuna iki kez bağlanır: çıkış deposu ve varış deposu.
-- varis_zamani teslimata kadar NULL, mesafe_km yola çıkana kadar 0'dır.
CREATE TABLE sevkiyatlar (
    sevkiyat_id   INT AUTO_INCREMENT PRIMARY KEY,
    arac_id       INT      NOT NULL,
    surucu_id     INT      NOT NULL,
    cikis_depo_id INT      NOT NULL,
    varis_depo_id INT      NOT NULL,
    cikis_zamani  DATETIME NOT NULL,
    varis_zamani  DATETIME NULL,
    mesafe_km     INT      NOT NULL DEFAULT 0,
    yakit_litre   INT      NOT NULL DEFAULT 0,
    durum         ENUM('Hazırlanıyor', 'Yolda', 'Teslim Edildi') NOT NULL DEFAULT 'Hazırlanıyor',
    FOREIGN KEY (arac_id)       REFERENCES araclar(arac_id),
    FOREIGN KEY (surucu_id)     REFERENCES suruculer(surucu_id),
    FOREIGN KEY (cikis_depo_id) REFERENCES depolar(depo_id),
    FOREIGN KEY (varis_depo_id) REFERENCES depolar(depo_id),
    CHECK (cikis_depo_id <> varis_depo_id),
    CHECK (varis_zamani IS NULL OR varis_zamani > cikis_zamani),
    CHECK (mesafe_km >= 0 AND yakit_litre >= 0)
);

-- Ara tablo: bir sevkiyatta çok ürün, bir ürün çok sevkiyatta olabilir (N:M).
CREATE TABLE sevkiyat_urunleri (
    sevkiyat_id INT NOT NULL,
    urun_id     INT NOT NULL,
    miktar      INT NOT NULL,
    PRIMARY KEY (sevkiyat_id, urun_id),
    FOREIGN KEY (sevkiyat_id) REFERENCES sevkiyatlar(sevkiyat_id),
    FOREIGN KEY (urun_id)     REFERENCES urunler(urun_id),
    CHECK (miktar > 0)
);

CREATE TABLE olcumler (
    olcum_id    INT AUTO_INCREMENT PRIMARY KEY,
    sensor_id   INT          NOT NULL,
    sevkiyat_id INT          NOT NULL,
    zaman       DATETIME     NOT NULL,
    sicaklik    DECIMAL(4,1) NOT NULL,
    UNIQUE (sensor_id, zaman),
    FOREIGN KEY (sensor_id)   REFERENCES sensorler(sensor_id),
    FOREIGN KEY (sevkiyat_id) REFERENCES sevkiyatlar(sevkiyat_id)
);

-- Bir ölçüm en fazla bir alarm üretir, bu yüzden olcum_id UNIQUE.
-- Bu tabloyu elle değil, 02 numaralı dosyadaki trigger doldurur.
CREATE TABLE alarmlar (
    alarm_id   INT AUTO_INCREMENT PRIMARY KEY,
    olcum_id   INT NOT NULL UNIQUE,
    alarm_turu ENUM('Düşük Sıcaklık', 'Yüksek Sıcaklık') NOT NULL,
    aciklama   VARCHAR(200) NOT NULL,
    cozuldu_mu BOOLEAN      NOT NULL DEFAULT FALSE,
    FOREIGN KEY (olcum_id) REFERENCES olcumler(olcum_id)
);
