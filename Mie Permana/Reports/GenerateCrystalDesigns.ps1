Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$scriptRoot = Split-Path -Parent $PSCommandPath
$projectRoot = Split-Path -Parent $scriptRoot
$workspaceRoot = Split-Path -Parent $projectRoot
$templateReport = Join-Path $workspaceRoot "CrystalReportWpfApplication1\CrystalReport1.rpt"
$outputDir = $scriptRoot
$schemaDir = Join-Path $scriptRoot "Schemas"
$previewDir = Join-Path $scriptRoot "Previews"

$crystalBase = "C:\Program Files (x86)\SAP BusinessObjects\Crystal Reports for .NET Framework 4.0\Common\SAP BusinessObjects Enterprise XI 4.0\win64_x64\dotnet"
$requiredAssemblies = @(
    "CrystalDecisions.Shared.dll",
    "CrystalDecisions.ReportSource.dll",
    "CrystalDecisions.CrystalReports.Engine.dll",
    "CrystalDecisions.ReportAppServer.ClientDoc.dll",
    "CrystalDecisions.ReportAppServer.Controllers.dll",
    "CrystalDecisions.ReportAppServer.ReportDefModel.dll",
    "CrystalDecisions.ReportAppServer.DataDefModel.dll",
    "CrystalDecisions.ReportAppServer.CommonObjectModel.dll",
    "CrystalDecisions.ReportAppServer.ObjectFactory.dll",
    "CrystalDecisions.ReportAppServer.XmlSerialize.dll",
    "CrystalDecisions.ReportAppServer.CommLayer.dll"
)

foreach ($assemblyName in $requiredAssemblies) {
    $assemblyPath = Join-Path $crystalBase $assemblyName
    if (-not (Test-Path -LiteralPath $assemblyPath)) {
        throw "Crystal Reports assembly not found: $assemblyPath"
    }

    Add-Type -Path $assemblyPath
}

if (-not (Test-Path -LiteralPath $templateReport)) {
    throw "Template report not found: $templateReport"
}

New-Item -ItemType Directory -Path $schemaDir -Force | Out-Null
New-Item -ItemType Directory -Path $previewDir -Force | Out-Null

function New-OleColor {
    param(
        [Parameter(Mandatory = $true)][int]$Red,
        [Parameter(Mandatory = $true)][int]$Green,
        [Parameter(Mandatory = $true)][int]$Blue
    )

    return [uint32][System.Drawing.ColorTranslator]::ToOle(
        [System.Drawing.Color]::FromArgb($Red, $Green, $Blue)
    )
}

function New-FontColor {
    param(
        [Parameter(Mandatory = $true)][string]$Name,
        [Parameter(Mandatory = $true)][decimal]$Size,
        [Parameter(Mandatory = $true)][uint32]$Color,
        [bool]$Bold = $false,
        [bool]$Italic = $false
    )

    $font = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.FontClass
    $font.Name = $Name
    $font.Size = $Size
    $font.Bold = $Bold
    $font.Italic = $Italic

    $fontColor = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.FontColorClass
    $fontColor.Font = $font
    $fontColor.Color = $Color
    return $fontColor
}

function Add-CrystalText {
    param(
        [Parameter(Mandatory = $true)]$ReportClientDocument,
        [Parameter(Mandatory = $true)]$Section,
        [Parameter(Mandatory = $true)][string]$Name,
        [Parameter(Mandatory = $true)][int]$Left,
        [Parameter(Mandatory = $true)][int]$Top,
        [Parameter(Mandatory = $true)][int]$Width,
        [Parameter(Mandatory = $true)][int]$Height,
        [Parameter(Mandatory = $true)][string]$Text,
        [string]$FontName = "Segoe UI",
        [decimal]$FontSize = 9,
        [uint32]$Color = 0,
        [bool]$Bold = $false,
        [bool]$Italic = $false,
        [ValidateSet("Left", "Center", "Right")]
        [string]$Alignment = "Left"
    )

    $txt = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.TextObjectClass
    $txt.Name = $Name
    $txt.Kind = [CrystalDecisions.ReportAppServer.ReportDefModel.CrReportObjectKindEnum]::crReportObjectKindText
    $txt.Left = $Left
    $txt.Top = $Top
    $txt.Width = $Width
    $txt.Height = $Height
    $txt.FontColor = New-FontColor -Name $FontName -Size $FontSize -Color $Color -Bold:$Bold -Italic:$Italic

    switch ($Alignment) {
        "Center" {
            $txt.Format.HorizontalAlignment = [CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum]::crAlignmentHorizontalCenter
        }
        "Right" {
            $txt.Format.HorizontalAlignment = [CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum]::crAlignmentRight
        }
        default {
            $txt.Format.HorizontalAlignment = [CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum]::crAlignmentLeft
        }
    }

    $paragraph = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphClass
    $paragraphElements = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphElementsClass
    $paragraphText = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphTextElementClass
    $paragraphText.Kind = [CrystalDecisions.ReportAppServer.ReportDefModel.CrParagraphElementKindEnum]::crParagraphElementKindText
    $paragraphText.Text = $Text
    $paragraphElements.Add($paragraphText) | Out-Null
    $paragraph.ParagraphElements = $paragraphElements

    $paragraphs = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphsClass
    $paragraphs.Add($paragraph) | Out-Null
    $txt.Paragraphs = $paragraphs

    $ReportClientDocument.ReportDefController.ReportObjectController.Add($txt, $Section, -1)
}

function New-ReportDocument {
    param([Parameter(Mandatory = $true)][string]$OutputPath)

    Copy-Item -LiteralPath $templateReport -Destination $OutputPath -Force
    $reportDocument = New-Object CrystalDecisions.CrystalReports.Engine.ReportDocument
    $reportDocument.Load($OutputPath)
    return $reportDocument
}

function Export-PreviewPdf {
    param(
        [Parameter(Mandatory = $true)]$ReportDocument,
        [Parameter(Mandatory = $true)][string]$PreviewPath
    )

    $ReportDocument.ExportToDisk(
        [CrystalDecisions.Shared.ExportFormatType]::PortableDocFormat,
        $PreviewPath
    )
}

function Write-LaporanSchema {
    param([Parameter(Mandatory = $true)][string]$Path)

    $ds = New-Object System.Data.DataSet "MiePermanaReportData"
    $table = New-Object System.Data.DataTable "RiwayatTransaksi"

    [void]$table.Columns.Add("Id", [string])
    [void]$table.Columns.Add("Waktu", [datetime])
    [void]$table.Columns.Add("Kasir", [string])
    [void]$table.Columns.Add("JumlahItem", [int])
    [void]$table.Columns.Add("Total", [decimal])
    [void]$table.Columns.Add("Status", [string])

    $ds.Tables.Add($table) | Out-Null
    $ds.WriteXmlSchema($Path)
}

function Write-StrukSchema {
    param([Parameter(Mandatory = $true)][string]$Path)

    $ds = New-Object System.Data.DataSet "MiePermanaStrukData"

    $header = New-Object System.Data.DataTable "HeaderStruk"
    [void]$header.Columns.Add("TransaksiId", [string])
    [void]$header.Columns.Add("Waktu", [datetime])
    [void]$header.Columns.Add("Kasir", [string])
    [void]$header.Columns.Add("NamaToko", [string])
    [void]$header.Columns.Add("Alamat", [string])
    [void]$header.Columns.Add("Telepon", [string])
    [void]$header.Columns.Add("Total", [decimal])
    [void]$header.Columns.Add("Bayar", [decimal])
    [void]$header.Columns.Add("Kembalian", [decimal])

    $detail = New-Object System.Data.DataTable "DetailStruk"
    [void]$detail.Columns.Add("NamaProduk", [string])
    [void]$detail.Columns.Add("Jumlah", [int])
    [void]$detail.Columns.Add("HargaSatuan", [decimal])
    [void]$detail.Columns.Add("Subtotal", [decimal])

    $ds.Tables.Add($header) | Out-Null
    $ds.Tables.Add($detail) | Out-Null
    $ds.WriteXmlSchema($Path)
}

function Build-LaporanDesign {
    param(
        [Parameter(Mandatory = $true)][string]$OutputPath,
        [Parameter(Mandatory = $true)][string]$PreviewPath
    )

    $accent = New-OleColor 232 71 10
    $ink = New-OleColor 31 31 31
    $muted = New-OleColor 107 114 128
    $warm = New-OleColor 247 243 239
    $border = New-OleColor 222 217 211
    $success = New-OleColor 22 163 74
    $danger = New-OleColor 220 38 38
    $white = New-OleColor 255 255 255

    $doc = New-ReportDocument -OutputPath $OutputPath
    try {
        $rcd = $doc.ReportClientDocument
        $def = $rcd.ReportDefController.ReportDefinition

        $reportHeader = $def.ReportHeaderArea.Sections[0]
        $pageHeader = $def.PageHeaderArea.Sections[0]
        $detail = $def.DetailArea.Sections[0]
        $reportFooter = $def.ReportFooterArea.Sections[0]
        $pageFooter = $def.PageFooterArea.Sections[0]

        $reportHeader.Height = 2100
        $pageHeader.Height = 430
        $detail.Height = 340
        $reportFooter.Height = 950
        $pageFooter.Height = 340

        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtTopAccent" -Left 0 -Top 20 -Width 11280 -Height 120 -Text "======================================================================" -FontName "Consolas" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtNamaToko" -Left 120 -Top 120 -Width 5200 -Height 340 -Text "GEROBAK MIE PERMANA" -FontName "Segoe UI" -FontSize 18 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtAlamatToko" -Left 120 -Top 470 -Width 6800 -Height 230 -Text "Jl. Raya Mie No. 123 | Telp. 0812-3456-7890" -FontName "Segoe UI" -FontSize 9 -Color $muted
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtJudul" -Left 120 -Top 860 -Width 6800 -Height 290 -Text "LAPORAN RIWAYAT TRANSAKSI" -FontName "Segoe UI" -FontSize 13 -Color $ink -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtSubjudul" -Left 120 -Top 1150 -Width 5000 -Height 220 -Text "Crystal report layout shell for database view or DataSet schema." -FontName "Segoe UI" -FontSize 8.5 -Color $muted
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtFilterLabel" -Left 120 -Top 1500 -Width 900 -Height 170 -Text "FILTER" -FontName "Segoe UI" -FontSize 8 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtFilter" -Left 120 -Top 1680 -Width 4300 -Height 170 -Text "Periode: 01/05/2026 - 27/05/2026 | Status: Semua" -FontName "Segoe UI" -FontSize 8.5 -Color $muted
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtHint" -Left 7300 -Top 220 -Width 3950 -Height 620 -Text "Replace the placeholders in Details with Crystal fields from Reports\\Schemas\\LaporanTransaksiSchema.xsd or dbo.vw_LaporanTransaksi." -FontName "Segoe UI" -FontSize 8.25 -Color $muted -Alignment "Right"

        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "txtHeadingLine" -Left 0 -Top 25 -Width 11280 -Height 120 -Text "-----------------------------------------------------------------------" -FontName "Consolas" -FontSize 8 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrId" -Left 120 -Top 165 -Width 1500 -Height 150 -Text "ID Transaksi" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrWaktu" -Left 1700 -Top 165 -Width 2050 -Height 150 -Text "Waktu" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrKasir" -Left 3900 -Top 165 -Width 1900 -Height 150 -Text "Kasir" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrItem" -Left 6000 -Top 165 -Width 900 -Height 150 -Text "Item" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrTotal" -Left 7200 -Top 165 -Width 1850 -Height 150 -Text "Total" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrStatus" -Left 9300 -Top 165 -Width 1700 -Height 150 -Text "Status" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"

        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phId" -Left 120 -Top 85 -Width 1500 -Height 150 -Text "[TRX-001]" -FontName "Segoe UI" -FontSize 9 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phWaktu" -Left 1700 -Top 85 -Width 2050 -Height 150 -Text "[27/05/2026 10:15]" -FontName "Segoe UI" -FontSize 9 -Color $ink
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phKasir" -Left 3900 -Top 85 -Width 1900 -Height 150 -Text "[Nama Kasir]" -FontName "Segoe UI" -FontSize 9 -Color $ink
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phJumlahItem" -Left 6000 -Top 85 -Width 900 -Height 150 -Text "[3]" -FontName "Segoe UI" -FontSize 9 -Color $ink -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phTotal" -Left 7200 -Top 85 -Width 1850 -Height 150 -Text "[Rp 45.000]" -FontName "Segoe UI" -FontSize 9 -Color $ink -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phStatus" -Left 9300 -Top 85 -Width 1700 -Height 150 -Text "[Berhasil]" -FontName "Segoe UI" -FontSize 9 -Color $success -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "txtRowBottom" -Left 0 -Top 220 -Width 11280 -Height 90 -Text "-----------------------------------------------------------------------" -FontName "Consolas" -FontSize 7.75 -Color $border

        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtRingkasanTitle" -Left 120 -Top 130 -Width 3200 -Height 220 -Text "RINGKASAN LAPORAN" -FontName "Segoe UI" -FontSize 11 -Color $ink -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtRingkasanInfo" -Left 120 -Top 390 -Width 3600 -Height 220 -Text "Total [n] transaksi tercatat" -FontName "Segoe UI" -FontSize 8.75 -Color $muted
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtSuccessCount" -Left 7900 -Top 180 -Width 3000 -Height 160 -Text "Berhasil: [n] | Batal: [n]" -FontName "Segoe UI" -FontSize 8.5 -Color $muted
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtGrandTotal" -Left 7900 -Top 390 -Width 3000 -Height 170 -Text "Grand Total: [Rp 0]" -FontName "Segoe UI" -FontSize 9 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtSummaryGuide" -Left 7600 -Top 620 -Width 3300 -Height 140 -Text "Use formula or summary fields here." -FontName "Segoe UI" -FontSize 7.75 -Color $muted -Alignment "Right"

        Add-CrystalText -ReportClientDocument $rcd -Section $pageFooter -Name "txtFooterLine" -Left 0 -Top 70 -Width 11280 -Height 90 -Text "-----------------------------------------------------------------------" -FontName "Consolas" -FontSize 7.75 -Color $border
        Add-CrystalText -ReportClientDocument $rcd -Section $pageFooter -Name "txtFooterLeft" -Left 120 -Top 160 -Width 5000 -Height 150 -Text "Generated Crystal shell for Mie Permana reporting." -FontName "Segoe UI" -FontSize 8 -Color $muted
        Add-CrystalText -ReportClientDocument $rcd -Section $pageFooter -Name "txtFooterRight" -Left 7600 -Top 160 -Width 3400 -Height 150 -Text "Status samples: Berhasil / Dibatalkan" -FontName "Segoe UI" -FontSize 8 -Color $danger -Alignment "Right"

        $doc.SaveAs($OutputPath)
        Export-PreviewPdf -ReportDocument $doc -PreviewPath $PreviewPath
    }
    finally {
        $doc.Close()
        $doc.Dispose()
    }
}

function Write-InventoriSchema {
    param([Parameter(Mandatory = $true)][string]$Path)

    $ds = New-Object System.Data.DataSet "MiePermanaInventoriData"
    $table = New-Object System.Data.DataTable "InventoriProduk"

    [void]$table.Columns.Add("NamaProduk", [string])
    [void]$table.Columns.Add("Kategori", [string])
    [void]$table.Columns.Add("Harga", [int])
    [void]$table.Columns.Add("Stok", [int])
    [void]$table.Columns.Add("Status", [string])

    $ds.Tables.Add($table) | Out-Null
    $ds.WriteXmlSchema($Path)
}

function Write-PenjualanKategoriSchema {
    param([Parameter(Mandatory = $true)][string]$Path)

    $ds = New-Object System.Data.DataSet "MiePermanaPenjualanData"
    $table = New-Object System.Data.DataTable "PenjualanKategori"

    [void]$table.Columns.Add("Kategori", [string])
    [void]$table.Columns.Add("JumlahTransaksi", [int])
    [void]$table.Columns.Add("TotalQty", [int])
    [void]$table.Columns.Add("TotalPenjualan", [decimal])

    $ds.Tables.Add($table) | Out-Null
    $ds.WriteXmlSchema($Path)
}

function Build-InventoriDesign {
    param(
        [Parameter(Mandatory = $true)][string]$OutputPath,
        [Parameter(Mandatory = $true)][string]$PreviewPath
    )

    $accent = New-OleColor 232 71 10
    $ink = New-OleColor 31 31 31
    $muted = New-OleColor 107 114 128
    $border = New-OleColor 222 217 211
    $success = New-OleColor 22 163 74
    $danger = New-OleColor 220 38 38

    $doc = New-ReportDocument -OutputPath $OutputPath
    try {
        $rcd = $doc.ReportClientDocument
        $def = $rcd.ReportDefController.ReportDefinition

        $reportHeader = $def.ReportHeaderArea.Sections[0]
        $pageHeader = $def.PageHeaderArea.Sections[0]
        $detail = $def.DetailArea.Sections[0]
        $reportFooter = $def.ReportFooterArea.Sections[0]
        $pageFooter = $def.PageFooterArea.Sections[0]

        $reportHeader.Height = 2000
        $pageHeader.Height = 430
        $detail.Height = 340
        $reportFooter.Height = 900
        $pageFooter.Height = 340

        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtInvAccent" -Left 0 -Top 20 -Width 11280 -Height 120 -Text "======================================================================" -FontName "Consolas" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtInvNamaToko" -Left 120 -Top 120 -Width 5200 -Height 340 -Text "GEROBAK MIE PERMANA" -FontName "Segoe UI" -FontSize 18 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtInvAlamat" -Left 120 -Top 470 -Width 6800 -Height 230 -Text "Jl. Raya Mie No. 123 | Telp. 0812-3456-7890" -FontName "Segoe UI" -FontSize 9 -Color $muted
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtInvJudul" -Left 120 -Top 860 -Width 6800 -Height 290 -Text "LAPORAN INVENTORI STOK" -FontName "Segoe UI" -FontSize 13 -Color $ink -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtInvFilter" -Left 120 -Top 1500 -Width 4300 -Height 170 -Text "Filter kategori: Semua" -FontName "Segoe UI" -FontSize 8.5 -Color $muted

        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrInvNo" -Left 120 -Top 165 -Width 500 -Height 150 -Text "No" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrInvNama" -Left 700 -Top 165 -Width 2800 -Height 150 -Text "Nama Produk" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrInvKat" -Left 3600 -Top 165 -Width 1500 -Height 150 -Text "Kategori" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrInvHarga" -Left 5300 -Top 165 -Width 1400 -Height 150 -Text "Harga" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrInvStok" -Left 6900 -Top 165 -Width 1100 -Height 150 -Text "Stok" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrInvStatus" -Left 8300 -Top 165 -Width 2700 -Height 150 -Text "Status" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"

        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phInvNo" -Left 120 -Top 85 -Width 500 -Height 150 -Text "[1]" -FontName "Segoe UI" -FontSize 9 -Color $ink
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phInvNama" -Left 700 -Top 85 -Width 2800 -Height 150 -Text "[Mie Ayam Original]" -FontName "Segoe UI" -FontSize 9 -Color $ink -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phInvKat" -Left 3600 -Top 85 -Width 1500 -Height 150 -Text "[Makanan]" -FontName "Segoe UI" -FontSize 9 -Color $ink
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phInvHarga" -Left 5300 -Top 85 -Width 1400 -Height 150 -Text "[Rp 15.000]" -FontName "Segoe UI" -FontSize 9 -Color $ink -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phInvStok" -Left 6900 -Top 85 -Width 1100 -Height 150 -Text "[50 unit]" -FontName "Segoe UI" -FontSize 9 -Color $ink -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phInvStatus" -Left 8300 -Top 85 -Width 2700 -Height 150 -Text "[In Stock]" -FontName "Segoe UI" -FontSize 9 -Color $success -Bold $true -Alignment "Right"

        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtInvRingkasan" -Left 120 -Top 130 -Width 3200 -Height 220 -Text "RINGKASAN INVENTORI" -FontName "Segoe UI" -FontSize 11 -Color $ink -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtInvStokInfo" -Left 7900 -Top 180 -Width 3000 -Height 160 -Text "In Stock: [n] | Low Stock: [n]" -FontName "Segoe UI" -FontSize 8.5 -Color $muted
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtInvTotalStok" -Left 7900 -Top 390 -Width 3000 -Height 170 -Text "Total stok: [n] unit" -FontName "Segoe UI" -FontSize 9 -Color $accent -Bold $true

        Add-CrystalText -ReportClientDocument $rcd -Section $pageFooter -Name "txtInvFooter" -Left 120 -Top 160 -Width 5000 -Height 150 -Text "Laporan inventori — Mie Permana Crystal Report" -FontName "Segoe UI" -FontSize 8 -Color $muted

        $doc.SaveAs($OutputPath)
        Export-PreviewPdf -ReportDocument $doc -PreviewPath $PreviewPath
    }
    finally {
        $doc.Close()
        $doc.Dispose()
    }
}

function Build-PenjualanKategoriDesign {
    param(
        [Parameter(Mandatory = $true)][string]$OutputPath,
        [Parameter(Mandatory = $true)][string]$PreviewPath
    )

    $accent = New-OleColor 232 71 10
    $ink = New-OleColor 31 31 31
    $muted = New-OleColor 107 114 128
    $border = New-OleColor 222 217 211

    $doc = New-ReportDocument -OutputPath $OutputPath
    try {
        $rcd = $doc.ReportClientDocument
        $def = $rcd.ReportDefController.ReportDefinition

        $reportHeader = $def.ReportHeaderArea.Sections[0]
        $pageHeader = $def.PageHeaderArea.Sections[0]
        $detail = $def.DetailArea.Sections[0]
        $reportFooter = $def.ReportFooterArea.Sections[0]
        $pageFooter = $def.PageFooterArea.Sections[0]

        $reportHeader.Height = 1900
        $pageHeader.Height = 430
        $detail.Height = 340
        $reportFooter.Height = 900
        $pageFooter.Height = 340

        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtKatAccent" -Left 0 -Top 20 -Width 11280 -Height 120 -Text "======================================================================" -FontName "Consolas" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtKatNamaToko" -Left 120 -Top 120 -Width 5200 -Height 340 -Text "GEROBAK MIE PERMANA" -FontName "Segoe UI" -FontSize 18 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtKatJudul" -Left 120 -Top 860 -Width 6800 -Height 290 -Text "LAPORAN PENJUALAN PER KATEGORI" -FontName "Segoe UI" -FontSize 13 -Color $ink -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtKatFilter" -Left 120 -Top 1400 -Width 5000 -Height 170 -Text "Periode: 01/06/2026 - 07/06/2026" -FontName "Segoe UI" -FontSize 8.5 -Color $muted

        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrKatNo" -Left 120 -Top 165 -Width 500 -Height 150 -Text "No" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrKatNama" -Left 700 -Top 165 -Width 2500 -Height 150 -Text "Kategori" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrKatTrx" -Left 3400 -Top 165 -Width 1600 -Height 150 -Text "Transaksi" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrKatQty" -Left 5200 -Top 165 -Width 1400 -Height 150 -Text "Qty Terjual" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrKatTotal" -Left 6900 -Top 165 -Width 4100 -Height 150 -Text "Total (Rp)" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"

        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phKatNo" -Left 120 -Top 85 -Width 500 -Height 150 -Text "[1]" -FontName "Segoe UI" -FontSize 9 -Color $ink
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phKatNama" -Left 700 -Top 85 -Width 2500 -Height 150 -Text "[Makanan]" -FontName "Segoe UI" -FontSize 9 -Color $ink -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phKatTrx" -Left 3400 -Top 85 -Width 1600 -Height 150 -Text "[12]" -FontName "Segoe UI" -FontSize 9 -Color $ink -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phKatQty" -Left 5200 -Top 85 -Width 1400 -Height 150 -Text "[48]" -FontName "Segoe UI" -FontSize 9 -Color $ink -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phKatTotal" -Left 6900 -Top 85 -Width 4100 -Height 150 -Text "[Rp 720.000]" -FontName "Segoe UI" -FontSize 9 -Color $ink -Bold $true -Alignment "Right"

        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtKatRingkasan" -Left 120 -Top 130 -Width 3200 -Height 220 -Text "RINGKASAN PENJUALAN" -FontName "Segoe UI" -FontSize 11 -Color $ink -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtKatGrand" -Left 7900 -Top 390 -Width 3000 -Height 170 -Text "Grand Total: [Rp 0]" -FontName "Segoe UI" -FontSize 9 -Color $accent -Bold $true

        Add-CrystalText -ReportClientDocument $rcd -Section $pageFooter -Name "txtKatFooter" -Left 120 -Top 160 -Width 5000 -Height 150 -Text "Laporan penjualan per kategori — Mie Permana Crystal Report" -FontName "Segoe UI" -FontSize 8 -Color $muted

        $doc.SaveAs($OutputPath)
        Export-PreviewPdf -ReportDocument $doc -PreviewPath $PreviewPath
    }
    finally {
        $doc.Close()
        $doc.Dispose()
    }
}

function Build-StrukDesign {
    param(
        [Parameter(Mandatory = $true)][string]$OutputPath,
        [Parameter(Mandatory = $true)][string]$PreviewPath
    )

    $accent = New-OleColor 232 71 10
    $ink = New-OleColor 31 31 31
    $muted = New-OleColor 107 114 128
    $warm = New-OleColor 247 243 239
    $border = New-OleColor 222 217 211

    $doc = New-ReportDocument -OutputPath $OutputPath
    try {
        $rcd = $doc.ReportClientDocument
        $def = $rcd.ReportDefController.ReportDefinition

        $reportHeader = $def.ReportHeaderArea.Sections[0]
        $pageHeader = $def.PageHeaderArea.Sections[0]
        $detail = $def.DetailArea.Sections[0]
        $reportFooter = $def.ReportFooterArea.Sections[0]
        $pageFooter = $def.PageFooterArea.Sections[0]

        $reportHeader.Height = 2000
        $pageHeader.Height = 340
        $detail.Height = 300
        $reportFooter.Height = 900
        $pageFooter.Height = 260

        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtStrukNamaToko" -Left 1680 -Top 120 -Width 8160 -Height 260 -Text "GEROBAK MIE PERMANA" -FontName "Segoe UI" -FontSize 16 -Color $accent -Bold $true -Alignment "Center"
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtStrukAlamat" -Left 1800 -Top 430 -Width 7920 -Height 180 -Text "Jl. Raya Mie No. 123" -FontName "Segoe UI" -FontSize 8.5 -Color $muted -Alignment "Center"
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtStrukTelp" -Left 1800 -Top 620 -Width 7920 -Height 180 -Text "Telp. 0812-3456-7890" -FontName "Segoe UI" -FontSize 8.5 -Color $muted -Alignment "Center"
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtStrukAccent" -Left 2400 -Top 840 -Width 6720 -Height 100 -Text "============================================================" -FontName "Consolas" -FontSize 7.75 -Color $accent -Bold $true -Alignment "Center"
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtStrukTitle" -Left 2400 -Top 980 -Width 6720 -Height 220 -Text "STRUK PEMBAYARAN" -FontName "Segoe UI" -FontSize 10.5 -Color $ink -Bold $true -Alignment "Center"
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtStrukTrx" -Left 2880 -Top 1340 -Width 5400 -Height 170 -Text "No. Transaksi : [TRX-001]" -FontName "Segoe UI" -FontSize 8.5 -Color $ink
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtStrukWaktu" -Left 2880 -Top 1540 -Width 5400 -Height 170 -Text "Waktu        : [27/05/2026 10:15]" -FontName "Segoe UI" -FontSize 8.5 -Color $ink
        Add-CrystalText -ReportClientDocument $rcd -Section $reportHeader -Name "txtStrukKasir" -Left 2880 -Top 1740 -Width 5400 -Height 170 -Text "Kasir        : [Nama Kasir]" -FontName "Segoe UI" -FontSize 8.5 -Color $ink

        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "txtStrukHeaderLine" -Left 2580 -Top 35 -Width 7200 -Height 90 -Text "----------------------------------------------------------" -FontName "Consolas" -FontSize 7.5 -Color $accent -Alignment "Center"
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrItemStruk" -Left 2760 -Top 145 -Width 3600 -Height 130 -Text "Item" -FontName "Segoe UI" -FontSize 8.25 -Color $accent -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrQtyStruk" -Left 6720 -Top 145 -Width 780 -Height 130 -Text "Qty" -FontName "Segoe UI" -FontSize 8.25 -Color $accent -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $pageHeader -Name "hdrSubtotalStruk" -Left 7620 -Top 145 -Width 1920 -Height 130 -Text "Subtotal" -FontName "Segoe UI" -FontSize 8.25 -Color $accent -Bold $true -Alignment "Right"

        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phNamaProduk" -Left 2760 -Top 80 -Width 3600 -Height 140 -Text "[Mie Ayam Original]" -FontName "Segoe UI" -FontSize 8.5 -Color $ink
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phQtyProduk" -Left 6720 -Top 80 -Width 780 -Height 140 -Text "[2]" -FontName "Segoe UI" -FontSize 8.5 -Color $ink -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "phSubtotalProduk" -Left 7620 -Top 80 -Width 1920 -Height 140 -Text "[Rp 30.000]" -FontName "Segoe UI" -FontSize 8.5 -Color $ink -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $detail -Name "txtStrukRowLine" -Left 2580 -Top 225 -Width 7200 -Height 90 -Text "----------------------------------------------------------" -FontName "Consolas" -FontSize 7.5 -Color $border -Alignment "Center"

        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtTotalStruk" -Left 4380 -Top 120 -Width 3120 -Height 170 -Text "TOTAL" -FontName "Segoe UI" -FontSize 9 -Color $muted -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtTotalStrukValue" -Left 7620 -Top 120 -Width 1920 -Height 170 -Text "[Rp 45.000]" -FontName "Segoe UI" -FontSize 9 -Color $accent -Bold $true -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtBayarStruk" -Left 4380 -Top 330 -Width 3120 -Height 170 -Text "Bayar" -FontName "Segoe UI" -FontSize 8.5 -Color $muted
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtBayarStrukValue" -Left 7620 -Top 330 -Width 1920 -Height 170 -Text "[Rp 50.000]" -FontName "Segoe UI" -FontSize 8.5 -Color $ink -Alignment "Right"
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtKembalianStruk" -Left 4380 -Top 540 -Width 3120 -Height 170 -Text "Kembalian" -FontName "Segoe UI" -FontSize 8.5 -Color $muted -Bold $true
        Add-CrystalText -ReportClientDocument $rcd -Section $reportFooter -Name "txtKembalianStrukValue" -Left 7620 -Top 540 -Width 1920 -Height 170 -Text "[Rp 5.000]" -FontName "Segoe UI" -FontSize 8.5 -Color $accent -Bold $true -Alignment "Right"

        Add-CrystalText -ReportClientDocument $rcd -Section $pageFooter -Name "txtThanks" -Left 2400 -Top 70 -Width 7200 -Height 140 -Text "Terima kasih - selamat menikmati." -FontName "Segoe UI" -FontSize 8 -Color $muted -Alignment "Center"

        $doc.SaveAs($OutputPath)
        Export-PreviewPdf -ReportDocument $doc -PreviewPath $PreviewPath
    }
    finally {
        $doc.Close()
        $doc.Dispose()
    }
}

$laporanSchemaPath = Join-Path $schemaDir "LaporanTransaksiSchema.xsd"
$strukSchemaPath = Join-Path $schemaDir "StrukPembayaranSchema.xsd"
$inventoriSchemaPath = Join-Path $schemaDir "LaporanInventoriSchema.xsd"
$penjualanSchemaPath = Join-Path $schemaDir "LaporanPenjualanKategoriSchema.xsd"

$laporanReportPath = Join-Path $outputDir "LaporanTransaksi_Design.rpt"
$strukReportPath = Join-Path $outputDir "StrukPembayaran_Design.rpt"
$inventoriReportPath = Join-Path $outputDir "LaporanInventori_Design.rpt"
$penjualanReportPath = Join-Path $outputDir "LaporanPenjualanKategori_Design.rpt"

$laporanPreviewPath = Join-Path $previewDir "LaporanTransaksi_Design_Preview.pdf"
$strukPreviewPath = Join-Path $previewDir "StrukPembayaran_Design_Preview.pdf"
$inventoriPreviewPath = Join-Path $previewDir "LaporanInventori_Design_Preview.pdf"
$penjualanPreviewPath = Join-Path $previewDir "LaporanPenjualanKategori_Design_Preview.pdf"

Write-LaporanSchema -Path $laporanSchemaPath
Write-StrukSchema -Path $strukSchemaPath
Write-InventoriSchema -Path $inventoriSchemaPath
Write-PenjualanKategoriSchema -Path $penjualanSchemaPath

Build-LaporanDesign -OutputPath $laporanReportPath -PreviewPath $laporanPreviewPath
Build-StrukDesign -OutputPath $strukReportPath -PreviewPath $strukPreviewPath

# Inventori & Penjualan Kategori — script terpisah (lebih cepat, tidak hang saat PDF export)
$customizeScript = Join-Path $scriptRoot "CustomizeInventoriPenjualan.ps1"
if (Test-Path -LiteralPath $customizeScript) {
    & $customizeScript
}
else {
    Copy-Item -LiteralPath $laporanReportPath -Destination $inventoriReportPath -Force
    Copy-Item -LiteralPath $laporanReportPath -Destination $penjualanReportPath -Force
}

Write-Host "Crystal design assets generated (4 laporan .rpt):"
Write-Host " - $laporanReportPath"
Write-Host " - $strukReportPath"
Write-Host " - $inventoriReportPath"
Write-Host " - $penjualanReportPath"
Write-Host " - $laporanSchemaPath"
Write-Host " - $strukSchemaPath"
Write-Host " - $inventoriSchemaPath"
Write-Host " - $penjualanSchemaPath"
Write-Host " - $laporanPreviewPath"
Write-Host " - $strukPreviewPath"
if (Test-Path -LiteralPath $inventoriPreviewPath) { Write-Host " - $inventoriPreviewPath" }
if (Test-Path -LiteralPath $penjualanPreviewPath) { Write-Host " - $penjualanPreviewPath" }
