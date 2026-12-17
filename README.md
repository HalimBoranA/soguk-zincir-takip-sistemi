# Soğuk Zincir Takip Sistemi

Aşı, ilaç ve gıda sevkiyatlarının sıcaklığını takip eden MySQL veri tabanı. Sıcaklık sınırı aşılınca trigger otomatik alarm oluşturur.

Doğuş Üniversitesi MYO, Veri Tabanı Yönetim Sistemleri dersi projesi. Veriler örnektir.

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

## Çalıştırma

`sql` klasöründeki dosyalar MySQL 8'de numara sırasıyla çalıştırılır. `01_tablolar.sql` varsa eski `soguk_zincir` veri tabanını silip yeniden kurar.

## Uygulama

`uygulama/SogukZincirUygulama.sln` dosyası Visual Studio ile açılıp F5 ile çalıştırılır. C# Windows Forms (.NET Framework 4.7.2) ile yazılmıştır. Önce veri tabanı kurulmalıdır; giriş ekranında MySQL bağlantı bilgileri girilir.

Ekranlar: Ana Menü, Sevkiyatlar, Ölçüm Ekle, Alarmlar, Raporlar.
