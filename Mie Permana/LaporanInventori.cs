using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Mie_Permana
{
    // Deskripsi:
    // Crystal Report — laporan inventori stok produk (Header, Detail, Footer, Print Preview).
    
    public class LaporanInventori
    {
        private readonly List<Produk> _dt;
        private readonly string _namaToko;
        private readonly string _alamatToko;
        private readonly string _teleponToko;
        private readonly DateTime _tanggalCetak;
        private readonly string? _filterText;
        
        private int _rowIndex;

        private const int MarginLeft = 60, MarginRight = 60, MarginTop = 50, MarginBottom = 60;
        private readonly int[] _colWidths = { 40, 200, 110, 100, 80, 100 };
        private readonly string[] _colHeaders = { "No", "Nama Produk", "Kategori", "Harga", "Stok", "Status" };

        private static readonly Font FntTitle = new Font("Segoe UI", 16, FontStyle.Bold);
        private static readonly Font FntSubTitle = new Font("Segoe UI", 9, FontStyle.Regular);
        private static readonly Font FntSection = new Font("Segoe UI", 10, FontStyle.Bold);
        private static readonly Font FntHeader = new Font("Segoe UI", 9, FontStyle.Bold);
        private static readonly Font FntBody = new Font("Segoe UI", 9, FontStyle.Regular);
        private static readonly Font FntBodyBold = new Font("Segoe UI", 9, FontStyle.Bold);
        private static readonly Font FntFooter = new Font("Segoe UI", 8, FontStyle.Regular);
        private static readonly Color ColorAccent = Color.FromArgb(232, 71, 10);
        private static readonly Color ColorRowAlt = Color.FromArgb(252, 250, 248);
        private static readonly Color ColorBorder = Color.FromArgb(200, 195, 190);
        private static readonly Color ColorSuccess = Color.FromArgb(22, 163, 74);
        private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);

        public LaporanInventori(List<Produk> dt, string namaToko, string alamatToko, string teleponToko,
            string? filterText = null)
        {
            _dt = dt;
            _namaToko = namaToko;
            _alamatToko = alamatToko;
            _teleponToko = teleponToko;
            _tanggalCetak = DateTime.Now;
            _filterText = filterText;
        }

        // Method untuk melakukan operasi TampilkanCrystalReport
        public void TampilkanCrystalReport(IWin32Window? owner = null)
        {
            _rowIndex = 0;
            PrintDocument doc = BuatPrintDocument();
            using var frm = new FrmCrystalReportPreview(doc, _namaToko, "Crystal Report — Laporan Inventori");
            if (owner != null) frm.ShowDialog(owner);
            else frm.ShowDialog();
        }

        // Method untuk melakukan operasi BuatPrintDocument
        private PrintDocument BuatPrintDocument()
        {
            var doc = new PrintDocument();
            doc.DocumentName = "Crystal Report - Laporan Inventori";
            doc.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
            doc.DefaultPageSettings.Margins = new Margins(MarginLeft, MarginRight, MarginTop, MarginBottom);
            doc.PrintPage += OnPrintPage;
            return doc;
        }

        // Menangani event untuk OnPrintPage
        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics!;
            Rectangle page = e.MarginBounds;
            int pageWidth = page.Width, x0 = page.Left, y = page.Top;
            bool isFirstPage = _rowIndex == 0;

            if (isFirstPage)
            {
                using var penAccent = new Pen(ColorAccent, 4);
                g.DrawLine(penAccent, x0, y, x0 + pageWidth, y);
                y += 10;

                using var brTitle = new SolidBrush(ColorAccent);
                g.DrawString(_namaToko, FntTitle, brTitle, x0, y);
                y += (int)g.MeasureString(_namaToko, FntTitle).Height + 2;

                using var brSub = new SolidBrush(Color.FromArgb(100, 100, 100));
                g.DrawString(_alamatToko + "  |  Telp: " + _teleponToko, FntSubTitle, brSub, x0, y);
                y += 20;
                g.DrawLine(new Pen(ColorBorder, 1), x0, y, x0 + pageWidth, y);
                y += 12;

                g.DrawString("LAPORAN INVENTORI STOK", FntSection, Brushes.Black, x0, y);
                y += 20;

                using var brGray = new SolidBrush(Color.FromArgb(130, 130, 130));
                g.DrawString("Dicetak pada: " + _tanggalCetak.ToString("dddd, dd MMMM yyyy HH:mm"),
                    FntSubTitle, brGray, x0, y);
                g.DrawString("Total " + _dt.Count + " produk", FntSubTitle, brGray, x0 + pageWidth - 120, y);
                y += 22;

                if (!string.IsNullOrWhiteSpace(_filterText))
                {
                    g.DrawString(_filterText, FntSubTitle, brGray, x0, y);
                    y += 18;
                }

                g.DrawLine(new Pen(ColorBorder, 1), x0, y, x0 + pageWidth, y);
                y += 12;
            }
            else
            {
                using var penAccent = new Pen(ColorAccent, 2);
                g.DrawLine(penAccent, x0, y, x0 + pageWidth, y);
                y += 8;
                g.DrawString(_namaToko + " — Laporan Inventori (lanjutan)", FntHeader,
                    new SolidBrush(ColorAccent), x0, y);
                y += 22;
            }

            DrawTableHeader(g, x0, y, pageWidth);
            y += 28;

            int rowH = 22, maxY = page.Bottom - MarginBottom - 60;
            while (_rowIndex < _dt.Count && y + rowH < maxY)
            {
                DrawTableRow(g, x0, y, pageWidth, _dt[_rowIndex], _rowIndex % 2 == 1, rowH);
                y += rowH;
                _rowIndex++;
            }

            g.DrawLine(new Pen(ColorBorder, 0.5f), x0, y, x0 + pageWidth, y);
            y += 12;

            bool isLastPage = _rowIndex >= _dt.Count;
            if (isLastPage) DrawSummary(g, x0, y, pageWidth);
            DrawFooter(g, page, isLastPage);
            e.HasMorePages = !isLastPage;
        }

        // Method untuk melakukan operasi DrawTableHeader
        private void DrawTableHeader(Graphics g, int x0, int y, int pageWidth)
        {
            g.FillRectangle(new SolidBrush(ColorAccent), x0, y, pageWidth, 28);
            int cx = x0 + 4;
            for (int i = 0; i < _colHeaders.Length; i++)
            {
                g.DrawString(_colHeaders[i], FntHeader, Brushes.White,
                    // Method untuk melakukan operasi RectangleF
                    new RectangleF(cx, y + 6, _colWidths[i] - 6, 20),
                    new StringFormat { Alignment = i >= 3 ? StringAlignment.Far : StringAlignment.Near,
                        LineAlignment = StringAlignment.Center });
                cx += _colWidths[i];
            }
        }

        // Method untuk melakukan operasi DrawTableRow
        private void DrawTableRow(Graphics g, int x0, int y, int pageWidth, Produk row, bool alt, int rowH)
        {
            if (alt) g.FillRectangle(new SolidBrush(ColorRowAlt), x0, y, pageWidth, rowH);

            int stok = row.Stok;
            string status = stok < 10 ? "Low Stock" : "In Stock";
            string[] vals = {
                (_rowIndex + 1).ToString(),
                row.NamaProduk,
                row.Kategori,
                AppData.FormatRupiah(row.Harga),
                stok + " unit",
                status
            };

            int cx = x0 + 4;
            for (int i = 0; i < vals.Length; i++)
            {
                Brush br = i == 5
                    ? new SolidBrush(status == "In Stock" ? ColorSuccess : ColorDanger)
                    : Brushes.Black;
                Font fnt = (i == 5 || i == 1) ? FntBodyBold : FntBody;
                g.DrawString(vals[i], fnt, br,
                    // Method untuk melakukan operasi RectangleF
                    new RectangleF(cx, y + 3, _colWidths[i] - 6, rowH - 4),
                    new StringFormat { Alignment = i >= 3 ? StringAlignment.Far : StringAlignment.Near,
                        LineAlignment = StringAlignment.Center,
                        Trimming = StringTrimming.EllipsisCharacter });
                if (i == 5) br.Dispose();
                cx += _colWidths[i];
            }
        }

        // Method untuk melakukan operasi DrawSummary
        private void DrawSummary(Graphics g, int x0, int y, int pageWidth)
        {
            int inStock = 0, lowStock = 0, totalStok = 0;
            foreach (var row in _dt)
            {
                int stok = row.Stok;
                totalStok += stok;
                if (stok < 10) lowStock++; else inStock++;
            }

            int boxW = 280, boxX = x0 + pageWidth - boxW;
            g.FillRectangle(new SolidBrush(Color.FromArgb(245, 240, 235)), boxX, y, boxW, 50);
            g.DrawRectangle(new Pen(ColorBorder, 1), boxX, y, boxW, 50);
            g.DrawString($"In Stock: {inStock}  |  Low Stock: {lowStock}", FntBody,
                new SolidBrush(Color.FromArgb(100, 100, 100)), boxX + 10, y + 8);
            g.DrawString($"Total stok keseluruhan: {totalStok} unit", FntBodyBold,
                new SolidBrush(ColorAccent), boxX + 10, y + 28);
            g.DrawString("RINGKASAN INVENTORI", FntSection, Brushes.Black, x0, y + 8);
        }

        // Method untuk melakukan operasi DrawFooter
        private static void DrawFooter(Graphics g, Rectangle page, bool isLast)
        {
            int y = page.Bottom - 30;
            g.DrawLine(new Pen(ColorBorder, 0.5f), page.Left, y, page.Right, y);
            y += 6;
            using var br = new SolidBrush(Color.FromArgb(150, 150, 150));
            g.DrawString("Laporan inventori dicetak otomatis oleh sistem Mie Permana.", FntFooter, br, page.Left, y);
            string pageInfo = isLast ? "Halaman terakhir" : "Halaman ...";
            SizeF sz = g.MeasureString(pageInfo, FntFooter);
            g.DrawString(pageInfo, FntFooter, br, page.Right - sz.Width, y);
        }
    }
}
