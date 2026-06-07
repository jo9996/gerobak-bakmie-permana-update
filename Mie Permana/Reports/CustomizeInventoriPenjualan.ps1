Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$scriptRoot = Split-Path -Parent $PSCommandPath
$projectRoot = Split-Path -Parent $scriptRoot
$workspaceRoot = Split-Path -Parent $projectRoot
$templateReport = Join-Path $workspaceRoot "CrystalReportWpfApplication1\CrystalReport1.rpt"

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
    Add-Type -Path (Join-Path $crystalBase $assemblyName)
}

function New-OleColor([int]$R, [int]$G, [int]$B) {
    [uint32][System.Drawing.ColorTranslator]::ToOle([System.Drawing.Color]::FromArgb($R, $G, $B))
}

function New-FontColor([string]$Name, [decimal]$Size, [uint32]$Color, [bool]$Bold = $false) {
    $font = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.FontClass
    $font.Name = $Name; $font.Size = $Size; $font.Bold = $Bold
    $fc = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.FontColorClass
    $fc.Font = $font; $fc.Color = $Color; return $fc
}

function Add-Text($rcd, $section, $name, $left, $top, $width, $height, $text, $color, $bold = $false) {
    $txt = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.TextObjectClass
    $txt.Name = $name
    $txt.Kind = [CrystalDecisions.ReportAppServer.ReportDefModel.CrReportObjectKindEnum]::crReportObjectKindText
    $txt.Left = $left; $txt.Top = $top; $txt.Width = $width; $txt.Height = $height
    $txt.FontColor = New-FontColor "Segoe UI" 13 $color $bold
    $pe = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphElementsClass
    $pte = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphTextElementClass
    $pte.Kind = [CrystalDecisions.ReportAppServer.ReportDefModel.CrParagraphElementKindEnum]::crParagraphElementKindText
    $pte.Text = $text
    $pe.Add($pte) | Out-Null
    $p = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphClass
    $p.ParagraphElements = $pe
    $ps = New-Object CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphsClass
    $ps.Add($p) | Out-Null
    $txt.Paragraphs = $ps
    $rcd.ReportDefController.ReportObjectController.Add($txt, $section, -1)
}

function Build-Report([string]$outputPath, [string]$judul, [string]$filter) {
    Copy-Item -LiteralPath $templateReport -Destination $outputPath -Force
    $doc = New-Object CrystalDecisions.CrystalReports.Engine.ReportDocument
    try {
        $doc.Load($outputPath)
        $rcd = $doc.ReportClientDocument
        $hdr = $rcd.ReportDefController.ReportDefinition.ReportHeaderArea.Sections[0]
        $hdr.Height = 1800
        $accent = New-OleColor 232 71 10
        $ink = New-OleColor 31 31 31
        $muted = New-OleColor 107 114 128
        Add-Text $rcd $hdr "txtJudul" 120 860 6800 290 $judul $ink $true
        Add-Text $rcd $hdr "txtFilter" 120 1400 5000 170 $filter $muted
        $doc.SaveAs($outputPath)
    }
    finally {
        $doc.Close(); $doc.Dispose()
    }
}

$invPath = Join-Path $scriptRoot "LaporanInventori_Design.rpt"
$katPath = Join-Path $scriptRoot "LaporanPenjualanKategori_Design.rpt"

Build-Report $invPath "LAPORAN INVENTORI STOK" "Filter kategori: Semua"
Build-Report $katPath "LAPORAN PENJUALAN PER KATEGORI" "Periode: [tanggal mulai] - [tanggal selesai]"

Write-Host "Customized:"
Write-Host " - $invPath"
Write-Host " - $katPath"
