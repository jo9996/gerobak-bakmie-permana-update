using System.Collections.Generic;
using System.Windows.Forms;

namespace Mie_Permana
{
    // Satu pintu untuk semua Crystal Report: struk & laporan.
    public static class CrystalReportService
    {
        // Preview + cetak struk setelah pembayaran kasir.
        public static void CetakStruk(string transaksiId, int bayar, int kembalian, IWin32Window? owner = null)
        {
            ValidasiBisaCetakStruk(transaksiId);
            var struk = StrukPembayaran.MuatDariDatabase(transaksiId, bayar, kembalian);
            struk.TampilkanCrystalReport(owner);
        }

        // Cetak ulang struk dari riwayat (tanpa info bayar/kembalian).
        public static void CetakStrukUlang(string transaksiId, IWin32Window? owner = null)
        {
            ValidasiBisaCetakStruk(transaksiId);
            var struk = StrukPembayaran.MuatDariDatabase(transaksiId);
            struk.TampilkanCrystalReport(owner);
        }

        // Melakukan validasi kelayakan cetak struk berdasarkan status transaksi di database
        private static void ValidasiBisaCetakStruk(string transaksiId)
        {
            if (!DatabaseHelper.BisaCetakStruk(transaksiId, out string pesan))
                throw new InvalidOperationException(pesan);
        }

        // Laporan riwayat transaksi (tabel lengkap).
        public static void CetakLaporanRiwayat(
            List<Transaksi> dt,
            string namaToko,
            string alamatToko,
            string teleponToko,
            IWin32Window? owner = null)
        {
            var laporan = new LaporanTransaksi(dt, namaToko, alamatToko, teleponToko);
            laporan.TampilkanCrystalReport(owner);
        }

        // Cetak laporan riwayat dengan teks parameter (ditampilkan di header laporan).
        public static void CetakLaporanRiwayat(
            List<Transaksi> dt,
            string namaToko,
            string alamatToko,
            string teleponToko,
            string? filterText,
            IWin32Window? owner = null)
        {
            var laporan = new LaporanTransaksi(dt, namaToko, alamatToko, teleponToko, filterText);
            laporan.TampilkanCrystalReport(owner);
        }

        // Laporan inventori stok produk dengan filter kategori.
        public static void CetakLaporanInventori(
            List<Produk> dt,
            string namaToko,
            string alamatToko,
            string teleponToko,
            string? filterText,
            IWin32Window? owner = null)
        {
            var laporan = new LaporanInventori(dt, namaToko, alamatToko, teleponToko, filterText);
            laporan.TampilkanCrystalReport(owner);
        }

        // Laporan penjualan per kategori dengan filter tanggal.
        public static void CetakLaporanPenjualanKategori(
            List<KategoriPenjualan> dt,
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
