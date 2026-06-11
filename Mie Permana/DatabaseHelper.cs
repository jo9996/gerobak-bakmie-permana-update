using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace Mie_Permana
{
    // Helper class untuk koneksi ADO.NET ke SQL Server
    // Week 9 - ADO.NET: Connection, Command, DataReader, DataAdapter
    public static class DatabaseHelper
    {
        // ── Connection String 
        private static readonly string _connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=Mie Permana;Integrated Security=True;TrustServerCertificate=True;";

        // ── Method: buat koneksi baru (Week 9 - Connection Object) ──
        public static SqlConnection BuatKoneksi()
        {
            return new SqlConnection(_connectionString);
        }

        // ── Method: test koneksi (Week 9) ─────────────────
        public static bool TestKoneksi()
        {
            try
            {
                using (SqlConnection conn = BuatKoneksi())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Method untuk melakukan operasi PastikanTeksWajib
        private static string PastikanTeksWajib(string nilai, string namaField)
        {
            if (string.IsNullOrWhiteSpace(nilai))
                throw new ArgumentException($"{namaField} tidak boleh kosong.", namaField);
            return nilai.Trim();
        }

        // Method untuk melakukan operasi PastikanIdValid
        private static void PastikanIdValid(int id, string namaField)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(namaField, $"{namaField} harus lebih dari 0.");
        }

        // Method untuk melakukan operasi ValidasiProdukInput
        private static void ValidasiProdukInput(string nama, string kategori, int harga, int stok)
        {
            PastikanTeksWajib(nama, nameof(nama));
            PastikanTeksWajib(kategori, nameof(kategori));
            if (harga <= 0)
                throw new ArgumentOutOfRangeException(nameof(harga), "Harga harus lebih dari 0.");
            if (stok < 0)
                throw new ArgumentOutOfRangeException(nameof(stok), "Stok tidak boleh negatif.");
        }

        // Method untuk melakukan operasi ValidasiPenggunaInput
        private static void ValidasiPenggunaInput(string username, string password, string namaLengkap, string role)
        {
            PastikanTeksWajib(username, nameof(username));
            PastikanTeksWajib(password, nameof(password));
            PastikanTeksWajib(namaLengkap, nameof(namaLengkap));
            role = PastikanTeksWajib(role, nameof(role));
            if (username.Trim().Length < 3)
                throw new ArgumentException("Username minimal 3 karakter.", nameof(username));
            if (password.Trim().Length < 6)
                throw new ArgumentException("Password minimal 6 karakter.", nameof(password));
            if (!role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                && !role.Equals("Kasir", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Role harus Admin atau Kasir.", nameof(role));
            }
        }

        // Method untuk melakukan operasi ValidasiPengaturanInput
        private static void ValidasiPengaturanInput(string namaToko, string telepon)
        {
            PastikanTeksWajib(namaToko, nameof(namaToko));
            if (!string.IsNullOrWhiteSpace(telepon) && telepon.Trim().Length < 6)
                throw new ArgumentException("Nomor telepon minimal 6 karakter.", nameof(telepon));
        }

        private static void ValidasiTransaksiInput(string trxId, int penggunaId,
            decimal total, int jumlahItem, List<ItemKeranjangDB> items)
        {
            PastikanTeksWajib(trxId, nameof(trxId));
            PastikanIdValid(penggunaId, nameof(penggunaId));
            if (total <= 0)
                throw new ArgumentOutOfRangeException(nameof(total), "Total transaksi harus lebih dari 0.");
            if (jumlahItem <= 0)
                throw new ArgumentOutOfRangeException(nameof(jumlahItem), "Jumlah item harus lebih dari 0.");
            if (items == null || items.Count == 0)
                throw new ArgumentException("Detail transaksi tidak boleh kosong.", nameof(items));

            foreach (var item in items)
            {
                PastikanIdValid(item.ProdukId, nameof(item.ProdukId));
                PastikanTeksWajib(item.Nama, nameof(item.Nama));
                if (item.Harga <= 0)
                    throw new ArgumentOutOfRangeException(nameof(item.Harga), "Harga item harus lebih dari 0.");
                if (item.Jumlah <= 0)
                    throw new ArgumentOutOfRangeException(nameof(item.Jumlah), "Jumlah item harus lebih dari 0.");
            }
        }

        private static void ValidasiDetailTransaksiInput(string transaksiId, int produkId,
            string namaProduk, int jumlah, int hargaSatuan)
        {
            PastikanTeksWajib(transaksiId, nameof(transaksiId));
            PastikanIdValid(produkId, nameof(produkId));
            PastikanTeksWajib(namaProduk, nameof(namaProduk));
            if (jumlah <= 0)
                throw new ArgumentOutOfRangeException(nameof(jumlah), "Jumlah harus lebih dari 0.");
            if (hargaSatuan <= 0)
                throw new ArgumentOutOfRangeException(nameof(hargaSatuan), "Harga satuan harus lebih dari 0.");
        }

        // ── PENGGUNA ──

        // Cek login dari database (Week 9 - DataReader)
        public static Pengguna? CekLogin(string username, string password)
        {
            username = PastikanTeksWajib(username, nameof(username));
            password = PastikanTeksWajib(password, nameof(password));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "SELECT Id, Username, NamaLengkap, Role FROM Pengguna " +
                             "WHERE Username = @user AND Password = @pass";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Pengguna
                            {
                                Id = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                NamaLengkap = reader.GetString(2),
                                Role = reader.GetString(3)
                            };
                        }
                    }
                }
                return null;
            }
        }

        // Method untuk melakukan operasi AmbilSemuaPengguna
        public static DataTable AmbilSemuaPengguna()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "SELECT Id, Username, NamaLengkap, Role FROM Pengguna ORDER BY Id";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Method untuk melakukan operasi TambahPengguna
        public static bool TambahPengguna(string username, string password, string namaLengkap, string role)
        {
            ValidasiPenggunaInput(username, password, namaLengkap, role);

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"INSERT INTO Pengguna (Username, Password, NamaLengkap, Role)
                               VALUES (@username, @password, @nama, @role)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", username.Trim());
                cmd.Parameters.AddWithValue("@password", password.Trim());
                cmd.Parameters.AddWithValue("@nama", namaLengkap.Trim());
                cmd.Parameters.AddWithValue("@role", role.Trim());
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi UpdatePengguna
        public static bool UpdatePengguna(int id, string username, string namaLengkap, string role)
        {
            PastikanIdValid(id, nameof(id));
            PastikanTeksWajib(username, nameof(username));
            PastikanTeksWajib(namaLengkap, nameof(namaLengkap));
            role = PastikanTeksWajib(role, nameof(role));
            if (username.Trim().Length < 3)
                throw new ArgumentException("Username minimal 3 karakter.", nameof(username));
            if (!role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                && !role.Equals("Kasir", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Role harus Admin atau Kasir.", nameof(role));
            }

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"UPDATE Pengguna
                               SET Username = @username, NamaLengkap = @nama, Role = @role
                               WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@username", username.Trim());
                cmd.Parameters.AddWithValue("@nama", namaLengkap.Trim());
                cmd.Parameters.AddWithValue("@role", role.Trim());
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi HapusPengguna
        public static bool HapusPengguna(int id)
        {
            PastikanIdValid(id, nameof(id));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "DELETE FROM Pengguna WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ── PRODUK — CRUD (Week 10) ──

        // Ambil semua produk (Week 9 - DataReader + List<Produk>)
        public static List<Produk> AmbilSemuaProduk()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"SELECT p.Id, p.NamaProduk, k.NamaKategori AS Kategori,
                               p.Harga, p.Stok, p.IsAktif, p.KategoriId
                               FROM Produk p
                               INNER JOIN Kategori k ON p.KategoriId = k.Id
                               WHERE p.IsAktif = 1
                               ORDER BY p.Id";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    var list = new List<Produk>();
                    while (reader.Read())
                    {
                        list.Add(new Produk
                        {
                            Id = reader.GetInt32(0),
                            NamaProduk = reader.GetString(1),
                            Kategori = reader.GetString(2),
                            Harga = reader.GetInt32(3),
                            Stok = reader.GetInt32(4),
                            IsAktif = reader.GetBoolean(5),
                            KategoriId = reader.GetInt32(6)
                        });
                    }
                    return list;
                }
            }
        }

        // FUNGSI CariProduk() TELAH DIHAPUS 
        // Karena pencarian sekarang ditangani jauh lebih cepat oleh LINQ di UI (InventoriControl & KasirControl)

        // Tambah produk baru
        public static bool TambahProduk(string nama, string kategori, int harga, int stok)
        {
            ValidasiProdukInput(nama, kategori, harga, stok);
            nama = nama.Trim();
            kategori = kategori.Trim();

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                // Cari KategoriId
                int kategoriId = AmbilKategoriId(conn, kategori);

                string sql = "INSERT INTO Produk (NamaProduk, KategoriId, Harga, Stok) " +
                             "VALUES (@nama, @katId, @harga, @stok)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama", nama);
                cmd.Parameters.AddWithValue("@katId", kategoriId);
                cmd.Parameters.AddWithValue("@harga", harga);
                cmd.Parameters.AddWithValue("@stok", stok);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Update produk
        public static bool UpdateProduk(int id, string nama, string kategori, int harga, int stok)
        {
            PastikanIdValid(id, nameof(id));
            ValidasiProdukInput(nama, kategori, harga, stok);
            nama = nama.Trim();
            kategori = kategori.Trim();

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                int kategoriId = AmbilKategoriId(conn, kategori);

                string sql = "UPDATE Produk SET NamaProduk=@nama, KategoriId=@katId, " +
                             "Harga=@harga, Stok=@stok WHERE Id=@id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nama", nama);
                cmd.Parameters.AddWithValue("@katId", kategoriId);
                cmd.Parameters.AddWithValue("@harga", harga);
                cmd.Parameters.AddWithValue("@stok", stok);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Hapus produk / soft delete
        public static bool HapusProduk(int id)
        {
            PastikanIdValid(id, nameof(id));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "UPDATE Produk SET IsAktif = 0 WHERE Id = @id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Update stok setelah transaksi
        public static void KurangiStok(int produkId, int jumlah)
        {
            PastikanIdValid(produkId, nameof(produkId));
            if (jumlah <= 0)
                throw new ArgumentOutOfRangeException(nameof(jumlah), "Jumlah stok harus lebih dari 0.");

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "UPDATE Produk SET Stok = Stok - @jml WHERE Id = @id AND Stok >= @jml";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", produkId);
                cmd.Parameters.AddWithValue("@jml", jumlah);
                cmd.ExecuteNonQuery();
            }
        }

        // ── KATEGORI ──

        public static List<Kategori> AmbilSemuaKategori()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id, NamaKategori FROM Kategori ORDER BY Id", conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    var list = new List<Kategori>();
                    while (reader.Read())
                    {
                        list.Add(new Kategori
                        {
                            Id = reader.GetInt32(0),
                            NamaKategori = reader.GetString(1)
                        });
                    }
                    return list;
                }
            }
        }

        // Method untuk melakukan operasi TambahKategori
        public static bool TambahKategori(string namaKategori)
        {
            namaKategori = PastikanTeksWajib(namaKategori, nameof(namaKategori));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "INSERT INTO Kategori (NamaKategori) VALUES (@nama)";
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama", namaKategori);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi UpdateKategori
        public static bool UpdateKategori(int id, string namaKategori)
        {
            PastikanIdValid(id, nameof(id));
            namaKategori = PastikanTeksWajib(namaKategori, nameof(namaKategori));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "UPDATE Kategori SET NamaKategori = @nama WHERE Id = @id";
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nama", namaKategori);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi HapusKategori
        public static bool HapusKategori(int id)
        {
            PastikanIdValid(id, nameof(id));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "DELETE FROM Kategori WHERE Id = @id";
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi AmbilKategoriId
        private static int AmbilKategoriId(SqlConnection conn, string namaKategori)
        {
            namaKategori = PastikanTeksWajib(namaKategori, nameof(namaKategori));
            string sql = "SELECT Id FROM Kategori WHERE NamaKategori = @nama";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nama", namaKategori);

            object? result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
                return Convert.ToInt32(result);

            // Jika tidak ada, default Makanan (Id=1)
            return 1;
        }

        // ── TRANSAKSI (Week 10 - INSERT + Transaction) ──

        // Simpan transaksi lengkap dengan detail
        // Menggunakan SqlTransaction untuk atomicity
        public static bool SimpanTransaksi(string trxId, int penggunaId,
            decimal total, int jumlahItem, List<ItemKeranjangDB> items)
        {
            ValidasiTransaksiInput(trxId, penggunaId, total, jumlahItem, items);

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // INSERT header transaksi
                    string sqlHeader = "INSERT INTO Transaksi (Id, PenggunaId, Total, JumlahItem, Status) " +
                                       "VALUES (@id, @userId, @total, @jmlItem, 'Berhasil')";

                    SqlCommand cmdH = new SqlCommand(sqlHeader, conn, transaction);
                    cmdH.Parameters.AddWithValue("@id", trxId);
                    cmdH.Parameters.AddWithValue("@userId", penggunaId);
                    cmdH.Parameters.AddWithValue("@total", total);
                    cmdH.Parameters.AddWithValue("@jmlItem", jumlahItem);
                    cmdH.ExecuteNonQuery();

                    // Looping INSERT detail + UPDATE stok disederhanakan dengan foreach
                    foreach (var item in items)
                    {
                        // INSERT detail
                        string sqlDetail = "INSERT INTO DetailTransaksi " +
                            "(TransaksiId, ProdukId, NamaProduk, Jumlah, HargaSatuan, Subtotal) " +
                            "VALUES (@trxId, @prodId, @nama, @jml, @harga, @subtotal)";

                        SqlCommand cmdD = new SqlCommand(sqlDetail, conn, transaction);
                        cmdD.Parameters.AddWithValue("@trxId", trxId);
                        cmdD.Parameters.AddWithValue("@prodId", item.ProdukId);
                        cmdD.Parameters.AddWithValue("@nama", item.Nama);
                        cmdD.Parameters.AddWithValue("@jml", item.Jumlah);
                        cmdD.Parameters.AddWithValue("@harga", item.Harga);
                        cmdD.Parameters.AddWithValue("@subtotal", item.Jumlah * item.Harga);
                        cmdD.ExecuteNonQuery();

                        // UPDATE stok
                        string sqlStok = "UPDATE Produk SET Stok = Stok - @jml WHERE Id = @id";
                        SqlCommand cmdS = new SqlCommand(sqlStok, conn, transaction);
                        cmdS.Parameters.AddWithValue("@jml", item.Jumlah);
                        cmdS.Parameters.AddWithValue("@id", item.ProdukId);
                        cmdS.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // Ambil semua transaksi untuk riwayat
        public static List<Transaksi> AmbilSemuaTransaksi()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"SELECT t.Id, t.Waktu, u.NamaLengkap AS Kasir,
                               t.Total, t.JumlahItem, t.Status, t.PenggunaId
                               FROM Transaksi t
                               INNER JOIN Pengguna u ON t.PenggunaId = u.Id
                               ORDER BY t.Waktu DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    var list = new List<Transaksi>();
                    while (reader.Read())
                    {
                        list.Add(new Transaksi
                        {
                            Id = reader.GetString(0),
                            Waktu = reader.GetDateTime(1),
                            NamaKasir = reader.GetString(2),
                            Total = Convert.ToInt32(reader.GetDecimal(3)),
                            JumlahItem = reader.GetInt32(4),
                            Status = reader.GetString(5),
                            PenggunaId = reader.IsDBNull(6) ? 0 : reader.GetInt32(6)
                        });
                    }
                    return list;
                }
            }
        }

        // Method untuk melakukan operasi AmbilTransaksiById
        public static Transaksi? AmbilTransaksiById(string transaksiId)
        {
            transaksiId = PastikanTeksWajib(transaksiId, nameof(transaksiId));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"SELECT t.Id, t.Waktu, u.NamaLengkap AS Kasir,
                               t.Total, t.JumlahItem, t.Status, t.PenggunaId
                               FROM Transaksi t
                               INNER JOIN Pengguna u ON t.PenggunaId = u.Id
                               WHERE t.Id = @id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", transaksiId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Transaksi
                            {
                                Id = reader.GetString(0),
                                Waktu = reader.GetDateTime(1),
                                NamaKasir = reader.GetString(2),
                                Total = Convert.ToInt32(reader.GetDecimal(3)),
                                JumlahItem = reader.GetInt32(4),
                                Status = reader.GetString(5),
                                PenggunaId = reader.IsDBNull(6) ? 0 : reader.GetInt32(6)
                            };
                        }
                    }
                }
                return null;
            }
        }

        // Method untuk melakukan operasi UpdateStatusTransaksi
        public static bool UpdateStatusTransaksi(string transaksiId, string status)
        {
            transaksiId = PastikanTeksWajib(transaksiId, nameof(transaksiId));
            status = PastikanTeksWajib(status, nameof(status));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "UPDATE Transaksi SET Status = @status WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", transaksiId);
                cmd.Parameters.AddWithValue("@status", status);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi HapusTransaksi
        public static bool HapusTransaksi(string transaksiId)
        {
            transaksiId = PastikanTeksWajib(transaksiId, nameof(transaksiId));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                SqlTransaction trx = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdDetail = new SqlCommand(
                        "DELETE FROM DetailTransaksi WHERE TransaksiId = @id", conn, trx);
                    cmdDetail.Parameters.AddWithValue("@id", transaksiId);
                    cmdDetail.ExecuteNonQuery();

                    SqlCommand cmdHeader = new SqlCommand(
                        "DELETE FROM Transaksi WHERE Id = @id", conn, trx);
                    cmdHeader.Parameters.AddWithValue("@id", transaksiId);
                    bool ok = cmdHeader.ExecuteNonQuery() > 0;

                    trx.Commit();
                    return ok;
                }
                catch
                {
                    trx.Rollback();
                    throw;
                }
            }
        }

        // Hitung total penjualan untuk dashboard 
        public static decimal HitungTotalPenjualan()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "SELECT ISNULL(SUM(Total), 0) FROM Transaksi WHERE Status = 'Berhasil'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                object? result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        // Method untuk melakukan operasi HitungJumlahTransaksi
        public static int HitungJumlahTransaksi()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Transaksi WHERE Status = 'Berhasil'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Method untuk melakukan operasi HitungStokMenipis
        public static int HitungStokMenipis()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Produk WHERE IsAktif = 1 AND Stok < 10";
                SqlCommand cmd = new SqlCommand(sql, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Generate ID transaksi berikutnya
        public static string GenerateIdTrx()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "SELECT ISNULL(MAX(CAST(REPLACE(Id,'TRX-','') AS INT)), 0) + 1 FROM Transaksi";
                SqlCommand cmd = new SqlCommand(sql, conn);
                int nextNum = Convert.ToInt32(cmd.ExecuteScalar());
                return "TRX-" + nextNum.ToString("D3");
            }
        }

        // ── DataSet: Ambil data ringkasan dashboard dalam satu DataSet ──
        // Menggunakan DataSet + SqlDataAdapter untuk memuat beberapa tabel sekaligus.
        // DataSet berisi:
        //   Table[0] "Ringkasan"  → 1 baris: TotalPenjualan, JumlahTransaksi, StokMenipis
        //   Table[1] "StokMenipis" → daftar produk yang stoknya < 10
        public static DataSet AmbilDataSetDashboard()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();

                DataSet ds = new DataSet("DashboardData");

                // Query 1: ringkasan statistik (total penjualan, jumlah transaksi, stok menipis)
                string sqlRingkasan = @"
                    SELECT 
                        ISNULL((SELECT SUM(Total) FROM Transaksi WHERE Status = 'Berhasil'), 0) AS TotalPenjualan,
                        ISNULL((SELECT COUNT(*) FROM Transaksi WHERE Status = 'Berhasil'), 0)   AS JumlahTransaksi,
                        ISNULL((SELECT COUNT(*) FROM Produk WHERE IsAktif = 1 AND Stok < 10), 0) AS StokMenipis";

                SqlDataAdapter daRingkasan = new SqlDataAdapter(sqlRingkasan, conn);
                daRingkasan.Fill(ds, "Ringkasan");

                // Query 2: daftar produk stok menipis (untuk ditampilkan di dashboard)
                string sqlProdukMenipis = @"
                    SELECT p.Id, p.NamaProduk, p.Stok, p.Harga, k.NamaKategori AS Kategori
                    FROM Produk p
                    LEFT JOIN Kategori k ON p.KategoriId = k.Id
                    WHERE p.IsAktif = 1 AND p.Stok < 10
                    ORDER BY p.Stok ASC";

                SqlDataAdapter daProduk = new SqlDataAdapter(sqlProdukMenipis, conn);
                daProduk.Fill(ds, "StokMenipis");

                return ds;
            }
        }

        // Ambil data total penjualan harian untuk chart (Senin s/d Minggu)
        public static int[] AmbilDataChartMingguan(DateTime startOfWeek)
        {
            int[] data = new int[7];
            DateTime endOfWeek = startOfWeek.AddDays(7); // exclusive upper bound

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"SELECT CAST(Waktu AS DATE) AS Tanggal, ISNULL(SUM(Total), 0) AS TotalHarian
                               FROM Transaksi
                               WHERE Status = 'Berhasil'
                                 AND Waktu >= @mulai AND Waktu < @selesai
                               GROUP BY CAST(Waktu AS DATE)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@mulai", startOfWeek);
                    cmd.Parameters.AddWithValue("@selesai", endOfWeek);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var dict = new Dictionary<DateTime, int>();
                        while (reader.Read())
                        {
                            DateTime tgl = reader.GetDateTime(0).Date;
                            int total = Convert.ToInt32(reader.GetDecimal(1));
                            dict[tgl] = total;
                        }

                        for (int i = 0; i < 7; i++)
                        {
                            DateTime targetDate = startOfWeek.AddDays(i).Date;
                            data[i] = dict.TryGetValue(targetDate, out int val) ? val : 0;
                        }
                    }
                }
            }
            return data;
        }

        // ── PENGATURAN ──

        // Pastikan kolom printer ada di tabel Pengaturan (untuk DB lama).
        public static void PastikanSkemaPengaturan()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string[] alter = {
                    @"IF COL_LENGTH('dbo.Pengaturan', 'NamaPrinter') IS NULL
                      ALTER TABLE dbo.Pengaturan ADD NamaPrinter NVARCHAR(100) NULL",
                    @"IF COL_LENGTH('dbo.Pengaturan', 'UkuranKertas') IS NULL
                      ALTER TABLE dbo.Pengaturan ADD UkuranKertas NVARCHAR(20) NULL DEFAULT '80mm'"
                };
                foreach (string sql in alter)
                {
                    using SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Pastikan ada minimal satu baris Pengaturan agar UPDATE tidak gagal diam-diam.
        public static void PastikanBarisPengaturan()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                PastikanSkemaPengaturan();
                string sqlCount = "SELECT COUNT(*) FROM Pengaturan";
                using SqlCommand cmdCount = new SqlCommand(sqlCount, conn);
                int jumlah = Convert.ToInt32(cmdCount.ExecuteScalar());
                if (jumlah > 0) return;

                bool punyaPrinter = ApakahKolomAda(conn, "Pengaturan", "NamaPrinter");
                string sqlInsert = punyaPrinter
                    ? @"INSERT INTO Pengaturan (NamaToko, Alamat, Telepon, NamaPrinter, UkuranKertas)
                        VALUES (@nama, @alamat, @telp, NULL, '80mm')"
                    : @"INSERT INTO Pengaturan (NamaToko, Alamat, Telepon)
                        VALUES (@nama, @alamat, @telp)";

                using SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn);
                cmdInsert.Parameters.AddWithValue("@nama", AppData.NamaToko);
                cmdInsert.Parameters.AddWithValue("@alamat", AppData.AlamatToko);
                cmdInsert.Parameters.AddWithValue("@telp", AppData.TeleponToko);
                cmdInsert.ExecuteNonQuery();
            }
        }

        // Method untuk melakukan operasi ApakahKolomAda
        private static bool ApakahKolomAda(SqlConnection conn, string tabel, string kolom, SqlTransaction? transaction = null)
        {
            string sql = "SELECT COL_LENGTH(@tabel, @kolom)";
            using SqlCommand cmd = transaction != null
                ? new SqlCommand(sql, conn, transaction)
                : new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@tabel", "dbo." + tabel);
            cmd.Parameters.AddWithValue("@kolom", kolom);
            object? hasil = cmd.ExecuteScalar();
            return hasil != null && hasil != DBNull.Value;
        }

        // Method untuk melakukan operasi TransaksiPunyaKolomAudit
        private static bool TransaksiPunyaKolomAudit(SqlConnection conn)
        {
            // Method untuk melakukan operasi ApakahKolomAda
            return ApakahKolomAda(conn, "Transaksi", "WaktuDibatalkan")
                && ApakahKolomAda(conn, "Transaksi", "DibatalkanOleh");
        }

        // Perbarui skema DB yang dibutuhkan fitur pengaturan & pembatalan transaksi.
        public static void PastikanSkemaAplikasi()
        {
            try
            {
                PastikanSkemaPengaturan();
                PastikanSkemaTransaksi();
                PastikanBarisPengaturan();
            }
            catch
            {
                // Login tetap boleh lanjut; operasi simpan/batalkan akan coba migrasi lagi
            }
        }

        // Method untuk melakukan operasi AmbilIdPengaturanUtama
        private static int AmbilIdPengaturanUtama(SqlConnection conn)
        {
            string sql = "SELECT TOP 1 Id FROM Pengaturan ORDER BY Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            object? hasil = cmd.ExecuteScalar();
            return hasil != null && hasil != DBNull.Value ? Convert.ToInt32(hasil) : 1;
        }

        // Method untuk melakukan operasi MuatPengaturanKeAppData
        public static void MuatPengaturanKeAppData()
        {
            try
            {
                PastikanSkemaPengaturan();
                var config = AmbilPengaturan();
                if (config == null) return;

                AppData.SetPengaturanToko(
                    config.NamaToko,
                    config.AlamatToko,
                    config.TeleponToko);

                AppData.NamaPrinter = config.NamaPrinter;
                AppData.UkuranKertas = config.UkuranKertas;
            }
            catch
            {
                // Tetap pakai nilai default AppData jika DB belum siap
            }
        }

        // Method untuk melakukan operasi AmbilPengaturan
        public static Pengaturan? AmbilPengaturan()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                PastikanSkemaPengaturan();
                string sql = "SELECT TOP 1 Id, NamaToko, Alamat, Telepon, NamaPrinter, UkuranKertas FROM Pengaturan";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Pengaturan
                        {
                            Id = reader.GetInt32(0),
                            NamaToko = reader.GetString(1),
                            AlamatToko = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            TeleponToko = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            NamaPrinter = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            UkuranKertas = reader.IsDBNull(5) ? "80mm" : reader.GetString(5)
                        };
                    }
                    return null;
                }
            }
        }

        // Method untuk melakukan operasi TambahPengaturan
        public static int TambahPengaturan(string namaToko, string alamat, string telepon)
        {
            ValidasiPengaturanInput(namaToko, telepon);

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                PastikanSkemaPengaturan();
                string sql = @"INSERT INTO Pengaturan (NamaToko, Alamat, Telepon)
                               OUTPUT INSERTED.Id
                               VALUES (@nama, @alamat, @telp)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama", namaToko.Trim());
                cmd.Parameters.AddWithValue("@alamat", alamat.Trim());
                cmd.Parameters.AddWithValue("@telp", telepon.Trim());
                object? hasil = cmd.ExecuteScalar();
                return hasil == null || hasil == DBNull.Value ? 0 : Convert.ToInt32(hasil);
            }
        }

        // Method untuk melakukan operasi SimpanPengaturan
        public static bool SimpanPengaturan(string namaToko, string alamat, string telepon)
        {
            ValidasiPengaturanInput(namaToko, telepon);
            namaToko = namaToko.Trim();
            alamat = alamat.Trim();
            telepon = telepon.Trim();

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                PastikanSkemaPengaturan();
                PastikanBarisPengaturan();
                int id = AmbilIdPengaturanUtama(conn);
                string sql = "UPDATE Pengaturan SET NamaToko=@nama, Alamat=@alamat, Telepon=@telp WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama", namaToko);
                cmd.Parameters.AddWithValue("@alamat", alamat);
                cmd.Parameters.AddWithValue("@telp", telepon);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi HapusPengaturan
        public static bool HapusPengaturan(int id)
        {
            PastikanIdValid(id, nameof(id));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "DELETE FROM Pengaturan WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi SimpanPengaturanPrinter
        public static bool SimpanPengaturanPrinter(string namaPrinter, string ukuranKertas)
        {
            ukuranKertas = PastikanTeksWajib(ukuranKertas, nameof(ukuranKertas));
            namaPrinter = namaPrinter.Trim();

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                PastikanSkemaPengaturan();
                PastikanBarisPengaturan();
                int id = AmbilIdPengaturanUtama(conn);
                string sql = "UPDATE Pengaturan SET NamaPrinter=@printer, UkuranKertas=@kertas WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@printer", string.IsNullOrWhiteSpace(namaPrinter) ? DBNull.Value : namaPrinter.Trim());
                cmd.Parameters.AddWithValue("@kertas", string.IsNullOrWhiteSpace(ukuranKertas) ? "80mm" : ukuranKertas.Trim());
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi UpdatePasswordPengguna
        public static bool UpdatePasswordPengguna(int penggunaId, string passwordBaru)
        {
            PastikanIdValid(penggunaId, nameof(penggunaId));
            passwordBaru = PastikanTeksWajib(passwordBaru, nameof(passwordBaru));
            if (passwordBaru.Length < 6)
                throw new ArgumentException("Password baru minimal 6 karakter.", nameof(passwordBaru));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "UPDATE Pengguna SET Password = @pass WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pass", passwordBaru);
                cmd.Parameters.AddWithValue("@id", penggunaId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Pastikan kolom audit pembatalan ada di tabel Transaksi (untuk DB lama).
        public static void PastikanSkemaTransaksi()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string[] alter = {
                    @"IF COL_LENGTH('dbo.Transaksi', 'WaktuDibatalkan') IS NULL
                      ALTER TABLE dbo.Transaksi ADD WaktuDibatalkan DATETIME NULL",
                    @"IF COL_LENGTH('dbo.Transaksi', 'DibatalkanOleh') IS NULL
                      ALTER TABLE dbo.Transaksi ADD DibatalkanOleh INT NULL"
                };
                foreach (string sql in alter)
                {
                    using SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                }

                string sqlFk = @"IF NOT EXISTS (
                    SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Transaksi_DibatalkanOleh')
                    ALTER TABLE dbo.Transaksi
                    ADD CONSTRAINT FK_Transaksi_DibatalkanOleh
                    FOREIGN KEY (DibatalkanOleh) REFERENCES dbo.Pengguna(Id)";
                using (SqlCommand cmdFk = new SqlCommand(sqlFk, conn))
                {
                    try { cmdFk.ExecuteNonQuery(); }
                    catch { /* FK opsional jika data lama tidak kompatibel */ }
                }
            }
        }

        // Batalkan transaksi berstatus Berhasil; status & audit disimpan di database, stok dikembalikan.
        public static bool BatalkanTransaksi(string transaksiId, int dibatalkanOlehPenggunaId, out string pesanError)
        {
            pesanError = string.Empty;
            if (string.IsNullOrWhiteSpace(transaksiId))
            {
                pesanError = "ID transaksi tidak valid.";
                return false;
            }

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                PastikanSkemaTransaksi();
                // Cek kolom sebelum BeginTransaction — ExecuteScalar tanpa transaction
                // pada koneksi yang sudah pending transaction akan error.
                bool punyaAudit = TransaksiPunyaKolomAudit(conn);

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string sqlStatus = "SELECT Status FROM Transaksi WHERE Id = @id";
                    SqlCommand cmdStatus = new SqlCommand(sqlStatus, conn, transaction);
                    cmdStatus.Parameters.AddWithValue("@id", transaksiId);
                    object? statusObj = cmdStatus.ExecuteScalar();

                    if (statusObj == null || statusObj == DBNull.Value)
                    {
                        pesanError = "Transaksi tidak ditemukan.";
                        transaction.Rollback();
                        return false;
                    }

                    string status = statusObj.ToString() ?? string.Empty;
                    if (AdalahStatusDibatalkan(status))
                    {
                        pesanError = "Transaksi ini sudah dibatalkan sebelumnya.";
                        transaction.Rollback();
                        return false;
                    }

                    if (!status.Equals("Berhasil", StringComparison.OrdinalIgnoreCase))
                    {
                        pesanError = "Hanya transaksi berstatus Berhasil yang dapat dibatalkan.";
                        transaction.Rollback();
                        return false;
                    }

                    string sqlUpdate = punyaAudit
                        ? @"UPDATE Transaksi
                            SET Status = 'Dibatalkan',
                                WaktuDibatalkan = GETDATE(),
                                DibatalkanOleh = @oleh
                            WHERE Id = @id AND Status = 'Berhasil'"
                        : @"UPDATE Transaksi
                            SET Status = 'Dibatalkan'
                            WHERE Id = @id AND Status = 'Berhasil'";

                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, transaction);
                    cmdUpdate.Parameters.AddWithValue("@id", transaksiId);
                    if (punyaAudit)
                    {
                        cmdUpdate.Parameters.AddWithValue("@oleh",
                            dibatalkanOlehPenggunaId > 0 ? dibatalkanOlehPenggunaId : DBNull.Value);
                    }

                    if (cmdUpdate.ExecuteNonQuery() == 0)
                    {
                        pesanError = "Gagal memperbarui status transaksi.";
                        transaction.Rollback();
                        return false;
                    }

                    string sqlDetail = "SELECT ProdukId, Jumlah FROM DetailTransaksi WHERE TransaksiId = @id";
                    SqlCommand cmdDetail = new SqlCommand(sqlDetail, conn, transaction);
                    cmdDetail.Parameters.AddWithValue("@id", transaksiId);

                    using (SqlDataReader reader = cmdDetail.ExecuteReader())
                    {
                        var detailItems = new List<(int ProdukId, int Jumlah)>();
                        while (reader.Read())
                        {
                            detailItems.Add((reader.GetInt32(0), reader.GetInt32(1)));
                        }
                        reader.Close();

                        foreach (var item in detailItems)
                        {
                            string sqlStok = "UPDATE Produk SET Stok = Stok + @jml WHERE Id = @prodId";
                            SqlCommand cmdStok = new SqlCommand(sqlStok, conn, transaction);
                            cmdStok.Parameters.AddWithValue("@jml", item.Jumlah);
                            cmdStok.Parameters.AddWithValue("@prodId", item.ProdukId);
                            cmdStok.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    pesanError = ex.Message;
                    return false;
                }
            }
        }

        // ── LAPORAN — untuk Crystal Report / Print Preview ──

        // Ambil semua transaksi lengkap dengan nama kasir — dipakai oleh LaporanTransaksi
        // Kolom yang dikembalikan: Id, Waktu, Kasir, JumlahItem, Total, Status
        public static List<Transaksi> AmbilSemuaTransaksiLengkap()
        {
            return AmbilSemuaTransaksi();
        }

        // Ringkasan penjualan per kategori dalam rentang tanggal (untuk Crystal Report).
        public static List<KategoriPenjualan> AmbilPenjualanPerKategori(DateTime mulai, DateTime selesai)
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"SELECT k.NamaKategori AS Kategori,
                               COUNT(DISTINCT dt.TransaksiId) AS JumlahTransaksi,
                               SUM(dt.Jumlah) AS TotalQty,
                               SUM(dt.Subtotal) AS TotalPenjualan
                               FROM DetailTransaksi dt
                               INNER JOIN Produk p ON dt.ProdukId = p.Id
                               INNER JOIN Kategori k ON p.KategoriId = k.Id
                               INNER JOIN Transaksi t ON dt.TransaksiId = t.Id
                               WHERE t.Status = 'Berhasil'
                                 AND t.Waktu >= @mulai AND t.Waktu <= @selesai
                               GROUP BY k.NamaKategori
                               ORDER BY TotalPenjualan DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@mulai", mulai);
                    cmd.Parameters.AddWithValue("@selesai", selesai);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var list = new List<KategoriPenjualan>();
                        while (reader.Read())
                        {
                            list.Add(new KategoriPenjualan
                            {
                                Kategori = reader.IsDBNull(0) ? "" : reader.GetString(0),
                                JumlahTransaksi = reader.IsDBNull(1) ? 0 : Convert.ToInt32(reader.GetValue(1)),
                                TotalQty = reader.IsDBNull(2) ? 0 : Convert.ToInt32(reader.GetValue(2)),
                                TotalPenjualan = reader.IsDBNull(3) ? 0 : Convert.ToDecimal(reader.GetValue(3))
                            });
                        }
                        return list;
                    }
                }
            }
        }

        // ── ARSIP LAPORAN — FileStream → VARBINARY(MAX) / FILESTREAM ──

        // Deskripsi:
        // Simpan file laporan (hasil export) ke tabel LaporanArsip memakai stream byte.
        
        public static int SimpanArsipLaporan(string namaFile, string jenisFile, int penggunaId, byte[] isiFile)
        {
            namaFile = PastikanTeksWajib(namaFile, nameof(namaFile));
            jenisFile = PastikanTeksWajib(jenisFile, nameof(jenisFile));
            PastikanIdValid(penggunaId, nameof(penggunaId));
            if (isiFile == null || isiFile.Length == 0)
                throw new ArgumentException("Isi file laporan tidak boleh kosong.", nameof(isiFile));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"INSERT INTO LaporanArsip (NamaFile, JenisFile, UkuranByte, PenggunaId, IsiFile)
                               OUTPUT INSERTED.Id
                               VALUES (@nama, @jenis, @ukuran, @userId, @isi)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama", namaFile);
                cmd.Parameters.AddWithValue("@jenis", jenisFile);
                cmd.Parameters.AddWithValue("@ukuran", isiFile.LongLength);
                cmd.Parameters.AddWithValue("@userId", penggunaId);
                cmd.Parameters.Add("@isi", SqlDbType.VarBinary, isiFile.Length).Value = isiFile;

                object? result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        // Deskripsi:
        // Ambil isi arsip laporan dari database untuk ditulis ulang ke FileStream.
        
        public static byte[]? AmbilArsipLaporan(int arsipId)
        {
            PastikanIdValid(arsipId, nameof(arsipId));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "SELECT IsiFile FROM LaporanArsip WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", arsipId);

                object? result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return null;
                return (byte[])result;
            }
        }

        // Deskripsi:
        // Daftar arsip laporan yang pernah disimpan (untuk restore / preview path).
        
        public static DataTable AmbilDaftarArsipLaporan()
        {
            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"SELECT a.Id, a.NamaFile, a.JenisFile, a.UkuranByte, a.WaktuSimpan,
                               u.NamaLengkap AS DisimpanOleh
                               FROM LaporanArsip a
                               LEFT JOIN Pengguna u ON a.PenggunaId = u.Id
                               ORDER BY a.WaktuSimpan DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Method untuk melakukan operasi UpdateMetadataArsipLaporan
        public static bool UpdateMetadataArsipLaporan(int arsipId, string namaFile, string jenisFile)
        {
            PastikanIdValid(arsipId, nameof(arsipId));
            namaFile = PastikanTeksWajib(namaFile, nameof(namaFile));
            jenisFile = PastikanTeksWajib(jenisFile, nameof(jenisFile));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"UPDATE LaporanArsip
                               SET NamaFile = @nama, JenisFile = @jenis
                               WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", arsipId);
                cmd.Parameters.AddWithValue("@nama", namaFile);
                cmd.Parameters.AddWithValue("@jenis", jenisFile);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi HapusArsipLaporan
        public static bool HapusArsipLaporan(int arsipId)
        {
            PastikanIdValid(arsipId, nameof(arsipId));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "DELETE FROM LaporanArsip WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", arsipId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // True jika status transaksi dibatalkan (tidak boleh cetak struk).
        public static bool AdalahStatusDibatalkan(string? status)
        {
            string s = (status ?? string.Empty).Trim();
            return s.Equals("Dibatalkan", StringComparison.OrdinalIgnoreCase)
                || s.Equals("Batal", StringComparison.OrdinalIgnoreCase);
        }

        // Cek apakah transaksi boleh dicetak struknya.
        public static bool BisaCetakStruk(string transaksiId, out string pesanError)
        {
            pesanError = string.Empty;
            Transaksi? header = AmbilHeaderStruk(transaksiId);
            if (header == null)
            {
                pesanError = "Transaksi tidak ditemukan.";
                return false;
            }

            string status = header.Status;
            if (AdalahStatusDibatalkan(status))
            {
                pesanError = "Transaksi berstatus Dibatalkan tidak dapat dicetak struk.";
                return false;
            }

            if (!status.Equals("Berhasil", StringComparison.OrdinalIgnoreCase))
            {
                pesanError = "Hanya transaksi berstatus Berhasil yang dapat dicetak struk.";
                return false;
            }

            return true;
        }

        // Deskripsi:
        // Header struk: info transaksi + toko (Crystal Report receipt).
        
        public static Transaksi? AmbilHeaderStruk(string transaksiId)
        {
            return AmbilTransaksiById(transaksiId);
        }

        // Deskripsi:
        // Ambil detail item untuk satu transaksi (untuk struk / nota)
        // Kolom: NamaProduk, Jumlah, HargaSatuan, Subtotal
        public static List<DetailTransaksi> AmbilDetailTransaksi(string transaksiId)
        {
            transaksiId = PastikanTeksWajib(transaksiId, nameof(transaksiId));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"SELECT Id, ProdukId, NamaProduk, Jumlah, HargaSatuan
                               FROM DetailTransaksi
                               WHERE TransaksiId = @id
                               ORDER BY Id";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", transaksiId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var list = new List<DetailTransaksi>();
                        while (reader.Read())
                        {
                            list.Add(new DetailTransaksi
                            {
                                Id = reader.GetInt32(0),
                                ProdukId = reader.GetInt32(1),
                                TransaksiId = transaksiId,
                                NamaProduk = reader.GetString(2),
                                Jumlah = reader.GetInt32(3),
                                HargaSatuan = reader.GetInt32(4)
                            });
                        }
                        return list;
                    }
                }
            }
        }

        public static int TambahDetailTransaksi(string transaksiId, int produkId,
            string namaProduk, int jumlah, int hargaSatuan)
        {
            ValidasiDetailTransaksiInput(transaksiId, produkId, namaProduk, jumlah, hargaSatuan);

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"INSERT INTO DetailTransaksi
                               (TransaksiId, ProdukId, NamaProduk, Jumlah, HargaSatuan, Subtotal)
                               OUTPUT INSERTED.Id
                               VALUES (@trxId, @produkId, @nama, @jumlah, @harga, @subtotal)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@trxId", transaksiId.Trim());
                cmd.Parameters.AddWithValue("@produkId", produkId);
                cmd.Parameters.AddWithValue("@nama", namaProduk.Trim());
                cmd.Parameters.AddWithValue("@jumlah", jumlah);
                cmd.Parameters.AddWithValue("@harga", hargaSatuan);
                cmd.Parameters.AddWithValue("@subtotal", jumlah * hargaSatuan);
                object? hasil = cmd.ExecuteScalar();
                return hasil == null || hasil == DBNull.Value ? 0 : Convert.ToInt32(hasil);
            }
        }

        public static bool UpdateDetailTransaksi(int id, int produkId,
            string namaProduk, int jumlah, int hargaSatuan)
        {
            PastikanIdValid(id, nameof(id));
            ValidasiDetailTransaksiInput("TRX-VALIDASI", produkId, namaProduk, jumlah, hargaSatuan);

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = @"UPDATE DetailTransaksi
                               SET ProdukId = @produkId,
                                   NamaProduk = @nama,
                                   Jumlah = @jumlah,
                                   HargaSatuan = @harga,
                                   Subtotal = @subtotal
                               WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@produkId", produkId);
                cmd.Parameters.AddWithValue("@nama", namaProduk.Trim());
                cmd.Parameters.AddWithValue("@jumlah", jumlah);
                cmd.Parameters.AddWithValue("@harga", hargaSatuan);
                cmd.Parameters.AddWithValue("@subtotal", jumlah * hargaSatuan);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method untuk melakukan operasi HapusDetailTransaksi
        public static bool HapusDetailTransaksi(int id)
        {
            PastikanIdValid(id, nameof(id));

            using (SqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                string sql = "DELETE FROM DetailTransaksi WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    // Class untuk item keranjang yang akan disimpan ke DB
    public class ItemKeranjangDB
    {
        public int ProdukId { get; set; }
        public string Nama { get; set; } = string.Empty;
        public int Harga { get; set; }
        public int Jumlah { get; set; }
    }
}
