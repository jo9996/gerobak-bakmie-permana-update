namespace Mie_Permana
{
    partial class FrmProdukDB
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtNama = new TextBox();
            cboKategori = new ComboBox();
            txtHarga = new TextBox();
            txtStok = new TextBox();
            btnBatal = new Button();
            btnSimpan = new Button();
            lblJudul = new Label();
            lblKeranjangJ = new Label();
            label1 = new Label();
            label4 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtNama
            // 
            txtNama.BorderStyle = BorderStyle.FixedSingle;
            txtNama.Location = new Point(22, 64);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(370, 27);
            txtNama.TabIndex = 0;
            // 
            // cboKategori
            // 
            cboKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKategori.Location = new Point(22, 130);
            cboKategori.Name = "cboKategori";
            cboKategori.Size = new Size(370, 28);
            cboKategori.TabIndex = 1;
            // 
            // txtHarga
            // 
            txtHarga.BorderStyle = BorderStyle.FixedSingle;
            txtHarga.Location = new Point(22, 193);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(370, 27);
            txtHarga.TabIndex = 2;
            txtHarga.KeyPress += txtAngka_KeyPress;
            // 
            // txtStok
            // 
            txtStok.BorderStyle = BorderStyle.FixedSingle;
            txtStok.Location = new Point(22, 260);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(370, 27);
            txtStok.TabIndex = 3;
            txtStok.KeyPress += txtAngka_KeyPress;
            // 
            // btnBatal
            // 
            btnBatal.BackColor = Color.White;
            btnBatal.FlatStyle = FlatStyle.Flat;
            btnBatal.Location = new Point(22, 314);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(170, 42);
            btnBatal.TabIndex = 4;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = false;
            btnBatal.Click += btnBatal_Click;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.FromArgb(232, 71, 10);
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(204, 314);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(188, 42);
            btnSimpan.TabIndex = 5;
            btnSimpan.Text = "Simpan Produk";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(26, 26, 26);
            lblJudul.Location = new Point(22, -2);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(0, 32);
            lblJudul.TabIndex = 0;
            // 
            // lblKeranjangJ
            // 
            lblKeranjangJ.AutoSize = true;
            lblKeranjangJ.BackColor = Color.White;
            lblKeranjangJ.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKeranjangJ.ForeColor = Color.FromArgb(26, 26, 26);
            lblKeranjangJ.Location = new Point(12, 36);
            lblKeranjangJ.Name = "lblKeranjangJ";
            lblKeranjangJ.Size = new Size(136, 25);
            lblKeranjangJ.TabIndex = 9;
            lblKeranjangJ.Text = "Nama Produk";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(26, 26, 26);
            label1.Location = new Point(12, 165);
            label1.Name = "label1";
            label1.Size = new Size(67, 25);
            label1.TabIndex = 10;
            label1.Text = "Harga";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(26, 26, 26);
            label4.Location = new Point(12, 232);
            label4.Name = "label4";
            label4.Size = new Size(75, 25);
            label4.TabIndex = 11;
            label4.Text = "Jumlah";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(26, 26, 26);
            label2.Location = new Point(12, 102);
            label2.Name = "label2";
            label2.Size = new Size(88, 25);
            label2.TabIndex = 12;
            label2.Text = "Kategori";
            // 
            // FrmProdukDB
            // 
            BackColor = Color.White;
            ClientSize = new Size(414, 374);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(lblKeranjangJ);
            Controls.Add(lblJudul);
            Controls.Add(txtNama);
            Controls.Add(cboKategori);
            Controls.Add(txtHarga);
            Controls.Add(txtStok);
            Controls.Add(btnBatal);
            Controls.Add(btnSimpan);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FrmProdukDB";
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.ComboBox cboKategori;
        private System.Windows.Forms.TextBox txtHarga;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.Button btnBatal;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Label lblJudul;
        private Label lblKeranjangJ;
        private Label label1;
        private Label label4;
        private Label label2;
    }
}