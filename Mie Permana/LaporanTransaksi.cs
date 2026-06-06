using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Mie_Permana
{
    // ══════════════════════════════════════════════════════════════════════════
    //  LaporanTransaksi — Crystal Report-style Print Preview
    //  Menggunakan PrintDocument + PrintPreviewDialog (built-in .NET, no extra NuGet)
    //  Fitur:
    //    • Header toko (nama, alamat, telp)
    //    • Judul laporan + tanggal cetak
    //    • Tabel transaksi (ID, Waktu, Kasir, Item, Total, Status)
    //    • Summary: total transaksi & grand total
    //    • Footer halaman
    //    • Multi-page support (pagination otomatis)
    // ══════════════════════════════════════════════════════════════════════════
    public class LaporanTransaksi
    {
        // ── Data ──────────────────────────────────────────────────────────────
        private readonly DataTable _dt;
        private readonly string _namaToko;
        private readonly string _alamatToko;
        private readonly string _teleponToko;
        private readonly DateTime _tanggalCetak;
        private readonly string? _filterText;

        // ── Pagination state ─────────────────────────────────────────────────
        private int _rowIndex = 0;           // baris data yang sedang dicetak
        private bool _morePages = true;

        // ── Layout constants (points, 1 inch = 100 pt di GDI+) ───────────────
        private const int MarginLeft   = 60;
        private const int MarginRight  = 60;
        private const int MarginTop    = 50;
        private const int MarginBottom = 60;

        // Lebar kolom tabel (total harus pas dalam pageWidth - 2*margin)
        // colId | colWaktu | colKasir | colItem | colTotal | colStatus
        private readonly int[] _colWidths = { 90, 130, 130, 60, 120, 80 };
        private readonly string[] _colHeaders = { "ID Transaksi", "Waktu", "Kasir", "Item", "Total", "Status" };

        // ── Fonts & Brushes ───────────────────────────────────────────────────
        private static readonly Font FntTitle     = new Font("Segoe UI", 16, FontStyle.Bold);
        private static readonly Font FntSubTitle  = new Font("Segoe UI",  9, FontStyle.Regular);
        private static readonly Font FntSection   = new Font("Segoe UI", 10, FontStyle.Bold);
        private static readonly Font FntHeader    = new Font("Segoe UI",  9, FontStyle.Bold);
        private static readonly Font FntBody      = new Font("Segoe UI",  9, FontStyle.Regular);
        private static readonly Font FntBodyBold  = new Font("Segoe UI",  9, FontStyle.Bold);
        private static readonly Font FntFooter    = new Font("Segoe UI",  8, FontStyle.Regular);

        private static readonly Color ColorAccent   = Color.FromArgb(232, 71, 10);   // orange brand
        private static readonly Color ColorHeaderBg = Color.FromArgb(245, 240, 235); // warm off-white
        private static readonly Color ColorRowAlt   = Color.FromArgb(252, 250, 248); // subtle zebra
        private static readonly Color ColorBorder   = Color.FromArgb(200, 195, 190);
        private static readonly Color ColorSuccess  = Color.FromArgb(22, 163, 74);
        private static readonly Color ColorDanger   = Color.FromArgb(220, 38, 38);

        // ── Constructor ───────────────────────────────────────────────────────
        public LaporanTransaksi(DataTable dt,
            string namaToko   = "Gerobak Mie Permana",
            string alamatToko = "Jl. Raya Mie No. 123",
            string teleponToko= "0812-3456-7890",
            string? filterText = null)
        {
            _dt           = dt;
            _namaToko     = namaToko;
            _alamatToko   = alamatToko;
            _teleponToko  = teleponToko;
            _tanggalCetak = DateTime.Now;
            _filterText   = filterText;
        }

        // ── Public: Crystal Report preview (form khusus + PrintPreviewControl) ──
        public void TampilkanCrystalReport(IWin32Window? owner = null)
        {
            _rowIndex  = 0;
            _morePages = true;

            PrintDocument doc = BuatPrintDocument();
            using var frm = new FrmCrystalReportPreview(doc, _namaToko);

            if (owner != null)
                frm.ShowDialog(owner);
            else
                frm.ShowDialog();
        }

        /// <summary>Alias — sama dengan TampilkanCrystalReport.</summary>
        public void TampilkanPreview(IWin32Window? owner = null) => TampilkanCrystalReport(owner);

        private PrintDocument BuatPrintDocument()
        {
            var doc = new PrintDocument();
            doc.DocumentName = "Crystal Report - Laporan Riwayat Transaksi";
            doc.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
            doc.DefaultPageSettings.Margins   = new Margins(MarginLeft, MarginRight, MarginTop, MarginBottom);
            doc.PrintPage += OnPrintPage;
            return doc;
        }

        // ── Public: langsung Print tanpa preview ──────────────────────────────
        public void CetakLangsung(IWin32Window? owner = null)
        {
            _rowIndex  = 0;
            _morePages = true;

            using PrintDocument doc = BuatPrintDocument();
            using PrintDialog dlg = new PrintDialog { Document = doc, UseEXDialog = true };
            if (owner != null)
            {
                if (dlg.ShowDialog(owner) == DialogResult.OK)
                    doc.Print();
            }
            else
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                    doc.Print();
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        //  CORE RENDERING — dipanggil per-halaman oleh PrintDocument
        // ══════════════════════════════════════════════════════════════════════
        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g    = e.Graphics!;
            Rectangle page = e.MarginBounds;
            int pageWidth  = page.Width;
            int x0         = page.Left;
            int y          = page.Top;
            bool isFirstPage = (_rowIndex == 0);

            // ── 1. HEADER TOKO (hanya halaman pertama) ────────────────────────
            if (isFirstPage)
            {
                // Garis aksen atas
                using var penAccent = new Pen(ColorAccent, 4);
                g.DrawLine(penAccent, x0, y, x0 + pageWidth, y);
                y += 10;

                // Nama toko
                using var brTitle = new SolidBrush(ColorAccent);
                SizeF titleSize = g.MeasureString(_namaToko, FntTitle);
                g.DrawString(_namaToko, FntTitle, brTitle, x0, y);
                y += (int)titleSize.Height + 2;

                // Alamat & telp
                using var brSub = new SolidBrush(Color.FromArgb(100, 100, 100));
                g.DrawString(_alamatToko + "  |  Telp: " + _teleponToko, FntSubTitle, brSub, x0, y);
                y += 20;

                // Garis pemisah
                using var penBorder = new Pen(ColorBorder, 1);
                g.DrawLine(penBorder, x0, y, x0 + pageWidth, y);
                y += 12;

                // ── 2. JUDUL LAPORAN ────────────────────────────────────────
                using var brSection = new SolidBrush(Color.FromArgb(26, 26, 26));
                g.DrawString("LAPORAN RIWAYAT TRANSAKSI", FntSection, brSection, x0, y);
                y += 20;

                using var brGray = new SolidBrush(Color.FromArgb(130, 130, 130));
                g.DrawString("Dicetak pada: " + _tanggalCetak.ToString("dddd, dd MMMM yyyy HH:mm"),
                    FntSubTitle, brGray, x0, y);
                g.DrawString("Total " + _dt.Rows.Count + " transaksi",
                    FntSubTitle, brGray, x0 + pageWidth - 140, y);
                y += 22;

                if (!string.IsNullOrWhiteSpace(_filterText))
                {
                    g.DrawString(_filterText, FntSubTitle, brGray, x0, y);
                    y += 18;
                }

                // Garis pemisah
                g.DrawLine(new Pen(ColorBorder, 1), x0, y, x0 + pageWidth, y);
                y += 12;
            }
            else
            {
                // Halaman berikutnya — header ringkas
                using var penAccent = new Pen(ColorAccent, 2);
                g.DrawLine(penAccent, x0, y, x0 + pageWidth, y);
                y += 8;

                using var brTitle = new SolidBrush(ColorAccent);
                g.DrawString(_namaToko + " — Laporan Riwayat Transaksi (lanjutan)", FntHeader, brTitle, x0, y);
                y += 22;
            }

            // ── 3. HEADER TABEL ───────────────────────────────────────────────
            int tableTop = y;
            DrawTableHeader(g, x0, y, pageWidth);
            y += 28;

            // ── 4. BARIS DATA ─────────────────────────────────────────────────
            int rowH    = 22;
            int maxY    = page.Bottom - MarginBottom - 60; // sisakan ruang footer + summary
            int rowsDrw = 0;

            while (_rowIndex < _dt.Rows.Count && (y + rowH) < maxY)
            {
                DataRow row   = _dt.Rows[_rowIndex];
                bool isAlt    = (_rowIndex % 2 == 1);
                DrawTableRow(g, x0, y, pageWidth, row, isAlt, rowH);
                y        += rowH;
                rowsDrw  ++;
                _rowIndex++;
            }

            // Garis bawah tabel
            using var penGrid = new Pen(ColorBorder, 0.5f);
            g.DrawLine(penGrid, x0, y, x0 + pageWidth, y);
            y += 12;

            // ── 5. SUMMARY (hanya halaman terakhir) ──────────────────────────
            bool isLastPage = (_rowIndex >= _dt.Rows.Count);
            if (isLastPage)
            {
                DrawSummary(g, x0, y, pageWidth);
                y += 60;
            }

            // ── 6. FOOTER ─────────────────────────────────────────────────────
            DrawFooter(g, page, isLastPage);

            // Tentukan apakah masih ada halaman
            e.HasMorePages = !isLastPage;
            _morePages     = !isLastPage;
        }

        // ── Helper: gambar header tabel ───────────────────────────────────────
        private void DrawTableHeader(Graphics g, int x0, int y, int pageWidth)
        {
            using var bgBrush = new SolidBrush(ColorAccent);
            g.FillRectangle(bgBrush, x0, y, pageWidth, 28);

            using var brText = new SolidBrush(Color.White);
            int cx = x0 + 4;
            for (int i = 0; i < _colHeaders.Length; i++)
            {
                var rect = new RectangleF(cx, y + 6, _colWidths[i] - 6, 20);
                g.DrawString(_colHeaders[i], FntHeader, brText, rect,
                    new StringFormat { Alignment = i >= 4 ? StringAlignment.Far : StringAlignment.Near,
                                       LineAlignment = StringAlignment.Center });
                cx += _colWidths[i];
            }
        }

        // ── Helper: gambar satu baris data ────────────────────────────────────
        private void DrawTableRow(Graphics g, int x0, int y, int pageWidth,
                                  DataRow row, bool alt, int rowH)
        {
            // Latar belakang zebra
            if (alt)
            {
                using var altBrush = new SolidBrush(ColorRowAlt);
                g.FillRectangle(altBrush, x0, y, pageWidth, rowH);
            }

            string id      = row["Id"]?.ToString()       ?? "";
            string waktu   = "";
            if (row["Waktu"] != DBNull.Value)
                waktu = Convert.ToDateTime(row["Waktu"]).ToString("dd/MM/yy HH:mm");
            string kasir   = row["Kasir"]?.ToString()    ?? "";
            string jml     = row["JumlahItem"]?.ToString() ?? "";
            string total   = "";
            if (row["Total"] != DBNull.Value)
                total = AppData.FormatRupiah(Convert.ToDecimal(row["Total"]));
            string status  = row["Status"]?.ToString()   ?? "";

            string[] vals = { id, waktu, kasir, jml, total, status };
            int cx = x0 + 4;

            for (int i = 0; i < vals.Length; i++)
            {
                // Warna khusus kolom status
                Brush brCell;
                Font  fnt = FntBody;
                if (i == 5) // Status
                {
                    bool ok = (status == "Berhasil");
                    brCell = new SolidBrush(ok ? ColorSuccess : ColorDanger);
                    fnt    = FntBodyBold;
                }
                else if (i == 0) // ID — bold
                {
                    brCell = new SolidBrush(ColorAccent);
                    fnt    = FntBodyBold;
                }
                else
                {
                    brCell = new SolidBrush(Color.FromArgb(40, 40, 40));
                }

                var rect = new RectangleF(cx, y + 3, _colWidths[i] - 6, rowH - 4);
                g.DrawString(vals[i], fnt, brCell, rect,
                    new StringFormat { Alignment = i >= 4 ? StringAlignment.Far : StringAlignment.Near,
                                       LineAlignment = StringAlignment.Center,
                                       Trimming     = StringTrimming.EllipsisCharacter });

                // Dispose brush kecuali yang statis
                if (i == 0 || i == 5) brCell.Dispose();

                cx += _colWidths[i];
            }

            // Garis bawah baris
            using var penLine = new Pen(Color.FromArgb(230, 225, 220), 0.5f);
            g.DrawLine(penLine, x0, y + rowH - 1, x0 + pageWidth, y + rowH - 1);
        }

        // ── Helper: ringkasan di akhir laporan ────────────────────────────────
        private void DrawSummary(Graphics g, int x0, int y, int pageWidth)
        {
            // Hitung total
            decimal grandTotal     = 0;
            int     countBerhasil  = 0;
            int     countBatal     = 0;

            foreach (DataRow row in _dt.Rows)
            {
                string status = row["Status"]?.ToString() ?? "";
                if (status == "Berhasil")
                {
                    countBerhasil++;
                    if (row["Total"] != DBNull.Value)
                        grandTotal += Convert.ToDecimal(row["Total"]);
                }
                else
                {
                    countBatal++;
                }
            }

            // Box summary
            int boxW = 300;
            int boxX = x0 + pageWidth - boxW;
            int boxY = y;

            using var boxBrush = new SolidBrush(ColorHeaderBg);
            using var penBox   = new Pen(ColorBorder, 1);
            g.FillRectangle(boxBrush, boxX, boxY, boxW, 50);
            g.DrawRectangle(penBox, boxX, boxY, boxW, 50);

            using var brLabel = new SolidBrush(Color.FromArgb(100, 100, 100));
            using var brValue = new SolidBrush(Color.FromArgb(26, 26, 26));
            using var brGrand = new SolidBrush(ColorAccent);

            // Baris 1: transaksi berhasil & batal
            g.DrawString($"Berhasil: {countBerhasil}  |  Batal: {countBatal}", FntBody, brLabel, boxX + 10, boxY + 8);

            // Baris 2: grand total
            string grandStr = "Grand Total: " + AppData.FormatRupiah(grandTotal);
            g.DrawString(grandStr, FntBodyBold, brGrand,
                new RectangleF(boxX + 10, boxY + 28, boxW - 20, 18),
                new StringFormat { Alignment = StringAlignment.Near });

            // Label "RINGKASAN" di kiri bawah
            using var brSectionLabel = new SolidBrush(Color.FromArgb(26, 26, 26));
            g.DrawString("RINGKASAN LAPORAN", FntSection, brSectionLabel, x0, boxY + 8);
            g.DrawString($"Total {_dt.Rows.Count} transaksi tercatat", FntBody, brLabel, x0, boxY + 28);
        }

        // ── Helper: footer tiap halaman ───────────────────────────────────────
        private static void DrawFooter(Graphics g, Rectangle page, bool isLast)
        {
            int y = page.Bottom - 30;
            using var penLine = new Pen(ColorBorder, 0.5f);
            g.DrawLine(penLine, page.Left, y, page.Right, y);
            y += 6;

            using var brFooter = new SolidBrush(Color.FromArgb(150, 150, 150));
            g.DrawString("Laporan ini dicetak secara otomatis oleh sistem Mie Permana.",
                FntFooter, brFooter, page.Left, y);

            string pageInfo = "Halaman " + (isLast ? "terakhir" : "...");
            SizeF sz = g.MeasureString(pageInfo, FntFooter);
            g.DrawString(pageInfo, FntFooter, brFooter, page.Right - sz.Width, y);
        }
    }
}
