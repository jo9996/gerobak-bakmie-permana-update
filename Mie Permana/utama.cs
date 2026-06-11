using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Mie_Permana
{
    // Form Dashboard - logic saja, semua UI ada di utama.Designer.cs
    public partial class utama : Form
    {
        // Konstruktor untuk class utama
        public utama()
        {
            InitializeComponent();
            this.AutoScroll = true;
            Resize += (_, _) => AturLayout();
            Load += (_, _) => AturLayout();
            
            pnlKartu1.Paint += FormLayoutHelper.PaintBentukCard;
            pnlKartu2.Paint += FormLayoutHelper.PaintBentukCard;
            pnlKartu3.Paint += FormLayoutHelper.PaintBentukCard;
            pnlGrafikWrapper.Paint += FormLayoutHelper.PaintBentukCard;
            pnlTrxWrapper.Paint += FormLayoutHelper.PaintBentukCard;

            pnlKartu1.Resize += (s, e) => pnlKartu1.Invalidate();
            pnlKartu2.Resize += (s, e) => pnlKartu2.Invalidate();
            pnlKartu3.Resize += (s, e) => pnlKartu3.Invalidate();
            pnlGrafikWrapper.Resize += (s, e) => pnlGrafikWrapper.Invalidate();
            pnlTrxWrapper.Resize += (s, e) => pnlTrxWrapper.Invalidate();
            pnlGrafik.Resize += (s, e) => pnlGrafik.Invalidate();

            MuatStatistik();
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

            int top = FormLayoutHelper.GetContentTop(lblS) + 10;
            int gap = 16;
            int availableW = Math.Max(100, ClientSize.Width - FormLayoutHelper.Margin * 2);

            int nextTop;
            if (availableW >= 572)
            {
                // 3 cards side-by-side
                int kartuW = (availableW - gap * 2) / 3;
                pnlKartu1.SetBounds(FormLayoutHelper.Margin, top, kartuW, 100);
                pnlKartu2.SetBounds(FormLayoutHelper.Margin + kartuW + gap, top, kartuW, 100);
                pnlKartu3.SetBounds(FormLayoutHelper.Margin + (kartuW + gap) * 2, top, kartuW, 100);
                nextTop = top + 100 + 20;
            }
            else if (availableW >= 376)
            {
                // 2 cards on first row, 1 card on second row (full width)
                int kartuW = (availableW - gap) / 2;
                pnlKartu1.SetBounds(FormLayoutHelper.Margin, top, kartuW, 100);
                pnlKartu2.SetBounds(FormLayoutHelper.Margin + kartuW + gap, top, kartuW, 100);
                pnlKartu3.SetBounds(FormLayoutHelper.Margin, top + 100 + gap, availableW, 100);
                nextTop = top + 100 + gap + 100 + 20;
            }
            else
            {
                // Stacked vertically (1 card per row)
                pnlKartu1.SetBounds(FormLayoutHelper.Margin, top, availableW, 100);
                pnlKartu2.SetBounds(FormLayoutHelper.Margin, top + 100 + gap, availableW, 100);
                pnlKartu3.SetBounds(FormLayoutHelper.Margin, top + (100 + gap) * 2, availableW, 100);
                nextTop = top + (100 + gap) * 2 + 100 + 20;
            }

            if (availableW >= 600)
            {
                // Side-by-side
                int trxW = Math.Min(360, Math.Max(280, availableW / 3));
                int grafikW = availableW - trxW - gap;
                int panelH = Math.Max(200, ClientSize.Height - nextTop - FormLayoutHelper.Margin);
                
                pnlGrafikWrapper.SetBounds(FormLayoutHelper.Margin, nextTop, grafikW, panelH);
                pnlTrxWrapper.SetBounds(FormLayoutHelper.Margin + grafikW + gap, nextTop, trxW, panelH);
            }
            else
            {
                // Stacked vertically
                int grafikH = 260;
                int trxH = 260;
                pnlGrafikWrapper.SetBounds(FormLayoutHelper.Margin, nextTop, availableW, grafikH);
                pnlTrxWrapper.SetBounds(FormLayoutHelper.Margin, nextTop + grafikH + gap, availableW, trxH);
            }

            pnlGrafik.Size = new Size(Math.Max(200, pnlGrafikWrapper.Width - 28), Math.Max(150, pnlGrafikWrapper.Height - 58));
            pnlListTrx.Size = new Size(Math.Max(200, pnlTrxWrapper.Width - 16), Math.Max(150, pnlTrxWrapper.Height - 54));
        }

        // Query database via DataSet dan update 3 label KPI + list transaksi
        // Menggunakan DataSet berisi 2 DataTable: Ringkasan + StokMenipis
        public void MuatStatistik()
        {
            try
            {
                // Ambil DataSet yang berisi Ringkasan (Table[0]) dan StokMenipis (Table[1])
                DataSet ds = DatabaseHelper.AmbilDataSetDashboard();

                // Baca DataTable "Ringkasan" dari DataSet
                DataTable dtRingkasan = ds.Tables["Ringkasan"]!;
                DataRow baris = dtRingkasan.Rows[0];

                lblTotalPenjualan.Text = AppData.FormatRupiah(Convert.ToDecimal(baris["TotalPenjualan"]));
                lblTotalPesanan.Text = Convert.ToInt32(baris["JumlahTransaksi"]).ToString();
                lblStokMenipis.Text = Convert.ToInt32(baris["StokMenipis"]) + " Item";

                // Hitung tanggal hari Senin di minggu ini
                DateTime today = DateTime.Today;
                int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                DateTime startOfWeek = today.AddDays(-diff).Date;

                // Muat data chart dari database
                AppData.ArrDataChart = DatabaseHelper.AmbilDataChartMingguan(startOfWeek);
                pnlGrafik.Invalidate();

                MuatTransaksiTerakhir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ambil data dashboard:\n" + ex.Message, "Error");
            }
        }

        // Buat label dinamis di pnlListTrx untuk 5 transaksi terbaru
        // Label dibuat runtime karena data berubah setiap saat dari database
        private void MuatTransaksiTerakhir()
        {
            pnlListTrx.Controls.Clear();
            var dt = DatabaseHelper.AmbilSemuaTransaksi();
            int y = 4;
            int batas = Math.Min(5, dt.Count);

            for (int i = 0; i < batas; i++)
            {
                var row = dt[i];
                string id = row.Id;
                DateTime waktu = row.Waktu;
                decimal total = row.Total;
                bool berhasil = row.Status == "Berhasil";

                var itemPanel = new Panel
                {
                    Location = new Point(4, y),
                    Size = new Size(pnlListTrx.Width - 24, 48),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    BackColor = Color.White
                };

                itemPanel.Controls.Add(new Label
                {
                    Text = id,
                    Location = new Point(4, 2),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(26, 26, 26),
                    BackColor = Color.White
                });
                itemPanel.Controls.Add(new Label
                {
                    Text = waktu.ToString("yyyy-MM-dd HH:mm"),
                    Location = new Point(4, 22),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = Color.FromArgb(136, 136, 136),
                    BackColor = Color.White
                });

                int totalWidth = 140;
                itemPanel.Controls.Add(new Label
                {
                    Text = AppData.FormatRupiah(total),
                    Location = new Point(itemPanel.Width - totalWidth - 4, 2),
                    Size = new Size(totalWidth, 20),
                    AutoSize = false,
                    TextAlign = ContentAlignment.TopRight,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = berhasil ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38),
                    BackColor = Color.White
                });

                pnlListTrx.Controls.Add(itemPanel);
                y += 54;
            }
        }

        // Dipanggil otomatis Windows saat pnlGrafik perlu digambar ulang
        private void pnlGrafik_Paint(object sender, PaintEventArgs e)
        {
            GambarGrafik(e.Graphics, pnlGrafik.Width, pnlGrafik.Height);
        }

        // Gambar bar chart 7 hari dengan GDI+ - skala otomatis terhadap nilai tertinggi & ukuran panel
        private static void GambarGrafik(Graphics g, int width, int height)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int kiri = 40;
            int atas = 20;
            int bawah = height - 25; // menyisakan ruang untuk label hari
            int kanan = width - 20;  // menyisakan margin kanan
            int H = bawah - atas;

            if (AppData.ArrDataChart == null || AppData.ArrDataChart.Length == 0) return;
            int maks = AppData.ArrDataChart.Max();
            if (maks == 0) maks = 1;

            // Garis bantu horizontal
            using (var penGrid = new Pen(Color.FromArgb(240, 240, 240), 1))
                for (int i = 1; i <= 4; i++)
                    g.DrawLine(penGrid, kiri, bawah - (int)(H * i / 4.0), kanan, bawah - (int)(H * i / 4.0));

            int n = AppData.ArrDataChart.Length;
            int bw = (kanan - kiri - (n - 1) * 12) / n;

            for (int i = 0; i < n; i++)
            {
                float rasio = (float)AppData.ArrDataChart[i] / maks;
                int tinggi = (int)(H * rasio * 0.85f); // dikurangi sedikit agar nilai diatas bar tidak menembus batas atas
                int x = kiri + i * (bw + 12);
                int y = bawah - tinggi;

                // Bar oranye
                using (var br = new SolidBrush(Color.FromArgb(232, 71, 10)))
                    g.FillRectangle(br, x, y, bw, tinggi);

                // Label hari di bawah bar
                using (var bt = new SolidBrush(Color.FromArgb(136, 136, 136)))
                    g.DrawString(AppData.ArrLabelHari[i], new Font("Segoe UI", 8F), bt,
                        new RectangleF(x - 2, bawah + 6, bw + 4, 16),
                        new StringFormat { Alignment = StringAlignment.Center });

                // Nilai di atas bar
                if (AppData.ArrDataChart[i] > 0)
                {
                    string teksNilai = AppData.ArrDataChart[i] >= 1000 
                        ? (AppData.ArrDataChart[i] / 1000) + "k" 
                        : AppData.ArrDataChart[i].ToString();
                    using (var bv = new SolidBrush(Color.FromArgb(232, 71, 10)))
                        g.DrawString(teksNilai,
                            new Font("Segoe UI", 7.5F, FontStyle.Bold), bv,
                            new RectangleF(x - 2, y - 18, bw + 4, 16),
                            new StringFormat { Alignment = StringAlignment.Center });
                }
            }
        }
    }
}
