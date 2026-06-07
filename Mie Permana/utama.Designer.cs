namespace Mie_Permana
{
    partial class utama
    {
        private System.ComponentModel.IContainer components = null;

        // ── Semua kontrol dideklarasi sebagai field private ──────────────────────
        // Cara standar VS agar kontrol bisa dirender di Designer view
        // dan bisa diakses dari utama.cs untuk update nilainya

        // Label judul & subtitle
        private System.Windows.Forms.Label lblJ;
        private System.Windows.Forms.Label lblS;

        // KPI Card 1 - Total Penjualan
        private System.Windows.Forms.Panel pnlKartu1;
        private System.Windows.Forms.Label lblKartu1Title;
        private System.Windows.Forms.Label lblTotalPenjualan;
        private System.Windows.Forms.Label lblKartu1Sub;

        // KPI Card 2 - Jumlah Pesanan
        private System.Windows.Forms.Panel pnlKartu2;
        private System.Windows.Forms.Label lblKartu2Title;
        private System.Windows.Forms.Label lblTotalPesanan;
        private System.Windows.Forms.Label lblKartu2Sub;

        // KPI Card 3 - Stok Menipis
        private System.Windows.Forms.Panel pnlKartu3;
        private System.Windows.Forms.Label lblKartu3Title;
        private System.Windows.Forms.Label lblStokMenipis;
        private System.Windows.Forms.Label lblKartu3Sub;

        // Panel grafik bar chart
        private System.Windows.Forms.Panel pnlGrafikWrapper;
        private System.Windows.Forms.Label lblGrafikTitle;
        private System.Windows.Forms.Panel pnlGrafik;

        // Panel transaksi terbaru
        private System.Windows.Forms.Panel pnlTrxWrapper;
        private System.Windows.Forms.Label lblTrxTitle;
        private System.Windows.Forms.Panel pnlListTrx;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── Inisialisasi semua field ─────────────────────────────────────────
            this.lblJ = new System.Windows.Forms.Label();
            this.lblS = new System.Windows.Forms.Label();
            this.pnlKartu1 = new System.Windows.Forms.Panel();
            this.lblKartu1Title = new System.Windows.Forms.Label();
            this.lblTotalPenjualan = new System.Windows.Forms.Label();
            this.lblKartu1Sub = new System.Windows.Forms.Label();
            this.pnlKartu2 = new System.Windows.Forms.Panel();
            this.lblKartu2Title = new System.Windows.Forms.Label();
            this.lblTotalPesanan = new System.Windows.Forms.Label();
            this.lblKartu2Sub = new System.Windows.Forms.Label();
            this.pnlKartu3 = new System.Windows.Forms.Panel();
            this.lblKartu3Title = new System.Windows.Forms.Label();
            this.lblStokMenipis = new System.Windows.Forms.Label();
            this.lblKartu3Sub = new System.Windows.Forms.Label();
            this.pnlGrafikWrapper = new System.Windows.Forms.Panel();
            this.lblGrafikTitle = new System.Windows.Forms.Label();
            this.pnlGrafik = new System.Windows.Forms.Panel();
            this.pnlTrxWrapper = new System.Windows.Forms.Panel();
            this.lblTrxTitle = new System.Windows.Forms.Label();
            this.pnlListTrx = new System.Windows.Forms.Panel();

            this.pnlKartu1.SuspendLayout();
            this.pnlKartu2.SuspendLayout();
            this.pnlKartu3.SuspendLayout();
            this.pnlGrafikWrapper.SuspendLayout();
            this.pnlTrxWrapper.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblJ - Judul Dashboard
            // 
            this.lblJ.AutoSize = true;
            this.lblJ.BackColor = System.Drawing.Color.FromArgb(245, 240, 235);
            this.lblJ.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblJ.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.lblJ.Location = new System.Drawing.Point(28, 20);
            this.lblJ.Name = "lblJ";
            this.lblJ.Text = "Dashboard";

            // 
            // lblS - Subtitle
            // 
            this.lblS.AutoSize = true;
            this.lblS.BackColor = System.Drawing.Color.FromArgb(245, 240, 235);
            this.lblS.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblS.ForeColor = System.Drawing.Color.FromArgb(136, 136, 136);
            this.lblS.Location = new System.Drawing.Point(28, 62);
            this.lblS.Name = "lblS";
            this.lblS.Text = "Selamat datang kembali!";

            // ════════════════════════════════════════════════════════════════════
            //  KARTU KPI 1 - Total Penjualan
            // ════════════════════════════════════════════════════════════════════

            // 
            // lblKartu1Title
            // 
            this.lblKartu1Title.AutoSize = true;
            this.lblKartu1Title.BackColor = System.Drawing.Color.White;
            this.lblKartu1Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKartu1Title.ForeColor = System.Drawing.Color.FromArgb(136, 136, 136);
            this.lblKartu1Title.Location = new System.Drawing.Point(14, 12);
            this.lblKartu1Title.Name = "lblKartu1Title";
            this.lblKartu1Title.Text = "Total Penjualan";

            // 
            // lblTotalPenjualan - diupdate dari utama.cs saat load data DB
            // 
            this.lblTotalPenjualan.AutoSize = true;
            this.lblTotalPenjualan.BackColor = System.Drawing.Color.White;
            this.lblTotalPenjualan.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalPenjualan.ForeColor = System.Drawing.Color.FromArgb(232, 71, 10);
            this.lblTotalPenjualan.Location = new System.Drawing.Point(14, 34);
            this.lblTotalPenjualan.Name = "lblTotalPenjualan";
            this.lblTotalPenjualan.Text = "Rp 0";

            // 
            // lblKartu1Sub
            // 
            this.lblKartu1Sub.AutoSize = true;
            this.lblKartu1Sub.BackColor = System.Drawing.Color.White;
            this.lblKartu1Sub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblKartu1Sub.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblKartu1Sub.Location = new System.Drawing.Point(14, 74);
            this.lblKartu1Sub.Name = "lblKartu1Sub";
            this.lblKartu1Sub.Text = "Hari ini";

            // 
            // pnlKartu1
            // 
            this.pnlKartu1.BackColor = System.Drawing.Color.White;
            this.pnlKartu1.Controls.Add(this.lblKartu1Title);
            this.pnlKartu1.Controls.Add(this.lblTotalPenjualan);
            this.pnlKartu1.Controls.Add(this.lblKartu1Sub);
            this.pnlKartu1.Location = new System.Drawing.Point(28, 100);
            this.pnlKartu1.Name = "pnlKartu1";
            this.pnlKartu1.Size = new System.Drawing.Size(260, 100);

            // ════════════════════════════════════════════════════════════════════
            //  KARTU KPI 2 - Jumlah Pesanan
            // ════════════════════════════════════════════════════════════════════

            // 
            // lblKartu2Title
            // 
            this.lblKartu2Title.AutoSize = true;
            this.lblKartu2Title.BackColor = System.Drawing.Color.White;
            this.lblKartu2Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKartu2Title.ForeColor = System.Drawing.Color.FromArgb(136, 136, 136);
            this.lblKartu2Title.Location = new System.Drawing.Point(14, 12);
            this.lblKartu2Title.Name = "lblKartu2Title";
            this.lblKartu2Title.Text = "Jumlah Pesanan";

            // 
            // lblTotalPesanan - diupdate dari utama.cs saat load data DB
            // 
            this.lblTotalPesanan.AutoSize = true;
            this.lblTotalPesanan.BackColor = System.Drawing.Color.White;
            this.lblTotalPesanan.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalPesanan.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.lblTotalPesanan.Location = new System.Drawing.Point(14, 34);
            this.lblTotalPesanan.Name = "lblTotalPesanan";
            this.lblTotalPesanan.Text = "0";

            // 
            // lblKartu2Sub
            // 
            this.lblKartu2Sub.AutoSize = true;
            this.lblKartu2Sub.BackColor = System.Drawing.Color.White;
            this.lblKartu2Sub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblKartu2Sub.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblKartu2Sub.Location = new System.Drawing.Point(14, 74);
            this.lblKartu2Sub.Name = "lblKartu2Sub";
            this.lblKartu2Sub.Text = "Transaksi hari ini";

            // 
            // pnlKartu2
            // 
            this.pnlKartu2.BackColor = System.Drawing.Color.White;
            this.pnlKartu2.Controls.Add(this.lblKartu2Title);
            this.pnlKartu2.Controls.Add(this.lblTotalPesanan);
            this.pnlKartu2.Controls.Add(this.lblKartu2Sub);
            this.pnlKartu2.Location = new System.Drawing.Point(304, 100);
            this.pnlKartu2.Name = "pnlKartu2";
            this.pnlKartu2.Size = new System.Drawing.Size(200, 100);

            // ════════════════════════════════════════════════════════════════════
            //  KARTU KPI 3 - Stok Menipis
            // ════════════════════════════════════════════════════════════════════

            // 
            // lblKartu3Title
            // 
            this.lblKartu3Title.AutoSize = true;
            this.lblKartu3Title.BackColor = System.Drawing.Color.White;
            this.lblKartu3Title.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKartu3Title.ForeColor = System.Drawing.Color.FromArgb(136, 136, 136);
            this.lblKartu3Title.Location = new System.Drawing.Point(14, 12);
            this.lblKartu3Title.Name = "lblKartu3Title";
            this.lblKartu3Title.Text = "Stok Menipis";

            // 
            // lblStokMenipis - diupdate dari utama.cs saat load data DB
            // 
            this.lblStokMenipis.AutoSize = true;
            this.lblStokMenipis.BackColor = System.Drawing.Color.White;
            this.lblStokMenipis.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblStokMenipis.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblStokMenipis.Location = new System.Drawing.Point(14, 34);
            this.lblStokMenipis.Name = "lblStokMenipis";
            this.lblStokMenipis.Text = "0 Item";

            // 
            // lblKartu3Sub
            // 
            this.lblKartu3Sub.AutoSize = true;
            this.lblKartu3Sub.BackColor = System.Drawing.Color.White;
            this.lblKartu3Sub.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblKartu3Sub.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblKartu3Sub.Location = new System.Drawing.Point(14, 74);
            this.lblKartu3Sub.Name = "lblKartu3Sub";
            this.lblKartu3Sub.Text = "Produk stok < 10";

            // 
            // pnlKartu3
            // 
            this.pnlKartu3.BackColor = System.Drawing.Color.White;
            this.pnlKartu3.Controls.Add(this.lblKartu3Title);
            this.pnlKartu3.Controls.Add(this.lblStokMenipis);
            this.pnlKartu3.Controls.Add(this.lblKartu3Sub);
            this.pnlKartu3.Location = new System.Drawing.Point(520, 100);
            this.pnlKartu3.Name = "pnlKartu3";
            this.pnlKartu3.Size = new System.Drawing.Size(200, 100);

            // ════════════════════════════════════════════════════════════════════
            //  PANEL GRAFIK BAR CHART 7 HARI
            // ════════════════════════════════════════════════════════════════════

            // 
            // lblGrafikTitle
            // 
            this.lblGrafikTitle.AutoSize = true;
            this.lblGrafikTitle.BackColor = System.Drawing.Color.White;
            this.lblGrafikTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGrafikTitle.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.lblGrafikTitle.Location = new System.Drawing.Point(14, 14);
            this.lblGrafikTitle.Name = "lblGrafikTitle";
            this.lblGrafikTitle.Text = "Penjualan 7 Hari Terakhir";

            // 
            // pnlGrafik - area gambar GDI+, Paint event di utama.cs
            // 
            this.pnlGrafik.BackColor = System.Drawing.Color.White;
            this.pnlGrafik.Location = new System.Drawing.Point(14, 44);
            this.pnlGrafik.Name = "pnlGrafik";
            this.pnlGrafik.Size = new System.Drawing.Size(522, 270);
            this.pnlGrafik.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGrafik_Paint);

            // 
            // pnlGrafikWrapper
            // 
            this.pnlGrafikWrapper.BackColor = System.Drawing.Color.White;
            this.pnlGrafikWrapper.Controls.Add(this.lblGrafikTitle);
            this.pnlGrafikWrapper.Controls.Add(this.pnlGrafik);
            this.pnlGrafikWrapper.Location = new System.Drawing.Point(28, 220);
            this.pnlGrafikWrapper.Name = "pnlGrafikWrapper";
            this.pnlGrafikWrapper.Size = new System.Drawing.Size(550, 340);

            // ════════════════════════════════════════════════════════════════════
            //  PANEL TRANSAKSI TERBARU
            // ════════════════════════════════════════════════════════════════════

            // 
            // lblTrxTitle
            // 
            this.lblTrxTitle.AutoSize = true;
            this.lblTrxTitle.BackColor = System.Drawing.Color.White;
            this.lblTrxTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrxTitle.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.lblTrxTitle.Location = new System.Drawing.Point(14, 14);
            this.lblTrxTitle.Name = "lblTrxTitle";
            this.lblTrxTitle.Text = "Transaksi Terbaru";

            // 
            // pnlListTrx - label transaksi dibuat dinamis dari utama.cs
            // 
            this.pnlListTrx.AutoScroll = true;
            this.pnlListTrx.BackColor = System.Drawing.Color.White;
            this.pnlListTrx.Location = new System.Drawing.Point(8, 46);
            this.pnlListTrx.Name = "pnlListTrx";
            this.pnlListTrx.Size = new System.Drawing.Size(294, 278);

            // 
            // pnlTrxWrapper
            // 
            this.pnlTrxWrapper.BackColor = System.Drawing.Color.White;
            this.pnlTrxWrapper.Controls.Add(this.lblTrxTitle);
            this.pnlTrxWrapper.Controls.Add(this.pnlListTrx);
            this.pnlTrxWrapper.Location = new System.Drawing.Point(594, 220);
            this.pnlTrxWrapper.Name = "pnlTrxWrapper";
            this.pnlTrxWrapper.Size = new System.Drawing.Size(310, 340);

            // 
            // utama - setting form & tambahkan semua kontrol
            // 
            this.BackColor = System.Drawing.Color.FromArgb(245, 240, 235);
            this.ClientSize = new System.Drawing.Size(980, 680);
            this.Controls.Add(this.lblJ);
            this.Controls.Add(this.lblS);
            this.Controls.Add(this.pnlKartu1);
            this.Controls.Add(this.pnlKartu2);
            this.Controls.Add(this.pnlKartu3);
            this.Controls.Add(this.pnlGrafikWrapper);
            this.Controls.Add(this.pnlTrxWrapper);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Name = "utama";
            this.Text = "Dashboard";

            this.pnlKartu1.ResumeLayout(false);
            this.pnlKartu1.PerformLayout();
            this.pnlKartu2.ResumeLayout(false);
            this.pnlKartu2.PerformLayout();
            this.pnlKartu3.ResumeLayout(false);
            this.pnlKartu3.PerformLayout();
            this.pnlGrafikWrapper.ResumeLayout(false);
            this.pnlGrafikWrapper.PerformLayout();
            this.pnlTrxWrapper.ResumeLayout(false);
            this.pnlTrxWrapper.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
