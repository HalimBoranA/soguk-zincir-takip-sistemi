# Soğuk Zincir Takip Sistemi

Aşı, ilaç ve gıda taşıyan araçların sıcaklığını takip edip bozulma riski olan sevkiyatları bulan bir **MySQL veri tabanı** projesi.

Doğuş Üniversitesi MYO – Bilgisayar Programcılığı, **Veri Tabanı Yönetim Sistemleri** dersi projesi.

## Nasıl çalışır?

1. Araç, depodan ürünlerle yola çıkar.
2. Araçtaki sensörün sıcaklık ölçümleri `olcumler` tablosuna kaydedilir.
3. Ölçüm, taşınan ürünlerin izin verilen aralığının dışındaysa trigger otomatik alarm oluşturur.

Sensör verileri örnektir, gerçek cihaz bağlantısı yoktur.

## ER diyagramı

```mermaid
erDiagram
    urun_turleri ||--o{ urunler : "türüdür"
    urunler ||--o{ sevkiyat_urunleri : "taşınır"
    sevkiyatlar ||--o{ sevkiyat_urunleri : "içerir"
    depolar |o--o{ suruculer : "bağlıdır"
    depolar ||--o{ sevkiyatlar : "çıkış"
    depolar ||--o{ sevkiyatlar : "varış"
    araclar ||--o{ sevkiyatlar : "taşır"
    suruculer ||--o{ sevkiyatlar : "götürür"
    araclar ||--o{ sensorler : "takılıdır"
    sensorler ||--o{ olcumler : "ölçer"
    sevkiyatlar ||--o{ olcumler : "ölçülür"
    olcumler ||--o| alarmlar : "üretir"

    urun_turleri {
        int tur_id PK
        varchar tur_adi
        decimal min_sicaklik
        decimal max_sicaklik
    }
    urunler {
        int urun_id PK
        varchar urun_adi
        varchar birim
        int tur_id FK
    }
    depolar {
        int depo_id PK
        varchar depo_adi
        varchar sehir
    }
    araclar {
        int arac_id PK
        varchar plaka
        varchar model
    }
    suruculer {
        int surucu_id PK
        varchar ad_soyad
        varchar telefon
        date dogum_tarihi
        int depo_id FK
    }
    sensorler {
        int sensor_id PK
        varchar seri_no
        boolean aktif_mi
        int arac_id FK
    }
    sevkiyatlar {
        int sevkiyat_id PK
        int arac_id FK
        int surucu_id FK
        int cikis_depo_id FK
        int varis_depo_id FK
        datetime cikis_zamani
        datetime varis_zamani
        int mesafe_km
        int yakit_litre
        enum durum
    }
    sevkiyat_urunleri {
        int sevkiyat_id PK, FK
        int urun_id PK, FK
        int miktar
    }
    olcumler {
        int olcum_id PK
        int sensor_id FK
        int sevkiyat_id FK
        datetime zaman
        decimal sicaklik
    }
    alarmlar {
        int alarm_id PK
        int olcum_id FK
        enum alarm_turu
        varchar aciklama
        boolean cozuldu_mu
    }
```

## Normalizasyon

- **1NF:** Her hücrede tek değer vardır. Bir sevkiyatın ürünleri virgülle yazılmaz, `sevkiyat_urunleri` tablosunda ayrı satırlarda tutulur.
- **2NF:** `sevkiyat_urunleri` tablosundaki `miktar`, anahtarın tamamına (sevkiyat + ürün) bağlıdır. Yalnızca ürüne bağlı bilgiler `urunler` tablosundadır.
- **3NF:** Sıcaklık sınırları ürüne değil ürün türüne bağlı olduğu için `urun_turleri` tablosuna ayrılmıştır.

## Dosyalar

| Dosya | İçerik |
|---|---|
| `sql/01_tablolar.sql` | Veri tabanı ve 10 tablo |
| `sql/02_view_trigger.sql` | 1 view, 2 trigger |
| `sql/03_ornek_veriler.sql` | Örnek veriler |
| `sql/04_temel_30_sorgu.sql` | 30 temel sorgu |
| `sql/05_rapor_sorgulari.sql` | 8 rapor sorgusu |
| `sql/06_fonksiyon_prosedur.sql` | 1 fonksiyon, 1 saklı yordam |
| `sql/07_trigger_testi.sql` | Alarm trigger'ının testi |

## Çalıştırma

MySQL Workbench'te (MySQL 8) dosyaları **numara sırasıyla** açıp çalıştırın.

`01_tablolar.sql` yalnızca `soguk_zincir` veri tabanını silip baştan kurar.
