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
        public panelMain()
        {
            InitializeComponent();
            FormClosing += panelMain_FormClosing;
            this.Text = "Gerobak Mie Permana - " + AppData.NamaPengguna + " (" + AppData.RolePengguna + ")";
            AturMenuBerdasarkanRole();

            // Dashboard pertama kali dibuka Maximized supaya langsung penuh
            // Saat user klik menu lain, window baru muncul di atas yang bisa di-drag
            var dashboard = new utama();
            dashboard.MdiParent = this;
            dashboard.WindowState = FormWindowState.Maximized;
            dashboard.Show();
        }

        // Disable menu Inventori & Pengaturan untuk role Kasir
        private void AturMenuBerdasarkanRole()
        {
            if (AppData.RolePengguna == "Kasir")
            {
                menuInventori.Enabled = false;
                menuPengaturan.Enabled = false;
            }
        }

        // ── EVENT HANDLER MENU ───────────────────────────────────────────────────
        // Setiap klik menu membuka window baru yang bisa di-drag, resize, minimize
        // Window lama tetap ada di belakang - bisa buka banyak window sekaligus

        private void menuDashboard_Click(object sender, EventArgs e) => BukaHalaman(new utama());
        private void menuKasir_Click(object sender, EventArgs e) => BukaHalaman(new KasirControl());
        private void menuInventori_Click(object sender, EventArgs e) => BukaHalaman(new InventoriControl());
        private void menuRiwayat_Click(object sender, EventArgs e) => BukaHalaman(new RiwayatControl());
        private void menuPengaturan_Click(object sender, EventArgs e) => BukaHalaman(new PengaturanControl());

        private void menuTentang_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Gerobak Mie Permana POS System\nVersi 1.0\n\nAplikasi POS & Inventori\nIS431 Visual Programming - UMN",
                "Tentang Aplikasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuKeluar_Click(object sender, EventArgs e) => ProsesKeluar();

        // ── BUKA HALAMAN (MDI CHILD) ─────────────────────────────────────────────
        // Buka form baru sebagai child window - Normal size agar user bisa drag & resize
        // Window lama tidak ditutup, bisa ada banyak window sekaligus
        private void BukaHalaman(Form frm)
        {
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Normal; // Normal = ada title bar, bisa di-drag
            frm.Show();

            lblStatus.Text = "  " + AppData.NamaPengguna + " (" + AppData.RolePengguna + ")"
                + "  |  " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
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

        private void panelMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            SimpanSemuaPengaturanTerbuka();
        }

        /// <summary>Pastikan perubahan di form Pengaturan tersimpan ke database sebelum app ditutup.</summary>
        private void SimpanSemuaPengaturanTerbuka()
        {
            foreach (Form child in MdiChildren)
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
    }
}
