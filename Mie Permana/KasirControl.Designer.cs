namespace Mie_Permana
{
    partial class KasirControl
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtCariMenu;
        private System.Windows.Forms.Panel pnlKategori;
        private System.Windows.Forms.Panel pnlGridMenu;
        private System.Windows.Forms.Panel pnlItemKeranjang;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnBayar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtCariMenu = new TextBox();
            pnlKategori = new Panel();
            pnlGridMenu = new Panel();
            pnlItemKeranjang = new Panel();
            lblSubtotal = new Label();
            lblTotal = new Label();
            lblSubtotalJudul = new Label();
            lblTotalJudul = new Label();
            btnBayar = new Button();
            lblJ = new Label();
            lblS = new Label();
            pnlKiri = new Panel();
            pnlKanan = new Panel();
            lblKeranjangJ = new Label();
            garis = new Panel();
            pnlFooter = new Panel();
            garisF = new Panel();
            garisT = new Panel();
            pnlKiri.SuspendLayout();
            pnlKanan.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // txtCariMenu
            // 
            txtCariMenu.BackColor = Color.FromArgb(245, 240, 235);
            txtCariMenu.BorderStyle = BorderStyle.FixedSingle;
            txtCariMenu.Font = new Font("Segoe UI", 9.5F);
            txtCariMenu.ForeColor = Color.FromArgb(85, 85, 85);
            txtCariMenu.Location = new Point(12, 12);
            txtCariMenu.Name = "txtCariMenu";
            txtCariMenu.Size = new Size(566, 29);
            txtCariMenu.TabIndex = 0;
            txtCariMenu.TextChanged += txtCariMenu_TextChanged;
            // 
            // pnlKategori
            // 
            pnlKategori.BackColor = Color.White;
            pnlKategori.Location = new Point(12, 52);
            pnlKategori.Name = "pnlKategori";
            pnlKategori.Size = new Size(566, 38);
            pnlKategori.TabIndex = 1;
            // 
            // pnlGridMenu
            // 
            pnlGridMenu.AutoScroll = true;
            pnlGridMenu.BackColor = Color.White;
            pnlGridMenu.Location = new Point(12, 98);
            pnlGridMenu.Name = "pnlGridMenu";
            pnlGridMenu.Size = new Size(566, 460);
            pnlGridMenu.TabIndex = 2;
            // 
            // pnlItemKeranjang
            // 
            pnlItemKeranjang.AutoScroll = true;
            pnlItemKeranjang.BackColor = Color.White;
            pnlItemKeranjang.Location = new Point(0, 46);
            pnlItemKeranjang.Name = "pnlItemKeranjang";
            pnlItemKeranjang.Size = new Size(336, 340);
            pnlItemKeranjang.TabIndex = 2;
            // 
            // lblSubtotalJudul
            // 
            lblSubtotalJudul.AutoSize = true;
            lblSubtotalJudul.BackColor = Color.White;
            lblSubtotalJudul.Font = new Font("Segoe UI", 9.5F);
            lblSubtotalJudul.ForeColor = Color.FromArgb(136, 136, 136);
            lblSubtotalJudul.Location = new Point(14, 14);
            lblSubtotalJudul.Name = "lblSubtotalJudul";
            lblSubtotalJudul.Size = new Size(68, 21);
            lblSubtotalJudul.TabIndex = 1;
            lblSubtotalJudul.Text = "Subtotal";
            // 
            // lblSubtotal
            // 
            lblSubtotal.BackColor = Color.White;
            lblSubtotal.Font = new Font("Segoe UI", 9.5F);
            lblSubtotal.ForeColor = Color.FromArgb(85, 85, 85);
            lblSubtotal.Location = new Point(160, 12);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(162, 22);
            lblSubtotal.TabIndex = 2;
            lblSubtotal.Text = "Rp 0";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalJudul
            // 
            lblTotalJudul.AutoSize = true;
            lblTotalJudul.BackColor = Color.White;
            lblTotalJudul.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalJudul.ForeColor = Color.FromArgb(26, 26, 26);
            lblTotalJudul.Location = new Point(14, 68);
            lblTotalJudul.Name = "lblTotalJudul";
            lblTotalJudul.Size = new Size(50, 23);
            lblTotalJudul.TabIndex = 6;
            lblTotalJudul.Text = "Total";
            // 
            // lblTotal
            // 
            lblTotal.BackColor = Color.White;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(232, 71, 10);
            lblTotal.Location = new Point(160, 66);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(162, 28);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Rp 0";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnBayar
            // 
            btnBayar.BackColor = Color.FromArgb(232, 71, 10);
            btnBayar.Cursor = Cursors.Hand;
            btnBayar.Enabled = false;
            btnBayar.FlatAppearance.BorderSize = 0;
            btnBayar.FlatStyle = FlatStyle.Flat;
            btnBayar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBayar.ForeColor = Color.White;
            btnBayar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnBayar.Location = new Point(14, 106);
            btnBayar.Name = "btnBayar";
            btnBayar.Size = new Size(308, 50);
            btnBayar.TabIndex = 8;
            btnBayar.Text = "Proses Pembayaran";
            btnBayar.UseVisualStyleBackColor = false;
            btnBayar.Click += btnBayar_Click;
            // 
            // lblJ
            // 
            lblJ.AutoSize = true;
            lblJ.BackColor = Color.FromArgb(245, 240, 235);
            lblJ.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblJ.ForeColor = Color.FromArgb(26, 26, 26);
            lblJ.Location = new Point(28, 14);
            lblJ.Name = "lblJ";
            lblJ.Size = new Size(200, 46);
            lblJ.TabIndex = 0;
            lblJ.Text = "Kasir (POS)";
            // 
            // lblS
            // 
            lblS.AutoSize = true;
            lblS.BackColor = Color.FromArgb(245, 240, 235);
            lblS.Font = new Font("Segoe UI", 9.5F);
            lblS.ForeColor = Color.FromArgb(136, 136, 136);
            lblS.Location = new Point(28, 60);
            lblS.Name = "lblS";
            lblS.Size = new Size(258, 21);
            lblS.TabIndex = 1;
            lblS.Text = "Pilih menu untuk memulai pesanan.";
            // 
            // pnlKiri
            // 
            pnlKiri.BackColor = Color.White;
            pnlKiri.Controls.Add(txtCariMenu);
            pnlKiri.Controls.Add(pnlKategori);
            pnlKiri.Controls.Add(pnlGridMenu);
            pnlKiri.Location = new Point(28, 90);
            pnlKiri.Name = "pnlKiri";
            pnlKiri.Size = new Size(590, 570);
            pnlKiri.TabIndex = 2;
            // 
            // pnlKanan
            // 
            pnlKanan.BackColor = Color.White;
            pnlKanan.Controls.Add(lblKeranjangJ);
            pnlKanan.Controls.Add(garis);
            pnlKanan.Controls.Add(pnlItemKeranjang);
            pnlKanan.Controls.Add(pnlFooter);
            pnlKanan.Location = new Point(634, 90);
            pnlKanan.Name = "pnlKanan";
            pnlKanan.Size = new Size(336, 570);
            pnlKanan.TabIndex = 3;
            // 
            // lblKeranjangJ
            // 
            lblKeranjangJ.AutoSize = true;
            lblKeranjangJ.BackColor = Color.White;
            lblKeranjangJ.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKeranjangJ.ForeColor = Color.FromArgb(26, 26, 26);
            lblKeranjangJ.Location = new Point(16, 14);
            lblKeranjangJ.Name = "lblKeranjangJ";
            lblKeranjangJ.Size = new Size(156, 25);
            lblKeranjangJ.TabIndex = 0;
            lblKeranjangJ.Text = "Pesanan Saat Ini";
            // 
            // garis
            // 
            garis.BackColor = Color.FromArgb(226, 221, 216);
            garis.Location = new Point(0, 44);
            garis.Name = "garis";
            garis.Size = new Size(336, 1);
            garis.TabIndex = 1;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(garisF);
            pnlFooter.Controls.Add(lblSubtotalJudul);
            pnlFooter.Controls.Add(lblSubtotal);
            pnlFooter.Controls.Add(garisT);
            pnlFooter.Controls.Add(lblTotalJudul);
            pnlFooter.Controls.Add(lblTotal);
            pnlFooter.Controls.Add(btnBayar);
            pnlFooter.Location = new Point(0, 390);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(336, 180);
            pnlFooter.TabIndex = 3;
            // 
            // garisF
            // 
            garisF.BackColor = Color.FromArgb(226, 221, 216);
            garisF.Location = new Point(0, 0);
            garisF.Name = "garisF";
            garisF.Size = new Size(336, 1);
            garisF.TabIndex = 0;
            // 
            // garisT
            // 
            garisT.BackColor = Color.FromArgb(226, 221, 216);
            garisT.Location = new Point(14, 62);
            garisT.Name = "garisT";
            garisT.Size = new Size(308, 1);
            garisT.TabIndex = 5;
            // 
            // KasirControl
            // 
            BackColor = Color.FromArgb(245, 240, 235);
            ClientSize = new Size(980, 680);
            Controls.Add(lblJ);
            Controls.Add(lblS);
            Controls.Add(pnlKiri);
            Controls.Add(pnlKanan);
            Font = new Font("Segoe UI", 9.5F);
            Name = "KasirControl";
            Text = "Kasir (POS)";
            pnlKiri.ResumeLayout(false);
            pnlKiri.PerformLayout();
            pnlKanan.ResumeLayout(false);
            pnlKanan.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblJ;
        private Label lblS;
        private Panel pnlKiri;
        private Panel pnlKanan;
        private Label lblKeranjangJ;
        private Panel garis;
        private Panel pnlFooter;
        private Panel garisF;
        private Panel garisT;
        private Label lblSubtotalJudul;
        private Label lblTotalJudul;
    }
}
