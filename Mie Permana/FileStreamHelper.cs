using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Mie_Permana
{
    /// <summary>
    /// Week 11 — FileStream: export CSV/Excel (pemisah ; agar tabel terbaca di Excel Indonesia).
    /// </summary>
    public static class FileStreamHelper
    {
        private const int BufferSize = 8192;

        /// <summary>Pemisah kolom — titik koma supaya Excel Indonesia memecah ke banyak kolom, bukan satu baris.</summary>
        private const char Delimiter = ';';

        private static readonly string[] HeaderTabel = {
            "ID Transaksi", "Waktu", "Kasir", "Jumlah Item", "Total (Rp)", "Status"
        };

        public static void TulisCsvLaporanTransaksi(
            string path,
            DataTable dt,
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
                dt.Rows.Count.ToString(CultureInfo.InvariantCulture));
            TulisBarisKosong(writer);

            // ── Header tabel transaksi (satu baris, banyak kolom) ───────────
            TulisBaris(writer, HeaderTabel);

            // ── Data — satu transaksi = satu baris ──────────────────────────
            int countBerhasil = 0;
            int countBatal = 0;
            decimal grandTotal = 0;

            foreach (DataRow row in dt.Rows)
            {
                string status = NormalisasiStatus(row["Status"]?.ToString());
                decimal total = row["Total"] != DBNull.Value
                    ? Convert.ToDecimal(row["Total"])
                    : 0;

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
                    NormalisasiId(row["Id"]?.ToString()),
                    NormalisasiWaktu(row["Waktu"]),
                    NormalisasiTeks(row["Kasir"]?.ToString()),
                    NormalisasiAngka(row["JumlahItem"]),
                    NormalisasiRupiah(total),
                    status);
            }

            // ── Ringkasan — tiap item satu baris ────────────────────────────
            TulisBarisKosong(writer);
            TulisBaris(writer, "RINGKASAN");
            TulisBaris(writer, "Total Transaksi",
                dt.Rows.Count.ToString(CultureInfo.InvariantCulture));
            TulisBaris(writer, "Transaksi Berhasil",
                countBerhasil.ToString(CultureInfo.InvariantCulture));
            TulisBaris(writer, "Transaksi Batal",
                countBatal.ToString(CultureInfo.InvariantCulture));
            TulisBaris(writer, "Grand Total (Rp)",
                grandTotal.ToString("0", CultureInfo.InvariantCulture));

            writer.Flush();
            fs.Flush(true);
        }

        public static void TulisCsvKeFile(string path, DataTable dt) =>
            TulisCsvLaporanTransaksi(
                path, dt,
                judulLaporan: "LAPORAN RIWAYAT TRANSAKSI",
                namaToko: AppData.NamaToko,
                alamatToko: AppData.AlamatToko,
                teleponToko: AppData.TeleponToko,
                dicetakOleh: string.IsNullOrEmpty(AppData.NamaPengguna) ? "Sistem" : AppData.NamaPengguna);

        private static void TulisBaris(StreamWriter writer, params string[] kolom) =>
            writer.WriteLine(string.Join(Delimiter, kolom.Select(EscapeField)));

        private static void TulisBarisKosong(StreamWriter writer) =>
            writer.WriteLine();

        private static string NormalisasiId(string? id) =>
            NormalisasiTeks(id).ToUpperInvariant();

        private static string NormalisasiTeks(string? teks) =>
            (teks ?? string.Empty).Trim();

        private static string NormalisasiStatus(string? status)
        {
            string s = NormalisasiTeks(status);
            if (s.Equals("Berhasil", StringComparison.OrdinalIgnoreCase)) return "Berhasil";
            if (s.Equals("Dibatalkan", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("Batal", StringComparison.OrdinalIgnoreCase)) return "Dibatalkan";
            return string.IsNullOrEmpty(s) ? "Tidak Diketahui" : s;
        }

        private static string NormalisasiWaktu(object? waktu)
        {
            if (waktu == null || waktu == DBNull.Value) return "";
            return Convert.ToDateTime(waktu).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }

        private static string NormalisasiAngka(object? nilai)
        {
            if (nilai == null || nilai == DBNull.Value) return "0";
            return Convert.ToInt32(nilai).ToString(CultureInfo.InvariantCulture);
        }

        private static string NormalisasiRupiah(decimal total) =>
            decimal.Truncate(total).ToString("0", CultureInfo.InvariantCulture);

        /// <summary>Folder default untuk demo File &amp; Stream (read.txt / write.txt).</summary>
        public static string FolderDataAplikasi =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        public static string PathReadTxt => Path.Combine(FolderDataAplikasi, "read.txt");
        public static string PathWriteTxt => Path.Combine(FolderDataAplikasi, "write.txt");

        /// <summary>Baca seluruh isi file teks memakai StreamReader + FileStream.</summary>
        public static string BacaFileTeks(string path)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, useAsync: false);
            using var reader = new StreamReader(fs, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        /// <summary>Tulis konten ke file teks memakai StreamWriter + FileStream.</summary>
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

        /// <summary>Baca file read.txt dari folder Data aplikasi.</summary>
        public static string BacaReadTxt() => BacaFileTeks(PathReadTxt);

        /// <summary>Tulis konten ke write.txt di folder Data aplikasi.</summary>
        public static void TulisWriteTxt(string konten) => TulisFileTeks(PathWriteTxt, konten);

        /// <summary>Pastikan read.txt ada dengan konten contoh bila belum dibuat.</summary>
        public static void PastikanReadTxtContoh()
        {
            if (File.Exists(PathReadTxt)) return;
            TulisFileTeks(PathReadTxt,
                "=== Mie Permana — Contoh File Teks (read.txt) ===\r\n" +
                "File ini dibaca memakai StreamReader + FileStream.\r\n" +
                "Gunakan tombol 'Baca read.txt' di tab File & Stream.\r\n" +
                $"Dibuat: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        }

        /// <summary>Export DataTable produk ke CSV sederhana.</summary>
        public static void TulisCsvInventori(string path, DataTable dt)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: false);
            using var writer = new StreamWriter(fs, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true))
            {
                NewLine = "\r\n"
            };

            TulisBaris(writer, "Nama Produk", "Kategori", "Harga (Rp)", "Stok", "Status");
            foreach (DataRow row in dt.Rows)
            {
                int stok = Convert.ToInt32(row["Stok"]);
                TulisBaris(writer,
                    NormalisasiTeks(row["NamaProduk"]?.ToString()),
                    NormalisasiTeks(row["Kategori"]?.ToString()),
                    NormalisasiAngka(row["Harga"]),
                    stok.ToString(CultureInfo.InvariantCulture),
                    stok < 10 ? "Low Stock" : "In Stock");
            }
            writer.Flush();
            fs.Flush(true);
        }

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

        public static void TulisByteArrayKeFile(string path, byte[] data)
        {
            using FileStream fs = new FileStream(
                path, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: false);

            fs.Write(data, 0, data.Length);
            fs.Flush(true);
        }

        public static void SalinStream(Stream sumber, Stream tujuan)
        {
            byte[] buffer = new byte[BufferSize];
            int read;
            while ((read = sumber.Read(buffer, 0, buffer.Length)) > 0)
                tujuan.Write(buffer, 0, read);
        }

        private static string EscapeField(string value)
        {
            if (value.Contains(Delimiter) || value.Contains('"') ||
                value.Contains('\n') || value.Contains('\r'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
