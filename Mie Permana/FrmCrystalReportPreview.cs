using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Mie_Permana
{
    // Crystal Report preview window - menampilkan laporan transaksi siap cetak.
    public class FrmCrystalReportPreview : Form
    {
        private readonly PrintDocument _document;

        // Inisialisasi window pratinjau laporan
        public FrmCrystalReportPreview(PrintDocument document, string namaToko,
            string judulWindow = "Crystal Report — Laporan Riwayat Transaksi")
        {
            _document = document;
            Text = judulWindow + " | " + namaToko;
            Size = new Size(1024, 720);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(800, 500);

            var toolStrip = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, Dock = DockStyle.Top };
            var btnCetak = new ToolStripButton("Cetak ke Printer");
            btnCetak.Click += (_, _) => CetakKePrinter();
            var btnTutup = new ToolStripButton("Tutup");
            btnTutup.Click += (_, _) => Close();
            toolStrip.Items.Add(btnCetak);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(btnTutup);

            var preview = new PrintPreviewControl
            {
                Dock = DockStyle.Fill,
                Document = _document,
                AutoZoom = false,
                Zoom = 1.0
            };

            Controls.Add(preview);
            Controls.Add(toolStrip);
        }

        // Membuka dialog print Windows untuk melakukan cetak fisik kertas
        private void CetakKePrinter()
        {
            using PrintDialog dlg = new PrintDialog { Document = _document, UseEXDialog = true };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                _document.Print();
        }

        // Membersihkan resource PrintDocument saat form ditutup
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _document.Dispose();
            base.OnFormClosed(e);
        }
    }
}
