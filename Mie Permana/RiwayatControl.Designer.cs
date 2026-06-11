namespace Mie_Permana
{
    partial class RiwayatControl
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvRiwayat;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.ComboBox cboFilterStatus;
        private System.Windows.Forms.ComboBox cboUrut;
        private System.Windows.Forms.Button btnCetak;
        private System.Windows.Forms.Button btnCetakPenjualan;
        private System.Windows.Forms.Button btnCetakStruk;
        private System.Windows.Forms.Button btnBatalkan;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnExportTxt;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dgvRiwayat = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colWaktu = new DataGridViewTextBoxColumn();
            colJumlahItem = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            txtCari = new TextBox();
            cboFilterStatus = new ComboBox();
            cboUrut = new ComboBox();
            btnCetak = new Button();
            btnCetakPenjualan = new Button();
            btnCetakStruk = new Button();
            btnBatalkan = new Button();
            btnExport = new Button();
            btnExportTxt = new Button();
            lblJ = new Label();
            lblS = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRiwayat).BeginInit();
            SuspendLayout();
            // 
            // dgvRiwayat
            // 
            dgvRiwayat.AllowUserToAddRows = false;
            dgvRiwayat.AllowUserToDeleteRows = false;
            dgvRiwayat.AllowUserToResizeRows = false;
            dgvRiwayat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRiwayat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRiwayat.BackgroundColor = Color.White;
            dgvRiwayat.BorderStyle = BorderStyle.None;
            dgvRiwayat.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRiwayat.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 240, 235);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(136, 136, 136);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRiwayat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRiwayat.ColumnHeadersHeight = 40;
            dgvRiwayat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRiwayat.Columns.AddRange(new DataGridViewColumn[] { colId, colWaktu, colJumlahItem, colTotal, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(254, 240, 234);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRiwayat.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRiwayat.Font = new Font("Segoe UI", 9.5F);
            dgvRiwayat.GridColor = Color.FromArgb(226, 221, 216);
            dgvRiwayat.Location = new Point(28, 168);
            dgvRiwayat.MultiSelect = false;
            dgvRiwayat.Name = "dgvRiwayat";
            dgvRiwayat.ReadOnly = true;
            dgvRiwayat.RowHeadersVisible = false;
            dgvRiwayat.RowHeadersWidth = 51;
            dgvRiwayat.RowTemplate.Height = 44;
            dgvRiwayat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRiwayat.Size = new Size(940, 484);
            dgvRiwayat.TabIndex = 4;
            // 
            // colId
            // 
            colId.HeaderText = "ID Transaksi";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colWaktu
            // 
            colWaktu.HeaderText = "Waktu";
            colWaktu.MinimumWidth = 6;
            colWaktu.Name = "colWaktu";
            colWaktu.ReadOnly = true;
            // 
            // colJumlahItem
            // 
            colJumlahItem.HeaderText = "Item";
            colJumlahItem.MinimumWidth = 6;
            colJumlahItem.Name = "colJumlahItem";
            colJumlahItem.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total";
            colTotal.MinimumWidth = 6;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // txtCari
            // 
            txtCari.BorderStyle = BorderStyle.FixedSingle;
            txtCari.Font = new Font("Segoe UI", 9.5F);
            txtCari.Location = new Point(28, 86);
            txtCari.Name = "txtCari";
            txtCari.PlaceholderText = "🔍  Cari ID / kasir...";
            txtCari.Size = new Size(260, 29);
            txtCari.TabIndex = 7;
            txtCari.TextChanged += txtCari_TextChanged;
            // 
            // cboFilterStatus
            // 
            cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterStatus.Font = new Font("Segoe UI", 9.5F);
            cboFilterStatus.Items.AddRange(new object[] { "Semua", "Berhasil", "Dibatalkan" });
            cboFilterStatus.Location = new Point(296, 86);
            cboFilterStatus.Name = "cboFilterStatus";
            cboFilterStatus.Size = new Size(120, 29);
            cboFilterStatus.TabIndex = 8;
            cboFilterStatus.SelectedIndexChanged += cboFilterStatus_SelectedIndexChanged;
            // 
            // cboUrut
            // 
            cboUrut.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUrut.Font = new Font("Segoe UI", 9.5F);
            cboUrut.Items.AddRange(new object[] {
                "Waktu (Terbaru)", "Waktu (Terlama)", "Total (Tertinggi)",
                "Total (Terendah)", "Status (A-Z)" });
            cboUrut.Location = new Point(424, 86);
            cboUrut.Name = "cboUrut";
            cboUrut.Size = new Size(180, 29);
            cboUrut.TabIndex = 9;
            cboUrut.SelectedIndexChanged += cboUrut_SelectedIndexChanged;
            // 
            // btnCetakStruk
            // 
            btnCetakStruk.BackColor = Color.FromArgb(254, 240, 234);
            btnCetakStruk.Cursor = Cursors.Hand;
            btnCetakStruk.FlatAppearance.BorderColor = Color.FromArgb(232, 71, 10);
            btnCetakStruk.FlatStyle = FlatStyle.Flat;
            btnCetakStruk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCetakStruk.ForeColor = Color.FromArgb(232, 71, 10);
            btnCetakStruk.Location = new Point(28, 124);
            btnCetakStruk.Name = "btnCetakStruk";
            btnCetakStruk.Size = new Size(130, 34);
            btnCetakStruk.TabIndex = 5;
            btnCetakStruk.Text = "Cetak Struk";
            btnCetakStruk.UseVisualStyleBackColor = false;
            btnCetakStruk.Click += btnCetakStruk_Click;
            // 
            // btnBatalkan
            // 
            btnBatalkan.BackColor = Color.FromArgb(254, 226, 226);
            btnBatalkan.Cursor = Cursors.Hand;
            btnBatalkan.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            btnBatalkan.FlatStyle = FlatStyle.Flat;
            btnBatalkan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBatalkan.ForeColor = Color.FromArgb(220, 38, 38);
            btnBatalkan.Location = new Point(166, 124);
            btnBatalkan.Name = "btnBatalkan";
            btnBatalkan.Size = new Size(110, 34);
            btnBatalkan.TabIndex = 6;
            btnBatalkan.Text = "Batalkan";
            btnBatalkan.UseVisualStyleBackColor = false;
            btnBatalkan.Click += btnBatalkan_Click;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.White;
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderColor = Color.FromArgb(226, 221, 216);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExport.ForeColor = Color.FromArgb(26, 26, 26);
            btnExport.Location = new Point(284, 124);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(110, 34);
            btnExport.TabIndex = 3;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnExportTxt
            // 
            btnExportTxt.BackColor = Color.White;
            btnExportTxt.Cursor = Cursors.Hand;
            btnExportTxt.FlatAppearance.BorderColor = Color.FromArgb(226, 221, 216);
            btnExportTxt.FlatStyle = FlatStyle.Flat;
            btnExportTxt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportTxt.ForeColor = Color.FromArgb(26, 26, 26);
            btnExportTxt.Location = new Point(400, 124);
            btnExportTxt.Name = "btnExportTxt";
            btnExportTxt.Size = new Size(110, 34);
            btnExportTxt.TabIndex = 11;
            btnExportTxt.Text = "Export TXT";
            btnExportTxt.UseVisualStyleBackColor = false;
            btnExportTxt.Click += btnExportTxt_Click;
            // 
            // btnCetak
            // 
            btnCetak.BackColor = Color.White;
            btnCetak.Cursor = Cursors.Hand;
            btnCetak.FlatAppearance.BorderColor = Color.FromArgb(226, 221, 216);
            btnCetak.FlatStyle = FlatStyle.Flat;
            btnCetak.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCetak.ForeColor = Color.FromArgb(26, 26, 26);
            btnCetak.Location = new Point(640, 124);
            btnCetak.Name = "btnCetak";
            btnCetak.Size = new Size(130, 34);
            btnCetak.TabIndex = 2;
            btnCetak.Text = "Cetak Transaksi";
            btnCetak.UseVisualStyleBackColor = false;
            btnCetak.Click += btnCetak_Click;
            // 
            // btnCetakPenjualan
            // 
            btnCetakPenjualan.BackColor = Color.White;
            btnCetakPenjualan.Cursor = Cursors.Hand;
            btnCetakPenjualan.FlatAppearance.BorderColor = Color.FromArgb(226, 221, 216);
            btnCetakPenjualan.FlatStyle = FlatStyle.Flat;
            btnCetakPenjualan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCetakPenjualan.ForeColor = Color.FromArgb(26, 26, 26);
            btnCetakPenjualan.Location = new Point(778, 124);
            btnCetakPenjualan.Name = "btnCetakPenjualan";
            btnCetakPenjualan.Size = new Size(190, 34);
            btnCetakPenjualan.TabIndex = 10;
            btnCetakPenjualan.Text = "Cetak per Kategori";
            btnCetakPenjualan.UseVisualStyleBackColor = false;
            btnCetakPenjualan.Click += btnCetakPenjualan_Click;
            // 
            // lblJ
            // 
            lblJ.AutoSize = true;
            lblJ.BackColor = Color.FromArgb(245, 240, 235);
            lblJ.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblJ.ForeColor = Color.FromArgb(26, 26, 26);
            lblJ.Location = new Point(28, 9);
            lblJ.Name = "lblJ";
            lblJ.Size = new Size(302, 46);
            lblJ.TabIndex = 0;
            lblJ.Text = "Riwayat Transaksi";
            // 
            // lblS
            // 
            lblS.AutoSize = true;
            lblS.BackColor = Color.FromArgb(245, 240, 235);
            lblS.Font = new Font("Segoe UI", 9.5F);
            lblS.ForeColor = Color.FromArgb(136, 136, 136);
            lblS.Location = new Point(28, 60);
            lblS.Name = "lblS";
            lblS.Size = new Size(289, 21);
            lblS.TabIndex = 1;
            lblS.Text = "Laporan penjualan dan riwayat pesanan.";
            // 
            // RiwayatControl
            // 
            BackColor = Color.FromArgb(245, 240, 235);
            ClientSize = new Size(980, 680);
            Controls.Add(lblJ);
            Controls.Add(lblS);
            Controls.Add(txtCari);
            Controls.Add(cboFilterStatus);
            Controls.Add(cboUrut);
            Controls.Add(btnBatalkan);
            Controls.Add(btnCetakStruk);
            Controls.Add(btnCetak);
            Controls.Add(btnCetakPenjualan);
            Controls.Add(btnExport);
            Controls.Add(btnExportTxt);
            Controls.Add(dgvRiwayat);
            Font = new Font("Segoe UI", 9.5F);
            Name = "RiwayatControl";
            Text = "Riwayat Transaksi";
            ((System.ComponentModel.ISupportInitialize)dgvRiwayat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colWaktu;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colJumlahItem;
        private DataGridViewTextBoxColumn colStatus;
        private Label lblJ;
        private Label lblS;
    }
}