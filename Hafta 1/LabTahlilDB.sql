-- Laboratuvar Tahlil Sonuc Sistemi - Hafta 1 veritabani scripti
-- Ogrenci: Mustafa Yusuf DENIZLI - 363425026
-- Not: Ornek veriler kurgusaldir.
IF DB_ID('LabTahlilDB') IS NULL CREATE DATABASE LabTahlilDB;
GO
USE LabTahlilDB;
GO

-- Yeniden calistirilabilsin diye bagimli tablolardan baslayarak sil
IF OBJECT_ID('Sonuclar') IS NOT NULL DROP TABLE Sonuclar;
IF OBJECT_ID('Tahliller') IS NOT NULL DROP TABLE Tahliller;
IF OBJECT_ID('ReferansAraliklari') IS NOT NULL DROP TABLE ReferansAraliklari;
IF OBJECT_ID('TahlilTurleri') IS NOT NULL DROP TABLE TahlilTurleri;
IF OBJECT_ID('Hastalar') IS NOT NULL DROP TABLE Hastalar;
GO

CREATE TABLE Hastalar (
    HastaId       INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad       NVARCHAR(100) NOT NULL,
    TcKimlikNo    CHAR(11)      NOT NULL UNIQUE,
    DogumTarihi   DATE          NULL,
    Cinsiyet      CHAR(1)       NULL CHECK (Cinsiyet IN ('E','K'))
);

CREATE TABLE TahlilTurleri (
    TurId     INT IDENTITY(1,1) PRIMARY KEY,
    Ad        NVARCHAR(60) NOT NULL,
    Kategori  NVARCHAR(10) NOT NULL CHECK (Kategori IN (N'Kan', N'Idrar', N'Hormon')),
    Birim     NVARCHAR(20) NOT NULL
);

-- Cinsiyet: 'T' = tumu, 'E' = erkek, 'K' = kadin
CREATE TABLE ReferansAraliklari (
    ReferansId  INT IDENTITY(1,1) PRIMARY KEY,
    TurId       INT NOT NULL,
    Cinsiyet    CHAR(1) NOT NULL DEFAULT 'T' CHECK (Cinsiyet IN ('T','E','K')),
    AltSinir    DECIMAL(10,3) NOT NULL,
    UstSinir    DECIMAL(10,3) NOT NULL,
    CONSTRAINT FK_Referans_Tur FOREIGN KEY (TurId) REFERENCES TahlilTurleri(TurId),
    CONSTRAINT UQ_Referans UNIQUE (TurId, Cinsiyet),
    CONSTRAINT CK_Referans_Sinir CHECK (AltSinir < UstSinir)
);

CREATE TABLE Tahliller (
    TahlilId       INT IDENTITY(1,1) PRIMARY KEY,
    HastaId        INT NOT NULL,
    TurId          INT NOT NULL,
    IstekTarihi    DATE NOT NULL,
    IsteyenDoktor  NVARCHAR(100) NULL,
    Durum          NVARCHAR(15) NOT NULL DEFAULT N'Beklemede'
                   CHECK (Durum IN (N'Beklemede', N'Sonuclandi', N'Onaylandi')),
    CONSTRAINT FK_Tahlil_Hasta FOREIGN KEY (HastaId) REFERENCES Hastalar(HastaId),
    CONSTRAINT FK_Tahlil_Tur   FOREIGN KEY (TurId)   REFERENCES TahlilTurleri(TurId)
);

CREATE TABLE Sonuclar (
    SonucId        INT IDENTITY(1,1) PRIMARY KEY,
    TahlilId       INT NOT NULL UNIQUE,
    Deger          DECIMAL(10,3) NOT NULL,
    GirisTarihi    DATETIME NOT NULL DEFAULT GETDATE(),
    Degerlendirme  NVARCHAR(10) NULL CHECK (Degerlendirme IN (N'Dusuk', N'Normal', N'Yuksek')),
    Onayli         BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Sonuc_Tahlil FOREIGN KEY (TahlilId) REFERENCES Tahliller(TahlilId)
);
GO

-- ---------- Ornek veriler ----------
INSERT INTO Hastalar (AdSoyad, TcKimlikNo, DogumTarihi, Cinsiyet) VALUES
(N'Ayse Yilmaz',  '10000000146', '1985-03-14', 'K'),
(N'Mehmet Kaya',  '10000000258', '1978-07-02', 'E'),
(N'Zeynep Demir', '10000000360', '1992-11-23', 'K'),
(N'Ali Celik',    '10000000472', '2001-01-09', 'E'),
(N'Fatma Sahin',  '10000000584', '1969-05-30', 'K'),
(N'Can Arslan',   '10000000696', '1995-09-17', 'E');

-- 15 tahlil tanimi (TurId sirasi onemli: 1..15)
INSERT INTO TahlilTurleri (Ad, Kategori, Birim) VALUES
(N'Hemoglobin',        N'Kan',    N'g/dL'),      -- 1
(N'Lokosit (WBC)',     N'Kan',    N'10^3/uL'),   -- 2
(N'Trombosit (PLT)',   N'Kan',    N'10^3/uL'),   -- 3
(N'Aclik Kan Sekeri',  N'Kan',    N'mg/dL'),     -- 4
(N'Total Kolesterol',  N'Kan',    N'mg/dL'),     -- 5
(N'Ure',               N'Kan',    N'mg/dL'),     -- 6
(N'Kreatinin',         N'Kan',    N'mg/dL'),     -- 7
(N'Idrar pH',          N'Idrar',  N'pH'),        -- 8
(N'Idrar Dansitesi',   N'Idrar',  N'g/mL'),      -- 9
(N'Idrar Protein',     N'Idrar',  N'mg/dL'),     -- 10
(N'Idrar Lokosit',     N'Idrar',  N'/HPF'),      -- 11
(N'TSH',               N'Hormon', N'mIU/L'),     -- 12
(N'Serbest T4',        N'Hormon', N'ng/dL'),     -- 13
(N'Kortizol',          N'Hormon', N'ug/dL'),     -- 14
(N'Prolaktin',         N'Hormon', N'ng/mL');     -- 15

INSERT INTO ReferansAraliklari (TurId, Cinsiyet, AltSinir, UstSinir) VALUES
(1,  'E', 13.500, 17.500),
(1,  'K', 12.000, 15.500),
(2,  'T',  4.000, 10.000),
(3,  'T', 150.000, 400.000),
(4,  'T', 70.000, 100.000),
(5,  'T',  0.000, 200.000),
(6,  'T', 17.000, 43.000),
(7,  'E',  0.700,  1.300),
(7,  'K',  0.600,  1.100),
(8,  'T',  5.000,  8.000),
(9,  'T',  1.005,  1.030),
(10, 'T',  0.000, 14.000),
(11, 'T',  0.000,  5.000),
(12, 'T',  0.400,  4.000),
(13, 'T',  0.800,  1.800),
(14, 'T',  6.000, 23.000),
(15, 'T',  3.000, 25.000);

INSERT INTO Tahliller (HastaId, TurId, IstekTarihi, IsteyenDoktor, Durum) VALUES
(1, 1,  '2026-11-03', N'Dr. Selim Aydin',  N'Onaylandi'),   -- 1
(1, 4,  '2026-11-03', N'Dr. Selim Aydin',  N'Onaylandi'),   -- 2
(2, 1,  '2026-10-05', N'Dr. Elif Korkmaz', N'Onaylandi'),   -- 3
(2, 1,  '2026-11-05', N'Dr. Elif Korkmaz', N'Onaylandi'),   -- 4 (degisim takibi icin)
(2, 5,  '2026-11-05', N'Dr. Elif Korkmaz', N'Onaylandi'),   -- 5
(3, 12, '2026-11-10', N'Dr. Selim Aydin',  N'Sonuclandi'),  -- 6
(3, 13, '2026-11-10', N'Dr. Selim Aydin',  N'Sonuclandi'),  -- 7
(4, 8,  '2026-11-12', N'Dr. Elif Korkmaz', N'Sonuclandi'),  -- 8
(4, 10, '2026-11-12', N'Dr. Elif Korkmaz', N'Sonuclandi'),  -- 9
(5, 7,  '2026-11-15', N'Dr. Selim Aydin',  N'Onaylandi'),   -- 10
(5, 6,  '2026-11-15', N'Dr. Selim Aydin',  N'Onaylandi'),   -- 11
(6, 14, '2026-11-20', N'Dr. Elif Korkmaz', N'Sonuclandi'),  -- 12
(6, 2,  '2026-11-20', N'Dr. Elif Korkmaz', N'Sonuclandi'),  -- 13
(6, 15, '2026-11-25', N'Dr. Elif Korkmaz', N'Beklemede');   -- 14 (sonucu yok)

INSERT INTO Sonuclar (TahlilId, Deger, GirisTarihi, Degerlendirme, Onayli) VALUES
(1,  13.200, '2026-11-03 10:15', N'Normal', 1),
(2,  112.000,'2026-11-03 10:20', N'Yuksek', 1),
(3,  14.800, '2026-10-05 09:40', N'Normal', 1),
(4,  12.900, '2026-11-05 09:45', N'Dusuk',  1),
(5,  245.000,'2026-11-05 09:50', N'Yuksek', 1),
(6,  6.200,  '2026-11-10 11:00', N'Yuksek', 0),
(7,  1.100,  '2026-11-10 11:05', N'Normal', 0),
(8,  6.000,  '2026-11-12 08:30', N'Normal', 0),
(9,  30.000, '2026-11-12 08:35', N'Yuksek', 0),
(10, 0.900,  '2026-11-15 14:10', N'Normal', 1),
(11, 15.000, '2026-11-15 14:12', N'Dusuk',  1),
(12, 14.000, '2026-11-20 13:00', N'Normal', 0),
(13, 3.200,  '2026-11-20 13:05', N'Dusuk',  0);
GO

-- Dogrulama sorgusu
SELECT h.AdSoyad, t.Ad AS Tahlil, s.Deger, tt.Birim, s.Degerlendirme
FROM Sonuclar s
JOIN Tahliller t ON t.TahlilId = s.TahlilId
JOIN Hastalar h ON h.HastaId = t.HastaId
JOIN TahlilTurleri tt ON tt.TurId = t.TurId
ORDER BY h.AdSoyad, t.IstekTarihi;
GO
