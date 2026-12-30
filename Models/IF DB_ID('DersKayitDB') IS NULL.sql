IF DB_ID('DersKayitDB') IS NULL
    CREATE DATABASE DersKayitDB;
GO

USE DersKayitDB;
GO

IF OBJECT_ID('Ogrenciler', 'U') IS NULL
CREATE TABLE Ogrenciler (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
    Sifre NVARCHAR(100) NOT NULL,
    AdSoyad NVARCHAR(100) NOT NULL,
    TcKimlikNo NVARCHAR(11) NOT NULL UNIQUE,
    DanismanAdi NVARCHAR(100) NOT NULL,
    TamamlananDersler NVARCHAR(250) NOT NULL DEFAULT ''
);

IF OBJECT_ID('Dersler', 'U') IS NULL
CREATE TABLE Dersler (
    DersKodu NVARCHAR(20) PRIMARY KEY,
    DersAdi NVARCHAR(120) NOT NULL,
    Kredi INT NOT NULL,
    Gun NVARCHAR(20) NOT NULL,
    Saat NVARCHAR(30) NOT NULL,
    OnKosulKodu NVARCHAR(20) NULL,
    HocaAdi NVARCHAR(120) NULL,
    Konular NVARCHAR(500) NULL,
    ToplamKontenjan INT NOT NULL,
    KayitliOgrenciSayisi INT NOT NULL,
    DanismanArtisMiktari INT NOT NULL
);

IF OBJECT_ID('KayitTalepleri', 'U') IS NULL
CREATE TABLE KayitTalepleri (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciTc NVARCHAR(11) NOT NULL,
    DersKodu NVARCHAR(20) NOT NULL,
    Durum NVARCHAR(30) NOT NULL,
    OlusturmaTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()    
);
 USE DersKayitDB;
SELECT * FROM Dersler;
SELECT 
    k.Id,
    k.OgrenciTc,
    o.AdSoyad,
    k.DersKodu,
    d.DersAdi,
    k.Durum,
    k.OlusturmaTarihi
FROM KayitTalepleri k
LEFT JOIN Ogrenciler o ON o.TcKimlikNo = k.OgrenciTc
LEFT JOIN Dersler d ON d.DersKodu = k.DersKodu
ORDER BY k.Id;
