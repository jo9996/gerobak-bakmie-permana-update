using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mie_Permana
{
    public partial class InventoriControl : Form 
    {
        // Simpan data asli di memori agar pencarian LINQ cepat tanpa bolak-balik database
        private DataTable _dtSemuaProduk;

        public InventoriControl()
        {
            InitializeComponent();
            AmbilDataDariDB(); // Tarik data HANYA saat form pertama kali dibuka
        }

        // Fungsi ini bertugas memanggil database. 
        // Dipanggil saat form di-load, atau setelah operasi nambah/edit/hapus.
        private void AmbilDataDariDB()
        {
            try
            {
                // Ambil semua data produk ke dalam variabel class
                _dtSemuaProduk = DatabaseHelper.AmbilSemuaProduk();

                // Setelah ditarik, langsung tampilkan
                TampilkanKeGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ambil data produk:\n" + ex.Message, "Error");
            }
        }

        // Fungsi ini bertugas me-render data ke layar dengan integrasi LINQ untuk fitur pencarian
        private void TampilkanKeGrid()
        {
            dgvProduk.Rows.Clear();
            if (_dtSemuaProduk == null) return; // Mencegah error jika data kosong

            string keyword = txtCari.Text.Trim().ToLower();

            // === IMPLEMENTASI LINQ ===
            // Menyaring data DataTable langsung dari memori RAM, jauh lebih cepat!
            var hasilFilter = _dtSemuaProduk.AsEnumerable()
                .Where(row =>
                    (row["NamaProduk"]?.ToString() ?? "").ToLower().Contains(keyword) ||
                    (row["Kategori"]?.ToString() ?? "").ToLower().Contains(keyword)
                ).ToList();

            int no = 1;
            // Menggunakan foreach untuk melooping hasil filter LINQ
            foreach (var row in hasilFilter)
            {
                int id = Convert.ToInt32(row["Id"]);
                string nama = row["NamaProduk"].ToString() ?? "";
                string kategori = row["Kategori"].ToString() ?? "";
                int harga = Convert.ToInt32(row["Harga"]);
                int stok = Convert.ToInt32(row["Stok"]);
                string status = stok < 10 ? "Low Stock" : "In Stock";

                int rowIdx = dgvProduk.Rows.Add(
                    "#" + no, nama, kategori,
                    AppData.FormatRupiah(harga),
                    stok + " unit", status);

                dgvProduk.Rows[rowIdx].Tag = id; // simpan Id DB di Tag untuk Edit/Hapus

                // Warnai kolom Status: hijau = In Stock, merah = Low Stock
                if (status == "Low Stock")
                {
                    dgvProduk.Rows[rowIdx].Cells["colStatus"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                    dgvProduk.Rows[rowIdx].Cells["colStatus"].Style.BackColor = Color.FromArgb(254, 226, 226);
                }
                else
                {
                    dgvProduk.Rows[rowIdx].Cells["colStatus"].Style.ForeColor = Color.FromArgb(22, 163, 74);
                    dgvProduk.Rows[rowIdx].Cells["colStatus"].Style.BackColor = Color.FromArgb(220, 252, 231);
                }

                // Bold kolom Nama Produk
                dgvProduk.Rows[rowIdx].Cells["colNama"].Style.Font =
                    new Font("Segoe UI", 9.5F, FontStyle.Bold);

                no++;
            }
        }

        // Real-time filter saat user mengetik di txtCari
        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            // Tidak perlu lagi memanggil database di sini, cukup filter ulang tabel di memori
            TampilkanKeGrid();
        }

        // Tombol "+ Tambah Produk" - buka FrmProdukDB mode tambah baru
        private void btnTambah_Click(object sender, EventArgs e)
        {
            using var frm = new FrmProdukDB(0, "", "", 0, 0); // 0 = mode tambah baru
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DatabaseHelper.TambahProduk(
                    frm.NamaProduk, frm.KategoriProduk, frm.HargaProduk, frm.StokProduk);

                // Karena data berubah di server, tarik ulang datanya
                AmbilDataDariDB();
            }
        }

        // Tangani klik di grid: cek kolom mana yang diklik (Edit atau Hapus)
        private void dgvProduk_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int dbId = (int)(dgvProduk.Rows[e.RowIndex].Tag ?? 0);
            string kolom = dgvProduk.Columns[e.ColumnIndex].Name;

            if (kolom == "colEdit")
            {
                // Ambil nilai dari grid untuk pre-fill form edit
                string nama = dgvProduk.Rows[e.RowIndex].Cells["colNama"].Value?.ToString() ?? "";
                string kat = dgvProduk.Rows[e.RowIndex].Cells["colKat"].Value?.ToString() ?? "";
                string hStr = dgvProduk.Rows[e.RowIndex].Cells["colHarga"].Value?.ToString() ?? "0";
                string sStr = dgvProduk.Rows[e.RowIndex].Cells["colStok"].Value?.ToString() ?? "0";

                // Parse balik dari format tampilan ke angka (Rp 15.000 → 15000, 50 unit → 50)
                int harga = int.Parse(hStr.Replace("Rp ", "").Replace(".", "").Trim());
                int stok = int.Parse(sStr.Replace(" unit", "").Trim());

                using var frm = new FrmProdukDB(dbId, nama, kat, harga, stok);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    DatabaseHelper.UpdateProduk(
                        dbId, frm.NamaProduk, frm.KategoriProduk, frm.HargaProduk, frm.StokProduk);

                    AmbilDataDariDB(); // Tarik ulang data setelah edit
                }
            }
            else if (kolom == "colHapus")
            {
                string nama = dgvProduk.Rows[e.RowIndex].Cells["colNama"].Value?.ToString() ?? "";
                if (MessageBox.Show(
                    "Hapus produk \"" + nama + "\"?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    DatabaseHelper.HapusProduk(dbId); // soft delete: set IsAktif = 0
                    AmbilDataDariDB(); // Tarik ulang data setelah hapus
                }
            }
        }
    }
}