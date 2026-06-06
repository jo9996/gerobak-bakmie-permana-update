-- ═══════════════════════════════════════════════════════════
-- Crystal Reports — data source untuk Laporan Riwayat Transaksi
-- Database: Mie Permana  |  Server: .\SQLEXPRESS
-- Jalankan di SSMS jika view belum ada.
-- ═══════════════════════════════════════════════════════════

USE [Mie Permana];
GO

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

-- Query untuk Crystal Report Designer (ODBC/OLE DB / SQL Server):
-- SELECT * FROM dbo.vw_LaporanTransaksi ORDER BY Waktu DESC

SELECT * FROM dbo.vw_LaporanTransaksi ORDER BY Waktu DESC;
GO
