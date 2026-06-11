namespace Mie_Permana
{
    partial class panelMain
    {
        private System.ComponentModel.IContainer components = null;

        // MenuStrip fields
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripLabel lblBrand;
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
        private System.Windows.Forms.ToolStripMenuItem menuItemJendela;
        private System.Windows.Forms.ToolStripMenuItem menuTileVertical;
        private System.Windows.Forms.ToolStripMenuItem menuTileHorizontal;
        private System.Windows.Forms.ToolStripMenuItem menuCascade;
        private System.Windows.Forms.ToolStripMenuItem menuItemDetach;

        // StatusStrip fields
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
            this.lblBrand = new System.Windows.Forms.ToolStripLabel();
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
            this.menuItemJendela = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTileVertical = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTileHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemDetach = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(71)))), ((int)(((byte)(10)))));
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.menuStrip.ForeColor = System.Drawing.Color.White;
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblBrand,
            this.menuItemMenu,
            this.menuItemJendela,
            this.menuItemBantuan,
            this.menuItemDetach});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStrip.Size = new System.Drawing.Size(1262, 31);
            this.menuStrip.TabIndex = 2;
            this.menuStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip_ItemClicked);
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(213, 24);
            this.lblBrand.Text = "Gerobak Mie Permana  |  ";
            // 
            // menuItemMenu
            // 
            this.menuItemMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(71)))), ((int)(((byte)(10)))));
            this.menuItemMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDashboard,
            this.menuKasir,
            this.menuMasterData,
            this.menuRiwayat,
            this.menuPengaturan,
            this.menuSep,
            this.menuKeluar});
            this.menuItemMenu.ForeColor = System.Drawing.Color.White;
            this.menuItemMenu.Name = "menuItemMenu";
            this.menuItemMenu.Size = new System.Drawing.Size(69, 27);
            this.menuItemMenu.Text = "Menu";
            // 
            // menuDashboard
            // 
            this.menuDashboard.Name = "menuDashboard";
            this.menuDashboard.Size = new System.Drawing.Size(255, 28);
            this.menuDashboard.Text = "Dashboard";
            this.menuDashboard.Click += new System.EventHandler(this.menuDashboard_Click);
            // 
            // menuKasir
            // 
            this.menuKasir.Name = "menuKasir";
            this.menuKasir.Size = new System.Drawing.Size(255, 28);
            this.menuKasir.Text = "POS / Kasir";
            this.menuKasir.Click += new System.EventHandler(this.menuKasir_Click);
            // 
            // menuMasterData
            // 
            this.menuMasterData.Name = "menuMasterData";
            this.menuMasterData.Size = new System.Drawing.Size(255, 28);
            this.menuMasterData.Text = "Master Data Produk";
            this.menuMasterData.Click += new System.EventHandler(this.menuMasterData_Click);
            // 
            // menuRiwayat
            // 
            this.menuRiwayat.Name = "menuRiwayat";
            this.menuRiwayat.Size = new System.Drawing.Size(255, 28);
            this.menuRiwayat.Text = "Riwayat Transaksi";
            this.menuRiwayat.Click += new System.EventHandler(this.menuRiwayat_Click);
            // 
            // menuPengaturan
            // 
            this.menuPengaturan.Name = "menuPengaturan";
            this.menuPengaturan.Size = new System.Drawing.Size(255, 28);
            this.menuPengaturan.Text = "Pengaturan";
            this.menuPengaturan.Click += new System.EventHandler(this.menuPengaturan_Click);
            // 
            // menuSep
            // 
            this.menuSep.Name = "menuSep";
            this.menuSep.Size = new System.Drawing.Size(252, 6);
            // 
            // menuKeluar
            // 
            this.menuKeluar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.menuKeluar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.menuKeluar.Name = "menuKeluar";
            this.menuKeluar.Size = new System.Drawing.Size(255, 28);
            this.menuKeluar.Text = "Keluar";
            this.menuKeluar.Click += new System.EventHandler(this.menuKeluar_Click);
            // 
            // menuItemBantuan
            // 
            this.menuItemBantuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(71)))), ((int)(((byte)(10)))));
            this.menuItemBantuan.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuTentang});
            this.menuItemBantuan.ForeColor = System.Drawing.Color.White;
            this.menuItemBantuan.Name = "menuItemBantuan";
            this.menuItemBantuan.Size = new System.Drawing.Size(90, 27);
            this.menuItemBantuan.Text = "Bantuan";
            // 
            // menuTentang
            // 
            this.menuTentang.Name = "menuTentang";
            this.menuTentang.Size = new System.Drawing.Size(227, 28);
            this.menuTentang.Text = "Tentang Aplikasi";
            this.menuTentang.Click += new System.EventHandler(this.menuTentang_Click);
            // 
            // menuItemJendela
            // 
            this.menuItemJendela.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(71)))), ((int)(((byte)(10)))));
            this.menuItemJendela.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuTileVertical,
            this.menuTileHorizontal,
            this.menuCascade});
            this.menuItemJendela.ForeColor = System.Drawing.Color.White;
            this.menuItemJendela.Name = "menuItemJendela";
            this.menuItemJendela.Size = new System.Drawing.Size(78, 27);
            this.menuItemJendela.Text = "Jendela";
            // 
            // menuTileVertical
            // 
            this.menuTileVertical.Name = "menuTileVertical";
            this.menuTileVertical.Size = new System.Drawing.Size(224, 28);
            this.menuTileVertical.Text = "Sejajar Vertikal";
            this.menuTileVertical.Click += new System.EventHandler(this.menuTileVertical_Click);
            // 
            // menuTileHorizontal
            // 
            this.menuTileHorizontal.Name = "menuTileHorizontal";
            this.menuTileHorizontal.Size = new System.Drawing.Size(224, 28);
            this.menuTileHorizontal.Text = "Sejajar Horizontal";
            this.menuTileHorizontal.Click += new System.EventHandler(this.menuTileHorizontal_Click);
            // 
            // menuCascade
            // 
            this.menuCascade.Name = "menuCascade";
            this.menuCascade.Size = new System.Drawing.Size(224, 28);
            this.menuCascade.Text = "Tumpuk (Cascade)";
            this.menuCascade.Click += new System.EventHandler(this.menuCascade_Click);
            // 
            // menuItemDetach
            // 
            this.menuItemDetach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(60)))), ((int)(((byte)(5)))));
            this.menuItemDetach.ForeColor = System.Drawing.Color.White;
            this.menuItemDetach.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.menuItemDetach.Name = "menuItemDetach";
            this.menuItemDetach.Size = new System.Drawing.Size(130, 27);
            this.menuItemDetach.Text = "⧉ Lepas Jendela";
            this.menuItemDetach.ToolTipText = "Lepaskan Jendela Aktif ke Jendela Terpisah (Ctrl+D)";
            this.menuItemDetach.Click += new System.EventHandler(this.menuItemDetach_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 707);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1262, 26);
            this.statusStrip.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(197, 20);
            this.lblStatus.Text = "Pengguna:   |    |  08/06/2026";
            // 
            // panelMain
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(225)))), ((int)(((byte)(220)))));
            this.ClientSize = new System.Drawing.Size(1262, 733);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "panelMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gerobak Mie Permana - POS System";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
