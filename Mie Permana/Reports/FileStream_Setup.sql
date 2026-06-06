-- ═══════════════════════════════════════════════════════════
-- SQL Server FILESTREAM (opsional) — LaporanArsip
-- Prasyarat: SQL Server Configuration Manager → SQL Server Services
--   → SQLEXPRESS → Properties → FILESTREAM → Enable FILESTREAM
--   → centang "Allow remote clients" → OK → restart SQL Server (SQLEXPRESS)
-- Lalu jalankan script ini di SSMS sebagai Administrator.
-- ═══════════════════════════════════════════════════════════

EXEC sp_configure 'show advanced options', 1;
RECONFIGURE;
EXEC sp_configure 'filestream access level', 2;
RECONFIGURE;
GO

USE [Mie Permana];
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.filegroups WHERE name = N'FileStreamGroup'
)
BEGIN
    ALTER DATABASE [Mie Permana]
    ADD FILEGROUP FileStreamGroup CONTAINS FILESTREAM;

    ALTER DATABASE [Mie Permana]
    ADD FILE (
        NAME = MiePermanaFS,
        FILENAME = N'C:\Vispro\Mie_Permana_Week11\Mie Permana\Mie Permana\SQLData\FileStream'
    ) TO FILEGROUP FileStreamGroup;
END
GO

-- Migrasi kolom IsiFile ke FILESTREAM (hanya jika tabel sudah ada tanpa FILESTREAM)
IF EXISTS (SELECT 1 FROM sys.tables WHERE name = N'LaporanArsip')
   AND NOT EXISTS (
       SELECT 1 FROM sys.columns c
       INNER JOIN sys.tables t ON c.object_id = t.object_id
       WHERE t.name = N'LaporanArsip' AND c.name = N'IsiFile'
         AND c.is_filestream = 1
   )
BEGIN
    -- Backup data lalu buat ulang dengan FILESTREAM
    SELECT * INTO #tmpArsip FROM dbo.LaporanArsip;
    DROP TABLE dbo.LaporanArsip;

    CREATE TABLE dbo.LaporanArsip (
        Id           INT IDENTITY(1,1) PRIMARY KEY,
        RowGuid      UNIQUEIDENTIFIER ROWGUIDCOL NOT NULL UNIQUE DEFAULT NEWID(),
        NamaFile     NVARCHAR(260) NOT NULL,
        JenisFile    NVARCHAR(50)  NOT NULL DEFAULT 'text/csv',
        UkuranByte   BIGINT        NOT NULL,
        PenggunaId   INT           NULL REFERENCES dbo.Pengguna(Id),
        WaktuSimpan  DATETIME      NOT NULL DEFAULT GETDATE(),
        IsiFile      VARBINARY(MAX) FILESTREAM
    );

    SET IDENTITY_INSERT dbo.LaporanArsip ON;
    INSERT INTO dbo.LaporanArsip (Id, RowGuid, NamaFile, JenisFile, UkuranByte, PenggunaId, WaktuSimpan, IsiFile)
    SELECT Id, RowGuid, NamaFile, JenisFile, UkuranByte, PenggunaId, WaktuSimpan, IsiFile FROM #tmpArsip;
    SET IDENTITY_INSERT dbo.LaporanArsip OFF;
    DROP TABLE #tmpArsip;
END
GO

PRINT 'FILESTREAM setup selesai (jika tidak ada error di atas).';
GO
