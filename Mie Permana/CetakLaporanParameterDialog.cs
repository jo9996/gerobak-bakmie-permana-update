using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mie_Permana
{
    // Dialog parameter untuk filter laporan (periode + status).
    // Tujuan: memberi "prompt parameter" sebelum laporan diprint.
    public class CetakLaporanParameterDialog : Form
    {
        private readonly DateTimePicker dtpMulai;
        private readonly DateTimePicker dtpSelesai;
        private readonly ComboBox cboStatus;
        private readonly Button btnOk;
        private readonly Button btnCancel;

        public DateTime Mulai => dtpMulai.Value.Date;
        public DateTime Selesai => dtpSelesai.Value.Date;
        public string Status => cboStatus.SelectedItem?.ToString() ?? "Semua";

        // Inisialisasi dialog parameter filter periode & status untuk laporan transaksi
        public CetakLaporanParameterDialog()
        {
            Text = "Parameter Laporan";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(380, 220);

            var lblPeriode = new Label
            {
                Text = "Pilih periode transaksi:",
                Location = new Point(20, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            Controls.Add(lblPeriode);

            var lblMulai = new Label
            {
                Text = "Tanggal mulai",
                Location = new Point(20, 52),
                AutoSize = true
            };
            Controls.Add(lblMulai);

            dtpMulai = new DateTimePicker
            {
                Location = new Point(140, 48),
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Value = DateTime.Today.AddDays(-30)
            };
            Controls.Add(dtpMulai);

            var lblSelesai = new Label
            {
                Text = "Tanggal selesai",
                Location = new Point(20, 82),
                AutoSize = true
            };
            Controls.Add(lblSelesai);

            dtpSelesai = new DateTimePicker
            {
                Location = new Point(140, 78),
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Value = DateTime.Today
            };
            Controls.Add(dtpSelesai);

            var lblStatus = new Label
            {
                Text = "Filter status:",
                Location = new Point(20, 118),
                AutoSize = true
            };
            Controls.Add(lblStatus);

            cboStatus = new ComboBox
            {
                Location = new Point(140, 114),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboStatus.Items.AddRange(new object[] { "Semua", "Berhasil", "Dibatalkan" });
            cboStatus.SelectedIndex = 0;
            Controls.Add(cboStatus);

            btnOk = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(200, 165),
                Width = 70,
                Cursor = Cursors.Hand
            };
            Controls.Add(btnOk);

            btnCancel = new Button
            {
                Text = "Batal",
                DialogResult = DialogResult.Cancel,
                Location = new Point(280, 165),
                Width = 70,
                Cursor = Cursors.Hand
            };
            Controls.Add(btnCancel);

            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }
    }
}

