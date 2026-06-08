using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Mie_Permana
{
    /// <summary>Dialog parameter filter kategori untuk laporan inventori.</summary>
    public class CetakLaporanInventoriParameterDialog : Form
    {
        private readonly ComboBox cboKategori;

        public string Kategori => cboKategori.SelectedItem?.ToString() ?? "Semua";

        public CetakLaporanInventoriParameterDialog()
        {
            Text = "Parameter Laporan Inventori";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 150);

            var lbl = new Label
            {
                Text = "Filter berdasarkan kategori:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            Controls.Add(lbl);

            cboKategori = new ComboBox
            {
                Location = new Point(20, 50),
                Width = 310,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboKategori.Items.Add("Semua");
            try
            {
                var dtKat = DatabaseHelper.AmbilSemuaKategori();
                foreach (var nama in dtKat.AsEnumerable()
                    .Select(r => r["NamaKategori"]?.ToString())
                    .Where(n => !string.IsNullOrWhiteSpace(n)))
                    cboKategori.Items.Add(nama);
            }
            catch { /* fallback: Semua saja */ }
            cboKategori.SelectedIndex = 0;
            Controls.Add(cboKategori);

            var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(180, 95), Width = 70, Cursor = Cursors.Hand };
            var btnCancel = new Button { Text = "Batal", DialogResult = DialogResult.Cancel, Location = new Point(260, 95), Width = 70, Cursor = Cursors.Hand };
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }
    }
}
