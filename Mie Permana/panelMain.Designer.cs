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
            menuStrip = new MenuStrip();
            lblBrand = new ToolStripLabel();
            menuItemMenu = new ToolStripMenuItem();
            menuDashboard = new ToolStripMenuItem();
            menuKasir = new ToolStripMenuItem();
            menuMasterData = new ToolStripMenuItem();
            menuRiwayat = new ToolStripMenuItem();
            menuPengaturan = new ToolStripMenuItem();
            menuSep = new ToolStripSeparator();
            menuKeluar = new ToolStripMenuItem();
            menuItemBantuan = new ToolStripMenuItem();
            menuTentang = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.BackColor = Color.FromArgb(232, 71, 10);
            menuStrip.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            menuStrip.ForeColor = Color.White;
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { lblBrand, menuItemMenu, menuItemBantuan });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(4, 2, 0, 2);
            menuStrip.RenderMode = ToolStripRenderMode.Professional;
            menuStrip.Size = new Size(1262, 31);
            menuStrip.TabIndex = 2;
            menuStrip.ItemClicked += menuStrip_ItemClicked;
            // 
            // lblBrand
            // 
            lblBrand.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(213, 24);
            lblBrand.Text = "Gerobak Mie Permana  |  ";
            // 
            // menuItemMenu
            // 
            menuItemMenu.BackColor = Color.FromArgb(232, 71, 10);
            menuItemMenu.DropDownItems.AddRange(new ToolStripItem[] { menuDashboard, menuKasir, menuMasterData, menuRiwayat, menuPengaturan, menuSep, menuKeluar });
            menuItemMenu.ForeColor = Color.White;
            menuItemMenu.Name = "menuItemMenu";
            menuItemMenu.Size = new Size(69, 27);
            menuItemMenu.Text = "Menu";
            // 
            // menuDashboard
            // 
            menuDashboard.Name = "menuDashboard";
            menuDashboard.Size = new Size(255, 28);
            menuDashboard.Text = "Dashboard";
            menuDashboard.Click += menuDashboard_Click;
            // 
            // menuKasir
            // 
            menuKasir.Name = "menuKasir";
            menuKasir.Size = new Size(255, 28);
            menuKasir.Text = "POS / Kasir";
            menuKasir.Click += menuKasir_Click;
            // 
            // menuMasterData
            // 
            menuMasterData.Name = "menuMasterData";
            menuMasterData.Size = new Size(255, 28);
            menuMasterData.Text = "Master Data Produk";
            menuMasterData.Click += menuMasterData_Click;
            // 
            // menuRiwayat
            // 
            menuRiwayat.Name = "menuRiwayat";
            menuRiwayat.Size = new Size(255, 28);
            menuRiwayat.Text = "Riwayat Transaksi";
            menuRiwayat.Click += menuRiwayat_Click;
            // 
            // menuPengaturan
            // 
            menuPengaturan.Name = "menuPengaturan";
            menuPengaturan.Size = new Size(255, 28);
            menuPengaturan.Text = "Pengaturan";
            menuPengaturan.Click += menuPengaturan_Click;
            // 
            // menuSep
            // 
            menuSep.Name = "menuSep";
            menuSep.Size = new Size(252, 6);
            // 
            // menuKeluar
            // 
            menuKeluar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            menuKeluar.ForeColor = Color.FromArgb(220, 38, 38);
            menuKeluar.Name = "menuKeluar";
            menuKeluar.Size = new Size(255, 28);
            menuKeluar.Text = "Keluar";
            menuKeluar.Click += menuKeluar_Click;
            // 
            // menuItemBantuan
            // 
            menuItemBantuan.BackColor = Color.FromArgb(232, 71, 10);
            menuItemBantuan.DropDownItems.AddRange(new ToolStripItem[] { menuTentang });
            menuItemBantuan.ForeColor = Color.White;
            menuItemBantuan.Name = "menuItemBantuan";
            menuItemBantuan.Size = new Size(90, 27);
            menuItemBantuan.Text = "Bantuan";
            // 
            // menuTentang
            // 
            menuTentang.Name = "menuTentang";
            menuTentang.Size = new Size(227, 28);
            menuTentang.Text = "Tentang Aplikasi";
            menuTentang.Click += menuTentang_Click;
            // 
            // statusStrip
            // 
            statusStrip.BackColor = Color.White;
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 707);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1262, 26);
            statusStrip.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Color.FromArgb(85, 85, 85);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(197, 20);
            lblStatus.Text = "Pengguna:   |    |  08/06/2026";
            // 
            // panelMain
            // 
            BackColor = Color.FromArgb(230, 225, 220);
            ClientSize = new Size(1262, 733);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            Font = new Font("Segoe UI", 9.5F);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Name = "panelMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerobak Mie Permana - POS System";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private ToolStripLabel lblBrand;
    }
}
