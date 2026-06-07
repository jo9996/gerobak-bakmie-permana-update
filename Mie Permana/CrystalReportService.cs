using System.Windows.Forms;

namespace Mie_Permana
{
    /// <summary>
    /// Satu pintu untuk semua Crystal Report: struk & laporan.
    /// </summary>
    public static class CrystalReportService
    {
        /// <summary>
        /// Preview + cetak struk setelah pembayaran kasir.
        /// </summary>
        public static void CetakStruk(string transaksiId, int bayar, int kembalian, IWin32Window? owner = null)
        {
            ValidasiBisaCetakStruk(transaksiId);
            var struk = StrukPembayaran.MuatDariDatabase(transaksiId, bayar, kembalian);
            struk.TampilkanCrystalReport(owner);
        }

        /// <summary>
        /// Cetak ulang struk dari riwayat (tanpa info bayar/kembalian).
        /// </summary>
        public static void CetakStrukUlang(string transaksiId, IWin32Window? owner = null)
        {
            ValidasiBisaCetakStruk(transaksiId);
            var struk = StrukPembayaran.MuatDariDatabase(transaksiId);
            struk.TampilkanCrystalReport(owner);
        }

        private static void ValidasiBisaCetakStruk(string transaksiId)
        {
            if (!DatabaseHelper.BisaCetakStruk(transaksiId, out string pesan))
                throw new InvalidOperationException(pesan);
        }

        /// <summary>
        /// Laporan riwayat transaksi (tabel lengkap).
        /// </summary>
        public static void CetakLaporanRiwayat(
            System.Data.DataTable dt,
            string namaToko,
            string alamatToko,
            string teleponToko,
            IWin32Window? owner = null)
        {
            var laporan = new LaporanTransaksi(dt, namaToko, alamatToko, teleponToko);
            laporan.TampilkanCrystalReport(owner);
        }

        /// <summary>
        /// Cetak laporan riwayat dengan teks parameter (ditampilkan di header laporan).
        /// </summary>
        public static void CetakLaporanRiwayat(
            System.Data.DataTable dt,
            string namaToko,
            string alamatToko,
            string teleponToko,
            string? filterText,
            IWin32Window? owner = null)
        {
            var laporan = new LaporanTransaksi(dt, namaToko, alamatToko, teleponToko, filterText);
            laporan.TampilkanCrystalReport(owner);
        }

        /// <summary>Laporan inventori stok produk dengan filter kategori.</summary>
        public static void CetakLaporanInventori(
            System.Data.DataTable dt,
            string namaToko,
            string alamatToko,
            string teleponToko,
            string? filterText,
            IWin32Window? owner = null)
        {
            var laporan = new LaporanInventori(dt, namaToko, alamatToko, teleponToko, filterText);
            laporan.TampilkanCrystalReport(owner);
        }

        /// <summary>Laporan penjualan per kategori dengan filter tanggal.</summary>
        public static void CetakLaporanPenjualanKategori(
            System.Data.DataTable dt,
            string namaToko,
            string alamatToko,
            string teleponToko,
            string? filterText,
            IWin32Window? owner = null)
        {
            var laporan = new LaporanPenjualanKategori(dt, namaToko, alamatToko, teleponToko, filterText);
            laporan.TampilkanCrystalReport(owner);
        }
    }
}
