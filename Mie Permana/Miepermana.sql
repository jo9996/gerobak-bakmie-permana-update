-- ═══════════════════════════════════════════════════════════
-- DATABASE: Mie Permana
-- Week 9-11: ADO.NET + SSMS + Laporan (Crystal Report data source)
-- Jalankan seluruh script ini di SSMS (Connect: .\SQLEXPRESS)
-- ═══════════════════════════════════════════════════════════

-- ── Buat database jika belum ada ─────────────────────────
IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'Mie Permana')
BEGIN
    CREATE DATABASE [Mie Permana];
END
GO

USE [Mie Permana];
GO

-- ── Drop tabel lama jika ada (urut dari child ke parent) 
IF OBJECT_ID('dbo.LaporanArsip', 'U') IS NOT NULL DROP TABLE dbo.LaporanArsip;
IF OBJECT_ID('dbo.DetailTransaksi', 'U') IS NOT NULL DROP TABLE dbo.DetailTransaksi;
IF OBJECT_ID('dbo.Transaksi',       'U') IS NOT NULL DROP TABLE dbo.Transaksi;
IF OBJECT_ID('dbo.Produk',          'U') IS NOT NULL DROP TABLE dbo.Produk;
IF OBJECT_ID('dbo.Kategori',        'U') IS NOT NULL DROP TABLE dbo.Kategori;
IF OBJECT_ID('dbo.Pengguna',        'U') IS NOT NULL DROP TABLE dbo.Pengguna;
IF OBJECT_ID('dbo.Pengaturan',      'U') IS NOT NULL DROP TABLE dbo.Pengaturan;
GO

-- ══════════════════════════════════════════════════════════
-- TABEL: Pengguna
-- ══════════════════════════════════════════════════════════
CREATE TABLE dbo.Pengguna (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    Password     NVARCHAR(100) NOT NULL,
    NamaLengkap  NVARCHAR(100) NOT NULL,
    Role         NVARCHAR(20)  NOT NULL DEFAULT 'Kasir'
);
GO

-- Data seed pengguna
INSERT INTO dbo.Pengguna (Username, Password, NamaLengkap, Role) VALUES
('admin', 'admin123', 'John Gerobak Mie Permana', 'Admin'),
('kasir', 'kasir123', 'Jane Doe Kasir', 'Kasir');
GO

-- ══════════════════════════════════════════════════════════
-- TABEL: Kategori
-- ══════════════════════════════════════════════════════════
CREATE TABLE dbo.Kategori (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    NamaKategori NVARCHAR(50) NOT NULL UNIQUE
);
GO

INSERT INTO dbo.Kategori (NamaKategori) VALUES
('Makanan'),
('Minuman'),
('Tambahan');
GO

-- ══════════════════════════════════════════════════════════
-- TABEL: Produk
-- ══════════════════════════════════════════════════════════
CREATE TABLE dbo.Produk (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    NamaProduk   NVARCHAR(100) NOT NULL,
    KategoriId   INT           NOT NULL REFERENCES dbo.Kategori(Id),
    Harga        INT           NOT NULL DEFAULT 0,
    Stok         INT           NOT NULL DEFAULT 0,
    IsAktif      BIT           NOT NULL DEFAULT 1
);
GO

-- Data seed produk (9 produk)
INSERT INTO dbo.Produk (NamaProduk, KategoriId, Harga, Stok) VALUES
('Mie Ayam Original', 1, 15000, 50),
('Mie Ayam Bakso',    1, 20000, 45),
('Mie Ayam Pangsit',  1, 18000, 40),
('Mie Yamin Manis',   1, 16000, 35),
('Mie Yamin Pedas',   1, 17000, 30),
('Es Teh Manis',      2,  5000, 100),
('Es Jeruk',          2,  7000, 80),
('Kerupuk Pangsit',   3,  2000, 150),
('Bakso Goreng',      3,  3000, 60);
GO

-- ══════════════════════════════════════════════════════════
-- TABEL: Transaksi
-- ══════════════════════════════════════════════════════════
CREATE TABLE dbo.Transaksi (
    Id           NVARCHAR(20)  PRIMARY KEY,
    Waktu        DATETIME      NOT NULL DEFAULT GETDATE(),
    PenggunaId   INT           NOT NULL REFERENCES dbo.Pengguna(Id),
    Total            DECIMAL(18,2) NOT NULL DEFAULT 0,
    JumlahItem       INT           NOT NULL DEFAULT 0,
    Status           NVARCHAR(20)  NOT NULL DEFAULT 'Berhasil',
    WaktuDibatalkan  DATETIME      NULL,
    DibatalkanOleh   INT           NULL REFERENCES dbo.Pengguna(Id)
);
GO

-- ══════════════════════════════════════════════════════════
-- TABEL: DetailTransaksi (item per transaksi)
-- ══════════════════════════════════════════════════════════
CREATE TABLE dbo.DetailTransaksi (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    TransaksiId  NVARCHAR(20) NOT NULL REFERENCES dbo.Transaksi(Id),
    ProdukId     INT          NOT NULL REFERENCES dbo.Produk(Id),
    NamaProduk   NVARCHAR(100) NOT NULL,
    Jumlah       INT          NOT NULL DEFAULT 1,
    HargaSatuan  INT          NOT NULL DEFAULT 0,
    Subtotal     INT          NOT NULL DEFAULT 0
);
GO

-- Data seed transaksi
INSERT INTO dbo.Transaksi (Id, Waktu, PenggunaId, Total, JumlahItem, Status) VALUES
('TRX-001', '2024-01-10 10:30:00', 1, 45000,  3, 'Berhasil'),
('TRX-002', '2024-01-10 11:15:00', 1, 22000,  2, 'Berhasil'),
('TRX-003', '2024-01-10 11:45:00', 2, 105000, 6, 'Berhasil'),
('TRX-004', '2024-01-10 12:00:00', 2, 15000,  1, 'Dibatalkan'),
('TRX-005', '2024-01-10 12:20:00', 1, 35000,  2, 'Berhasil');
GO

INSERT INTO dbo.DetailTransaksi (TransaksiId, ProdukId, NamaProduk, Jumlah, HargaSatuan, Subtotal) VALUES
('TRX-001', 1, 'Mie Ayam Original', 2, 15000, 30000),
('TRX-001', 6, 'Es Teh Manis',      1,  5000,  5000),
('TRX-002', 3, 'Mie Ayam Pangsit',  1, 18000, 18000),
('TRX-002', 8, 'Kerupuk Pangsit',   2,  2000,  4000),
('TRX-003', 2, 'Mie Ayam Bakso',    4, 20000, 80000),
('TRX-003', 7, 'Es Jeruk',          2,  7000, 14000),
('TRX-004', 1, 'Mie Ayam Original', 1, 15000, 15000),
('TRX-005', 2, 'Mie Ayam Bakso',    1, 20000, 20000),
('TRX-005', 5, 'Mie Yamin Pedas',   1, 17000, 17000);
GO

-- ══════════════════════════════════════════════════════════
-- TABEL: Pengaturan
-- ══════════════════════════════════════════════════════════
CREATE TABLE dbo.Pengaturan (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    NamaToko     NVARCHAR(100) NOT NULL,
    Alamat       NVARCHAR(200) NOT NULL,
    Telepon      NVARCHAR(20)  NOT NULL,
    NamaPrinter  NVARCHAR(100) NULL,
    UkuranKertas NVARCHAR(20)  NULL DEFAULT '80mm'
);
GO

INSERT INTO dbo.Pengaturan (NamaToko, Alamat, Telepon, NamaPrinter, UkuranKertas) VALUES
('Gerobak Mie Permana', 'Jl. Raya Mie No. 123', '0812-3456-7890', NULL, '80mm');
GO

-- ══════════════════════════════════════════════════════════
-- TABEL: LaporanArsip (arsip export CSV — dibaca/tulis via FileStream di app)
-- VARBINARY(MAX); upgrade ke FILESTREAM: jalankan Reports\FileStream_Setup.sql
-- ══════════════════════════════════════════════════════════
CREATE TABLE dbo.LaporanArsip (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    RowGuid      UNIQUEIDENTIFIER NOT NULL UNIQUE DEFAULT NEWID(),
    NamaFile     NVARCHAR(260) NOT NULL,
    JenisFile    NVARCHAR(50)  NOT NULL DEFAULT 'text/csv',
    UkuranByte   BIGINT        NOT NULL,
    PenggunaId   INT           NULL REFERENCES dbo.Pengguna(Id),
    WaktuSimpan  DATETIME      NOT NULL DEFAULT GETDATE(),
    IsiFile      VARBINARY(MAX) NOT NULL
);
GO

-- ══════════════════════════════════════════════════════════
-- CEK SEMUA DATA
-- ══════════════════════════════════════════════════════════
SELECT 'Pengguna' AS Tabel, COUNT(*) AS JumlahRow FROM dbo.Pengguna
UNION ALL
SELECT 'Kategori',  COUNT(*) FROM dbo.Kategori
UNION ALL
SELECT 'Produk',    COUNT(*) FROM dbo.Produk
UNION ALL
SELECT 'Transaksi', COUNT(*) FROM dbo.Transaksi
UNION ALL
SELECT 'DetailTrx', COUNT(*) FROM dbo.DetailTransaksi
UNION ALL
SELECT 'Pengaturan',COUNT(*) FROM dbo.Pengaturan
UNION ALL
SELECT 'LaporanArsip', COUNT(*) FROM dbo.LaporanArsip;
GO

-- ══════════════════════════════════════════════════════════
-- VIEW: vw_LaporanTransaksi (data source untuk Crystal Report)
-- Kolom sama dengan DatabaseHelper.AmbilSemuaTransaksiLengkap()
-- ══════════════════════════════════════════════════════════
IF OBJECT_ID('dbo.vw_LaporanTransaksi', 'V') IS NOT NULL
    DROP VIEW dbo.vw_LaporanTransaksi;
GO

CREATE VIEW dbo.vw_LaporanTransaksi AS
SELECT
    t.Id,
    t.Waktu,
    u.NamaLengkap AS Kasir,
    t.JumlahItem,
    t.Total,
    t.Status
FROM dbo.Transaksi t
INNER JOIN dbo.Pengguna u ON t.PenggunaId = u.Id;
GO

-- Preview data laporan (sama yang dipakai tombol Cetak di aplikasi)
SELECT * FROM dbo.vw_LaporanTransaksi ORDER BY Waktu DESC;
GO

-- ── INDEX UTILITY (Optimasi Performa) ────────────────────
CREATE NONCLUSTERED INDEX IX_Produk_KategoriId ON dbo.Produk(KategoriId);
CREATE NONCLUSTERED INDEX IX_Transaksi_PenggunaId ON dbo.Transaksi(PenggunaId);
CREATE NONCLUSTERED INDEX IX_DetailTransaksi_TransaksiId ON dbo.DetailTransaksi(TransaksiId);
CREATE NONCLUSTERED INDEX IX_DetailTransaksi_ProdukId ON dbo.DetailTransaksi(ProdukId);
GO
