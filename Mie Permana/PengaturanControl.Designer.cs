namespace Mie_Permana
{
    partial class PengaturanControl
    {
        private System.ComponentModel.IContainer components = null;

        // Label judul & subtitle
        private System.Windows.Forms.Label lblJ;
        private System.Windows.Forms.Label lblS;

        // Tombol tab navigasi
        private System.Windows.Forms.Panel pnlTab;
        private System.Windows.Forms.Button btnTabUmum;
        private System.Windows.Forms.Button btnTabAkun;
        private System.Windows.Forms.Button btnTabPrinter;
        private System.Windows.Forms.Button btnTabFile;

        // GroupBox konten tab Umum
        private System.Windows.Forms.GroupBox grpUmum;
        private System.Windows.Forms.Label lblUmumTitle;
        private System.Windows.Forms.Label lblUmumSub;
        private System.Windows.Forms.Label lblNamaToko;
        private System.Windows.Forms.TextBox txtNamaToko;
        private System.Windows.Forms.Label lblAlamat;
        private System.Windows.Forms.TextBox txtAlamat;
        private System.Windows.Forms.Label lblTelepon;
        private System.Windows.Forms.TextBox txtTelepon;
        private System.Windows.Forms.Button btnSimpanUmum;

        // GroupBox konten tab Akun
        private System.Windows.Forms.GroupBox grpAkun;
        private System.Windows.Forms.Label lblAkunTitle;
        private System.Windows.Forms.Label lblAkunSub;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassBaru;
        private System.Windows.Forms.TextBox txtPassBaru;
        private System.Windows.Forms.Button btnSimpanAkun;

        // GroupBox konten tab Printer
        private System.Windows.Forms.GroupBox grpPrinter;
        private System.Windows.Forms.Label lblPrinterTitle;
        private System.Windows.Forms.Label lblPrinterSub;
        private System.Windows.Forms.Label lblNamaPrinter;
        private System.Windows.Forms.TextBox txtNamaPrinter;
        private System.Windows.Forms.Label lblKertas;
        private System.Windows.Forms.ComboBox cboKertas;
        private System.Windows.Forms.Button btnSimpanPrinter;

        private System.Windows.Forms.GroupBox grpFile;
        private System.Windows.Forms.Label lblFileTitle;
        private System.Windows.Forms.Label lblFileSub;
        private System.Windows.Forms.TextBox txtIsiFile;
        private System.Windows.Forms.Button btnBacaReadTxt;
        private System.Windows.Forms.Button btnTulisWriteTxt;
        private System.Windows.Forms.Button btnExportData;
        private System.Windows.Forms.Label lblFileInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblJ = new Label();
            lblS = new Label();
            pnlTab = new Panel();
            btnTabUmum = new Button();
            btnTabAkun = new Button();
            btnTabPrinter = new Button();
            btnTabFile = new Button();
            grpUmum = new GroupBox();
            lblUmumTitle = new Label();
            lblUmumSub = new Label();
            lblNamaToko = new Label();
            txtNamaToko = new TextBox();
            lblAlamat = new Label();
            txtAlamat = new TextBox();
            lblTelepon = new Label();
            txtTelepon = new TextBox();
            btnSimpanUmum = new Button();
            grpAkun = new GroupBox();
            lblAkunTitle = new Label();
            lblAkunSub = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassBaru = new Label();
            txtPassBaru = new TextBox();
            btnSimpanAkun = new Button();
            grpPrinter = new GroupBox();
            lblPrinterTitle = new Label();
            lblPrinterSub = new Label();
            lblNamaPrinter = new Label();
            txtNamaPrinter = new TextBox();
            lblKertas = new Label();
            cboKertas = new ComboBox();
            btnSimpanPrinter = new Button();
            grpFile = new GroupBox();
            lblFileTitle = new Label();
            lblFileSub = new Label();
            txtIsiFile = new TextBox();
            btnBacaReadTxt = new Button();
            btnTulisWriteTxt = new Button();
            btnExportData = new Button();
            lblFileInfo = new Label();
            pnlTab.SuspendLayout();
            grpUmum.SuspendLayout();
            grpAkun.SuspendLayout();
            grpPrinter.SuspendLayout();
            grpFile.SuspendLayout();
            SuspendLayout();
            // 
            // lblJ
            // 
            lblJ.AutoSize = true;
            lblJ.BackColor = Color.FromArgb(245, 240, 235);
            lblJ.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblJ.ForeColor = Color.FromArgb(26, 26, 26);
            lblJ.Location = new Point(68, 48);
            lblJ.Name = "lblJ";
            lblJ.Size = new Size(205, 46);
            lblJ.TabIndex = 0;
            lblJ.Text = "Pengaturan";
            // 
            // lblS
            // 
            lblS.AutoSize = true;
            lblS.BackColor = Color.FromArgb(245, 240, 235);
            lblS.Font = new Font("Segoe UI", 9.5F);
            lblS.ForeColor = Color.FromArgb(136, 136, 136);
            lblS.Location = new Point(68, 94);
            lblS.Name = "lblS";
            lblS.Size = new Size(213, 21);
            lblS.TabIndex = 1;
            lblS.Text = "Konfigurasi aplikasi dan toko.";
            // 
            // pnlTab
            // 
            pnlTab.BackColor = Color.FromArgb(245, 240, 235);
            pnlTab.Controls.Add(btnTabUmum);
            pnlTab.Controls.Add(btnTabAkun);
            pnlTab.Controls.Add(btnTabPrinter);
            pnlTab.Controls.Add(btnTabFile);
            pnlTab.Location = new Point(68, 128);
            pnlTab.Name = "pnlTab";
            pnlTab.Size = new Size(480, 44);
            pnlTab.TabIndex = 2;
            // 
            // btnTabUmum
            // 
            btnTabUmum.BackColor = Color.White;
            btnTabUmum.Cursor = Cursors.Hand;
            btnTabUmum.FlatAppearance.BorderSize = 0;
            btnTabUmum.FlatStyle = FlatStyle.Flat;
            btnTabUmum.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTabUmum.ForeColor = Color.FromArgb(26, 26, 26);
            btnTabUmum.Location = new Point(4, 4);
            btnTabUmum.Name = "btnTabUmum";
            btnTabUmum.Size = new Size(110, 36);
            btnTabUmum.TabIndex = 0;
            btnTabUmum.Text = "Umum";
            btnTabUmum.UseVisualStyleBackColor = false;
            btnTabUmum.Click += btnTabUmum_Click;
            // 
            // btnTabAkun
            // 
            btnTabAkun.BackColor = Color.FromArgb(245, 240, 235);
            btnTabAkun.Cursor = Cursors.Hand;
            btnTabAkun.FlatAppearance.BorderSize = 0;
            btnTabAkun.FlatStyle = FlatStyle.Flat;
            btnTabAkun.Font = new Font("Segoe UI", 9.5F);
            btnTabAkun.ForeColor = Color.FromArgb(136, 136, 136);
            btnTabAkun.Location = new Point(118, 4);
            btnTabAkun.Name = "btnTabAkun";
            btnTabAkun.Size = new Size(110, 36);
            btnTabAkun.TabIndex = 1;
            btnTabAkun.Text = "Akun";
            btnTabAkun.UseVisualStyleBackColor = false;
            btnTabAkun.Click += btnTabAkun_Click;
            // 
            // btnTabPrinter
            // 
            btnTabPrinter.BackColor = Color.FromArgb(245, 240, 235);
            btnTabPrinter.Cursor = Cursors.Hand;
            btnTabPrinter.FlatAppearance.BorderSize = 0;
            btnTabPrinter.FlatStyle = FlatStyle.Flat;
            btnTabPrinter.Font = new Font("Segoe UI", 9.5F);
            btnTabPrinter.ForeColor = Color.FromArgb(136, 136, 136);
            btnTabPrinter.Location = new Point(232, 4);
            btnTabPrinter.Name = "btnTabPrinter";
            btnTabPrinter.Size = new Size(110, 36);
            btnTabPrinter.TabIndex = 2;
            btnTabPrinter.Text = "Printer";
            btnTabPrinter.UseVisualStyleBackColor = false;
            btnTabPrinter.Click += btnTabPrinter_Click;
            // 
            // btnTabFile
            // 
            btnTabFile.BackColor = Color.FromArgb(245, 240, 235);
            btnTabFile.Cursor = Cursors.Hand;
            btnTabFile.FlatAppearance.BorderSize = 0;
            btnTabFile.FlatStyle = FlatStyle.Flat;
            btnTabFile.Font = new Font("Segoe UI", 9.5F);
            btnTabFile.ForeColor = Color.FromArgb(136, 136, 136);
            btnTabFile.Location = new Point(346, 4);
            btnTabFile.Name = "btnTabFile";
            btnTabFile.Size = new Size(130, 36);
            btnTabFile.TabIndex = 3;
            btnTabFile.Text = "File & Stream";
            btnTabFile.UseVisualStyleBackColor = false;
            btnTabFile.Click += btnTabFile_Click;
            // 
            // grpUmum
            // 
            grpUmum.BackColor = Color.White;
            grpUmum.Controls.Add(lblUmumTitle);
            grpUmum.Controls.Add(lblUmumSub);
            grpUmum.Controls.Add(lblNamaToko);
            grpUmum.Controls.Add(txtNamaToko);
            grpUmum.Controls.Add(lblAlamat);
            grpUmum.Controls.Add(txtAlamat);
            grpUmum.Controls.Add(lblTelepon);
            grpUmum.Controls.Add(txtTelepon);
            grpUmum.Controls.Add(btnSimpanUmum);
            grpUmum.Location = new Point(68, 184);
            grpUmum.Name = "grpUmum";
            grpUmum.Size = new Size(640, 370);
            grpUmum.TabIndex = 3;
            grpUmum.TabStop = false;
            grpUmum.Text = "Umum";
            // 
            // lblUmumTitle
            // 
            lblUmumTitle.AutoSize = true;
            lblUmumTitle.BackColor = Color.White;
            lblUmumTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUmumTitle.ForeColor = Color.FromArgb(26, 26, 26);
            lblUmumTitle.Location = new Point(18, 16);
            lblUmumTitle.Name = "lblUmumTitle";
            lblUmumTitle.Size = new Size(115, 28);
            lblUmumTitle.TabIndex = 0;
            lblUmumTitle.Text = "Profil Toko";
            // 
            // lblUmumSub
            // 
            lblUmumSub.AutoSize = true;
            lblUmumSub.BackColor = Color.White;
            lblUmumSub.Font = new Font("Segoe UI", 8.5F);
            lblUmumSub.ForeColor = Color.FromArgb(136, 136, 136);
            lblUmumSub.Location = new Point(18, 44);
            lblUmumSub.Name = "lblUmumSub";
            lblUmumSub.Size = new Size(250, 20);
            lblUmumSub.TabIndex = 1;
            lblUmumSub.Text = "Informasi dasar tentang usaha Anda.";
            // 
            // lblNamaToko
            // 
            lblNamaToko.AutoSize = true;
            lblNamaToko.BackColor = Color.White;
            lblNamaToko.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNamaToko.ForeColor = Color.FromArgb(26, 26, 26);
            lblNamaToko.Location = new Point(18, 80);
            lblNamaToko.Name = "lblNamaToko";
            lblNamaToko.Size = new Size(97, 21);
            lblNamaToko.TabIndex = 2;
            lblNamaToko.Text = "Nama Toko";
            // 
            // txtNamaToko
            // 
            txtNamaToko.BorderStyle = BorderStyle.FixedSingle;
            txtNamaToko.Font = new Font("Segoe UI", 9.5F);
            txtNamaToko.Location = new Point(18, 100);
            txtNamaToko.Name = "txtNamaToko";
            txtNamaToko.Size = new Size(600, 29);
            txtNamaToko.TabIndex = 3;
            // 
            // lblAlamat
            // 
            lblAlamat.AutoSize = true;
            lblAlamat.BackColor = Color.White;
            lblAlamat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAlamat.ForeColor = Color.FromArgb(26, 26, 26);
            lblAlamat.Location = new Point(18, 146);
            lblAlamat.Name = "lblAlamat";
            lblAlamat.Size = new Size(65, 21);
            lblAlamat.TabIndex = 4;
            lblAlamat.Text = "Alamat";
            // 
            // txtAlamat
            // 
            txtAlamat.BorderStyle = BorderStyle.FixedSingle;
            txtAlamat.Font = new Font("Segoe UI", 9.5F);
            txtAlamat.Location = new Point(18, 166);
            txtAlamat.Name = "txtAlamat";
            txtAlamat.Size = new Size(600, 29);
            txtAlamat.TabIndex = 5;
            // 
            // lblTelepon
            // 
            lblTelepon.AutoSize = true;
            lblTelepon.BackColor = Color.White;
            lblTelepon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTelepon.ForeColor = Color.FromArgb(26, 26, 26);
            lblTelepon.Location = new Point(18, 212);
            lblTelepon.Name = "lblTelepon";
            lblTelepon.Size = new Size(129, 21);
            lblTelepon.TabIndex = 6;
            lblTelepon.Text = "Nomor Telepon";
            // 
            // txtTelepon
            // 
            txtTelepon.BorderStyle = BorderStyle.FixedSingle;
            txtTelepon.Font = new Font("Segoe UI", 9.5F);
            txtTelepon.Location = new Point(18, 232);
            txtTelepon.Name = "txtTelepon";
            txtTelepon.Size = new Size(600, 29);
            txtTelepon.TabIndex = 7;
            // 
            // btnSimpanUmum
            // 
            btnSimpanUmum.BackColor = Color.FromArgb(232, 71, 10);
            btnSimpanUmum.Cursor = Cursors.Hand;
            btnSimpanUmum.FlatAppearance.BorderSize = 0;
            btnSimpanUmum.FlatStyle = FlatStyle.Flat;
            btnSimpanUmum.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSimpanUmum.ForeColor = Color.White;
            btnSimpanUmum.Location = new Point(18, 292);
            btnSimpanUmum.Name = "btnSimpanUmum";
            btnSimpanUmum.Size = new Size(176, 44);
            btnSimpanUmum.TabIndex = 8;
            btnSimpanUmum.Text = "Simpan Perubahan";
            btnSimpanUmum.UseVisualStyleBackColor = false;
            btnSimpanUmum.Click += btnSimpanUmum_Click;
            // 
            // grpAkun
            // 
            grpAkun.BackColor = Color.White;
            grpAkun.Controls.Add(lblAkunTitle);
            grpAkun.Controls.Add(lblAkunSub);
            grpAkun.Controls.Add(lblUsername);
            grpAkun.Controls.Add(txtUsername);
            grpAkun.Controls.Add(lblPassBaru);
            grpAkun.Controls.Add(txtPassBaru);
            grpAkun.Controls.Add(btnSimpanAkun);
            grpAkun.Location = new Point(68, 184);
            grpAkun.Name = "grpAkun";
            grpAkun.Size = new Size(640, 320);
            grpAkun.TabIndex = 4;
            grpAkun.TabStop = false;
            grpAkun.Text = "Akun";
            grpAkun.Visible = false;
            // 
            // lblAkunTitle
            // 
            lblAkunTitle.AutoSize = true;
            lblAkunTitle.BackColor = Color.White;
            lblAkunTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAkunTitle.ForeColor = Color.FromArgb(26, 26, 26);
            lblAkunTitle.Location = new Point(18, 16);
            lblAkunTitle.Name = "lblAkunTitle";
            lblAkunTitle.Size = new Size(178, 28);
            lblAkunTitle.TabIndex = 0;
            lblAkunTitle.Text = "Manajemen Akun";
            // 
            // lblAkunSub
            // 
            lblAkunSub.AutoSize = true;
            lblAkunSub.BackColor = Color.White;
            lblAkunSub.Font = new Font("Segoe UI", 8.5F);
            lblAkunSub.ForeColor = Color.FromArgb(136, 136, 136);
            lblAkunSub.Location = new Point(18, 44);
            lblAkunSub.Name = "lblAkunSub";
            lblAkunSub.Size = new Size(206, 20);
            lblAkunSub.TabIndex = 1;
            lblAkunSub.Text = "Kelola akun pengguna sistem.";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.White;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(26, 26, 26);
            lblUsername.Location = new Point(18, 80);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(87, 21);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 9.5F);
            txtUsername.Location = new Point(18, 100);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(600, 29);
            txtUsername.TabIndex = 3;
            // 
            // lblPassBaru
            // 
            lblPassBaru.AutoSize = true;
            lblPassBaru.BackColor = Color.White;
            lblPassBaru.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassBaru.ForeColor = Color.FromArgb(26, 26, 26);
            lblPassBaru.Location = new Point(18, 146);
            lblPassBaru.Name = "lblPassBaru";
            lblPassBaru.Size = new Size(121, 21);
            lblPassBaru.TabIndex = 4;
            lblPassBaru.Text = "Password Baru";
            // 
            // txtPassBaru
            // 
            txtPassBaru.BorderStyle = BorderStyle.FixedSingle;
            txtPassBaru.Font = new Font("Segoe UI", 9.5F);
            txtPassBaru.Location = new Point(18, 166);
            txtPassBaru.Name = "txtPassBaru";
            txtPassBaru.PasswordChar = '*';
            txtPassBaru.Size = new Size(600, 29);
            txtPassBaru.TabIndex = 5;
            // 
            // btnSimpanAkun
            // 
            btnSimpanAkun.BackColor = Color.FromArgb(232, 71, 10);
            btnSimpanAkun.Cursor = Cursors.Hand;
            btnSimpanAkun.FlatAppearance.BorderSize = 0;
            btnSimpanAkun.FlatStyle = FlatStyle.Flat;
            btnSimpanAkun.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSimpanAkun.ForeColor = Color.White;
            btnSimpanAkun.Location = new Point(18, 230);
            btnSimpanAkun.Name = "btnSimpanAkun";
            btnSimpanAkun.Size = new Size(176, 44);
            btnSimpanAkun.TabIndex = 6;
            btnSimpanAkun.Text = "Simpan Perubahan";
            btnSimpanAkun.UseVisualStyleBackColor = false;
            btnSimpanAkun.Click += btnSimpanAkun_Click;
            // 
            // grpPrinter
            // 
            grpPrinter.BackColor = Color.White;
            grpPrinter.Controls.Add(lblPrinterTitle);
            grpPrinter.Controls.Add(lblPrinterSub);
            grpPrinter.Controls.Add(lblNamaPrinter);
            grpPrinter.Controls.Add(txtNamaPrinter);
            grpPrinter.Controls.Add(lblKertas);
            grpPrinter.Controls.Add(cboKertas);
            grpPrinter.Controls.Add(btnSimpanPrinter);
            grpPrinter.Location = new Point(68, 184);
            grpPrinter.Name = "grpPrinter";
            grpPrinter.Size = new Size(640, 300);
            grpPrinter.TabIndex = 5;
            grpPrinter.TabStop = false;
            grpPrinter.Text = "Printer";
            grpPrinter.Visible = false;
            // 
            // lblPrinterTitle
            // 
            lblPrinterTitle.AutoSize = true;
            lblPrinterTitle.BackColor = Color.White;
            lblPrinterTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPrinterTitle.ForeColor = Color.FromArgb(26, 26, 26);
            lblPrinterTitle.Location = new Point(18, 16);
            lblPrinterTitle.Name = "lblPrinterTitle";
            lblPrinterTitle.Size = new Size(192, 28);
            lblPrinterTitle.TabIndex = 0;
            lblPrinterTitle.Text = "Konfigurasi Printer";
            // 
            // lblPrinterSub
            // 
            lblPrinterSub.AutoSize = true;
            lblPrinterSub.BackColor = Color.White;
            lblPrinterSub.Font = new Font("Segoe UI", 8.5F);
            lblPrinterSub.ForeColor = Color.FromArgb(136, 136, 136);
            lblPrinterSub.Location = new Point(18, 44);
            lblPrinterSub.Name = "lblPrinterSub";
            lblPrinterSub.Size = new Size(231, 20);
            lblPrinterSub.TabIndex = 1;
            lblPrinterSub.Text = "Atur printer untuk mencetak struk.";
            // 
            // lblNamaPrinter
            // 
            lblNamaPrinter.AutoSize = true;
            lblNamaPrinter.BackColor = Color.White;
            lblNamaPrinter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNamaPrinter.ForeColor = Color.FromArgb(26, 26, 26);
            lblNamaPrinter.Location = new Point(18, 80);
            lblNamaPrinter.Name = "lblNamaPrinter";
            lblNamaPrinter.Size = new Size(112, 21);
            lblNamaPrinter.TabIndex = 2;
            lblNamaPrinter.Text = "Nama Printer";
            // 
            // txtNamaPrinter
            // 
            txtNamaPrinter.BorderStyle = BorderStyle.FixedSingle;
            txtNamaPrinter.Font = new Font("Segoe UI", 9.5F);
            txtNamaPrinter.Location = new Point(18, 100);
            txtNamaPrinter.Name = "txtNamaPrinter";
            txtNamaPrinter.Size = new Size(600, 29);
            txtNamaPrinter.TabIndex = 3;
            txtNamaPrinter.Text = "EPSON TM-T82";
            // 
            // lblKertas
            // 
            lblKertas.AutoSize = true;
            lblKertas.BackColor = Color.White;
            lblKertas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKertas.ForeColor = Color.FromArgb(26, 26, 26);
            lblKertas.Location = new Point(18, 146);
            lblKertas.Name = "lblKertas";
            lblKertas.Size = new Size(103, 21);
            lblKertas.TabIndex = 4;
            lblKertas.Text = "Lebar Kertas";
            // 
            // cboKertas
            // 
            cboKertas.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKertas.Font = new Font("Segoe UI", 9.5F);
            cboKertas.Items.AddRange(new object[] { "58mm", "80mm" });
            cboKertas.Location = new Point(18, 166);
            cboKertas.Name = "cboKertas";
            cboKertas.Size = new Size(600, 29);
            cboKertas.TabIndex = 5;
            // 
            // btnSimpanPrinter
            // 
            btnSimpanPrinter.BackColor = Color.FromArgb(232, 71, 10);
            btnSimpanPrinter.Cursor = Cursors.Hand;
            btnSimpanPrinter.FlatAppearance.BorderSize = 0;
            btnSimpanPrinter.FlatStyle = FlatStyle.Flat;
            btnSimpanPrinter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSimpanPrinter.ForeColor = Color.White;
            btnSimpanPrinter.Location = new Point(18, 220);
            btnSimpanPrinter.Name = "btnSimpanPrinter";
            btnSimpanPrinter.Size = new Size(176, 44);
            btnSimpanPrinter.TabIndex = 6;
            btnSimpanPrinter.Text = "Simpan Perubahan";
            btnSimpanPrinter.UseVisualStyleBackColor = false;
            btnSimpanPrinter.Click += btnSimpanPrinter_Click;
            // 
            // grpFile
            // 
            grpFile.BackColor = Color.White;
            grpFile.Controls.Add(lblFileTitle);
            grpFile.Controls.Add(lblFileSub);
            grpFile.Controls.Add(txtIsiFile);
            grpFile.Controls.Add(btnBacaReadTxt);
            grpFile.Controls.Add(btnTulisWriteTxt);
            grpFile.Controls.Add(btnExportData);
            grpFile.Controls.Add(lblFileInfo);
            grpFile.Location = new Point(68, 184);
            grpFile.Name = "grpFile";
            grpFile.Size = new Size(640, 370);
            grpFile.TabIndex = 6;
            grpFile.TabStop = false;
            grpFile.Text = "File & Stream";
            grpFile.Visible = false;
            // 
            // lblFileTitle
            // 
            lblFileTitle.AutoSize = true;
            lblFileTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFileTitle.Location = new Point(18, 16);
            lblFileTitle.Name = "lblFileTitle";
            lblFileTitle.Size = new Size(200, 28);
            lblFileTitle.TabIndex = 0;
            lblFileTitle.Text = "File & Stream (.NET)";
            // 
            // lblFileSub
            // 
            lblFileSub.AutoSize = true;
            lblFileSub.Font = new Font("Segoe UI", 8.5F);
            lblFileSub.ForeColor = Color.FromArgb(136, 136, 136);
            lblFileSub.Location = new Point(18, 44);
            lblFileSub.Name = "lblFileSub";
            lblFileSub.Size = new Size(420, 20);
            lblFileSub.TabIndex = 1;
            lblFileSub.Text = "Baca read.txt (StreamReader), tulis write.txt (StreamWriter), export data.";
            // 
            // txtIsiFile
            // 
            txtIsiFile.BorderStyle = BorderStyle.FixedSingle;
            txtIsiFile.Font = new Font("Consolas", 9.5F);
            txtIsiFile.Location = new Point(18, 76);
            txtIsiFile.Multiline = true;
            txtIsiFile.Name = "txtIsiFile";
            txtIsiFile.ScrollBars = ScrollBars.Vertical;
            txtIsiFile.Size = new Size(600, 200);
            txtIsiFile.TabIndex = 2;
            // 
            // btnBacaReadTxt
            // 
            btnBacaReadTxt.BackColor = Color.White;
            btnBacaReadTxt.FlatAppearance.BorderColor = Color.FromArgb(226, 221, 216);
            btnBacaReadTxt.FlatStyle = FlatStyle.Flat;
            btnBacaReadTxt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBacaReadTxt.Location = new Point(18, 290);
            btnBacaReadTxt.Name = "btnBacaReadTxt";
            btnBacaReadTxt.Size = new Size(150, 36);
            btnBacaReadTxt.TabIndex = 3;
            btnBacaReadTxt.Text = "Baca read.txt";
            btnBacaReadTxt.UseVisualStyleBackColor = false;
            btnBacaReadTxt.Click += btnBacaReadTxt_Click;
            // 
            // btnTulisWriteTxt
            // 
            btnTulisWriteTxt.BackColor = Color.FromArgb(232, 71, 10);
            btnTulisWriteTxt.FlatAppearance.BorderSize = 0;
            btnTulisWriteTxt.FlatStyle = FlatStyle.Flat;
            btnTulisWriteTxt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTulisWriteTxt.ForeColor = Color.White;
            btnTulisWriteTxt.Location = new Point(178, 290);
            btnTulisWriteTxt.Name = "btnTulisWriteTxt";
            btnTulisWriteTxt.Size = new Size(150, 36);
            btnTulisWriteTxt.TabIndex = 4;
            btnTulisWriteTxt.Text = "Tulis write.txt";
            btnTulisWriteTxt.UseVisualStyleBackColor = false;
            btnTulisWriteTxt.Click += btnTulisWriteTxt_Click;
            // 
            // btnExportData
            // 
            btnExportData.BackColor = Color.White;
            btnExportData.FlatAppearance.BorderColor = Color.FromArgb(226, 221, 216);
            btnExportData.FlatStyle = FlatStyle.Flat;
            btnExportData.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportData.Location = new Point(338, 290);
            btnExportData.Name = "btnExportData";
            btnExportData.Size = new Size(150, 36);
            btnExportData.TabIndex = 5;
            btnExportData.Text = "Export Data CSV";
            btnExportData.UseVisualStyleBackColor = false;
            btnExportData.Click += btnExportData_Click;
            // 
            // lblFileInfo
            // 
            lblFileInfo.AutoSize = true;
            lblFileInfo.Font = new Font("Segoe UI", 8F);
            lblFileInfo.ForeColor = Color.FromArgb(136, 136, 136);
            lblFileInfo.Location = new Point(18, 336);
            lblFileInfo.Name = "lblFileInfo";
            lblFileInfo.Size = new Size(200, 19);
            lblFileInfo.TabIndex = 6;
            lblFileInfo.Text = "Folder: Data\\read.txt, write.txt";
            // 
            // PengaturanControl
            // 
            BackColor = Color.FromArgb(245, 240, 235);
            ClientSize = new Size(980, 680);
            Controls.Add(lblJ);
            Controls.Add(lblS);
            Controls.Add(pnlTab);
            Controls.Add(grpUmum);
            Controls.Add(grpAkun);
            Controls.Add(grpPrinter);
            Controls.Add(grpFile);
            Font = new Font("Segoe UI", 9.5F);
            Name = "PengaturanControl";
            Text = "Pengaturan";
            pnlTab.ResumeLayout(false);
            grpUmum.ResumeLayout(false);
            grpUmum.PerformLayout();
            grpAkun.ResumeLayout(false);
            grpAkun.PerformLayout();
            grpPrinter.ResumeLayout(false);
            grpPrinter.PerformLayout();
            grpFile.ResumeLayout(false);
            grpFile.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
