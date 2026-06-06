namespace Mie_Permana
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnMasuk;
        private System.Windows.Forms.Label lblHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            lblJudul = new Label();
            lblSub = new Label();
            lblUser = new Label();
            txtUsername = new TextBox();
            lblPass = new Label();
            txtPassword = new TextBox();
            lblError = new Label();
            btnMasuk = new Button();
            lblHint = new Label();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(lblJudul);
            pnlCard.Controls.Add(lblSub);
            pnlCard.Controls.Add(lblUser);
            pnlCard.Controls.Add(txtUsername);
            pnlCard.Controls.Add(lblPass);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblError);
            pnlCard.Controls.Add(btnMasuk);
            pnlCard.Controls.Add(lblHint);
            pnlCard.Location = new Point(36, 36);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(388, 428);
            pnlCard.TabIndex = 0;
            // 
            // lblJudul
            // 
            lblJudul.BackColor = Color.White;
            lblJudul.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(232, 71, 10);
            lblJudul.Location = new Point(14, 24);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(360, 30);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Gerobak Mie Permana";
            lblJudul.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSub
            // 
            lblSub.BackColor = Color.White;
            lblSub.Font = new Font("Segoe UI", 8.5F);
            lblSub.ForeColor = Color.FromArgb(136, 136, 136);
            lblSub.Location = new Point(14, 58);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(360, 20);
            lblSub.TabIndex = 1;
            lblSub.Text = "Masuk ke sistem POS & Inventori";
            lblSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.BackColor = Color.White;
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(26, 26, 26);
            lblUser.Location = new Point(22, 100);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(87, 21);
            lblUser.TabIndex = 2;
            lblUser.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 9.5F);
            txtUsername.Location = new Point(22, 120);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(344, 29);
            txtUsername.TabIndex = 3;
            txtUsername.KeyDown += txtUsername_KeyDown;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.BackColor = Color.White;
            lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(26, 26, 26);
            lblPass.Location = new Point(22, 164);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(82, 21);
            lblPass.TabIndex = 4;
            lblPass.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 9.5F);
            txtPassword.Location = new Point(22, 184);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(344, 29);
            txtPassword.TabIndex = 5;
            txtPassword.KeyDown += txtPassword_KeyDown;
            // 
            // lblError
            // 
            lblError.BackColor = Color.White;
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(22, 226);
            lblError.Name = "lblError";
            lblError.Size = new Size(344, 20);
            lblError.TabIndex = 6;
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            lblError.Visible = false;
            // 
            // btnMasuk
            // 
            btnMasuk.BackColor = Color.FromArgb(232, 71, 10);
            btnMasuk.Cursor = Cursors.Hand;
            btnMasuk.FlatAppearance.BorderSize = 0;
            btnMasuk.FlatStyle = FlatStyle.Flat;
            btnMasuk.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMasuk.ForeColor = Color.White;
            btnMasuk.Location = new Point(22, 258);
            btnMasuk.Name = "btnMasuk";
            btnMasuk.Size = new Size(344, 46);
            btnMasuk.TabIndex = 7;
            btnMasuk.Text = "Masuk";
            btnMasuk.UseVisualStyleBackColor = false;
            btnMasuk.Click += btnMasuk_Click;
            // 
            // lblHint
            // 
            lblHint.BackColor = Color.White;
            lblHint.Font = new Font("Segoe UI", 8.5F);
            lblHint.ForeColor = Color.FromArgb(136, 136, 136);
            lblHint.Location = new Point(14, 323);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(360, 20);
            lblHint.TabIndex = 8;
            lblHint.Text = "admin / admin123     kasir / kasir123";
            lblHint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Login
            // 
            BackColor = Color.FromArgb(245, 240, 235);
            ClientSize = new Size(442, 473);
            Controls.Add(pnlCard);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Gerobak Mie Permana";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }
    }
}
