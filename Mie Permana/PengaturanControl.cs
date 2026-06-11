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
    // Form Pengaturan (Admin only) - konfigurasi data toko & akun
    // Terdiri dari 3 tab: Umum (nama/alamat toko), Akun (user login), Printer
    // Hak akses: hanya Admin yang bisa masuk, menu sudah di-disable di panelMain untuk Kasir
    public partial class PengaturanControl : Form
    {
        private int _tabAktif = 0; // Index tab yang sedang tampil (0 = Umum)

        // Nilai terakhir yang tersimpan di DB — untuk deteksi perubahan & auto-save saat form ditutup
        private string _simpanNamaToko = string.Empty;
        private string _simpanAlamat = string.Empty;
        private string _simpanTelepon = string.Empty;
        private string _simpanNamaPrinter = string.Empty;
        private string _simpanUkuranKertas = "80mm";
        private bool _dataAwalSelesai;

        // Konstruktor untuk class PengaturanControl
        public PengaturanControl()
        {
            InitializeComponent();
            FormClosing += PengaturanControl_FormClosing;
            Resize += (_, _) => AturLayout();
            Load += (_, _) => AturLayout();
            pnlTab.Paint += FormLayoutHelper.PaintBentukCard;
            pnlTab.Resize += (s, e) => pnlTab.Invalidate();
            IsiDataAwal();
            _dataAwalSelesai = true;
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

            int tabW = Math.Min(460, ClientSize.Width - FormLayoutHelper.Margin * 2);
            int tabTop = lblS.Bottom + 50;
            pnlTab.SetBounds(FormLayoutHelper.Margin, tabTop, tabW, 44);

            int grpTop = tabTop + 44 + 12;
            int grpH = Math.Max(350, ClientSize.Height - grpTop - FormLayoutHelper.Margin);
            int grpW = Math.Max(400, ClientSize.Width - FormLayoutHelper.Margin * 2);

            foreach (var grp in new[] { grpUmum, grpAkun, grpPrinter, grpFile })
                grp.SetBounds(FormLayoutHelper.Margin, grpTop, grpW, grpH);

            int fieldW = Math.Max(300, grpW - 40);
            txtNamaToko.Width = fieldW;
            txtAlamat.Width = fieldW;
            txtTelepon.Width = fieldW;
            txtUsername.Width = fieldW;
            txtPassBaru.Width = fieldW;
            txtNamaPrinter.Width = fieldW;
            cboKertas.Width = fieldW;

            int subFieldW = Math.Max(180, (grpW - 60) / 2);
            txtReadContent.Width = subFieldW;
            txtWriteContent.SetBounds(18 + subFieldW + 20, 80, subFieldW, 150);
            btnWriteTxt.Location = new Point(18 + subFieldW + 20, 240);
        }

        // Load data pengaturan dari DB ke textbox, sebagai nilai awal sebelum user edit
        private void IsiDataAwal()
        {
            try
            {
                var row = DatabaseHelper.AmbilPengaturan(); // Ambil baris dari tabel Pengaturan (Id = 1)
                if (row != null)
                {
                    txtNamaToko.Text = row.NamaToko;
                    txtAlamat.Text = row.AlamatToko;
                    txtTelepon.Text = row.TeleponToko;
                    txtNamaPrinter.Text = row.NamaPrinter;
                    string kertas = row.UkuranKertas;
                    if (cboKertas.Items.Contains(kertas))
                        cboKertas.SelectedItem = kertas;
                    else
                        cboKertas.Text = kertas;

                    SimpanSnapshotNilaiDb();
                }
            }
            catch
            {
                // Jika DB error, isi dengan nilai default agar form tidak kosong
                txtNamaToko.Text = AppData.NamaToko;
                txtAlamat.Text = AppData.AlamatToko;
                txtTelepon.Text = AppData.TeleponToko;
                txtNamaPrinter.Text = AppData.NamaPrinter;
                if (cboKertas.Items.Contains(AppData.UkuranKertas))
                    cboKertas.SelectedItem = AppData.UkuranKertas;
            }

            txtUsername.Text = AppData.NamaPengguna; // Tampilkan nama user yang sedang login di tab Akun
            SimpanSnapshotNilaiDb(); // Snapshot wajib di-set agar auto-save tidak menganggap semua field "berubah"
        }

        // Method untuk melakukan operasi SimpanSnapshotNilaiDb
        private void SimpanSnapshotNilaiDb()
        {
            _simpanNamaToko = txtNamaToko.Text.Trim();
            _simpanAlamat = txtAlamat.Text.Trim();
            _simpanTelepon = txtTelepon.Text.Trim();
            _simpanNamaPrinter = txtNamaPrinter.Text.Trim();
            _simpanUkuranKertas = cboKertas.SelectedItem?.ToString() ?? cboKertas.Text.Trim();
            if (string.IsNullOrWhiteSpace(_simpanUkuranKertas))
                _simpanUkuranKertas = "80mm";
        }

        // Method untuk melakukan operasi TabUmumBerubah
        private bool TabUmumBerubah()
        {
            return txtNamaToko.Text.Trim() != _simpanNamaToko
                || txtAlamat.Text.Trim() != _simpanAlamat
                || txtTelepon.Text.Trim() != _simpanTelepon;
        }

        // Method untuk melakukan operasi TabPrinterBerubah
        private bool TabPrinterBerubah()
        {
            string kertas = cboKertas.SelectedItem?.ToString() ?? cboKertas.Text.Trim();
            if (string.IsNullOrWhiteSpace(kertas)) kertas = "80mm";
            return txtNamaPrinter.Text.Trim() != _simpanNamaPrinter
                || kertas != _simpanUkuranKertas;
        }

        // Method untuk melakukan operasi SimpanTabUmumKeDb
        private bool SimpanTabUmumKeDb(bool tampilkanSukses, bool wajibBerhasil = false)
        {
            if (string.IsNullOrWhiteSpace(txtNamaToko.Text))
            {
                if (tampilkanSukses || wajibBerhasil)
                {
                    MessageBox.Show("Nama toko tidak boleh kosong!", "Validasi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNamaToko.Focus();
                }
                return false;
            }

            if (!DatabaseHelper.SimpanPengaturan(
                txtNamaToko.Text.Trim(),
                txtAlamat.Text.Trim(),
                txtTelepon.Text.Trim()))
            {
                if (wajibBerhasil)
                    throw new InvalidOperationException("Gagal menyimpan pengaturan toko ke database.");
                return false;
            }

            AppData.SetPengaturanToko(txtNamaToko.Text.Trim(), txtAlamat.Text.Trim(), txtTelepon.Text.Trim());
            SimpanSnapshotNilaiDb();

            if (tampilkanSukses)
            {
                MessageBox.Show("Pengaturan berhasil disimpan!", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return true;
        }

        // Method untuk melakukan operasi SimpanTabPrinterKeDb
        private bool SimpanTabPrinterKeDb(bool tampilkanSukses, bool wajibBerhasil = false)
        {
            string kertas = cboKertas.SelectedItem?.ToString() ?? cboKertas.Text.Trim();
            if (string.IsNullOrWhiteSpace(kertas)) kertas = "80mm";

            if (!DatabaseHelper.SimpanPengaturanPrinter(txtNamaPrinter.Text.Trim(), kertas))
            {
                if (wajibBerhasil)
                    throw new InvalidOperationException("Gagal menyimpan konfigurasi printer ke database.");
                return false;
            }

            AppData.SetPengaturanPrinter(txtNamaPrinter.Text.Trim(), kertas);
            SimpanSnapshotNilaiDb();

            if (tampilkanSukses)
            {
                MessageBox.Show("Konfigurasi printer berhasil disimpan!", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return true;
        }

        // Simpan perubahan tab Umum/Printer ke DB jika ada perubahan (dipanggil saat tutup/keluar app).
        public void SimpanPerubahanBelumDisimpan()
        {
            if (!_dataAwalSelesai) return;
            if (TabUmumBerubah())
                SimpanTabUmumKeDb(tampilkanSukses: false);
            if (TabPrinterBerubah())
                SimpanTabPrinterKeDb(tampilkanSukses: false);
        }

        // Menangani event untuk PengaturanControl_FormClosing
        private void PengaturanControl_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_dataAwalSelesai) return;

            bool umumBerubah = TabUmumBerubah();
            bool printerBerubah = TabPrinterBerubah();
            if (!umumBerubah && !printerBerubah) return;

            if (umumBerubah && string.IsNullOrWhiteSpace(txtNamaToko.Text))
            {
                MessageBox.Show("Nama toko tidak boleh kosong sebelum menutup pengaturan.",
                    "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
                return;
            }

            bool umumOk = true;
            bool printerOk = true;
            try
            {
                if (umumBerubah)
                    umumOk = SimpanTabUmumKeDb(tampilkanSukses: false, wajibBerhasil: true);
                if (printerBerubah)
                    printerOk = SimpanTabPrinterKeDb(tampilkanSukses: false, wajibBerhasil: true);
            }
            catch
            {
                umumOk = false;
                printerOk = false;
            }

            if (!umumOk || !printerOk)
            {
                var hasil = MessageBox.Show(
                    "Perubahan pengaturan gagal disimpan ke database.\n\nTutup tanpa menyimpan?",
                    "Simpan Pengaturan",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (hasil == DialogResult.No)
                    e.Cancel = true;
            }
        }

        // Event handler tombol tab - masing-masing memanggil PindahTab dengan index berbeda
        private void btnTabUmum_Click(object sender, EventArgs e) => PindahTab(0);
        private void btnTabAkun_Click(object sender, EventArgs e) => PindahTab(1);
        private void btnTabPrinter_Click(object sender, EventArgs e) => PindahTab(2);
        private void btnTabFile_Click(object sender, EventArgs e) => PindahTab(3);

        // Method untuk melakukan operasi PindahTab
        private void PindahTab(int indeks)
        {
            _tabAktif = indeks;
            Button[] arrBtn = { btnTabUmum, btnTabAkun, btnTabPrinter, btnTabFile };
            GroupBox[] arrPanel = { grpUmum, grpAkun, grpPrinter, grpFile };

            for (int i = 0; i < arrBtn.Length; i++)
            {
                bool aktif = (i == indeks);
                // Tab aktif: putih & bold; tab lain: abu muda & normal
                arrBtn[i].BackColor = aktif ? Color.White : Color.FromArgb(245, 240, 235);
                arrBtn[i].ForeColor = aktif ? Color.FromArgb(26, 26, 26) : Color.FromArgb(136, 136, 136);
                arrBtn[i].Font = aktif
                    ? new Font("Segoe UI", 9.5F, FontStyle.Bold)
                    : new Font("Segoe UI", 9.5F);
                arrPanel[i].Visible = aktif; // Hanya panel tab aktif yang ditampilkan
            }
        }

        // Simpan perubahan nama toko, alamat, dan telepon ke tabel Pengaturan di DB
        private void btnSimpanUmum_Click(object sender, EventArgs e)
        {
            try
            {
                SimpanTabUmumKeDb(tampilkanSukses: true, wajibBerhasil: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error simpan pengaturan:\n" + ex.Message, "Error");
            }
        }

        // Simpan perubahan password akun yang sedang login
        private void btnSimpanAkun_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassBaru.Text))
            {
                MessageBox.Show("Isi password baru untuk memperbarui akun.", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassBaru.Focus();
                return;
            }

            if (AppData.PenggunaId <= 0)
            {
                MessageBox.Show("Sesi login tidak valid. Silakan login ulang.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DatabaseHelper.UpdatePasswordPengguna(AppData.PenggunaId, txtPassBaru.Text);
                txtPassBaru.Clear();
                MessageBox.Show("Password berhasil diperbarui!", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error simpan akun:\n" + ex.Message, "Error");
            }
        }

        // Simpan konfigurasi printer untuk cetak struk
        private void btnSimpanPrinter_Click(object sender, EventArgs e)
        {
            try
            {
                SimpanTabPrinterKeDb(tampilkanSukses: true, wajibBerhasil: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error simpan printer:\n" + ex.Message, "Error");
            }
        }

        // Menangani event untuk tombol ReadTxt_Click
        private void btnReadTxt_Click(object sender, EventArgs e)
        {
            try
            {
                FileStreamHelper.PastikanReadTxtContoh();
                string konten = FileStreamHelper.BacaReadTxt();
                txtReadContent.Text = konten;
                MessageBox.Show("Berhasil membaca dari read.txt!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membaca berkas:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Menangani event untuk tombol WriteTxt_Click
        private void btnWriteTxt_Click(object sender, EventArgs e)
        {
            try
            {
                string konten = txtWriteContent.Text;
                FileStreamHelper.TulisWriteTxt(konten);
                MessageBox.Show("Berhasil menulis ke write.txt!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menulis berkas:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
