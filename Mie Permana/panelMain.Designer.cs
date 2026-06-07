namespace Mie_Permana
{
    partial class panelMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuItemMenu;
        private System.Windows.Forms.ToolStripMenuItem menuDashboard;
        private System.Windows.Forms.ToolStripMenuItem menuKasir;
        private System.Windows.Forms.ToolStripMenuItem menuMasterData;
        private System.Windows.Forms.ToolStripMenuItem menuRiwayat;
        private System.Windows.Forms.ToolStripMenuItem menuPengaturan;
        private System.Windows.Forms.ToolStripSeparator menuSep;
        private System.Windows.Forms.ToolStripMenuItem menuKeluar;
        private System.Windows.Forms.ToolStripMenuItem menuItemBantuan;
        private System.Windows.Forms.ToolStripMenuItem menuTentang;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuItemMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuKasir = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMasterData = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRiwayat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPengaturan = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSep = new System.Windows.Forms.ToolStripSeparator();
            this.menuKeluar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemBantuan = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTentang = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();

            this.menuStrip.SuspendLayout();
            this.SuspendLayout();

            // ── Form MDI ──────────────────────────────────
            this.Text = "Gerobak Mie Permana - POS System";
            this.Size = new System.Drawing.Size(1280, 780);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.IsMdiContainer = true;   // <-- MDI Container
            this.BackColor = System.Drawing.Color.FromArgb(230, 225, 220);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.MainMenuStrip = this.menuStrip;

            // ── MenuStrip ─────────────────────────────────
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(232, 71, 10);
            this.menuStrip.ForeColor = System.Drawing.Color.White;
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.menuStrip.Dock = System.Windows.Forms.DockStyle.Top;
            this.menuStrip.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;

            // Brand label di kiri menu
            var lblBrand = new System.Windows.Forms.ToolStripLabel();
            lblBrand.Text = "Gerobak Mie Permana  |  ";
            lblBrand.ForeColor = System.Drawing.Color.White;
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.menuStrip.Items.Add(lblBrand);

            // ── Menu Item: Menu ───────────────────────────
            this.menuItemMenu.Text = "Menu";
            this.menuItemMenu.ForeColor = System.Drawing.Color.White;
            this.menuItemMenu.BackColor = System.Drawing.Color.FromArgb(232, 71, 10);

            this.menuDashboard.Text = "Dashboard";
            this.menuDashboard.Click += new System.EventHandler(this.menuDashboard_Click);

            this.menuKasir.Text = "POS / Kasir";
            this.menuKasir.Click += new System.EventHandler(this.menuKasir_Click);

            this.menuMasterData.Text = "Master Data Produk";
            this.menuMasterData.Click += new System.EventHandler(this.menuMasterData_Click);

            this.menuRiwayat.Text = "Riwayat Transaksi";
            this.menuRiwayat.Click += new System.EventHandler(this.menuRiwayat_Click);

            this.menuPengaturan.Text = "Pengaturan";
            this.menuPengaturan.Click += new System.EventHandler(this.menuPengaturan_Click);

            this.menuKeluar.Text = "Keluar";
            this.menuKeluar.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.menuKeluar.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.menuKeluar.Click += new System.EventHandler(this.menuKeluar_Click);

            this.menuItemMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuDashboard,
                this.menuKasir,
                this.menuMasterData,
                this.menuRiwayat,
                this.menuPengaturan,
                this.menuSep,
                this.menuKeluar
            });

            // ── Menu Item: Bantuan ────────────────────────
            this.menuItemBantuan.Text = "Bantuan";
            this.menuItemBantuan.ForeColor = System.Drawing.Color.White;
            this.menuItemBantuan.BackColor = System.Drawing.Color.FromArgb(232, 71, 10);

            this.menuTentang.Text = "Tentang Aplikasi";
            this.menuTentang.Click += new System.EventHandler(this.menuTentang_Click);
            this.menuItemBantuan.DropDownItems.Add(this.menuTentang);


            this.menuStrip.Items.Add(this.menuItemMenu);
            this.menuStrip.Items.Add(this.menuItemBantuan);

            // ── StatusStrip (bar bawah) ───────────────────
            this.lblStatus.Text = "Pengguna: " + AppData.NamaPengguna + "  |  " + AppData.RolePengguna + "  |  " + System.DateTime.Now.ToString("dd/MM/yyyy");
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(85, 85, 85);

            this.statusStrip.Items.Add(this.lblStatus);
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Dock = System.Windows.Forms.DockStyle.Bottom;

            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);

            this.menuStrip.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
