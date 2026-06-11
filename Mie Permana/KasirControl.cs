using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq; // Wajib untuk integrasi LINQ
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mie_Permana
{
    // Form POS (Point of Sale) - tempat kasir memilih menu, isi keranjang, dan proses bayar
    public partial class KasirControl : Form
    {
        // List keranjang belanja - isi sementara selama kasir belum checkout
        private readonly List<ItemKeranjangDB> _keranjang = new List<ItemKeranjangDB>();

        private string _kategoriAktif = "Semua";
        private List<Produk> _dtProduk = new List<Produk>();

        private readonly string[] _arrKategori = { "Semua", "Makanan", "Minuman", "Tambahan" };
        private int _lastGridMenuWidth = 0;

        // Konstruktor untuk class KasirControl
        public KasirControl()
        {
            InitializeComponent();
            Resize += (_, _) => AturLayout();
            Load += (_, _) => AturLayout();
            pnlKiri.Paint += FormLayoutHelper.PaintBentukCard;
            pnlKanan.Paint += FormLayoutHelper.PaintBentukCard;
            pnlKiri.Resize += (s, e) => pnlKiri.Invalidate();
            pnlKanan.Resize += (s, e) => pnlKanan.Invalidate();
            MuatProdukDariDB();
            TampilkanKategori();
            TampilkanGridMenu();
        }

        // Method untuk melakukan operasi AturLayout
        private void AturLayout()
        {
            if (this.WindowState == FormWindowState.Minimized || 
                (this.MdiParent != null && this.MdiParent.WindowState == FormWindowState.Minimized) ||
                this.ClientSize.Width <= 100 || this.ClientSize.Height <= 100)
            {
                return;
            }
            FormLayoutHelper.AturJudul(lblJ, lblS);
            FormLayoutHelper.LetakkanDuaKolom(pnlKiri, pnlKanan, this, 336, FormLayoutHelper.GetContentTop(lblS));

            int innerH = Math.Max(200, pnlKiri.Height - 110);
            int newWidth = Math.Max(200, pnlKiri.Width - 24);
            pnlGridMenu.SetBounds(12, 98, newWidth, innerH);
            txtCariMenu.Width = Math.Max(200, pnlKiri.Width - 24);
            pnlKategori.Width = Math.Max(200, pnlKiri.Width - 24);

            pnlItemKeranjang.SetBounds(0, 46, pnlKanan.Width, Math.Max(120, pnlKanan.Height - 226));
            pnlFooter.SetBounds(0, pnlKanan.Height - 180, pnlKanan.Width, 180);

            int footerW = Math.Max(200, pnlFooter.Width - 28);
            btnBayar.Width = footerW;
            garisT.Width = footerW;
            lblSubtotal.SetBounds(pnlFooter.Width - 14 - 162, 12, 162, 22);
            lblTotal.SetBounds(pnlFooter.Width - 14 - 162, 66, 162, 28);

            if (newWidth != _lastGridMenuWidth)
            {
                _lastGridMenuWidth = newWidth;
                TampilkanGridMenu();
            }
        }

        // Method untuk melakukan operasi MuatProdukDariDB
        private void MuatProdukDariDB()
        {
            try
            {
                _dtProduk = DatabaseHelper.AmbilSemuaProduk();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ambil data produk:\n" + ex.Message, "Error");
            }
        }

        // Method untuk melakukan operasi TampilkanKategori
        private void TampilkanKategori()
        {
            pnlKategori.Controls.Clear();
            int x = 0;

            for (int i = 0; i < _arrKategori.Length; i++)
            {
                string kat = _arrKategori[i];
                bool aktif = (kat == _kategoriAktif);

                var btn = new Button();
                btn.Text = kat;
                btn.Location = new Point(x, 0);
                btn.Size = new Size(kat.Length * 10 + 24, 30);
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = aktif ? Color.FromArgb(232, 71, 10) : Color.White;
                btn.ForeColor = aktif ? Color.White : Color.FromArgb(85, 85, 85);
                btn.Font = new Font("Segoe UI", 9F, aktif ? FontStyle.Bold : FontStyle.Regular);
                btn.FlatAppearance.BorderColor = aktif ? Color.FromArgb(232, 71, 10) : Color.FromArgb(220, 215, 210);
                btn.FlatAppearance.BorderSize = 1;
                btn.Cursor = Cursors.Hand;
                btn.Tag = kat;

                btn.Click += (s, e) =>
                {
                    if (s is Button b && b.Tag is string k)
                    {
                        _kategoriAktif = k;
                        TampilkanKategori();
                        TampilkanGridMenu();
                    }
                };
                pnlKategori.Controls.Add(btn);
                x += btn.Width + 8;
            }
        }

        // Menangani event untuk kotak teks CariMenu_TextChanged
        private void txtCariMenu_TextChanged(object sender, EventArgs e)
        {
            TampilkanGridMenu();
        }

        // Method untuk melakukan operasi TampilkanGridMenu
        private void TampilkanGridMenu()
        {
            pnlGridMenu.Controls.Clear();
            int cw = 176, ch = 148, gx = 10, gy = 10, idx = 0;
            int cols = Math.Max(1, (pnlGridMenu.Width - 12) / (cw + gx));
            string cari = txtCariMenu.Text.Trim().ToLower();

            // === LINQ: Filter + Sort (OrderBy nama produk A-Z) ===
            var menuTerfilter = _dtProduk
                .Where(row =>
                    (_kategoriAktif == "Semua" || row.Kategori == _kategoriAktif) &&
                    (string.IsNullOrEmpty(cari) || row.NamaProduk.ToLower().Contains(cari)))
                .OrderBy(row => row.NamaProduk)
                .ThenBy(row => row.Harga)
                .ToList();

            // Render UI menggunakan hasil filter dari LINQ
            foreach (var row in menuTerfilter)
            {
                string nama = row.NamaProduk;
                int id = row.Id;
                int harga = row.Harga;
                int stok = row.Stok;

                int captureId = id;
                int captureHarga = harga;
                string captureNama = nama;

                var card = new Panel();
                card.Location = new Point((idx % cols) * (cw + gx), (idx / cols) * (ch + gy));
                card.Size = new Size(cw, ch);
                card.BackColor = Color.FromArgb(245, 240, 235);
                card.Cursor = Cursors.Hand;
                card.Tag = captureId;
                card.Paint += FormLayoutHelper.PaintBentukCard;
                card.Click += (s, e) => TambahKeranjang(captureId, captureNama, captureHarga, stok);

                var lblInisial = new Label();
                lblInisial.Text = nama.Length > 0 ? nama[0].ToString() : "?";
                lblInisial.Location = new Point(8, 8);
                lblInisial.Size = new Size(160, 58);
                lblInisial.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
                lblInisial.BackColor = Color.FromArgb(254, 240, 234);
                lblInisial.ForeColor = Color.FromArgb(232, 71, 10);
                lblInisial.TextAlign = ContentAlignment.MiddleCenter;
                lblInisial.Cursor = Cursors.Hand;
                lblInisial.Click += (s, e) => TambahKeranjang(captureId, captureNama, captureHarga, stok);

                string dispNama = nama.Length > 18 ? nama.Substring(0, 18) + ".." : nama;
                var lblNama = new Label();
                lblNama.Text = dispNama;
                lblNama.Location = new Point(8, 72);
                lblNama.Size = new Size(160, 18);
                lblNama.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                lblNama.ForeColor = Color.FromArgb(26, 26, 26);
                lblNama.BackColor = Color.FromArgb(245, 240, 235);
                lblNama.Cursor = Cursors.Hand;
                lblNama.Click += (s, e) => TambahKeranjang(captureId, captureNama, captureHarga, stok);

                var lblStok = new Label();
                lblStok.Text = "Stok: " + stok;
                lblStok.Location = new Point(8, 92);
                lblStok.Size = new Size(160, 16);
                lblStok.Font = new Font("Segoe UI", 8.5F);
                lblStok.ForeColor = Color.FromArgb(136, 136, 136);
                lblStok.BackColor = Color.FromArgb(245, 240, 235);

                var lblHarga = new Label();
                lblHarga.Text = AppData.FormatRupiah(harga);
                lblHarga.Location = new Point(8, 112);
                lblHarga.Size = new Size(160, 18);
                lblHarga.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                lblHarga.ForeColor = Color.FromArgb(26, 26, 26);
                lblHarga.BackColor = Color.FromArgb(245, 240, 235);
                lblHarga.Cursor = Cursors.Hand;
                lblHarga.Click += (s, e) => TambahKeranjang(captureId, captureNama, captureHarga, stok);

                card.Controls.Add(lblInisial);
                card.Controls.Add(lblNama);
                card.Controls.Add(lblStok);
                card.Controls.Add(lblHarga);
                pnlGridMenu.Controls.Add(card);
                idx++;
            }
        }

        // Method untuk melakukan operasi TambahKeranjang
        private void TambahKeranjang(int produkId, string nama, int harga, int stokMax)
        {
            // === INTEGRASI LINQ 2: Mencari item di dalam list keranjang ===
            // Mengganti proses for-loop manual dengan FirstOrDefault
            var itemExist = _keranjang.FirstOrDefault(k => k.ProdukId == produkId);

            if (itemExist != null)
            {
                // Jika barang sudah ada di keranjang, cek stok lalu tambahkan jumlahnya
                if (itemExist.Jumlah >= stokMax)
                {
                    MessageBox.Show("Stok tidak mencukupi!", "Info");
                    return;
                }
                itemExist.Jumlah++;
            }
            else
            {
                // Jika barang belum ada, masukkan item baru
                if (stokMax <= 0)
                {
                    MessageBox.Show("Stok habis!", "Info");
                    return;
                }
                _keranjang.Add(new ItemKeranjangDB
                {
                    ProdukId = produkId,
                    Nama = nama,
                    Harga = harga,
                    Jumlah = 1
                });
            }

            TampilkanKeranjang();
        }

        // Method untuk melakukan operasi UbahJumlah
        private void UbahJumlah(int produkId, int delta)
        {
            // === INTEGRASI LINQ 3: Mencari item spesifik untuk diubah jumlahnya ===
            var item = _keranjang.FirstOrDefault(k => k.ProdukId == produkId);

            if (item != null)
            {
                item.Jumlah += delta;
                if (item.Jumlah <= 0)
                {
                    _keranjang.Remove(item); // Langsung hapus objeknya jika <= 0
                }
            }
            TampilkanKeranjang();
        }

        // Method untuk melakukan operasi TampilkanKeranjang
        private void TampilkanKeranjang()
        {
            pnlItemKeranjang.Controls.Clear();

            if (_keranjang.Count == 0)
            {
                pnlItemKeranjang.Controls.Add(new Label
                {
                    Text = "Keranjang kosong.\nSilakan pilih menu.",
                    Location = new Point(30, 100),
                    Size = new Size(276, 40),
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.FromArgb(136, 136, 136),
                    BackColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter
                });
                btnBayar.Enabled = false;
                lblSubtotal.Text = "Rp 0";
                lblTotal.Text = "Rp 0";
                return;
            }

            int y = 8;

            foreach (var item in _keranjang)
            {
                int capturePid = item.ProdukId;

                var baris = new Panel();
                baris.Location = new Point(8, y);
                baris.Size = new Size(320, 52);
                baris.BackColor = Color.FromArgb(250, 248, 245);
                baris.Paint += FormLayoutHelper.PaintBentukCard;

                baris.Controls.Add(new Label
                {
                    Text = item.Nama,
                    Location = new Point(8, 6),
                    Size = new Size(180, 18),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(26, 26, 26),
                    BackColor = Color.FromArgb(250, 248, 245)
                });

                baris.Controls.Add(new Label
                {
                    Text = AppData.FormatRupiah(item.Harga),
                    Location = new Point(8, 28),
                    Size = new Size(140, 16),
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(136, 136, 136),
                    BackColor = Color.FromArgb(250, 248, 245)
                });

                var bm = new Button
                {
                    Text = "-",
                    Location = new Point(188, 12),
                    Size = new Size(28, 28),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                bm.FlatAppearance.BorderColor = Color.FromArgb(220, 215, 210);
                bm.Click += (s, e) => UbahJumlah(capturePid, -1);

                baris.Controls.Add(new Label
                {
                    Text = item.Jumlah.ToString(),
                    Location = new Point(220, 14),
                    Size = new Size(40, 22),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(26, 26, 26),
                    BackColor = Color.FromArgb(250, 248, 245),
                    TextAlign = ContentAlignment.MiddleCenter
                });

                var bp = new Button
                {
                    Text = "+",
                    Location = new Point(264, 12),
                    Size = new Size(28, 28),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                bp.FlatAppearance.BorderColor = Color.FromArgb(220, 215, 210);
                bp.Click += (s, e) => UbahJumlah(capturePid, +1);

                baris.Controls.Add(bm);
                baris.Controls.Add(bp);
                pnlItemKeranjang.Controls.Add(baris);
                y += 58;
            }

            // === INTEGRASI LINQ 4: Perhitungan Total Harga ===
            // Tidak perlu lagi menambah variabel bantuan (totalSemua += subtotal) di dalam loop UI
            int totalSemua = _keranjang.Sum(k => k.Harga * k.Jumlah);

            lblSubtotal.Text = AppData.FormatRupiah(totalSemua);
            lblTotal.Text = AppData.FormatRupiah(totalSemua);
            btnBayar.Enabled = true;
        }

        // Menangani event untuk tombol Bayar_Click
        private void btnBayar_Click(object sender, EventArgs e)
        {
            ProsesPayment();
        }

        // Method untuk melakukan operasi ProsesPayment
        private void ProsesPayment()
        {
            // === INTEGRASI LINQ 5: Perhitungan Total dan Jumlah Keseluruhan ===
            // Otomatis menjumlahkan property menggunakan expression
            int total = _keranjang.Sum(k => k.Harga * k.Jumlah);
            int jmlItem = _keranjang.Sum(k => k.Jumlah);

            string input = TampilkanInputDialog(
                "Total: " + AppData.FormatRupiah(total) + "\nMasukkan jumlah uang bayar:",
                "Proses Pembayaran", total.ToString());

            if (string.IsNullOrEmpty(input)) return;

            if (!int.TryParse(input, out int bayar) || bayar < total)
            {
                MessageBox.Show("Jumlah bayar tidak mencukupi!",
                    "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string trxId = DatabaseHelper.GenerateIdTrx();
                bool berhasil = DatabaseHelper.SimpanTransaksi(
                    trxId, AppData.PenggunaId, total, jmlItem, _keranjang);

                if (berhasil)
                {
                    int kembalian = bayar - total;
                    MessageBox.Show(
                        "Transaksi " + trxId + " berhasil!\nKembalian: " + AppData.FormatRupiah(kembalian) +
                        "\n\nStruk pembayaran akan ditampilkan.",
                        "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _keranjang.Clear();
                    MuatProdukDariDB();
                    TampilkanKeranjang();
                    TampilkanGridMenu();

                    // Refresh dashboard jika sedang terbuka
                    var frmUtama = Application.OpenForms.Cast<Form>().OfType<utama>().FirstOrDefault();
                    if (frmUtama != null)
                    {
                        frmUtama.MuatStatistik();
                    }

                    try
                    {
                        CrystalReportService.CetakStruk(trxId, bayar, kembalian, PemilikDialog());
                    }
                    catch (Exception exStruk)
                    {
                        MessageBox.Show("Transaksi tersimpan, tetapi struk gagal dibuka:\n" + exStruk.Message,
                            "Struk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Gagal menyimpan transaksi!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error simpan transaksi:\n" + ex.Message, "Error");
            }
        }

        private IWin32Window PemilikDialog() => MdiParent ?? FindForm() ?? this;

        private string TampilkanInputDialog(string prompt, string judul, string defaultVal)
        {
            using var dlg = new Form();
            dlg.Text = judul;
            dlg.ClientSize = new Size(400, 175);
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false;
            dlg.MinimizeBox = false;
            dlg.BackColor = Color.White;
            dlg.Font = new Font("Segoe UI", 9.5F);

            var lbl = new Label { 
                Text = prompt, 
                Location = new Point(20, 20), 
                Size = new Size(360, 44), 
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(40, 40, 40)
            };
            
            var txt = new TextBox { 
                Location = new Point(20, 74), 
                Size = new Size(360, 25), 
                Font = new Font("Segoe UI", 10.5F), 
                BorderStyle = BorderStyle.FixedSingle, 
                Text = defaultVal 
            };
            txt.GotFocus += (s, e) => txt.SelectAll();

            var bOk = new Button { 
                Text = "OK", 
                Location = new Point(190, 117), 
                Size = new Size(90, 36), 
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), 
                BackColor = Color.FromArgb(232, 71, 10), 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat, 
                DialogResult = DialogResult.OK,
                Cursor = Cursors.Hand
            };
            bOk.FlatAppearance.BorderSize = 0;

            var bCancel = new Button { 
                Text = "Batal", 
                Location = new Point(290, 117), 
                Size = new Size(90, 36), 
                Font = new Font("Segoe UI", 9.5F), 
                FlatStyle = FlatStyle.Flat, 
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            bCancel.FlatAppearance.BorderColor = Color.FromArgb(220, 215, 210);

            dlg.Controls.Add(lbl); 
            dlg.Controls.Add(txt); 
            dlg.Controls.Add(bOk); 
            dlg.Controls.Add(bCancel);
            dlg.AcceptButton = bOk;
            dlg.CancelButton = bCancel;

            return dlg.ShowDialog() == DialogResult.OK ? txt.Text : string.Empty;
        }
    }
}
