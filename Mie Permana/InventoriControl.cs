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
        private List<Produk> _dtSemuaProduk = new List<Produk>();

        // Konstruktor untuk class InventoriControl
        public InventoriControl()
        {
            InitializeComponent();
            dgvProduk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Resize += (_, _) => AturLayout();
            Load += (_, _) => AturLayout();
            dgvProduk.Paint += FormLayoutHelper.PaintBentukCard;
            dgvProduk.Resize += (s, e) => dgvProduk.Invalidate();
            IsiComboKategori();
            AmbilDataDariDB();
        }

        // Method untuk melakukan operasi AturLayout
        private void AturLayout()
        {
            if (this.WindowState == FormWindowState.Minimized || 
                (this.MdiParent != null && this.MdiParent.WindowState == FormWindowState.Minimized) ||
                this.ClientSize.Width <= 100 || this.ClientSize.Height <= 100)
            {
                return;
            }
            FormLayoutHelper.AturJudul(lblJ, lblS);

            int filterTop = FormLayoutHelper.GetContentTop(lblS);
            int filterH = 29;
            int btnH = 34;
            int gap = 8;
            int right = ClientSize.Width - FormLayoutHelper.Margin;
            int availableW = ClientSize.Width - FormLayoutHelper.Margin * 2;

            int urutW = 190;
            int katW = 140;
            int minCariW = 180;
            int neededW = minCariW + gap + katW + gap + urutW;
            int currentY = filterTop;

            if (availableW >= neededW)
            {
                cboUrut.SetBounds(right - urutW, currentY, urutW, filterH);
                cboFilterKategori.SetBounds(cboUrut.Left - gap - katW, currentY, katW, filterH);
                txtCari.SetBounds(FormLayoutHelper.Margin, currentY, cboFilterKategori.Left - gap - FormLayoutHelper.Margin, filterH);
                currentY += filterH + 9;
            }
            else
            {
                txtCari.SetBounds(FormLayoutHelper.Margin, currentY, availableW, filterH);
                currentY += filterH + 8;
                if (availableW >= katW + gap + urutW)
                {
                    cboFilterKategori.SetBounds(FormLayoutHelper.Margin, currentY, katW, filterH);
                    cboUrut.SetBounds(FormLayoutHelper.Margin + katW + gap, currentY, urutW, filterH);
                    currentY += filterH + 9;
                }
                else
                {
                    cboFilterKategori.SetBounds(FormLayoutHelper.Margin, currentY, availableW, filterH);
                    currentY += filterH + 8;
                    cboUrut.SetBounds(FormLayoutHelper.Margin, currentY, availableW, filterH);
                    currentY += filterH + 9;
                }
            }

            int actionTop = currentY;
            Control[] buttons = { btnExportTxt, btnExport, btnCetakLaporan, btnTambah };
            int btnGapX = 8;
            int btnGapY = 8;
            int btnX = FormLayoutHelper.Margin;
            int btnY = actionTop;

            foreach (var btn in buttons)
            {
                if (btnX + btn.Width > right)
                {
                    btnX = FormLayoutHelper.Margin;
                    btnY += btnH + btnGapY;
                }
                btn.SetBounds(btnX, btnY, btn.Width, btnH);
                btnX += btn.Width + btnGapX;
            }

            int gridTop = btnY + btnH + 12;
            dgvProduk.SetBounds(
                FormLayoutHelper.Margin, gridTop,
                Math.Max(300, ClientSize.Width - FormLayoutHelper.Margin * 2),
                Math.Max(200, ClientSize.Height - gridTop - FormLayoutHelper.Margin));
        }

        // Method untuk melakukan operasi IsiComboKategori
        private void IsiComboKategori()
        {
            cboFilterKategori.Items.Clear();
            cboFilterKategori.Items.Add("Semua");
            try
            {
                var dtKat = DatabaseHelper.AmbilSemuaKategori();
                foreach (var kat in dtKat.Where(k => !string.IsNullOrWhiteSpace(k.NamaKategori)))
                    cboFilterKategori.Items.Add(kat.NamaKategori);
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

        // Method untuk melakukan operasi TampilkanKeGrid
        private void TampilkanKeGrid()
        {
            dgvProduk.Rows.Clear();
            if (_dtSemuaProduk == null) return;

            string keyword = txtCari.Text.Trim().ToLower();
            string filterKat = cboFilterKategori.SelectedItem?.ToString() ?? "Semua";
            string urut = cboUrut.SelectedItem?.ToString() ?? "Nama (A-Z)";

            // === LINQ: Filter (search + kategori) ===
            var query = _dtSemuaProduk
                .Where(row =>
                {
                    string nama = row.NamaProduk.ToLower();
                    string kat = row.Kategori;
                    bool cocokCari = string.IsNullOrEmpty(keyword) ||
                        nama.Contains(keyword) || kat.ToLower().Contains(keyword);
                    bool cocokKat = filterKat == "Semua" || kat == filterKat;
                    return cocokCari && cocokKat;
                });

            // === LINQ: Sort (OrderBy / OrderByDescending) ===
            query = urut switch
            {
                "Nama (Z-A)" => query.OrderByDescending(r => r.NamaProduk),
                "Harga (Terendah)" => query.OrderBy(r => r.Harga),
                "Harga (Tertinggi)" => query.OrderByDescending(r => r.Harga),
                "Stok (Terendah)" => query.OrderBy(r => r.Stok),
                "Stok (Tertinggi)" => query.OrderByDescending(r => r.Stok),
                _ => query.OrderBy(r => r.NamaProduk)
            };

            var hasilFilter = query.ToList();

            int no = 1;
            // Menggunakan foreach untuk melooping hasil filter LINQ
            foreach (var row in hasilFilter)
            {
                int id = row.Id;
                string nama = row.NamaProduk;
                string kategori = row.Kategori;
                int harga = row.Harga;
                int stok = row.Stok;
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

        // Method untuk melakukan operasi AmbilDataTampilanLinq
        private List<Produk> AmbilDataTampilanLinq()
        {
            string keyword = txtCari.Text.Trim().ToLower();
            string filterKat = cboFilterKategori.SelectedItem?.ToString() ?? "Semua";
            string urut = cboUrut.SelectedItem?.ToString() ?? "Nama (A-Z)";

            var query = _dtSemuaProduk
                .Where(row =>
                {
                    string nama = row.NamaProduk.ToLower();
                    string kat = row.Kategori;
                    bool cocokCari = string.IsNullOrEmpty(keyword) ||
                        nama.Contains(keyword) || kat.ToLower().Contains(keyword);
                    bool cocokKat = filterKat == "Semua" || kat == filterKat;
                    return cocokCari && cocokKat;
                });

            query = urut switch
            {
                "Nama (Z-A)" => query.OrderByDescending(r => r.NamaProduk),
                "Harga (Terendah)" => query.OrderBy(r => r.Harga),
                "Harga (Tertinggi)" => query.OrderByDescending(r => r.Harga),
                "Stok (Terendah)" => query.OrderBy(r => r.Stok),
                "Stok (Tertinggi)" => query.OrderByDescending(r => r.Stok),
                _ => query.OrderBy(r => r.NamaProduk)
            };

            return query.ToList();
        }

        // Menangani event untuk tombol CetakLaporan_Click
        private void btnCetakLaporan_Click(object sender, EventArgs e)
        {
            if (_dtSemuaProduk.Count == 0)
            {
                MessageBox.Show("Tidak ada data produk untuk dicetak.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using var dlg = new CetakLaporanInventoriParameterDialog();
                if (dlg.ShowDialog(PemilikDialog()) != DialogResult.OK) return;

                List<Produk> dtLaporan = AmbilDataTampilanLinq();
                if (dlg.Kategori != "Semua")
                {
                    dtLaporan = _dtSemuaProduk
                        .Where(row => row.Kategori == dlg.Kategori)
                        .OrderBy(row => row.NamaProduk)
                        .ToList();
                }

                if (dtLaporan.Count == 0)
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

        // Menangani event untuk tombol Export_Click
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_dtSemuaProduk.Count == 0)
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
                List<Produk> dtExport = AmbilDataTampilanLinq();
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

        private void btnExportTxt_Click(object sender, EventArgs e)
        {
            if (_dtSemuaProduk.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk diekspor.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "Export Inventori TXT",
                Filter = "Text Files (*.txt)|*.txt",
                FileName = $"Laporan_Inventori_{DateTime.Now:yyyyMMdd_HHmm}.txt",
                DefaultExt = "txt"
            };
            if (dlg.ShowDialog(PemilikDialog()) != DialogResult.OK) return;

            try
            {
                List<Produk> dtExport = AmbilDataTampilanLinq();
                FileStreamHelper.TulisTxtInventori(dlg.FileName, dtExport);
                MessageBox.Show($"Export berhasil:\n{dlg.FileName}", "Export Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal export TXT:\n" + ex.Message, "Error",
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
