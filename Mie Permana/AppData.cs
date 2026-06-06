using System;
using System.Collections.Generic;

namespace Mie_Permana
{
    // ── MODEL CLASSES ──────────────────────────────────────────────────────────
    // Semua class di bawah adalah representasi dari tabel database.
    // Dipakai untuk mapping data (DataTable row → object C#) supaya lebih mudah diakses.

    // Representasi tabel Pengguna - untuk data user yang bisa login
    public class Pengguna
    {
        public int Id { get; set; }             // Primary Key
        public string Username { get; set; }    // Username untuk login
        public string Password { get; set; }    // Password (plain text di demo, hash di production)
        public string NamaLengkap { get; set; } // Nama yang tampil di sidebar & title bar
        public string Role { get; set; }        // "Admin" atau "Kasir" - penentu hak akses menu
    }

    // Representasi tabel Kategori - dipakai untuk filter di POS & inventory
    public class Kategori
    {
        public int Id { get; set; }              // Primary Key
        public string NamaKategori { get; set; } // "Makanan", "Minuman", atau "Tambahan"
    }

    // Representasi tabel Produk - data menu yang dijual
    public class Produk
    {
        public int Id { get; set; }          // Primary Key
        public string NamaProduk { get; set; } // Nama menu, misal "Mie Goreng Special"
        public int KategoriId { get; set; }  // FK ke tabel Kategori
        public int Harga { get; set; }       // Harga satuan dalam Rupiah
        public int Stok { get; set; }        // Stok tersedia saat ini
        public bool IsAktif { get; set; }    // false = soft delete (tidak muncul di menu POS)
    }

    // Representasi tabel Transaksi - header/induk dari setiap transaksi
    // 1 transaksi = 1 kali kasir proses bayar, bisa berisi banyak item (lihat DetailTransaksi)
    public class Transaksi
    {
        public string Id { get; set; }       // ID transaksi, format: "TRX-001", "TRX-002", dst
        public DateTime Waktu { get; set; }  // Waktu transaksi dibuat
        public int PenggunaId { get; set; }  // FK ke Pengguna - siapa kasir yang input
        public string NamaKasir { get; set; } // Nama kasir dicopy saat transaksi (bukan FK join)
        public int Total { get; set; }       // Total harga semua item
        public int Bayar { get; set; }       // Uang yang diberikan customer
        public int Kembalian { get; set; }   // Kembalian = Bayar - Total
        public string Status { get; set; }   // "Berhasil" atau "Dibatalkan"
    }

    // Representasi tabel DetailTransaksi - rincian item per transaksi
    // Contoh: TRX-001 beli 2 Mie + 1 Es Teh → ada 2 baris DetailTransaksi untuk TRX-001
    public class DetailTransaksi
    {
        public int Id { get; set; }              // Primary Key
        public string TransaksiId { get; set; }  // FK ke Transaksi
        public int ProdukId { get; set; }        // FK ke Produk
        public string NamaProduk { get; set; }   // Nama dicopy saat transaksi agar tidak berubah jika produk diedit
        public int Jumlah { get; set; }          // Berapa qty dibeli
        public int HargaSatuan { get; set; }     // Harga saat transaksi (bukan harga sekarang)
        public int Subtotal => Jumlah * HargaSatuan; // Dihitung otomatis, tidak disimpan terpisah di DB
    }

    // Representasi tabel Pengaturan - konfigurasi toko (biasanya cuma 1 baris, Id = 1)
    public class Pengaturan
    {
        public int Id { get; set; }           // Selalu 1
        public string NamaToko { get; set; }  // Muncul di struk & header laporan
        public string AlamatToko { get; set; }
        public string TeleponToko { get; set; }
    }

    // Bukan tabel DB - objek sementara untuk isi keranjang belanja di form Kasir
    // Disimpan di List<ItemKeranjang> saat kasir input item, dihapus setelah checkout
    public class ItemKeranjang
    {
        public int IdProduk { get; set; }
        public string NamaProduk { get; set; }
        public int Harga { get; set; }
        public int Jumlah { get; set; }
        public int Subtotal => Harga * Jumlah; // Computed property, tidak perlu di-set manual
    }

    // ── STATIC CLASS: AppData ──────────────────────────────────────────────────
    // Tempat menyimpan data sesi (siapa yang login) & helper method yang dipakai di seluruh form.
    // Karena static, bisa diakses langsung: AppData.NamaPengguna, AppData.FormatRupiah(), dll.
    public static class AppData
    {
        // Data sesi pengguna yang sedang login - diisi di Login.cs saat berhasil, direset saat logout
        public static int PenggunaId = 0;          // ID dari tabel Pengguna
        public static string NamaPengguna = string.Empty; // Ditampilkan di title bar
        public static string RolePengguna = string.Empty; // "Admin" atau "Kasir" - penentu akses menu

        // Data toko - default value, bisa dioverride dari tabel Pengaturan saat load
        public static string NamaToko = "Gerobak Mie Permana";
        public static string AlamatToko = "Jl. Raya Mie No. 123";
        public static string TeleponToko = "0812-3456-7890";

        // Data untuk chart di dashboard - nilai penjualan 7 hari (Sen s/d Min)
        // Index 0 = Senin, 1 = Selasa, ... 6 = Minggu
        public static int[] ArrDataChart = { 1500, 2100, 1700, 2700, 3100, 4500, 3600 };
        public static string[] ArrLabelHari = { "Sen", "Sel", "Rab", "Kam", "Jum", "Sab", "Min" };

        // Daftar kategori untuk tombol filter di form Kasir
        public static string[] ArrKategori = { "Semua", "Makanan", "Minuman", "Tambahan" };

        // Format angka ke Rupiah - misal 15000 → "Rp 15.000"
        // Dipakai di semua form untuk tampilkan harga, total, kembalian, dsb
        public static string FormatRupiah(int nilai)
        {
            return "Rp " + nilai.ToString("N0").Replace(",", "."); // N0 = pemisah ribuan, ganti koma → titik
        }

        // Overload untuk decimal (kalau ada perhitungan yang menghasilkan desimal)
        public static string FormatRupiah(decimal nilai)
        {
            return "Rp " + nilai.ToString("N0").Replace(",", ".");
        }

        // Printer — disimpan di tabel Pengaturan
        public static string NamaPrinter = string.Empty;
        public static string UkuranKertas = "80mm";

        /// <summary>Muat pengaturan toko & printer dari database ke AppData.</summary>
        public static void MuatPengaturanDariDatabase()
        {
            DatabaseHelper.MuatPengaturanKeAppData();
        }

        /// <summary>Perbarui nilai toko di memori setelah simpan ke database.</summary>
        public static void SetPengaturanToko(string namaToko, string alamat, string telepon)
        {
            NamaToko = namaToko;
            AlamatToko = alamat;
            TeleponToko = telepon;
        }

        /// <summary>Perbarui konfigurasi printer di memori setelah simpan ke database.</summary>
        public static void SetPengaturanPrinter(string namaPrinter, string ukuranKertas)
        {
            NamaPrinter = namaPrinter;
            UkuranKertas = ukuranKertas;
        }

        // Hapus semua data sesi - dipanggil saat user logout agar user berikutnya mulai bersih
        public static void ResetSesi()
        {
            PenggunaId = 0;
            NamaPengguna = string.Empty;
            RolePengguna = string.Empty;
            ArrDataChart = new int[7] { 1500, 2100, 1700, 2700, 3100, 4500, 3600 };
        }
    }
}
