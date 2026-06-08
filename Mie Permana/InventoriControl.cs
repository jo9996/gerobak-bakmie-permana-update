using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Mie_Permana
{
    public partial class InventoriControl : Form 
    {
        // Simpan data asli di memori agar pencarian LINQ cepat tanpa bolak-balik database
        private DataTable _dtSemuaProduk = new DataTable();

        public InventoriControl()
        {
            InitializeComponent();
            Resize += (_, _) => AturLayout();
            Load += (_, _) => AturLayout();
            dgvProduk.Paint += FormLayoutHelper.PaintBentukCard;
            IsiComboKategori();
            AmbilDataDariDB();
        }

        private void AturLayout()
        {
            FormLayoutHelper.AturJudul(lblJ, lblS);

            int filterTop = FormLayoutHelper.GetContentTop(lblS);
            int filterH = 29;
            int actionTop = filterTop + filterH + 9;
            int btnH = 34;
            int right = ClientSize.Width - FormLayoutHelper.Margin;

            btnTambah.SetBounds(right - 160, actionTop, 160, btnH);
            btnCetakLaporan.SetBounds(right - 324, actionTop, 150, btnH);
            btnExport.SetBounds(right - 444, actionTop, 110, btnH);

            int urutW = 190;
            int katW = 140;
            cboUrut.SetBounds(right - urutW, filterTop, urutW, filterH);
            cboFilterKategori.SetBounds(right - urutW - 8 - katW, filterTop, katW, filterH);

            int cariW = Math.Max(180, cboFilterKategori.Left - FormLayoutHelper.Margin - 8);
            txtCari.SetBounds(FormLayoutHelper.Margin, filterTop, cariW, filterH);

            int gridTop = actionTop + btnH + 10;
            dgvProduk.SetBounds(
                FormLayoutHelper.Margin, gridTop,
                Math.Max(300, ClientSize.Width - FormLayoutHelper.Margin * 2),
                Math.Max(200, ClientSize.Height - gridTop - FormLayoutHelper.Margin));
        }

        private void IsiComboKategori()
        {
            cboFilterKategori.Items.Clear();
            cboFilterKategori.Items.Add("Semua");
            try
            {
                var dtKat = DatabaseHelper.AmbilSemuaKategori();
                foreach (var nama in dtKat.AsEnumerable()
                    .Select(r => r["NamaKategori"]?.ToString())
                    .Where(n => !string.IsNullOrWhiteSpace(n)))
                    cboFilterKategori.Items.Add(nama);
            }
            catch { /* Semua saja */ }
            cboFilterKategori.SelectedIndex = 0;
            cboUrut.SelectedIndex = 0;
        }

        private IWin32Window PemilikDialog() => MdiParent ?? FindForm() ?? this;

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

        // Fungsi ini bertugas me-render data ke layar dengan integrasi LINQ: search, filter, sort
        private void TampilkanKeGrid()
        {
            dgvProduk.Rows.Clear();
            if (_dtSemuaProduk == null) return;

            string keyword = txtCari.Text.Trim().ToLower();
            string filterKat = cboFilterKategori.SelectedItem?.ToString() ?? "Semua";
            string urut = cboUrut.SelectedItem?.ToString() ?? "Nama (A-Z)";

            // === LINQ: Filter (search + kategori) ===
            IEnumerable<DataRow> query = _dtSemuaProduk.AsEnumerable()
                .Where(row =>
                {
                    string nama = (row["NamaProduk"]?.ToString() ?? "").ToLower();
                    string kat = row["Kategori"]?.ToString() ?? "";
                    bool cocokCari = string.IsNullOrEmpty(keyword) ||
                        nama.Contains(keyword) || kat.ToLower().Contains(keyword);
                    bool cocokKat = filterKat == "Semua" || kat == filterKat;
                    return cocokCari && cocokKat;
                });

            // === LINQ: Sort (OrderBy / OrderByDescending) ===
            query = urut switch
            {
                "Nama (Z-A)" => query.OrderByDescending(r => r["NamaProduk"]?.ToString()),
                "Harga (Terendah)" => query.OrderBy(r => Convert.ToInt32(r["Harga"])),
                "Harga (Tertinggi)" => query.OrderByDescending(r => Convert.ToInt32(r["Harga"])),
                "Stok (Terendah)" => query.OrderBy(r => Convert.ToInt32(r["Stok"])),
                "Stok (Tertinggi)" => query.OrderByDescending(r => Convert.ToInt32(r["Stok"])),
                _ => query.OrderBy(r => r["NamaProduk"]?.ToString())
            };

            var hasilFilter = query.ToList();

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

        private void txtCari_TextChanged(object sender, EventArgs e) => TampilkanKeGrid();
        private void cboFilterKategori_SelectedIndexChanged(object sender, EventArgs e) => TampilkanKeGrid();
        private void cboUrut_SelectedIndexChanged(object sender, EventArgs e) => TampilkanKeGrid();

        private DataTable AmbilDataTampilanLinq()
        {
            string keyword = txtCari.Text.Trim().ToLower();
            string filterKat = cboFilterKategori.SelectedItem?.ToString() ?? "Semua";
            string urut = cboUrut.SelectedItem?.ToString() ?? "Nama (A-Z)";

            IEnumerable<DataRow> query = _dtSemuaProduk.AsEnumerable()
                .Where(row =>
                {
                    string nama = (row["NamaProduk"]?.ToString() ?? "").ToLower();
                    string kat = row["Kategori"]?.ToString() ?? "";
                    bool cocokCari = string.IsNullOrEmpty(keyword) ||
                        nama.Contains(keyword) || kat.ToLower().Contains(keyword);
                    bool cocokKat = filterKat == "Semua" || kat == filterKat;
                    return cocokCari && cocokKat;
                });

            query = urut switch
            {
                "Nama (Z-A)" => query.OrderByDescending(r => r["NamaProduk"]?.ToString()),
                "Harga (Terendah)" => query.OrderBy(r => Convert.ToInt32(r["Harga"])),
                "Harga (Tertinggi)" => query.OrderByDescending(r => Convert.ToInt32(r["Harga"])),
                "Stok (Terendah)" => query.OrderBy(r => Convert.ToInt32(r["Stok"])),
                "Stok (Tertinggi)" => query.OrderByDescending(r => Convert.ToInt32(r["Stok"])),
                _ => query.OrderBy(r => r["NamaProduk"]?.ToString())
            };

            DataTable dt = _dtSemuaProduk.Clone();
            foreach (var r in query) dt.ImportRow(r);
            return dt;
        }

        private void btnCetakLaporan_Click(object sender, EventArgs e)
        {
            if (_dtSemuaProduk.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data produk untuk dicetak.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using var dlg = new CetakLaporanInventoriParameterDialog();
                if (dlg.ShowDialog(PemilikDialog()) != DialogResult.OK) return;

                DataTable dtLaporan = AmbilDataTampilanLinq();
                if (dlg.Kategori != "Semua")
                {
                    dtLaporan = _dtSemuaProduk.Clone();
                    foreach (var r in _dtSemuaProduk.AsEnumerable()
                        .Where(row => (row["Kategori"]?.ToString() ?? "") == dlg.Kategori)
                        .OrderBy(row => row["NamaProduk"]?.ToString()))
                        dtLaporan.ImportRow(r);
                }

                if (dtLaporan.Rows.Count == 0)
                {
                    MessageBox.Show("Tidak ada produk sesuai filter.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string filterText = $"Filter kategori: {dlg.Kategori}";
                CrystalReportService.CetakLaporanInventori(
                    dtLaporan, AppData.NamaToko, AppData.AlamatToko, AppData.TeleponToko,
                    filterText, PemilikDialog());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal cetak laporan inventori:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_dtSemuaProduk.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk diekspor.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "Export Inventori CSV",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"Laporan_Inventori_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                DefaultExt = "csv"
            };
            if (dlg.ShowDialog(PemilikDialog()) != DialogResult.OK) return;

            try
            {
                DataTable dtExport = AmbilDataTampilanLinq();
                FileStreamHelper.TulisCsvInventori(dlg.FileName, dtExport);
                MessageBox.Show($"Export berhasil:\n{dlg.FileName}", "Export Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal export:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
