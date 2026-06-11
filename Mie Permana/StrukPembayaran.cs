using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Mie_Permana
{
    // Deskripsi:
    // Crystal Report — struk/nota pembayaran (format thermal 80mm).
    
    public class StrukPembayaran
    {
        private readonly List<DetailTransaksi> _items;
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
            List<DetailTransaksi> items, string trxId, DateTime waktu, string kasir, decimal total,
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

        // Muat data struk dari database.
        public static StrukPembayaran MuatDariDatabase(string transaksiId, int? bayar = null, int? kembalian = null)
        {
            if (!DatabaseHelper.BisaCetakStruk(transaksiId, out string pesan))
                throw new InvalidOperationException(pesan);

            Transaksi? header = DatabaseHelper.AmbilHeaderStruk(transaksiId)
                ?? throw new InvalidOperationException("Transaksi tidak ditemukan: " + transaksiId);

            List<DetailTransaksi> items = DatabaseHelper.AmbilDetailTransaksi(transaksiId);
            if (items.Count == 0)
                throw new InvalidOperationException("Detail transaksi kosong.");

            return new StrukPembayaran(
                items,
                transaksiId,
                header.Waktu,
                header.NamaKasir,
                header.Total,
                AppData.NamaToko,
                AppData.AlamatToko,
                AppData.TeleponToko,
                bayar,
                kembalian);
        }

        // Menampilkan window pratinjau struk pembayaran (Preview Dialog)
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

        // Membuat objek PrintDocument untuk mengatur layout ukuran kertas Receipt 80mm
        private PrintDocument BuatPrintDocument()
        {
            var doc = new PrintDocument();
            doc.DocumentName = "Struk " + _trxId;
            doc.DefaultPageSettings.PaperSize = new PaperSize("Receipt80", 315, 1200);
            doc.DefaultPageSettings.Margins = new Margins(MarginH, MarginH, 10, 10);
            doc.PrintPage += OnPrintPage;
            return doc;
        }

        // Event handler cetak halaman struk (mengatur urutan rendering header, item, total, dan footer)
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

            while (_itemIndex < _items.Count && y + rowH < maxY)
            {
                DetailTransaksi row = _items[_itemIndex];
                GambarBarisItem(g, x, y, w, row, rowH);
                y += rowH;
                _itemIndex++;
            }

            bool selesai = _itemIndex >= _items.Count;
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

        // Menggambar header struk belanja (Nama Toko, Alamat, Telepon, Garis Batas)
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

        // Menggambar informasi meta transaksi (No. Transaksi, Tanggal/Waktu, Nama Kasir)
        private int GambarInfoTransaksi(Graphics g, int x, int y, int w)
        {
            TulisBarisLabel(g, x, ref y, w, "No. Transaksi", _trxId);
            TulisBarisLabel(g, x, ref y, w, "Waktu", _waktu.ToString("dd/MM/yyyy HH:mm"));
            TulisBarisLabel(g, x, ref y, w, "Kasir", _kasir);
            y += 6;
            return y;
        }

        // Menggambar background header tabel kolom item (Item, Qty, Subtotal)
        private static int GambarHeaderItem(Graphics g, int x, int y, int w)
        {
            using var bg = new SolidBrush(Color.FromArgb(245, 240, 235));
            g.FillRectangle(bg, x, y, w, 20);
            g.DrawString("Item", FntBodyBold, Brushes.Black, x + 2, y + 3);
            g.DrawString("Qty", FntBodyBold, Brushes.Black, x + w - 130, y + 3);
            g.DrawString("Subtotal", FntBodyBold, Brushes.Black, x + w - 58, y + 3);
            return y + 22;
        }

        // Menggambar baris produk/item pesanan pelanggan
        private static void GambarBarisItem(Graphics g, int x, int y, int w, DetailTransaksi row, int rowH)
        {
            string nama = row.NamaProduk;
            int qty = row.Jumlah;
            int sub = row.Subtotal;

            if (nama.Length > 22) nama = nama.Substring(0, 20) + "..";

            g.DrawString(nama, FntBody, Brushes.Black, x + 2, y + 2);
            g.DrawString(qty.ToString(), FntBody, Brushes.Black, x + w - 128, y + 2);
            g.DrawString(AppData.FormatRupiah(sub), FntBody, Brushes.Black, x + w - 56, y + 2);
        }

        // Menggambar data ringkasan total biaya, pembayaran tunai, dan nominal kembalian
        private int GambarRingkasan(Graphics g, int x, int y, int w)
        {
            TulisBarisLabel(g, x, ref y, w, "TOTAL", AppData.FormatRupiah(_total), bold: true);

            if (_bayar.HasValue)
                TulisBarisLabel(g, x, ref y, w, "Bayar", AppData.FormatRupiah(_bayar.Value));
            if (_kembalian.HasValue)
                TulisBarisLabel(g, x, ref y, w, "Kembalian", AppData.FormatRupiah(_kembalian.Value), bold: true);

            return y + 4;
        }

        // Menggambar pesan penutup struk belanja dan tanggal cetak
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

        // Method utilitas pembantu untuk membagi string label dan nilai secara rata kiri-kanan (alignment)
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
