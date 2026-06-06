using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Mie_Permana
{
    /// <summary>
    /// Crystal Report — struk/nota pembayaran (format thermal 80mm).
    /// </summary>
    public class StrukPembayaran
    {
        private readonly DataTable _items;
        private readonly string _trxId;
        private readonly DateTime _waktu;
        private readonly string _kasir;
        private readonly decimal _total;
        private readonly string _namaToko;
        private readonly string _alamatToko;
        private readonly string _teleponToko;
        private readonly int? _bayar;
        private readonly int? _kembalian;

        private int _itemIndex;

        private static readonly Font FntToko    = new Font("Segoe UI", 11, FontStyle.Bold);
        private static readonly Font FntJudul   = new Font("Segoe UI", 9, FontStyle.Bold);
        private static readonly Font FntBody      = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        private static readonly Font FntBodyBold  = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        private static readonly Font FntKecil     = new Font("Segoe UI", 7.5f, FontStyle.Regular);
        private static readonly Color ColorAccent = Color.FromArgb(232, 71, 10);

        private const int MarginH = 12;

        private StrukPembayaran(
            DataTable items, string trxId, DateTime waktu, string kasir, decimal total,
            string namaToko, string alamatToko, string teleponToko,
            int? bayar, int? kembalian)
        {
            _items       = items;
            _trxId       = trxId;
            _waktu       = waktu;
            _kasir       = kasir;
            _total       = total;
            _namaToko    = namaToko;
            _alamatToko  = alamatToko;
            _teleponToko = teleponToko;
            _bayar       = bayar;
            _kembalian   = kembalian;
        }

        /// <summary>Muat data struk dari database.</summary>
        public static StrukPembayaran MuatDariDatabase(string transaksiId, int? bayar = null, int? kembalian = null)
        {
            if (!DatabaseHelper.BisaCetakStruk(transaksiId, out string pesan))
                throw new InvalidOperationException(pesan);

            DataRow? header = DatabaseHelper.AmbilHeaderStruk(transaksiId)
                ?? throw new InvalidOperationException("Transaksi tidak ditemukan: " + transaksiId);

            DataTable items = DatabaseHelper.AmbilDetailTransaksi(transaksiId);
            if (items.Rows.Count == 0)
                throw new InvalidOperationException("Detail transaksi kosong.");

            return new StrukPembayaran(
                items,
                transaksiId,
                Convert.ToDateTime(header["Waktu"]),
                header["Kasir"]?.ToString() ?? "-",
                Convert.ToDecimal(header["Total"]),
                header["NamaToko"]?.ToString() ?? AppData.NamaToko,
                header["Alamat"]?.ToString() ?? AppData.AlamatToko,
                header["Telepon"]?.ToString() ?? AppData.TeleponToko,
                bayar,
                kembalian);
        }

        public void TampilkanCrystalReport(IWin32Window? owner = null)
        {
            _itemIndex = 0;
            PrintDocument doc = BuatPrintDocument();
            using var frm = new FrmCrystalReportPreview(doc, _namaToko, "Crystal Report — Struk Pembayaran");

            if (owner != null)
                frm.ShowDialog(owner);
            else
                frm.ShowDialog();
        }

        private PrintDocument BuatPrintDocument()
        {
            var doc = new PrintDocument();
            doc.DocumentName = "Struk " + _trxId;
            doc.DefaultPageSettings.PaperSize = new PaperSize("Receipt80", 315, 1200);
            doc.DefaultPageSettings.Margins = new Margins(MarginH, MarginH, 10, 10);
            doc.PrintPage += OnPrintPage;
            return doc;
        }

        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics!;
            int x = e.MarginBounds.Left;
            int w = e.MarginBounds.Width;
            int y = e.MarginBounds.Top;

            if (_itemIndex == 0)
            {
                y = GambarHeader(g, x, y, w);
                y = GambarInfoTransaksi(g, x, y, w);
                y = GambarHeaderItem(g, x, y, w);
            }

            int rowH = 18;
            int maxY = e.MarginBounds.Bottom - 120;

            while (_itemIndex < _items.Rows.Count && y + rowH < maxY)
            {
                DataRow row = _items.Rows[_itemIndex];
                GambarBarisItem(g, x, y, w, row, rowH);
                y += rowH;
                _itemIndex++;
            }

            bool selesai = _itemIndex >= _items.Rows.Count;
            if (selesai)
            {
                using var pen = new Pen(Color.LightGray, 0.5f);
                g.DrawLine(pen, x, y, x + w, y);
                y += 8;
                y = GambarRingkasan(g, x, y, w);
                y = GambarFooter(g, x, y, w);
            }

            e.HasMorePages = !selesai;
        }

        private int GambarHeader(Graphics g, int x, int y, int w)
        {
            using var br = new SolidBrush(ColorAccent);
            var sf = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(_namaToko, FntToko, br, new RectangleF(x, y, w, 24), sf);
            y += 26;

            using var brSub = new SolidBrush(Color.FromArgb(90, 90, 90));
            g.DrawString(_alamatToko, FntKecil, brSub, new RectangleF(x, y, w, 14), sf);
            y += 14;
            g.DrawString("Telp: " + _teleponToko, FntKecil, brSub, new RectangleF(x, y, w, 14), sf);
            y += 16;

            using var pen = new Pen(ColorAccent, 2);
            g.DrawLine(pen, x, y, x + w, y);
            y += 10;

            g.DrawString("STRUK PEMBAYARAN", FntJudul, Brushes.Black, new RectangleF(x, y, w, 18), sf);
            y += 22;
            return y;
        }

        private int GambarInfoTransaksi(Graphics g, int x, int y, int w)
        {
            TulisBarisLabel(g, x, ref y, w, "No. Transaksi", _trxId);
            TulisBarisLabel(g, x, ref y, w, "Waktu", _waktu.ToString("dd/MM/yyyy HH:mm"));
            TulisBarisLabel(g, x, ref y, w, "Kasir", _kasir);
            y += 6;
            return y;
        }

        private static int GambarHeaderItem(Graphics g, int x, int y, int w)
        {
            using var bg = new SolidBrush(Color.FromArgb(245, 240, 235));
            g.FillRectangle(bg, x, y, w, 20);
            g.DrawString("Item", FntBodyBold, Brushes.Black, x + 2, y + 3);
            g.DrawString("Qty", FntBodyBold, Brushes.Black, x + w - 130, y + 3);
            g.DrawString("Subtotal", FntBodyBold, Brushes.Black, x + w - 58, y + 3);
            return y + 22;
        }

        private static void GambarBarisItem(Graphics g, int x, int y, int w, DataRow row, int rowH)
        {
            string nama = row["NamaProduk"]?.ToString() ?? "";
            int qty = Convert.ToInt32(row["Jumlah"]);
            int sub = row["Subtotal"] != DBNull.Value
                ? Convert.ToInt32(row["Subtotal"])
                : qty * Convert.ToInt32(row["HargaSatuan"]);

            if (nama.Length > 22) nama = nama.Substring(0, 20) + "..";

            g.DrawString(nama, FntBody, Brushes.Black, x + 2, y + 2);
            g.DrawString(qty.ToString(), FntBody, Brushes.Black, x + w - 128, y + 2);
            g.DrawString(AppData.FormatRupiah(sub), FntBody, Brushes.Black, x + w - 56, y + 2);
        }

        private int GambarRingkasan(Graphics g, int x, int y, int w)
        {
            TulisBarisLabel(g, x, ref y, w, "TOTAL", AppData.FormatRupiah(_total), bold: true);

            if (_bayar.HasValue)
                TulisBarisLabel(g, x, ref y, w, "Bayar", AppData.FormatRupiah(_bayar.Value));
            if (_kembalian.HasValue)
                TulisBarisLabel(g, x, ref y, w, "Kembalian", AppData.FormatRupiah(_kembalian.Value), bold: true);

            return y + 4;
        }

        private static int GambarFooter(Graphics g, int x, int y, int w)
        {
            var sf = new StringFormat { Alignment = StringAlignment.Center };
            using var br = new SolidBrush(Color.FromArgb(120, 120, 120));
            g.DrawString("Terima kasih — selamat menikmati!", FntKecil, br, new RectangleF(x, y, w, 14), sf);
            y += 16;
            g.DrawString("Dicetak: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), FntKecil, br,
                new RectangleF(x, y, w, 14), sf);
            return y + 14;
        }

        private static void TulisBarisLabel(Graphics g, int x, ref int y, int w,
            string label, string nilai, bool bold = false)
        {
            Font fnt = bold ? FntBodyBold : FntBody;
            g.DrawString(label, fnt, Brushes.Gray, x, y);
            var sf = new StringFormat { Alignment = StringAlignment.Far };
            g.DrawString(nilai, fnt, Brushes.Black, new RectangleF(x, y, w, 16), sf);
            y += 18;
        }
    }
}
