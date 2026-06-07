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
    // Form Login - pintu masuk aplikasi, validasi username & password ke database
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            Resize += (_, _) => AturLayout();
            Load += (_, _) => AturLayout();
        }

        private void AturLayout()
        {
            pnlCard.Left = Math.Max(12, (ClientSize.Width - pnlCard.Width) / 2);
            pnlCard.Top = Math.Max(12, (ClientSize.Height - pnlCard.Height) / 2);
        }

        // Tombol "Masuk" diklik → jalankan proses login
        private void btnMasuk_Click(object sender, EventArgs e)
        {
            ProsesLogin();
        }

        // Tekan Enter di field username → pindah fokus ke password (UX shortcut)
        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtPassword.Focus();
        }

        // Tekan Enter di field password → langsung jalankan login tanpa klik tombol
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) ProsesLogin();
        }

        // Tampilkan pesan error di label merah bawah form
        private void TampilkanError(string pesan)
        {
            lblError.Text = pesan;
            lblError.Visible = true;
        }

        // Sembunyikan label error (dipanggil di awal ProsesLogin agar error lama hilang)
        private void SembunyikanError()
        {
            lblError.Visible = false;
        }

        // Cek input sebelum query ke DB - return false jika ada field kosong
        private bool ValidasiInput()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                TampilkanError("Username tidak boleh kosong.");
                txtUsername.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                TampilkanError("Password tidak boleh kosong.");
                txtPassword.Focus();
                return false;
            }
            return true;
        }

        // Inti proses login: validasi input → query DB → simpan sesi → buka panelMain
        private void ProsesLogin()
        {
            SembunyikanError();
            if (!ValidasiInput()) return; // Hentikan jika input tidak valid

            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            try
            {
                // Cek username & password ke tabel Pengguna di database
                var row = DatabaseHelper.CekLogin(user, pass);

                if (row != null)
                {
                    // Login berhasil - simpan data sesi ke AppData agar bisa diakses form lain
                    AppData.PenggunaId = Convert.ToInt32(row["Id"]);
                    AppData.NamaPengguna = row["NamaLengkap"].ToString() ?? user;
                    AppData.RolePengguna = row["Role"].ToString() ?? "Kasir";
                    DatabaseHelper.PastikanSkemaAplikasi();
                    AppData.MuatPengaturanDariDatabase();

                    // DialogResult.OK memberi sinyal ke Program.cs bahwa login sukses
                    this.DialogResult = DialogResult.OK;
                    this.Close(); // panelMain akan dibuka oleh Program.cs
                }
                else
                {
                    // Username/password tidak cocok di database
                    TampilkanError("Username atau password salah!");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                // Koneksi ke SQL Server gagal - bisa karena service mati atau DB belum dibuat
                TampilkanError("Gagal koneksi database!");
                MessageBox.Show(
                    "Error koneksi ke SQL Server:\n" + ex.Message +
                    "\n\nPastikan SQL Server Express berjalan dan database 'Mie Permana' sudah dibuat.",
                    "Error Koneksi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
