namespace Mie_Permana
{
    partial class InventoriControl
    {
        private System.ComponentModel.IContainer components = null;

        // ── Deklarasi semua kontrol sebagai field private ──────────────────────
        private System.Windows.Forms.Label lblJ;
        private System.Windows.Forms.Label lblS;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnCetakLaporan;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnExportTxt;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.ComboBox cboFilterKategori;
        private System.Windows.Forms.ComboBox cboUrut;
        private System.Windows.Forms.DataGridView dgvProduk;

        // Kolom DataGridView - nama dipakai di InventoriControl.cs
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNama;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHarga;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStok;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colHapus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            lblJ = new System.Windows.Forms.Label();
            lblS = new System.Windows.Forms.Label();
            btnTambah = new System.Windows.Forms.Button();
            btnCetakLaporan = new System.Windows.Forms.Button();
            btnExport = new System.Windows.Forms.Button();
            btnExportTxt = new System.Windows.Forms.Button();
            txtCari = new System.Windows.Forms.TextBox();
            cboFilterKategori = new System.Windows.Forms.ComboBox();
            cboUrut = new System.Windows.Forms.ComboBox();
            dgvProduk = new System.Windows.Forms.DataGridView();
            colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colKat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colHarga = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStok = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            colHapus = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(dgvProduk)).BeginInit();
            SuspendLayout();
            // 
            // lblJ
            // 
            lblJ.AutoSize = true;
            lblJ.BackColor = System.Drawing.Color.FromArgb(245, 240, 235);
            lblJ.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblJ.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            lblJ.Location = new System.Drawing.Point(28, 9);
            lblJ.Name = "lblJ";
            lblJ.Size = new System.Drawing.Size(256, 46);
            lblJ.TabIndex = 0;
            lblJ.Text = "Inventori & Stok";
            // 
            // lblS
            // 
            lblS.AutoSize = true;
            lblS.BackColor = System.Drawing.Color.FromArgb(245, 240, 235);
            lblS.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblS.ForeColor = System.Drawing.Color.FromArgb(136, 136, 136);
            lblS.Location = new System.Drawing.Point(28, 60);
            lblS.Name = "lblS";
            lblS.Size = new System.Drawing.Size(257, 21);
            lblS.TabIndex = 1;
            lblS.Text = "Kelola bahan baku dan stok produk.";
            // 
            // btnTambah
            // 
            btnTambah.BackColor = System.Drawing.Color.FromArgb(232, 71, 10);
            btnTambah.Cursor = System.Windows.Forms.Cursors.Hand;
            btnTambah.FlatAppearance.BorderSize = 0;
            btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTambah.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnTambah.ForeColor = System.Drawing.Color.White;
            btnTambah.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnTambah.Location = new System.Drawing.Point(792, 28);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new System.Drawing.Size(160, 34);
            btnTambah.TabIndex = 2;
            btnTambah.Text = "+ Tambah Produk";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += new System.EventHandler(btnTambah_Click);
            // 
            // btnCetakLaporan
            // 
            btnCetakLaporan.BackColor = System.Drawing.Color.White;
            btnCetakLaporan.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCetakLaporan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 221, 216);
            btnCetakLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCetakLaporan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnCetakLaporan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnCetakLaporan.Location = new System.Drawing.Point(634, 28);
            btnCetakLaporan.Name = "btnCetakLaporan";
            btnCetakLaporan.Size = new System.Drawing.Size(150, 34);
            btnCetakLaporan.TabIndex = 5;
            btnCetakLaporan.Text = "Cetak Laporan";
            btnCetakLaporan.UseVisualStyleBackColor = false;
            btnCetakLaporan.Click += new System.EventHandler(btnCetakLaporan_Click);
            // 
            // btnExport
            // 
            btnExport.BackColor = System.Drawing.Color.White;
            btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 221, 216);
            btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnExport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExport.Location = new System.Drawing.Point(516, 28);
            btnExport.Name = "btnExport";
            btnExport.Size = new System.Drawing.Size(110, 34);
            btnExport.TabIndex = 6;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += new System.EventHandler(btnExport_Click);
            // 
            // btnExportTxt
            // 
            btnExportTxt.BackColor = System.Drawing.Color.White;
            btnExportTxt.Cursor = System.Windows.Forms.Cursors.Hand;
            btnExportTxt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 221, 216);
            btnExportTxt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExportTxt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnExportTxt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExportTxt.Location = new System.Drawing.Point(398, 28);
            btnExportTxt.Name = "btnExportTxt";
            btnExportTxt.Size = new System.Drawing.Size(110, 34);
            btnExportTxt.TabIndex = 11;
            btnExportTxt.Text = "Export TXT";
            btnExportTxt.UseVisualStyleBackColor = false;
            btnExportTxt.Click += new System.EventHandler(btnExportTxt_Click);
            // 
            // txtCari
            // 
            txtCari.BackColor = System.Drawing.Color.White;
            txtCari.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtCari.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            txtCari.Location = new System.Drawing.Point(28, 86);
            txtCari.Name = "txtCari";
            txtCari.PlaceholderText = "🔍  Cari nama produk...";
            txtCari.Size = new System.Drawing.Size(300, 29);
            txtCari.TabIndex = 3;
            txtCari.TextChanged += new System.EventHandler(txtCari_TextChanged);
            // 
            // cboFilterKategori
            // 
            cboFilterKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboFilterKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cboFilterKategori.Location = new System.Drawing.Point(336, 86);
            cboFilterKategori.Name = "cboFilterKategori";
            cboFilterKategori.Size = new System.Drawing.Size(140, 29);
            cboFilterKategori.TabIndex = 7;
            cboFilterKategori.SelectedIndexChanged += new System.EventHandler(cboFilterKategori_SelectedIndexChanged);
            // 
            // cboUrut
            // 
            cboUrut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboUrut.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cboUrut.Items.AddRange(new object[] {
                "Nama (A-Z)", "Nama (Z-A)", "Harga (Terendah)", "Harga (Tertinggi)",
                "Stok (Terendah)", "Stok (Tertinggi)"});
            cboUrut.Location = new System.Drawing.Point(484, 86);
            cboUrut.Name = "cboUrut";
            cboUrut.Size = new System.Drawing.Size(190, 29);
            cboUrut.TabIndex = 8;
            cboUrut.SelectedIndexChanged += new System.EventHandler(cboUrut_SelectedIndexChanged);
            // 
            // dgvProduk
            // 
            dgvProduk.AllowUserToAddRows = false;
            dgvProduk.AllowUserToDeleteRows = false;
            dgvProduk.AllowUserToResizeRows = false;
            dgvProduk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvProduk.BackgroundColor = System.Drawing.Color.White;
            dgvProduk.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvProduk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProduk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(245, 240, 235);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(136, 136, 136);
            dgvProduk.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProduk.ColumnHeadersHeight = 40;
            dgvProduk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProduk.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colNama, colKat, colHarga, colStok, colStatus, colEdit, colHapus });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(254, 240, 234);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvProduk.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProduk.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvProduk.GridColor = System.Drawing.Color.FromArgb(226, 221, 216);
            dgvProduk.Location = new System.Drawing.Point(28, 126);
            dgvProduk.MultiSelect = false;
            dgvProduk.Name = "dgvProduk";
            dgvProduk.RowHeadersVisible = false;
            dgvProduk.RowHeadersWidth = 51;
            dgvProduk.RowTemplate.Height = 44;
            dgvProduk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvProduk.Size = new System.Drawing.Size(940, 526);
            dgvProduk.TabIndex = 4;
            dgvProduk.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvProduk_CellClick);
            // 
            // colId
            // 
            colId.HeaderText = "No";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 50;
            // 
            // colNama
            // 
            colNama.HeaderText = "Nama Produk";
            colNama.MinimumWidth = 6;
            colNama.Name = "colNama";
            colNama.ReadOnly = true;
            colNama.Width = 220;
            // 
            // colKat
            // 
            colKat.HeaderText = "Kategori";
            colKat.MinimumWidth = 6;
            colKat.Name = "colKat";
            colKat.ReadOnly = true;
            colKat.Width = 120;
            // 
            // colHarga
            // 
            colHarga.HeaderText = "Harga";
            colHarga.MinimumWidth = 6;
            colHarga.Name = "colHarga";
            colHarga.ReadOnly = true;
            colHarga.Width = 120;
            // 
            // colStok
            // 
            colStok.HeaderText = "Stok";
            colStok.MinimumWidth = 6;
            colStok.Name = "colStok";
            colStok.ReadOnly = true;
            colStok.Width = 90;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 125;
            // 
            // colEdit
            // 
            colEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            colEdit.HeaderText = "";
            colEdit.MinimumWidth = 6;
            colEdit.Name = "colEdit";
            colEdit.Text = "Edit";
            colEdit.UseColumnTextForButtonValue = true;
            colEdit.Width = 70;
            // 
            // colHapus
            // 
            colHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            colHapus.HeaderText = "";
            colHapus.MinimumWidth = 6;
            colHapus.Name = "colHapus";
            colHapus.Text = "Hapus";
            colHapus.UseColumnTextForButtonValue = true;
            colHapus.Width = 70;
            // 
            // InventoriControl
            // 
            BackColor = System.Drawing.Color.FromArgb(245, 240, 235);
            ClientSize = new System.Drawing.Size(980, 680);
            Controls.Add(lblJ);
            Controls.Add(lblS);
            Controls.Add(btnTambah);
            Controls.Add(btnCetakLaporan);
            Controls.Add(btnExport);
            Controls.Add(btnExportTxt);
            Controls.Add(txtCari);
            Controls.Add(cboFilterKategori);
            Controls.Add(cboUrut);
            Controls.Add(dgvProduk);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            Name = "InventoriControl";
            Text = "Inventori & Stok";
            ((System.ComponentModel.ISupportInitialize)(dgvProduk)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}