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
    // Form Riwayat Transaksi - tampilkan history semua transaksi ke DataGridView
    // Admin melihat semua transaksi; Kasir hanya melihat transaksinya sendiri (filter by PenggunaId)
    public partial class RiwayatControl : Form
    {
        // Cache data transaksi yang sudah dimuat — dipakai ulang saat cetak & export
        private DataTable _dtTransaksi = new DataTable();

        public RiwayatControl()
        {
            InitializeComponent();
            cboFilterStatus.SelectedIndex = 0;
            cboUrut.SelectedIndex = 0;
            Resize += (_, _) => AturLayout();
            Load += (_, _) => AturLayout();
            dgvRiwayat.Paint += FormLayoutHelper.PaintBentukCard;
            dgvRiwayat.SelectionChanged += (_, _) => PerbaruiTombolAksi();
            MuatDataGrid();
        }

        private void AturLayout()
        {
            FormLayoutHelper.AturJudul(lblJ, lblS);

            int filterTop = FormLayoutHelper.GetContentTop(lblS);
            int filterH = 29;
            int actionTop = filterTop + filterH + 9;
            int btnH = 34;
            int right = ClientSize.Width - FormLayoutHelper.Margin;

            btnCetakPenjualan.SetBounds(right - 190, actionTop, 190, btnH);
            btnCetak.SetBounds(right - 328, actionTop, 130, btnH);

            btnCetakStruk.SetBounds(FormLayoutHelper.Margin, actionTop, 130, btnH);
            btnBatalkan.SetBounds(FormLayoutHelper.Margin + 138, actionTop, 110, btnH);
            btnExport.SetBounds(FormLayoutHelper.Margin + 256, actionTop, 110, btnH);

            int urutW = 180;
            int statusW = 120;
            cboUrut.SetBounds(right - urutW, filterTop, urutW, filterH);
            cboFilterStatus.SetBounds(right - urutW - 8 - statusW, filterTop, statusW, filterH);

            int cariW = Math.Max(180, cboFilterStatus.Left - FormLayoutHelper.Margin - 8);
            txtCari.SetBounds(FormLayoutHelper.Margin, filterTop, cariW, filterH);

            int gridTop = actionTop + btnH + 10;
            dgvRiwayat.SetBounds(
                FormLayoutHelper.Margin, gridTop,
                Math.Max(300, ClientSize.Width - FormLayoutHelper.Margin * 2),
                Math.Max(200, ClientSize.Height - gridTop - FormLayoutHelper.Margin));
        }

        private IWin32Window PemilikDialog() => MdiParent ?? FindForm() ?? this;

        private void MuatDataGrid()
        {
            try
            {
                _dtTransaksi = DatabaseHelper.AmbilSemuaTransaksi();
                TampilkanKeGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ambil riwayat:\n" + ex.Message, "Error");
            }
        }

        // LINQ: search, filter status, sort — render ke grid
        private void TampilkanKeGrid()
        {
            dgvRiwayat.Rows.Clear();
            if (_dtTransaksi == null || _dtTransaksi.Rows.Count == 0)
            {
                lblS.Text = "Total 0 transaksi  |  Grand Total: Rp 0";
                PerbaruiTombolAksi();
                return;
            }

            string keyword = txtCari.Text.Trim().ToLower();
            string filterStatus = cboFilterStatus.SelectedItem?.ToString() ?? "Semua";
            string urut = cboUrut.SelectedItem?.ToString() ?? "Waktu (Terbaru)";

            IEnumerable<DataRow> query = _dtTransaksi.AsEnumerable()
                .Where(row =>
                {
                    string id = (row["Id"]?.ToString() ?? "").ToLower();
                    string kasir = (row["Kasir"]?.ToString() ?? "").ToLower();
                    string status = row["Status"]?.ToString() ?? "";
                    bool cocokCari = string.IsNullOrEmpty(keyword) ||
                        id.Contains(keyword) || kasir.Contains(keyword);
                    bool cocokStatus = filterStatus == "Semua" ||
                        status.Equals(filterStatus, StringComparison.OrdinalIgnoreCase);
                    return cocokCari && cocokStatus;
                });

            query = urut switch
            {
                "Waktu (Terlama)" => query.OrderBy(r => Convert.ToDateTime(r["Waktu"])),
                "Total (Terendah)" => query.OrderBy(r => Convert.ToDecimal(r["Total"])),
                "Total (Tertinggi)" => query.OrderByDescending(r => Convert.ToDecimal(r["Total"])),
                "Status (A-Z)" => query.OrderBy(r => r["Status"]?.ToString()),
                _ => query.OrderByDescending(r => Convert.ToDateTime(r["Waktu"]))
            };

            var hasil = query.ToList();
            foreach (var row in hasil)
            {
                string id = row["Id"].ToString() ?? "";
                DateTime waktu = Convert.ToDateTime(row["Waktu"]);
                int jmlItem = Convert.ToInt32(row["JumlahItem"]);
                decimal total = Convert.ToDecimal(row["Total"]);
                string status = row["Status"].ToString() ?? "";
                bool ok = status == "Berhasil";

                int idx = dgvRiwayat.Rows.Add(
                    id, waktu.ToString("yyyy-MM-dd HH:mm"),
                    jmlItem + " Item", AppData.FormatRupiah(total), status);

                dgvRiwayat.Rows[idx].Cells["colStatus"].Style.ForeColor =
                    ok ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38);
                dgvRiwayat.Rows[idx].Cells["colStatus"].Style.BackColor =
                    ok ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226);
                dgvRiwayat.Rows[idx].Cells["colId"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                dgvRiwayat.Rows[idx].Cells["colTotal"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }

            decimal grandTotal = hasil
                .Where(r => r["Status"].ToString() == "Berhasil")
                .Sum(r => Convert.ToDecimal(r["Total"]));

            lblS.Text = $"Menampilkan {hasil.Count} dari {_dtTransaksi.Rows.Count} transaksi  |  " +
                        $"Grand Total: {AppData.FormatRupiah(grandTotal)}";
            PerbaruiTombolAksi();
        }

        private void txtCari_TextChanged(object sender, EventArgs e) => TampilkanKeGrid();
        private void cboFilterStatus_SelectedIndexChanged(object sender, EventArgs e) => TampilkanKeGrid();
        private void cboUrut_SelectedIndexChanged(object sender, EventArgs e) => TampilkanKeGrid();

        private void PerbaruiTombolAksi()
        {
            bool berhasil = false;
            if (dgvRiwayat.CurrentRow != null && !dgvRiwayat.CurrentRow.IsNewRow)
            {
                string status = dgvRiwayat.CurrentRow.Cells["colStatus"].Value?.ToString() ?? "";
                berhasil = status.Equals("Berhasil", StringComparison.OrdinalIgnoreCase);
            }

            btnCetakStruk.Enabled = berhasil;
            btnBatalkan.Enabled = berhasil;
        }

        private void btnBatalkan_Click(object sender, EventArgs e)
        {
            string? trxId = AmbilIdTransaksiTerpilih();
            if (trxId == null)
            {
                MessageBox.Show("Pilih satu transaksi pada tabel terlebih dahulu.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string status = AmbilStatusTransaksiTerpilih() ?? "";
            if (DatabaseHelper.AdalahStatusDibatalkan(status))
            {
                MessageBox.Show("Transaksi ini sudah dibatalkan.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!status.Equals("Berhasil", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Hanya transaksi berstatus Berhasil yang dapat dibatalkan.",
                    "Tidak Dapat Batalkan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var konfirmasi = MessageBox.Show(
                $"Batalkan transaksi {trxId}?\n\nStok produk akan dikembalikan dan status disimpan sebagai Dibatalkan di database.",
                "Konfirmasi Pembatalan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes) return;

            try
            {
                if (!DatabaseHelper.BatalkanTransaksi(trxId, AppData.PenggunaId, out string pesanError))
                {
                    MessageBox.Show(pesanError, "Gagal Membatalkan",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    $"Transaksi {trxId} berhasil dibatalkan.\nStatus tercatat di database sebagai Dibatalkan.",
                    "Pembatalan Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MuatDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membatalkan transaksi:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Cetak struk transaksi terpilih (Crystal Report) ───────────────────
        private void btnCetakStruk_Click(object sender, EventArgs e)
        {
            string? trxId = AmbilIdTransaksiTerpilih();
            if (trxId == null)
            {
                MessageBox.Show("Pilih satu transaksi pada tabel terlebih dahulu.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string status = AmbilStatusTransaksiTerpilih() ?? "";
            if (DatabaseHelper.AdalahStatusDibatalkan(status))
            {
                MessageBox.Show(
                    "Transaksi dengan status Dibatalkan tidak dapat dicetak struk.",
                    "Tidak Dapat Cetak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!status.Equals("Berhasil", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Hanya transaksi berstatus Berhasil yang dapat dicetak struk.",
                    "Tidak Dapat Cetak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                CrystalReportService.CetakStrukUlang(trxId, PemilikDialog());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal cetak struk:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string? AmbilIdTransaksiTerpilih()
        {
            if (dgvRiwayat.CurrentRow == null || dgvRiwayat.CurrentRow.IsNewRow)
                return null;
            return dgvRiwayat.CurrentRow.Cells["colId"].Value?.ToString();
        }

        private string? AmbilStatusTransaksiTerpilih()
        {
            if (dgvRiwayat.CurrentRow == null || dgvRiwayat.CurrentRow.IsNewRow)
                return null;
            return dgvRiwayat.CurrentRow.Cells["colStatus"].Value?.ToString();
        }

        // ── Laporan penjualan per kategori (Crystal Report #4) ────────────────
        private void btnCetakPenjualan_Click(object sender, EventArgs e)
        {
            try
            {
                AmbilInfoToko(out string namaToko, out string alamatToko, out string teleponToko);
                using var dlg = new CetakLaporanParameterDialog();
                if (dlg.ShowDialog(PemilikDialog()) != DialogResult.OK) return;

                DateTime start = dlg.Mulai.Date;
                DateTime end = dlg.Selesai.Date.AddDays(1).AddTicks(-1);

                DataTable dtLaporan = DatabaseHelper.AmbilPenjualanPerKategori(start, end);
                if (dtLaporan.Rows.Count == 0)
                {
                    MessageBox.Show("Tidak ada penjualan pada periode tersebut.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string periodeText = $"Periode: {start:dd/MM/yyyy} - {dlg.Selesai:dd/MM/yyyy}";
                CrystalReportService.CetakLaporanPenjualanKategori(
                    dtLaporan, namaToko, alamatToko, teleponToko, periodeText, PemilikDialog());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal cetak laporan penjualan:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Tombol Cetak: Crystal Report preview ──────────────────────────────
        private void btnCetak_Click(object sender, EventArgs e)
        {
            if (dgvRiwayat.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data transaksi untuk dicetak.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                AmbilInfoToko(out string namaToko, out string alamatToko, out string teleponToko);
                using var dlg = new CetakLaporanParameterDialog();
                if (dlg.ShowDialog(PemilikDialog()) != DialogResult.OK)
                    return;

                DateTime start = dlg.Mulai.Date;
                DateTime end = dlg.Selesai.Date.AddDays(1).AddTicks(-1);
                string status = dlg.Status;

                DataTable dtLaporanFull = DatabaseHelper.AmbilSemuaTransaksiLengkap();
                if (dtLaporanFull.Rows.Count == 0)
                {
                    MessageBox.Show("Tidak ada data transaksi di database.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var rowsFiltered = dtLaporanFull.AsEnumerable().Where(r =>
                {
                    DateTime waktu;
                    try { waktu = Convert.ToDateTime(r["Waktu"]); }
                    catch { return false; }

                    if (waktu < start || waktu > end) return false;

                    if (status.Equals("Semua", StringComparison.OrdinalIgnoreCase))
                        return true;

                    string st = r["Status"]?.ToString() ?? "";
                    return st.Equals(status, StringComparison.OrdinalIgnoreCase);
                });

                DataTable dtLaporan = dtLaporanFull.Clone();
                foreach (var r in rowsFiltered)
                    dtLaporan.ImportRow(r);

                if (dtLaporan.Rows.Count == 0)
                {
                    MessageBox.Show("Tidak ada transaksi sesuai filter yang dipilih.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string periodeText =
                    $"Periode: {start:dd/MM/yyyy} - {dlg.Selesai:dd/MM/yyyy} | Status: {status}";

                CrystalReportService.CetakLaporanRiwayat(
                    dtLaporan, namaToko, alamatToko, teleponToko, periodeText, PemilikDialog());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membuka Crystal Report:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Tombol Export CSV ─────────────────────────────────────────────────
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvRiwayat.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk diekspor.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dlg = new SaveFileDialog
            {
                Title      = "Export Laporan CSV",
                Filter     = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                FileName   = $"Laporan_Transaksi_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                DefaultExt = "csv"
            };

            if (dlg.ShowDialog(PemilikDialog()) != DialogResult.OK) return;

            try
            {
                DataTable dtFull = DatabaseHelper.AmbilSemuaTransaksiLengkap();
                if (dtFull.Rows.Count == 0)
                {
                    MessageBox.Show("Tidak ada data transaksi di database.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                AmbilInfoToko(out string namaToko, out string alamatToko, out string teleponToko);
                string dicetakOleh = string.IsNullOrEmpty(AppData.NamaPengguna)
                    ? "Sistem" : AppData.NamaPengguna;

                FileStreamHelper.TulisCsvLaporanTransaksi(
                    dlg.FileName,
                    dtFull,
                    judulLaporan: "LAPORAN RIWAYAT TRANSAKSI",
                    namaToko,
                    alamatToko,
                    teleponToko,
                    dicetakOleh);

                string pesan = $"Export CSV berhasil:\n{dlg.FileName}";

                try
                {
                    byte[] isiFile = FileStreamHelper.BacaFileKeByteArray(dlg.FileName);
                    int arsipId = DatabaseHelper.SimpanArsipLaporan(
                        Path.GetFileName(dlg.FileName),
                        "text/csv",
                        AppData.PenggunaId > 0 ? AppData.PenggunaId : 1,
                        isiFile);
                    pesan += $"\n\nArsip database (LaporanArsip Id={arsipId}).";
                }
                catch
                {
                    pesan += "\n\n(Catatan: arsip database dilewati — tabel LaporanArsip belum ada.)";
                }

                MessageBox.Show(pesan, "Export Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal export CSV:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AmbilInfoToko(out string nama, out string alamat, out string telepon)
        {
            nama    = AppData.NamaToko;
            alamat  = AppData.AlamatToko;
            telepon = AppData.TeleponToko;

            try
            {
                DataRow? pref = DatabaseHelper.AmbilPengaturan();
                if (pref == null) return;
                nama    = pref["NamaToko"]?.ToString()  ?? nama;
                alamat  = pref["Alamat"]?.ToString()    ?? alamat;
                telepon = pref["Telepon"]?.ToString()   ?? telepon;
            }
            catch { /* pakai AppData */ }
        }
    }
}
