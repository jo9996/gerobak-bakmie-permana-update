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
    // Form utama MDI Parent - wadah semua child window
    // Setiap menu bisa dibuka berkali-kali, user bebas drag & resize tiap window
    public partial class panelMain : Form
    {
        private bool _bukaDiJendelaTerpisah = false;

        // Konstruktor untuk class panelMain
        public panelMain()
        {
            InitializeComponent();
            this.IsMdiContainer = true; // Enable MDI container
            this.WindowState = FormWindowState.Maximized; // Show full screen
            this.ControlBox = true;
            this.MinimizeBox = true;
            this.MaximizeBox = true;
            this.menuStrip.AllowMerge = false;
            FormClosing += panelMain_FormClosing;
            this.Text = "Gerobak Mie Permana - " + AppData.NamaPengguna + " (" + AppData.RolePengguna + ")";
            AturMenuBerdasarkanRole();

            // Tambahkan menu opsi multi-jendela secara dinamis
            var sep = new ToolStripSeparator();
            menuItemJendela.DropDownItems.Add(sep);

            var menuJendelaTerpisah = new ToolStripMenuItem("Buka di Jendela Terpisah")
            {
                CheckOnClick = true,
                Checked = false
            };
            menuJendelaTerpisah.Click += (s, e) =>
            {
                _bukaDiJendelaTerpisah = menuJendelaTerpisah.Checked;
            };
            menuItemJendela.DropDownItems.Add(menuJendelaTerpisah);

            var menuLepasAktif = new ToolStripMenuItem("Lepaskan Jendela Aktif");
            menuLepasAktif.ShortcutKeys = Keys.Control | Keys.D;
            menuLepasAktif.Click += (s, e) => DetachActiveChild();
            menuItemJendela.DropDownItems.Add(menuLepasAktif);

            var menuLepasSemua = new ToolStripMenuItem("Lepaskan Semua Jendela");
            menuLepasSemua.Click += (s, e) => LepasSemuaJendela();
            menuItemJendela.DropDownItems.Add(menuLepasSemua);

            var menuMasukkanSemua = new ToolStripMenuItem("Masukkan Semua Jendela");
            menuMasukkanSemua.Click += (s, e) => MasukkanSemuaJendela();
            menuItemJendela.DropDownItems.Add(menuMasukkanSemua);

            // Load both Dashboard and POS Kasir side-by-side on startup
            BukaHalaman(new utama());
            BukaHalaman(new KasirControl());

            // Tile windows vertically once fully loaded
            this.Load += (s, e) =>
            {
                if (this.WindowState != FormWindowState.Minimized)
                {
                    this.LayoutMdi(MdiLayout.TileVertical);
                }
            };
        }

        // Layout MDI Child windows vertical, horizontal, or cascade
        private void menuTileVertical_Click(object? sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileVertical);
        private void menuTileHorizontal_Click(object? sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileHorizontal);
        private void menuCascade_Click(object? sender, EventArgs e) => this.LayoutMdi(MdiLayout.Cascade);

        // Disable menu Inventori & Pengaturan untuk role Kasir
        private void AturMenuBerdasarkanRole()
        {
            if (AppData.RolePengguna == "Kasir")
            {
                menuMasterData.Enabled = false;
                menuPengaturan.Enabled = false;
            }
        }

        // ── EVENT HANDLER MENU ───────────────────────────────────────────────────
        // Setiap klik menu membuka window baru yang bisa di-drag, resize, minimize
        // Window lama tetap ada di belakang - bisa buka banyak window sekaligus

        private void menuDashboard_Click(object sender, EventArgs e) => BukaHalaman(new utama());
        private void menuKasir_Click(object sender, EventArgs e) => BukaHalaman(new KasirControl());
        private void menuMasterData_Click(object sender, EventArgs e) => BukaHalaman(new InventoriControl());
        private void menuRiwayat_Click(object sender, EventArgs e) => BukaHalaman(new RiwayatControl());
        private void menuPengaturan_Click(object sender, EventArgs e) => BukaHalaman(new PengaturanControl());

        // Menangani event untuk menuTentang_Click
        private void menuTentang_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Gerobak Mie Permana POS System\nVersi 1.0\n\nAplikasi POS & Inventori\nIS431 Visual Programming - UMN",
                "Tentang Aplikasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuKeluar_Click(object sender, EventArgs e) => ProsesKeluar();

        // ── BUKA HALAMAN (MDI CHILD / FLOATING) ──────────────────────────────────
        // Buka halaman sebagai MDI child window baru or jendela terpisah. Mendukung multi-window.
        private void BukaHalaman(Form frm)
        {
            // Cari apakah form dengan tipe yang sama sudah ada di daftar form yang terbuka
            Form? formAda = Application.OpenForms.Cast<Form>().FirstOrDefault(c => c.GetType() == frm.GetType() && c != this);

            if (formAda != null)
            {
                // Jika sudah ada, jangan buat baru, cukup aktifkan form yang ada
                if (formAda.WindowState == FormWindowState.Minimized)
                {
                    formAda.WindowState = FormWindowState.Normal;
                }
                formAda.Activate();
                formAda.BringToFront();
                frm.Dispose(); // Buang instance baru yang tidak jadi digunakan
            }
            else
            {
                // Jika belum ada, tampilkan form baru
                if (_bukaDiJendelaTerpisah)
                {
                    frm.MdiParent = null;
                    frm.Owner = this;
                    frm.ShowInTaskbar = true;
                }
                else
                {
                    frm.MdiParent = this;
                    frm.ShowInTaskbar = false;
                }
                frm.ControlBox = true;
                frm.MinimizeBox = true;
                frm.MaximizeBox = true; // Izinkan tombol maximize untuk fleksibilitas windows
                frm.ShowIcon = true;
                frm.WindowState = FormWindowState.Normal;
                frm.FormBorderStyle = FormBorderStyle.Sizable;
                frm.Show();
                this.LayoutMdi(MdiLayout.TileVertical);
            }

            lblStatus.Text = "  " + AppData.NamaPengguna + " (" + AppData.RolePengguna + ")"
                + "  |  " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        // ── LAYOUT / DOCKING METHODS ──────────────────────────────────────────────
        private void LepasJendela(Form frm)
        {
            frm.MdiParent = null;
            frm.Owner = this;
            frm.ShowInTaskbar = true;
            frm.FormBorderStyle = FormBorderStyle.Sizable;
            frm.Show(); // Pastikan terlihat setelah dilepas
            frm.Activate();
        }

        private void MasukkanJendela(Form frm)
        {
            frm.Owner = null;
            frm.MdiParent = this;
            frm.ShowInTaskbar = false;
            frm.FormBorderStyle = FormBorderStyle.Sizable;
            frm.Show(); // Pastikan terlihat di dalam container MDI
            frm.Activate();
        }

        // Detach the currently active MDI child as a separate floating window
        private void DetachActiveChild()
        {
            if (ActiveMdiChild != null)
            {
                Form child = ActiveMdiChild;
                // Remove from MDI container
                child.MdiParent = null;
                child.Owner = this;
                child.ShowInTaskbar = true;
                child.FormBorderStyle = FormBorderStyle.Sizable;
                child.Show();
                child.Activate();
            }
            else
            {
                MessageBox.Show("Tidak ada jendela MDI aktif yang bisa dilepas.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void LepasSemuaJendela()
        {
            var mdiChildren = MdiChildren.ToList();
            if (mdiChildren.Count == 0)
            {
                MessageBox.Show("Tidak ada jendela MDI yang bisa dilepas.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var frm in mdiChildren)
            {
                LepasJendela(frm);
            }
        }

        private void MasukkanSemuaJendela()
        {
            // Cari semua form anak yang sedang melayang/terpisah (di-own oleh this)
            var floatingForms = Application.OpenForms.Cast<Form>()
                .Where(f => f.Owner == this && f.MdiParent != this)
                .ToList();

            if (floatingForms.Count == 0)
            {
                MessageBox.Show("Tidak ada jendela terpisah yang bisa dimasukkan kembali.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var frm in floatingForms)
            {
                MasukkanJendela(frm);
            }
            
            if (this.WindowState != FormWindowState.Minimized)
            {
                this.LayoutMdi(MdiLayout.TileVertical);
            }
        }

        // ── PROSES LOGOUT ────────────────────────────────────────────────────────
        private void ProsesKeluar()
        {
            var hasil = MessageBox.Show(
                "Apakah Anda yakin ingin keluar?",
                "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (hasil == DialogResult.Yes)
            {
                SimpanSemuaPengaturanTerbuka();
                AppData.ResetSesi();
                Application.Restart();
            }
        }

        // Menangani event untuk panelMain_FormClosing
        private void panelMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            SimpanSemuaPengaturanTerbuka();

            // Tutup semua jendela anak yang terbuka secara terpisah
            var openForms = Application.OpenForms.Cast<Form>().ToList();
            foreach (var f in openForms)
            {
                if (f != this && f.Name != "Login")
                {
                    f.Close();
                }
            }
        }

        // Pastikan perubahan di form Pengaturan tersimpan ke database sebelum app ditutup.
        private void SimpanSemuaPengaturanTerbuka()
        {
            var openForms = Application.OpenForms.Cast<Form>().ToList();
            foreach (Form child in openForms)
            {
                if (child is not PengaturanControl pengaturan) continue;
                try
                {
                    pengaturan.SimpanPerubahanBelumDisimpan();
                }
                catch
                {
                    // Lanjut tutup app; user bisa perbaiki pengaturan saat login berikutnya
                }
            }
        }

        // Menangani event untuk menuStrip_ItemClicked
        private void menuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuItemDetach_Click(object? sender, EventArgs e)
        {
            DetachActiveChild();
        }
    }
}
