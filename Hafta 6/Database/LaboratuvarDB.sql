-- ============================================================================
-- Proje 19: Laboratuvar Tahlil Sonuç Sistemi
-- Öğrenci : MUSTAFA YUSUF DENİZLİ (363425026)
-- Hafta 1 : Veritabanı Şeması (5 Tablo, FK İlişkileri) + Örnek Veriler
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
-- ÖRNEK VERİLER (Kurgusal): 6 Hasta, 15 Tahlil Tanımı, Referanslar ve Sonuçlar
-- ============================================================================

-- 6 Hasta
INSERT INTO dbo.Hastalar (TCKimlikNo, AdSoyad, DogumTarihi, Cinsiyet) VALUES
('10000000001', N'Ahmet Yılmaz',   '1985-04-12', N'Erkek'),
('10000000002', N'Ayşe Demir',     '1992-09-23', N'Kadın'),
('10000000003', N'Mehmet Kaya',    '1978-01-30', N'Erkek'),
('10000000004', N'Fatma Şahin',    '1998-07-15', N'Kadın'),
('10000000005', N'Emre Öztürk',    '2001-11-05', N'Erkek'),
('10000000006', N'Zeynep Arslan',  '1989-03-19', N'Kadın');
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

-- Örnek Tahlil Oturumları (Farklı tarihler - değişim takibi ve günlük rapor için)
SET IDENTITY_INSERT dbo.Tahliller ON;
INSERT INTO dbo.Tahliller (TahlilID, HastaID, TahlilTarihi, OnayDurumu, DoktorNotu) VALUES
(1, 1, '2026-11-15 09:30:00', 1, N'İlk kontrol, glukoz sınır üstünde.'),
(2, 1, '2026-12-10 10:15:00', 1, N'Diyet sonrası glukoz takibi.'),
(3, 2, '2026-12-10 11:00:00', 1, N'Hafif anemi ve D vitamini eksikliği.'),
(4, 2, '2026-12-14 09:45:00', 0, NULL),
(5, 3, '2026-12-14 14:20:00', 1, N'Böbrek fonksiyon ve idrar kontrolü.'),
(6, 4, '2026-12-15 08:50:00', 0, NULL);
SET IDENTITY_INSERT dbo.Tahliller OFF;
GO

-- Örnek Sonuçlar (Normal, Düşük, Yüksek, Kritik, Pozitif)
INSERT INTO dbo.Sonuclar (TahlilID, TahlilTurID, Deger, Durum) VALUES
-- Hasta 1 - 15 Kasım
(1, 1,  14.8, N'Normal'),
(1, 4,  128,  N'Yüksek'),
(1, 12, 2.1,  N'Normal'),
-- Hasta 1 - 10 Aralık (değişim karşılaştırması için)
(2, 1,  15.2, N'Normal'),
(2, 4,  96,   N'Normal'),
(2, 12, 1.9,  N'Normal'),
-- Hasta 2 - 10 Aralık
(3, 1,  10.8, N'Düşük'),
(3, 14, 12.5, N'Düşük (Hormonal Eksiklik)'),
-- Hasta 2 - 14 Aralık
(4, 1,  11.6, N'Düşük'),
(4, 14, 18.0, N'Düşük (Hormonal Eksiklik)'),
-- Hasta 3 - 14 Aralık
(5, 4,  165,  N'Yüksek (Kritik)'),
(5, 6,  1.6,  N'Yüksek'),
(5, 9,  35,   N'Yüksek (Pozitif)'),
-- Hasta 4 - 15 Aralık
(6, 2,  7.4,  N'Normal'),
(6, 7,  6.0,  N'Normal'),
(6, 12, 6.8,  N'Yüksek (Hormonal Artış)');
GO

