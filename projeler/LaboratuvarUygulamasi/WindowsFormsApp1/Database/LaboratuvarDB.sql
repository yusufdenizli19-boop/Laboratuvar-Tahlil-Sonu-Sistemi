-- ============================================================================
-- Proje 19: Laboratuvar Tahlil Sonuç Sistemi
-- Öğrenci : MUSTAFA YUSUF DENİZLİ (363425026)
-- Hafta 1-6 : Veritabanı Şeması (5 Tablo, FK İlişkileri) + 10 Dolu Hasta Verisi
-- Not     : Tüm hasta ve tahlil verileri kurgusaldır.
-- ============================================================================

IF DB_ID(N'LaboratuvarDB') IS NULL
BEGIN
    CREATE DATABASE LaboratuvarDB;
END
GO

USE LaboratuvarDB;
GO

-- Tekrar çalıştırılabilirlik için mevcut tabloları bağımlılık sırasına göre temizle
IF OBJECT_ID(N'dbo.Sonuclar', N'U') IS NOT NULL DROP TABLE dbo.Sonuclar;
IF OBJECT_ID(N'dbo.Tahliller', N'U') IS NOT NULL DROP TABLE dbo.Tahliller;
IF OBJECT_ID(N'dbo.ReferansAraliklari', N'U') IS NOT NULL DROP TABLE dbo.ReferansAraliklari;
IF OBJECT_ID(N'dbo.TahlilTurleri', N'U') IS NOT NULL DROP TABLE dbo.TahlilTurleri;
IF OBJECT_ID(N'dbo.Hastalar', N'U') IS NOT NULL DROP TABLE dbo.Hastalar;
GO

-- 1. Tablo: Hastalar
CREATE TABLE dbo.Hastalar (
    HastaID INT IDENTITY(1,1) PRIMARY KEY,
    TCKimlikNo CHAR(11) NOT NULL UNIQUE,
    AdSoyad NVARCHAR(100) NOT NULL,
    DogumTarihi DATE NULL,
    Cinsiyet NVARCHAR(10) NOT NULL DEFAULT N'Genel',
    CONSTRAINT CK_Hastalar_Cinsiyet CHECK (Cinsiyet IN (N'Erkek', N'Kadın', N'Genel'))
);
GO

-- 2. Tablo: TahlilTurleri (Kan, Idrar, Hormon)
CREATE TABLE dbo.TahlilTurleri (
    TahlilTurID INT IDENTITY(1,1) PRIMARY KEY,
    TahlilAdi NVARCHAR(100) NOT NULL UNIQUE,
    Kategori NVARCHAR(20) NOT NULL,
    Birim NVARCHAR(30) NOT NULL,
    AltParametre NVARCHAR(60) NULL,
    CONSTRAINT CK_TahlilTurleri_Kategori CHECK (Kategori IN (N'Kan', N'Idrar', N'Hormon'))
);
GO

-- 3. Tablo: ReferansAraliklari (FK -> TahlilTurleri)
CREATE TABLE dbo.ReferansAraliklari (
    ReferansID INT IDENTITY(1,1) PRIMARY KEY,
    TahlilTurID INT NOT NULL,
    Cinsiyet NVARCHAR(10) NOT NULL DEFAULT N'Genel',
    AltSinir FLOAT NOT NULL,
    UstSinir FLOAT NOT NULL,
    CONSTRAINT FK_Referans_TahlilTur FOREIGN KEY (TahlilTurID)
        REFERENCES dbo.TahlilTurleri(TahlilTurID) ON DELETE CASCADE,
    CONSTRAINT CK_Referans_Sinir CHECK (AltSinir >= 0 AND UstSinir >= AltSinir),
    CONSTRAINT CK_Referans_Cinsiyet CHECK (Cinsiyet IN (N'Erkek', N'Kadın', N'Genel'))
);
GO

-- 4. Tablo: Tahliller (FK -> Hastalar)
CREATE TABLE dbo.Tahliller (
    TahlilID INT IDENTITY(1,1) PRIMARY KEY,
    HastaID INT NOT NULL,
    TahlilTarihi DATETIME NOT NULL DEFAULT GETDATE(),
    OnayDurumu BIT NOT NULL DEFAULT 0,
    DoktorNotu NVARCHAR(250) NULL,
    CONSTRAINT FK_Tahliller_Hastalar FOREIGN KEY (HastaID)
        REFERENCES dbo.Hastalar(HastaID) ON DELETE CASCADE
);
GO

-- 5. Tablo: Sonuclar (FK -> Tahliller, FK -> TahlilTurleri)
CREATE TABLE dbo.Sonuclar (
    SonucID INT IDENTITY(1,1) PRIMARY KEY,
    TahlilID INT NOT NULL,
    TahlilTurID INT NOT NULL,
    Deger FLOAT NOT NULL,
    Durum NVARCHAR(50) NOT NULL,
    CONSTRAINT FK_Sonuclar_Tahliller FOREIGN KEY (TahlilID)
        REFERENCES dbo.Tahliller(TahlilID) ON DELETE CASCADE,
    CONSTRAINT FK_Sonuclar_TahlilTurleri FOREIGN KEY (TahlilTurID)
        REFERENCES dbo.TahlilTurleri(TahlilTurID)
);
GO

-- ============================================================================
-- ÖRNEK VERİLER (Kurgusal): 10 Hasta, 15 Tahlil Tanımı, Referanslar ve Tüm Hastalar İçin Sonuçlar
-- ============================================================================

-- 10 Hasta (Tüm alanları dolu)
SET IDENTITY_INSERT dbo.Hastalar ON;
INSERT INTO dbo.Hastalar (HastaID, TCKimlikNo, AdSoyad, DogumTarihi, Cinsiyet) VALUES
(1,  '10000000146', N'Ahmet Yılmaz',   '1985-04-12', N'Erkek'),
(2,  '10000000214', N'Ayşe Demir',     '1992-09-23', N'Kadın'),
(3,  '10000000382', N'Mehmet Kaya',    '1978-01-30', N'Erkek'),
(4,  '10000000450', N'Fatma Şahin',    '1998-07-15', N'Kadın'),
(5,  '10000000528', N'Emre Öztürk',    '2001-11-05', N'Erkek'),
(6,  '10000000696', N'Zeynep Arslan',  '1989-03-19', N'Kadın'),
(7,  '10000000764', N'Burak Çelik',    '1982-06-27', N'Erkek'),
(8,  '10000000832', N'Elif Yıldız',    '1995-12-08', N'Kadın'),
(9,  '10000000900', N'Murat Aydın',    '1974-08-14', N'Erkek'),
(10, '10000001068', N'Selin Koç',      '1999-02-21', N'Kadın');
SET IDENTITY_INSERT dbo.Hastalar OFF;
GO

-- 15 Tahlil Tanımı (6 Kan, 5 İdrar, 4 Hormon)
SET IDENTITY_INSERT dbo.TahlilTurleri ON;
INSERT INTO dbo.TahlilTurleri (TahlilTurID, TahlilAdi, Kategori, Birim, AltParametre) VALUES
(1,  N'Hemoglobin (HGB)',       N'Kan',    N'g/dL',     N'Eritrosit'),
(2,  N'Lökosit (WBC)',          N'Kan',    N'10^3/uL',  N'Lökosit'),
(3,  N'Trombosit (PLT)',        N'Kan',    N'10^3/uL',  N'Trombosit'),
(4,  N'Açlık Glukoz',           N'Kan',    N'mg/dL',    N'Biyokimya'),
(5,  N'Üre',                    N'Kan',    N'mg/dL',    N'Biyokimya'),
(6,  N'Kreatinin',              N'Kan',    N'mg/dL',    N'Biyokimya'),
(7,  N'İdrar pH',               N'Idrar',  N'pH',       N'Fiziksel'),
(8,  N'İdrar Dansitesi',        N'Idrar',  N'SG',       N'Fiziksel'),
(9,  N'İdrar Proteini',         N'Idrar',  N'mg/dL',    N'Kimyasal'),
(10, N'İdrar Glukozu',          N'Idrar',  N'mg/dL',    N'Kimyasal'),
(11, N'İdrar Lökosit',          N'Idrar',  N'/HPF',     N'Mikroskobik'),
(12, N'TSH',                    N'Hormon', N'mIU/L',    N'Tiroid'),
(13, N'Serbest T4',             N'Hormon', N'ng/dL',    N'Tiroid'),
(14, N'Vitamin D (25-OH)',      N'Hormon', N'ng/mL',    N'Vitamin'),
(15, N'Kortizol',               N'Hormon', N'ug/dL',    N'Steroid');
SET IDENTITY_INSERT dbo.TahlilTurleri OFF;
GO

-- Referans Aralıkları (Tüm 15 tahlil için + cinsiyet bazlı farklar)
INSERT INTO dbo.ReferansAraliklari (TahlilTurID, Cinsiyet, AltSinir, UstSinir) VALUES
(1,  N'Erkek', 13.5, 17.5),
(1,  N'Kadın', 12.0, 15.5),
(1,  N'Genel', 12.0, 17.5),
(2,  N'Genel', 4.0,  10.5),
(3,  N'Genel', 150,  450),
(4,  N'Genel', 70,   100),
(5,  N'Genel', 10,   50),
(6,  N'Erkek', 0.7,  1.3),
(6,  N'Kadın', 0.6,  1.1),
(6,  N'Genel', 0.6,  1.3),
(7,  N'Genel', 4.5,  8.0),
(8,  N'Genel', 1.005, 1.030),
(9,  N'Genel', 0,    15),
(10, N'Genel', 0,    15),
(11, N'Genel', 0,    5),
(12, N'Genel', 0.4,  4.0),
(13, N'Genel', 0.8,  1.8),
(14, N'Genel', 20,   80),
(15, N'Genel', 6.2,  19.4);
GO

-- 10 Hastanın Tamamı İçin Tahlil Oturumları (15 Oturum - değişim takibi dahil)
SET IDENTITY_INSERT dbo.Tahliller ON;
INSERT INTO dbo.Tahliller (TahlilID, HastaID, TahlilTarihi, OnayDurumu, DoktorNotu) VALUES
(1,  1,  '2026-11-15 09:30:00', 1, N'İlk kontrol, glukoz sınır üstünde.'),
(2,  1,  '2026-12-10 10:15:00', 1, N'Diyet sonrası glukoz normale döndü.'),
(3,  2,  '2026-12-01 11:00:00', 1, N'Hafif anemi ve D vitamini eksikliği.'),
(4,  2,  '2026-12-14 09:45:00', 1, N'Takviye sonrası değerler yükseliyor.'),
(5,  3,  '2026-12-12 14:20:00', 1, N'Böbrek fonksiyon ve glukoz kontrolü önerildi.'),
(6,  3,  '2026-12-19 10:05:00', 1, N'İlaç düzenlemesi sonrası kısmi düzelme.'),
(7,  4,  '2026-12-15 08:50:00', 1, N'Tiroid yüksekliği nedeniyle endokrin kontrolü.'),
(8,  5,  '2026-12-16 13:15:00', 1, N'Rutin kan ve idrar değerleri normal.'),
(9,  6,  '2026-12-17 09:20:00', 1, N'Vitamin D desteği başlandı.'),
(10, 7,  '2026-12-18 11:40:00', 1, N'Lökosit ve üre kontrolü normal.'),
(11, 8,  '2026-12-19 15:10:00', 1, N'Demir eksikliği şüphesi, hemoglobin takibi.'),
(12, 9,  '2026-12-20 08:40:00', 1, N'Kortizol ve kan şekeri takibi yapıldı.'),
(13, 9,  '2026-12-22 09:00:00', 0, N'Kontrol değerlendirmesi bekleniyor.'),
(14, 10, '2026-12-21 14:30:00', 1, N'Genel hormon ve idrar taraması normal.'),
(15, 10, '2026-12-22 10:30:00', 0, N'İkinci kontrol sonucu onay bekliyor.');
SET IDENTITY_INSERT dbo.Tahliller OFF;
GO

-- Tüm 10 Hastanın Dolu Sonuçları (Her hasta için Kan, İdrar ve Hormon örnekleri)
INSERT INTO dbo.Sonuclar (TahlilID, TahlilTurID, Deger, Durum) VALUES
-- Hasta 1 (Ahmet Yılmaz) - 2 tarih
(1,  1,  14.8,  N'Normal'),
(1,  4,  128,   N'Yüksek'),
(1,  12, 2.1,   N'Normal'),
(2,  1,  15.2,  N'Normal'),
(2,  4,  96,    N'Normal'),
(2,  12, 1.9,   N'Normal'),

-- Hasta 2 (Ayşe Demir) - 2 tarih
(3,  1,  10.8,  N'Düşük'),
(3,  14, 12.5,  N'Düşük (Hormonal Eksiklik)'),
(3,  7,  6.2,   N'Normal'),
(4,  1,  11.6,  N'Düşük'),
(4,  14, 18.0,  N'Düşük (Hormonal Eksiklik)'),
(4,  7,  6.5,   N'Normal'),

-- Hasta 3 (Mehmet Kaya) - 2 tarih
(5,  4,  165,   N'Yüksek (Kritik)'),
(5,  6,  1.6,   N'Yüksek'),
(5,  9,  35,    N'Yüksek (Pozitif)'),
(6,  4,  132,   N'Yüksek'),
(6,  6,  1.4,   N'Yüksek'),
(6,  9,  12,    N'Normal'),

-- Hasta 4 (Fatma Şahin)
(7,  2,  7.4,   N'Normal'),
(7,  7,  6.0,   N'Normal'),
(7,  12, 6.8,   N'Yüksek (Hormonal Artış)'),

-- Hasta 5 (Emre Öztürk)
(8,  1,  15.6,  N'Normal'),
(8,  3,  265,   N'Normal'),
(8,  8,  1.018, N'Normal'),
(8,  13, 1.25,  N'Normal'),

-- Hasta 6 (Zeynep Arslan)
(9,  1,  12.8,  N'Normal'),
(9,  10, 8,     N'Normal'),
(9,  14, 14.2,  N'Düşük (Hormonal Eksiklik)'),

-- Hasta 7 (Burak Çelik)
(10, 2,  8.1,   N'Normal'),
(10, 5,  38,    N'Normal'),
(10, 11, 7,     N'Yüksek (Pozitif)'),
(10, 15, 14.5,  N'Normal'),

-- Hasta 8 (Elif Yıldız)
(11, 1,  11.2,  N'Düşük'),
(11, 3,  195,   N'Normal'),
(11, 12, 2.4,   N'Normal'),

-- Hasta 9 (Murat Aydın) - 2 tarih
(12, 4,  118,   N'Yüksek'),
(12, 15, 22.8,  N'Yüksek (Hormonal Artış)'),
(13, 4,  104,   N'Yüksek'),
(13, 15, 18.6,  N'Normal'),

-- Hasta 10 (Selin Koç) - 2 tarih
(14, 2,  6.3,   N'Normal'),
(14, 7,  6.4,   N'Normal'),
(14, 13, 1.15,  N'Normal'),
(15, 1,  13.1,  N'Normal'),
(15, 14, 32.0,  N'Normal');
GO
