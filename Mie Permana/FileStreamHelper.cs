using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Mie_Permana
{
    // Deskripsi:
    // Week 11 — FileStream: export CSV/Excel (pemisah ; agar tabel terbaca di Excel Indonesia).
    
    public static class FileStreamHelper
    {
        private const int BufferSize = 8192;

        // Pemisah kolom — titik koma supaya Excel Indonesia memecah ke banyak kolom, bukan satu baris.
        private const char Delimiter = ';';

        private static readonly string[] HeaderTabel = {
            "ID Transaksi", "Waktu", "Kasir", "Jumlah Item", "Total (Rp)", "Status"
        };

        public static void TulisCsvLaporanTransaksi(
            string path,
            List<Transaksi> dt,
            string judulLaporan,
            string namaToko,
            string alamatToko,
            string teleponToko,
            string dicetakOleh)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: false);

            using var writer = new StreamWriter(
                fs, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true))
            {
                NewLine = "\r\n"
            };

            DateTime waktuCetak = DateTime.Now;

            // ── Judul laporan (satu sel, baris sendiri) ─────────────────────
            TulisBaris(writer, judulLaporan);
            TulisBarisKosong(writer);

            // ── Info toko — tiap field satu baris, 2 kolom (Label | Nilai) ──
            TulisBaris(writer, "Nama Toko", namaToko);
            TulisBaris(writer, "Alamat", alamatToko);
            TulisBaris(writer, "Telepon", teleponToko);
            TulisBaris(writer, "Dicetak Pada",
                waktuCetak.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            TulisBaris(writer, "Dicetak Oleh", NormalisasiTeks(dicetakOleh));
            TulisBaris(writer, "Jumlah Record",
                dt.Count.ToString(CultureInfo.InvariantCulture));
            TulisBarisKosong(writer);

            // ── Header tabel transaksi (satu baris, banyak kolom) ───────────
            TulisBaris(writer, HeaderTabel);

            // ── Data — satu transaksi = satu baris ──────────────────────────
            int countBerhasil = 0;
            int countBatal = 0;
            decimal grandTotal = 0;

            foreach (var row in dt)
            {
                string status = NormalisasiStatus(row.Status);
                decimal total = row.Total;

                if (status == "Berhasil")
                {
                    countBerhasil++;
                    grandTotal += total;
                }
                else
                {
                    countBatal++;
                }

                TulisBaris(writer,
                    NormalisasiId(row.Id),
                    NormalisasiWaktu(row.Waktu),
                    NormalisasiTeks(row.NamaKasir),
                    NormalisasiAngka(row.JumlahItem),
                    NormalisasiRupiah(total),
                    status);
            }

            // ── Ringkasan — tiap item satu baris ────────────────────────────
            TulisBarisKosong(writer);
            TulisBaris(writer, "RINGKASAN");
            TulisBaris(writer, "Total Transaksi",
                dt.Count.ToString(CultureInfo.InvariantCulture));
            TulisBaris(writer, "Transaksi Berhasil",
                countBerhasil.ToString(CultureInfo.InvariantCulture));
            TulisBaris(writer, "Transaksi Batal",
                countBatal.ToString(CultureInfo.InvariantCulture));
            TulisBaris(writer, "Grand Total (Rp)",
                grandTotal.ToString("0", CultureInfo.InvariantCulture));

            writer.Flush();
            fs.Flush(true);
        }

        // Method untuk melakukan operasi TulisCsvKeFile
        public static void TulisCsvKeFile(string path, List<Transaksi> dt) =>
            TulisCsvLaporanTransaksi(
                path, dt,
                judulLaporan: "LAPORAN RIWAYAT TRANSAKSI",
                namaToko: AppData.NamaToko,
                alamatToko: AppData.AlamatToko,
                teleponToko: AppData.TeleponToko,
                dicetakOleh: string.IsNullOrEmpty(AppData.NamaPengguna) ? "Sistem" : AppData.NamaPengguna);

        // Method untuk melakukan operasi TulisBaris
        private static void TulisBaris(StreamWriter writer, params string[] kolom) =>
            writer.WriteLine(string.Join(Delimiter, kolom.Select(EscapeField)));

        // Method untuk melakukan operasi TulisBarisKosong
        private static void TulisBarisKosong(StreamWriter writer) =>
            writer.WriteLine();

        // Method untuk melakukan operasi NormalisasiId
        private static string NormalisasiId(string? id) =>
            NormalisasiTeks(id).ToUpperInvariant();

        // Method untuk melakukan operasi NormalisasiTeks
        private static string NormalisasiTeks(string? teks) =>
            (teks ?? string.Empty).Trim();

        // Method untuk melakukan operasi NormalisasiStatus
        private static string NormalisasiStatus(string? status)
        {
            string s = NormalisasiTeks(status);
            if (s.Equals("Berhasil", StringComparison.OrdinalIgnoreCase)) return "Berhasil";
            if (s.Equals("Dibatalkan", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("Batal", StringComparison.OrdinalIgnoreCase)) return "Dibatalkan";
            return string.IsNullOrEmpty(s) ? "Tidak Diketahui" : s;
        }

        // Method untuk melakukan operasi NormalisasiWaktu
        private static string NormalisasiWaktu(object? waktu)
        {
            if (waktu == null || waktu == DBNull.Value) return "";
            return Convert.ToDateTime(waktu).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }

        // Method untuk melakukan operasi NormalisasiAngka
        private static string NormalisasiAngka(object? nilai)
        {
            if (nilai == null || nilai == DBNull.Value) return "0";
            return Convert.ToInt32(nilai).ToString(CultureInfo.InvariantCulture);
        }

        // Method untuk melakukan operasi NormalisasiRupiah
        private static string NormalisasiRupiah(decimal total) =>
            decimal.Truncate(total).ToString("0", CultureInfo.InvariantCulture);

        // Folder default untuk demo File &amp; Stream (read.txt / write.txt).
        public static string FolderDataAplikasi =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        public static string PathReadTxt => Path.Combine(FolderDataAplikasi, "read.txt");
        public static string PathWriteTxt => Path.Combine(FolderDataAplikasi, "write.txt");

        // Baca seluruh isi file teks memakai StreamReader + FileStream.
        public static string BacaFileTeks(string path)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, useAsync: false);
            using var reader = new StreamReader(fs, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        // Tulis konten ke file teks memakai StreamWriter + FileStream.
        public static void TulisFileTeks(string path, string konten)
        {
            string? folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            using FileStream fs = new FileStream(
                path, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: false);
            using var writer = new StreamWriter(fs, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true))
            {
                NewLine = "\r\n"
            };
            writer.Write(konten ?? string.Empty);
            writer.Flush();
            fs.Flush(true);
        }

        // Baca file read.txt dari folder Data aplikasi.
        public static string BacaReadTxt() => BacaFileTeks(PathReadTxt);

        // Tulis konten ke write.txt di folder Data aplikasi.
        public static void TulisWriteTxt(string konten) => TulisFileTeks(PathWriteTxt, konten);

        // Pastikan read.txt ada dengan konten contoh bila belum dibuat.
        public static void PastikanReadTxtContoh()
        {
            if (File.Exists(PathReadTxt)) return;
            TulisFileTeks(PathReadTxt,
                "=== Mie Permana — Contoh File Teks (read.txt) ===\r\n" +
                "File ini dibaca memakai StreamReader + FileStream.\r\n" +
                "Gunakan tombol 'Baca read.txt' di tab File & Stream.\r\n" +
                $"Dibuat: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        }

        // Export List<Produk> produk ke CSV sederhana.
        public static void TulisCsvInventori(string path, List<Produk> list)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: false);
            using var writer = new StreamWriter(fs, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true))
            {
                NewLine = "\r\n"
            };

            TulisBaris(writer, "Nama Produk", "Kategori", "Harga (Rp)", "Stok", "Status");
            foreach (var p in list)
            {
                int stok = p.Stok;
                TulisBaris(writer,
                    NormalisasiTeks(p.NamaProduk),
                    NormalisasiTeks(p.Kategori),
                    NormalisasiAngka(p.Harga),
                    stok.ToString(CultureInfo.InvariantCulture),
                    stok < 10 ? "Low Stock" : "In Stock");
            }
            writer.Flush();
            fs.Flush(true);
        }

        // Export List<Transaksi> transaksi ke TXT terformat rapi.
        public static void TulisTxtLaporanTransaksi(
            string path,
            List<Transaksi> dt,
            string judulLaporan,
            string namaToko,
            string alamatToko,
            string teleponToko,
            string dicetakOleh)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: false);

            using var writer = new StreamWriter(
                fs, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true))
            {
                NewLine = "\r\n"
            };

            DateTime waktuCetak = DateTime.Now;

            writer.WriteLine("====================================================================================================");
            writer.WriteLine($" {judulLaporan}");
            writer.WriteLine("====================================================================================================");
            writer.WriteLine($"Nama Toko    : {namaToko}");
            writer.WriteLine($"Alamat       : {alamatToko}");
            writer.WriteLine($"Telepon      : {teleponToko}");
            writer.WriteLine($"Dicetak Pada : {waktuCetak.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}");
            writer.WriteLine($"Dicetak Oleh : {NormalisasiTeks(dicetakOleh)}");
            writer.WriteLine($"Jumlah Record: {dt.Count}");
            writer.WriteLine("====================================================================================================");
            writer.WriteLine();

            // Table Header
            string format = "| {0,-18} | {1,-19} | {2,-18} | {3,12} | {4,15} | {5,-12} |";
            string line = "------------------------------------------------------------------------------------------------------";
            writer.WriteLine(line);
            writer.WriteLine(string.Format(format, "ID Transaksi", "Waktu", "Kasir", "Jumlah Item", "Total (Rp)", "Status"));
            writer.WriteLine(line);

            int countBerhasil = 0;
            int countBatal = 0;
            decimal grandTotal = 0;

            foreach (var row in dt)
            {
                string status = NormalisasiStatus(row.Status);
                decimal total = row.Total;

                if (status == "Berhasil")
                {
                    countBerhasil++;
                    grandTotal += total;
                }
                else
                {
                    countBatal++;
                }

                string idStr = NormalisasiId(row.Id);
                string waktuStr = NormalisasiWaktu(row.Waktu);
                string kasirStr = NormalisasiTeks(row.NamaKasir);
                string qtyStr = NormalisasiAngka(row.JumlahItem);
                string totalStr = NormalisasiRupiah(total);

                writer.WriteLine(string.Format(format, idStr, waktuStr, kasirStr, qtyStr, totalStr, status));
            }
            writer.WriteLine(line);
            writer.WriteLine();

            writer.WriteLine("RINGKASAN:");
            writer.WriteLine($"Total Transaksi    : {dt.Count}");
            writer.WriteLine($"Transaksi Berhasil : {countBerhasil}");
            writer.WriteLine($"Transaksi Batal    : {countBatal}");
            writer.WriteLine($"Grand Total (Rp)   : {grandTotal.ToString("0", CultureInfo.InvariantCulture)}");
            writer.WriteLine("====================================================================================================");

            writer.Flush();
            fs.Flush(true);
        }

        // Export List<Produk> produk ke TXT terformat rapi.
        public static void TulisTxtInventori(string path, List<Produk> list)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: false);
            using var writer = new StreamWriter(fs, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true))
            {
                NewLine = "\r\n"
            };

            writer.WriteLine("====================================================================================================");
            writer.WriteLine("                                   LAPORAN INVENTORI PRODUK                                        ");
            writer.WriteLine("====================================================================================================");
            writer.WriteLine($"Dicetak Pada : {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}");
            writer.WriteLine($"Jumlah Item  : {list.Count}");
            writer.WriteLine("====================================================================================================");
            writer.WriteLine();

            string format = "| {0,-30} | {1,-20} | {2,15} | {3,10} | {4,-12} |";
            string line = "------------------------------------------------------------------------------------------------------";
            writer.WriteLine(line);
            writer.WriteLine(string.Format(format, "Nama Produk", "Kategori", "Harga (Rp)", "Stok", "Status"));
            writer.WriteLine(line);

            foreach (var p in list)
            {
                int stok = p.Stok;
                string namaStr = NormalisasiTeks(p.NamaProduk);
                string katStr = NormalisasiTeks(p.Kategori);
                string hargaStr = NormalisasiAngka(p.Harga);
                string stokStr = stok.ToString(CultureInfo.InvariantCulture);
                string statusStr = stok < 10 ? "Low Stock" : "In Stock";

                writer.WriteLine(string.Format(format, namaStr, katStr, hargaStr, stokStr, statusStr));
            }
            writer.WriteLine(line);

            writer.Flush();
            fs.Flush(true);
        }

        // Method untuk melakukan operasi BacaFileKeByteArray
        public static byte[] BacaFileKeByteArray(string path)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, useAsync: false);

            if (fs.Length > int.MaxValue)
                throw new InvalidOperationException("File terlalu besar untuk diarsipkan.");

            byte[] buffer = new byte[fs.Length];
            int totalRead = 0;
            while (totalRead < buffer.Length)
            {
                int read = fs.Read(buffer, totalRead, buffer.Length - totalRead);
                if (read == 0) break;
                totalRead += read;
            }

            return buffer;
        }

        // Method untuk melakukan operasi TulisByteArrayKeFile
        public static void TulisByteArrayKeFile(string path, byte[] data)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: false);

            fs.Write(data, 0, data.Length);
            fs.Flush(true);
        }

        // Method untuk melakukan operasi SalinStream
        public static void SalinStream(Stream sumber, Stream tujuan)
        {
            byte[] buffer = new byte[BufferSize];
            int read;
            while ((read = sumber.Read(buffer, 0, buffer.Length)) > 0)
                tujuan.Write(buffer, 0, read);
        }

        // Method untuk melakukan operasi EscapeField
        private static string EscapeField(string value)
        {
            if (value.Contains(Delimiter) || value.Contains('"') ||
                value.Contains('\n') || value.Contains('\r'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
