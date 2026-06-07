using System;
using System.Collections.Generic;

namespace Mie_Permana
{
    // ── MODEL CLASSES ──────────────────────────────────────────────────────────
    // Semua class di bawah adalah representasi dari tabel database.
    // Dipakai untuk mapping data (DataTable row → object C#) supaya lebih mudah diakses.

    // Parent class 1: dasar untuk model tabel dengan Id integer.
    // Encapsulation diterapkan lewat backing field private dan validasi di property.
    public abstract class ModelDatabase
    {
        private int _id;

        public int Id
        {
            get => _id;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(Id), "Id tidak boleh negatif.");
                _id = value;
            }
        }

        public abstract string NamaTampilan { get; }

        protected static string WajibIsi(string nilai, string namaField)
        {
            if (string.IsNullOrWhiteSpace(nilai))
                throw new ArgumentException($"{namaField} tidak boleh kosong.", namaField);
            return nilai.Trim();
        }
    }

    // Parent class 2: dasar untuk model transaksi yang memakai Id string seperti TRX-001.
    public abstract class ModelTransaksi
    {
        private string _id = string.Empty;
        private string _status = "Berhasil";

        public string Id
        {
            get => _id;
            set => _id = WajibIsi(value, nameof(Id));
        }

        public DateTime Waktu { get; set; } = DateTime.Now;

        public string Status
        {
            get => _status;
            set => _status = WajibIsi(value, nameof(Status));
        }

        public abstract decimal TotalNilai { get; }

        protected static string WajibIsi(string nilai, string namaField)
        {
            if (string.IsNullOrWhiteSpace(nilai))
                throw new ArgumentException($"{namaField} tidak boleh kosong.", namaField);
            return nilai.Trim();
        }
    }

    // Child class dari ModelDatabase: data user yang bisa login.
    public class Pengguna : ModelDatabase
    {
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _namaLengkap = string.Empty;
        private string _role = "Kasir";

        public string Username
        {
            get => _username;
            set => _username = WajibIsi(value, nameof(Username));
        }

        public string Password
        {
            get => _password;
            set => _password = WajibIsi(value, nameof(Password));
        }

        public string NamaLengkap
        {
            get => _namaLengkap;
            set => _namaLengkap = WajibIsi(value, nameof(NamaLengkap));
        }

        public string Role
        {
            get => _role;
            set => _role = WajibIsi(value, nameof(Role));
        }

        public override string NamaTampilan => NamaLengkap;
    }

    // Child class dari ModelDatabase: kategori produk.
    public class Kategori : ModelDatabase
    {
        private string _namaKategori = string.Empty;

        public string NamaKategori
        {
            get => _namaKategori;
            set => _namaKategori = WajibIsi(value, nameof(NamaKategori));
        }

        public override string NamaTampilan => NamaKategori;
    }

    // Child class dari ModelDatabase: data menu yang dijual.
    public class Produk : ModelDatabase
    {
        private string _namaProduk = string.Empty;
        private int _harga;
        private int _stok;

        public string NamaProduk
        {
            get => _namaProduk;
            set => _namaProduk = WajibIsi(value, nameof(NamaProduk));
        }

        public int KategoriId { get; set; }

        public int Harga
        {
            get => _harga;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(Harga), "Harga harus lebih dari 0.");
                _harga = value;
            }
        }

        public int Stok
        {
            get => _stok;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(Stok), "Stok tidak boleh negatif.");
                _stok = value;
            }
        }

        public bool IsAktif { get; set; } = true;
        public override string NamaTampilan => NamaProduk;
    }

    // Child class dari ModelTransaksi: header/induk dari setiap transaksi
    // 1 transaksi = 1 kali kasir proses bayar, bisa berisi banyak item (lihat DetailTransaksi)
    public class Transaksi : ModelTransaksi
    {
        private string _namaKasir = string.Empty;
        private int _total;
        private int _bayar;

        public int PenggunaId { get; set; }  // FK ke Pengguna - siapa kasir yang input

        public string NamaKasir
        {
            get => _namaKasir;
            set => _namaKasir = WajibIsi(value, nameof(NamaKasir));
        }

        public int Total
        {
            get => _total;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(Total), "Total tidak boleh negatif.");
                _total = value;
            }
        }

        public int Bayar
        {
            get => _bayar;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(Bayar), "Bayar tidak boleh negatif.");
                _bayar = value;
            }
        }

        public int Kembalian { get; set; }   // Kembalian = Bayar - Total
        public override decimal TotalNilai => Total;
    }

    // Child class dari ModelDatabase: rincian item per transaksi
    // Contoh: TRX-001 beli 2 Mie + 1 Es Teh → ada 2 baris DetailTransaksi untuk TRX-001
    public class DetailTransaksi : ModelDatabase
    {
        private string _transaksiId = string.Empty;
        private string _namaProduk = string.Empty;
        private int _jumlah;
        private int _hargaSatuan;

        public string TransaksiId
        {
            get => _transaksiId;
            set => _transaksiId = WajibIsi(value, nameof(TransaksiId));
        }

        public int ProdukId { get; set; }        // FK ke Produk

        public string NamaProduk
        {
            get => _namaProduk;
            set => _namaProduk = WajibIsi(value, nameof(NamaProduk));
        }

        public int Jumlah
        {
            get => _jumlah;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(Jumlah), "Jumlah harus lebih dari 0.");
                _jumlah = value;
            }
        }

        public int HargaSatuan
        {
            get => _hargaSatuan;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(HargaSatuan), "Harga satuan harus lebih dari 0.");
                _hargaSatuan = value;
            }
        }

        public int Subtotal => Jumlah * HargaSatuan; // Dihitung otomatis, tidak disimpan terpisah di DB
        public override string NamaTampilan => NamaProduk;
    }

    // Child class dari ModelDatabase: konfigurasi toko (biasanya cuma 1 baris).
    public class Pengaturan : ModelDatabase
    {
        private string _namaToko = string.Empty;
        private string _alamatToko = string.Empty;
        private string _teleponToko = string.Empty;

        public string NamaToko
        {
            get => _namaToko;
            set => _namaToko = WajibIsi(value, nameof(NamaToko));
        }

        public string AlamatToko
        {
            get => _alamatToko;
            set => _alamatToko = value.Trim();
        }

        public string TeleponToko
        {
            get => _teleponToko;
            set => _teleponToko = value.Trim();
        }

        public override string NamaTampilan => NamaToko;
    }

    // Bukan tabel DB - objek sementara untuk isi keranjang belanja di form Kasir
    // Disimpan di List<ItemKeranjang> saat kasir input item, dihapus setelah checkout
    public class ItemKeranjang
    {
        public int IdProduk { get; set; }
        public string NamaProduk { get; set; } = string.Empty;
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
