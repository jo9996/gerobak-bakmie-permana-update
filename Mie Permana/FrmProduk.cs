using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Mie_Permana
{
    // Dialog form untuk Tambah atau Edit produk - dipanggil dari InventoriControl
    // Mode ditentukan dari parameter dbId: dbId = 0 → Tambah baru, dbId > 0 → Edit produk
    public partial class FrmProdukDB : Form
    {
        private readonly int _dbId; // Simpan ID produk untuk dipakai saat UPDATE di DB (0 jika mode tambah)

        // Property hasil input - diisi saat user klik Simpan, dibaca oleh InventoriControl
        public string NamaProduk { get; private set; } = string.Empty;
        public string KategoriProduk { get; private set; } = string.Empty;
        public int HargaProduk { get; private set; }
        public int StokProduk { get; private set; }

        // Constructor: terima data produk yang ingin diedit (kosong jika mode tambah baru)
        public FrmProdukDB(int dbId, string nama, string kategori, int harga, int stok)
        {
            _dbId = dbId;
            InitializeComponent();

            bool isEdit = dbId > 0; // Tentukan mode berdasarkan dbId
            this.Text = isEdit ? "Edit Produk" : "Tambah Produk";
            lblJudul.Text = isEdit ? "Edit Produk" : "Tambah Produk";

            MuatDataKategori(); // Isi ComboBox kategori dari DB

            // Jika mode edit, pre-fill form dengan data produk yang ada
            if (isEdit)
            {
                txtNama.Text = nama;
                cboKategori.Text = kategori;
                txtHarga.Text = harga.ToString();
                txtStok.Text = stok.ToString();
            }
        }

        // Load daftar kategori dari DB ke ComboBox menggunakan LINQ
        // Fallback ke hardcoded jika DB error agar form tetap bisa dipakai
        private void MuatDataKategori()
        {
            try
            {
                DataTable dtKat = DatabaseHelper.AmbilSemuaKategori();

                // === IMPLEMENTASI LINQ ===
                // Mengambil nilai kolom "NamaKategori" dari semua baris, lalu mengubahnya jadi Array/List
                var listKategori = dtKat.AsEnumerable()
                                        .Select(row => row.Field<string>("NamaKategori"))
                                        .Where(namaKategori => !string.IsNullOrWhiteSpace(namaKategori))
                                        .Cast<object>()
                                        .ToArray();

                // Memasukkan array langsung ke ComboBox tanpa perlu looping manual
                cboKategori.Items.AddRange(listKategori);

                if (cboKategori.Items.Count > 0) cboKategori.SelectedIndex = 0;
            }
            catch
            {
                // Fallback jika DB tidak tersedia
                cboKategori.Items.AddRange(new object[] { "Makanan", "Minuman", "Tambahan" });
                cboKategori.SelectedIndex = 0;
            }
        }

        // Tombol Batal - tutup dialog tanpa menyimpan (DialogResult.Cancel = tidak ada aksi di InventoriControl)
        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Tombol Simpan - validasi input, simpan ke property, set DialogResult.OK
        // InventoriControl akan membaca property ini setelah dialog ditutup
        private void btnSimpan_Click(object sender, EventArgs e)
        {
            // Validasi nama produk tidak boleh kosong
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Nama produk tidak boleh kosong!", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }

            // Validasi harga: harus angka dan lebih dari 0
            if (!int.TryParse(txtHarga.Text, out int h) || h <= 0)
            {
                MessageBox.Show("Harga harus angka lebih dari 0!", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHarga.Focus();
                return;
            }

            // Validasi stok: harus angka dan tidak negatif
            if (!int.TryParse(txtStok.Text, out int s) || s < 0)
            {
                MessageBox.Show("Stok harus angka 0 atau lebih!", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStok.Focus();
                return;
            }

            // Semua valid - simpan ke property agar bisa dibaca InventoriControl
            NamaProduk = txtNama.Text.Trim();
            KategoriProduk = cboKategori.Text;
            HargaProduk = h;
            StokProduk = s;

            this.DialogResult = DialogResult.OK; // Beri sinyal ke InventoriControl bahwa simpan berhasil
            this.Close();
        }

        // Blokir input non-angka di field Harga dan Stok (hanya angka & backspace yang diizinkan)
        private void txtAngka_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true; // e.Handled = true → karakter tidak diteruskan ke textbox
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
