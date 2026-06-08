namespace Mie_Permana
{
    partial class FrmProdukDB
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblJudul = new Label();
            lblNama = new Label();
            txtNama = new TextBox();
            lblKategori = new Label();
            cboKategori = new ComboBox();
            lblHarga = new Label();
            txtHarga = new TextBox();
            lblStok = new Label();
            txtStok = new TextBox();
            btnBatal = new Button();
            btnSimpan = new Button();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(26, 26, 26);
            lblJudul.Location = new Point(22, 16);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(140, 32);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Tambah Produk";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNama.Location = new Point(22, 58);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(104, 21);
            lblNama.TabIndex = 1;
            lblNama.Text = "Nama Produk";
            // 
            // txtNama
            // 
            txtNama.BorderStyle = BorderStyle.FixedSingle;
            txtNama.Font = new Font("Segoe UI", 9.5F);
            txtNama.Location = new Point(22, 82);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(370, 29);
            txtNama.TabIndex = 2;
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKategori.Location = new Point(22, 122);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(72, 21);
            lblKategori.TabIndex = 3;
            lblKategori.Text = "Kategori";
            // 
            // cboKategori
            // 
            cboKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKategori.Font = new Font("Segoe UI", 9.5F);
            cboKategori.Location = new Point(22, 146);
            cboKategori.Name = "cboKategori";
            cboKategori.Size = new Size(370, 29);
            cboKategori.TabIndex = 4;
            // 
            // lblHarga
            // 
            lblHarga.AutoSize = true;
            lblHarga.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHarga.Location = new Point(22, 186);
            lblHarga.Name = "lblHarga";
            lblHarga.Size = new Size(54, 21);
            lblHarga.TabIndex = 5;
            lblHarga.Text = "Harga";
            // 
            // txtHarga
            // 
            txtHarga.BorderStyle = BorderStyle.FixedSingle;
            txtHarga.Font = new Font("Segoe UI", 9.5F);
            txtHarga.Location = new Point(22, 210);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(370, 29);
            txtHarga.TabIndex = 6;
            txtHarga.KeyPress += txtAngka_KeyPress;
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStok.Location = new Point(22, 250);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(44, 21);
            lblStok.TabIndex = 7;
            lblStok.Text = "Stok";
            // 
            // txtStok
            // 
            txtStok.BorderStyle = BorderStyle.FixedSingle;
            txtStok.Font = new Font("Segoe UI", 9.5F);
            txtStok.Location = new Point(22, 274);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(370, 29);
            txtStok.TabIndex = 8;
            txtStok.KeyPress += txtAngka_KeyPress;
            // 
            // btnBatal
            // 
            btnBatal.BackColor = Color.White;
            btnBatal.Cursor = Cursors.Hand;
            btnBatal.FlatAppearance.BorderColor = Color.FromArgb(226, 221, 216);
            btnBatal.FlatStyle = FlatStyle.Flat;
            btnBatal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBatal.Location = new Point(22, 326);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(170, 42);
            btnBatal.TabIndex = 9;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = false;
            btnBatal.Click += btnBatal_Click;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.FromArgb(232, 71, 10);
            btnSimpan.Cursor = Cursors.Hand;
            btnSimpan.FlatAppearance.BorderSize = 0;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(204, 326);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(188, 42);
            btnSimpan.TabIndex = 10;
            btnSimpan.Text = "Simpan Produk";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // FrmProdukDB
            // 
            BackColor = Color.White;
            ClientSize = new Size(414, 388);
            Controls.Add(lblJudul);
            Controls.Add(lblNama);
            Controls.Add(txtNama);
            Controls.Add(lblKategori);
            Controls.Add(cboKategori);
            Controls.Add(lblHarga);
            Controls.Add(txtHarga);
            Controls.Add(lblStok);
            Controls.Add(txtStok);
            Controls.Add(btnBatal);
            Controls.Add(btnSimpan);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmProdukDB";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Produk";
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtNama;
        private ComboBox cboKategori;
        private TextBox txtHarga;
        private TextBox txtStok;
        private Button btnBatal;
        private Button btnSimpan;
        private Label lblJudul;
        private Label lblNama;
        private Label lblHarga;
        private Label lblStok;
        private Label lblKategori;
    }
}
