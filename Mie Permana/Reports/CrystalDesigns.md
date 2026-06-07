# Crystal Report Designs (.rpt)

Folder ini berisi **4 file Crystal Report** untuk aplikasi Mie Permana.

## File `.rpt` (4 laporan)

| File | Jenis Laporan | Filter |
|------|---------------|--------|
| `LaporanTransaksi_Design.rpt` | Riwayat transaksi | Tanggal + status |
| `StrukPembayaran_Design.rpt` | Struk/nota pembayaran | Per transaksi |
| `LaporanInventori_Design.rpt` | Inventori stok produk | Kategori |
| `LaporanPenjualanKategori_Design.rpt` | Penjualan per kategori | Tanggal |

Setiap laporan memiliki **Report Header**, **Page Header**, **Detail**, **Report Footer**, dan **Page Footer**.

## Skema data (XML Schema)

- `Schemas\LaporanTransaksiSchema.xsd`
- `Schemas\StrukPembayaranSchema.xsd`
- `Schemas\LaporanInventoriSchema.xsd`
- `Schemas\LaporanPenjualanKategoriSchema.xsd`

## Cara generate ulang

Jalankan dari folder `Reports`:

```powershell
powershell -ExecutionPolicy Bypass -File .\GenerateCrystalDesigns.ps1
```

**Prasyarat:** SAP Crystal Reports for .NET Framework 4.0 terinstal, dan template `CrystalReportWpfApplication1\CrystalReport1.rpt` tersedia.

Output tambahan: `Previews\*.pdf` (preview PDF tiap laporan).

## Binding di Crystal Designer

- **Laporan Transaksi** — bind ke `Schemas\LaporanTransaksiSchema.xsd` atau view `dbo.vw_LaporanTransaksi` (lihat `LaporanTransaksi_CrystalSetup.sql`)
- **Struk** — bind `HeaderStruk` + `DetailStruk` dari `Schemas\StrukPembayaranSchema.xsd`
- **Inventori** — bind `InventoriProduk` dari `Schemas\LaporanInventoriSchema.xsd` atau `DatabaseHelper.AmbilSemuaProduk()`
- **Penjualan Kategori** — bind `PenjualanKategori` dari `Schemas\LaporanPenjualanKategoriSchema.xsd` atau `DatabaseHelper.AmbilPenjualanPerKategori()`
