Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$scriptRoot = Split-Path -Parent $PSCommandPath

Write-Host "Preparing C# Report Builder..." -ForegroundColor Cyan

$csharpSource = @'
using System;
using System.Data;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.DataDefModel;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string workspaceRoot = @"c:\Vispro\Mie_Permana_Week11\Mie Permana\Mie Permana-v7\Mie Permana";
            if (args.Length > 0 && !string.IsNullOrEmpty(args[0]))
            {
                workspaceRoot = args[0];
            }
            string templateReport = Path.Combine(workspaceRoot, @"CrystalReportWpfApplication1\CrystalReport1.rpt");
            string outputDir = Path.Combine(workspaceRoot, @"Mie Permana\Reports");
            string schemaDir = Path.Combine(outputDir, "Schemas");
            string previewDir = Path.Combine(outputDir, "Previews");

            Console.WriteLine("Creating directories...");
            Directory.CreateDirectory(schemaDir);
            Directory.CreateDirectory(previewDir);

            // Schemas
            string laporanSchemaPath = Path.Combine(schemaDir, "LaporanTransaksiSchema.xsd");
            string strukSchemaPath = Path.Combine(schemaDir, "StrukPembayaranSchema.xsd");
            string inventoriSchemaPath = Path.Combine(schemaDir, "LaporanInventoriSchema.xsd");
            string penjualanSchemaPath = Path.Combine(schemaDir, "LaporanPenjualanKategoriSchema.xsd");

            Console.WriteLine("Generating Schemas...");
            WriteLaporanSchema(laporanSchemaPath);
            WriteStrukSchema(strukSchemaPath);
            WriteInventoriSchema(inventoriSchemaPath);
            WritePenjualanKategoriSchema(penjualanSchemaPath);

            // Output Paths
            string laporanReportPath = Path.Combine(outputDir, "LaporanTransaksi_Design.rpt");
            string strukReportPath = Path.Combine(outputDir, "StrukPembayaran_Design.rpt");
            string inventoriReportPath = Path.Combine(outputDir, "LaporanInventori_Design.rpt");
            string penjualanReportPath = Path.Combine(outputDir, "LaporanPenjualanKategori_Design.rpt");

            // Preview Paths
            string laporanPreviewPath = Path.Combine(previewDir, "LaporanTransaksi_Design_Preview.pdf");
            string strukPreviewPath = Path.Combine(previewDir, "StrukPembayaran_Design_Preview.pdf");
            string inventoriPreviewPath = Path.Combine(previewDir, "LaporanInventori_Design_Preview.pdf");
            string penjualanPreviewPath = Path.Combine(previewDir, "LaporanPenjualanKategori_Design_Preview.pdf");

            // Copy templates first
            Console.WriteLine("Copying templates...");
            File.Copy(templateReport, laporanReportPath, true);
            File.Copy(templateReport, strukReportPath, true);
            File.Copy(templateReport, inventoriReportPath, true);
            File.Copy(templateReport, penjualanReportPath, true);

            // Build Report 1
            Console.WriteLine("Building LaporanTransaksi...");
            BuildLaporanDesign(laporanReportPath, laporanPreviewPath, schemaDir);

            // Build Report 2
            Console.WriteLine("Building StrukPembayaran...");
            BuildStrukDesign(strukReportPath, strukPreviewPath, schemaDir);

            // Build Report 3
            Console.WriteLine("Building LaporanInventori...");
            BuildInventoriDesign(inventoriReportPath, inventoriPreviewPath, schemaDir);

            // Build Report 4
            Console.WriteLine("Building LaporanPenjualanKategori...");
            BuildPenjualanKategoriDesign(penjualanReportPath, penjualanPreviewPath, schemaDir);

            Console.WriteLine("ALL REPORTS BUILT SUCCESSFULLY!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("FATAL ERROR: " + ex.ToString());
            Environment.Exit(1);
        }
    }

    #region Color and Font Helpers
    static uint NewOleColor(int r, int g, int b)
    {
        return (uint)System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(r, g, b));
    }

    static CrystalDecisions.ReportAppServer.ReportDefModel.FontColorClass NewFontColor(string name, float size, uint color, bool bold = false, bool italic = false)
    {
        var font = new CrystalDecisions.ReportAppServer.ReportDefModel.FontClass();
        font.Name = name;
        font.Size = (decimal)size;
        font.Bold = bold;
        font.Italic = italic;

        var fontColor = new CrystalDecisions.ReportAppServer.ReportDefModel.FontColorClass();
        fontColor.Font = font;
        fontColor.Color = color;
        return fontColor;
    }
    #endregion

    #region Layout and Control Insertion Helpers
    static void AddCrystalText(
        ISCDReportClientDocument rcd,
        CrystalDecisions.ReportAppServer.ReportDefModel.ISCRSection section,
        string name, int left, int top, int width, int height, string text,
        string fontName = "Segoe UI", float fontSize = 9f, uint color = 0,
        bool bold = false, bool italic = false, string alignment = "Left")
    {
        var txt = new CrystalDecisions.ReportAppServer.ReportDefModel.TextObjectClass();
        txt.Name = name;
        txt.Kind = CrystalDecisions.ReportAppServer.ReportDefModel.CrReportObjectKindEnum.crReportObjectKindText;
        txt.Left = left;
        txt.Top = top;
        txt.Width = width;
        txt.Height = height;
        txt.FontColor = NewFontColor(fontName, fontSize, color, bold, italic);

        switch (alignment)
        {
            case "Center":
                txt.Format.HorizontalAlignment = CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum.crAlignmentHorizontalCenter;
                break;
            case "Right":
                txt.Format.HorizontalAlignment = CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum.crAlignmentRight;
                break;
            default:
                txt.Format.HorizontalAlignment = CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum.crAlignmentLeft;
                break;
        }

        var paragraph = new CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphClass();
        var paragraphElements = new CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphElementsClass();
        var paragraphText = new CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphTextElementClass();
        paragraphText.Kind = CrystalDecisions.ReportAppServer.ReportDefModel.CrParagraphElementKindEnum.crParagraphElementKindText;
        paragraphText.Text = text;
        paragraphElements.Add(paragraphText);
        paragraph.ParagraphElements = paragraphElements;

        var paragraphs = new CrystalDecisions.ReportAppServer.ReportDefModel.ParagraphsClass();
        paragraphs.Add(paragraph);
        txt.Paragraphs = paragraphs;

        rcd.ReportDefController.ReportObjectController.Add(txt, (CrystalDecisions.ReportAppServer.ReportDefModel.Section)section, -1);
    }

    static void AddCrystalFormula(
        ISCDReportClientDocument rcd,
        CrystalDecisions.ReportAppServer.ReportDefModel.ISCRSection section,
        string formulaName, string formulaText, int left, int top, int width, int height,
        string fontName = "Segoe UI", float fontSize = 9f, uint color = 0,
        bool bold = false, bool italic = false, string alignment = "Left")
    {
        var formulaDef = new CrystalDecisions.ReportAppServer.DataDefModel.FormulaFieldClass();
        formulaDef.Text = formulaText;
        formulaDef.Name = formulaName;
        formulaDef.Syntax = CrystalDecisions.ReportAppServer.DataDefModel.CrFormulaSyntaxEnum.crFormulaSyntaxCrystal;

        rcd.DataDefController.FormulaFieldController.Add(formulaDef);

        var formulaFields = rcd.DataDefController.DataDefinition.FormulaFields;
        CrystalDecisions.ReportAppServer.DataDefModel.ISCRField resultField = null;
        for (int i = 0; i < formulaFields.Count; i++)
        {
            if (formulaFields[i].Name == formulaName)
            {
                resultField = formulaFields[i];
                break;
            }
        }

        if (resultField == null)
        {
            Console.WriteLine("Warning: Formula '" + formulaName + "' was added but could not be retrieved. Falling back to text placeholder.");
            AddCrystalText(rcd, section, "txt_" + formulaName, left, top, width, height, "[@" + formulaName + "]", fontName, fontSize, color, bold, italic, alignment);
            return;
        }

        var fieldObj = new CrystalDecisions.ReportAppServer.ReportDefModel.FieldObjectClass();
        fieldObj.Kind = CrystalDecisions.ReportAppServer.ReportDefModel.CrReportObjectKindEnum.crReportObjectKindField;
        fieldObj.DataSourceName = resultField.FormulaForm;
        fieldObj.FieldValueType = resultField.Type;
        fieldObj.Left = left;
        fieldObj.Top = top;
        fieldObj.Width = width;
        fieldObj.Height = height;
        fieldObj.FontColor = NewFontColor(fontName, fontSize, color, bold, italic);

        switch (alignment)
        {
            case "Center":
                fieldObj.Format.HorizontalAlignment = CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum.crAlignmentHorizontalCenter;
                break;
            case "Right":
                fieldObj.Format.HorizontalAlignment = CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum.crAlignmentRight;
                break;
            default:
                fieldObj.Format.HorizontalAlignment = CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum.crAlignmentLeft;
                break;
        }

        rcd.ReportDefController.ReportObjectController.Add(fieldObj, (CrystalDecisions.ReportAppServer.ReportDefModel.Section)section, -1);
    }

    static void AddCrystalParameter(
        ISCDReportClientDocument rcd,
        CrystalDecisions.ReportAppServer.ReportDefModel.ISCRSection section,
        string paramName, int left, int top, int width, int height,
        string fontName = "Segoe UI", float fontSize = 9f, uint color = 0,
        bool bold = false, bool italic = false, string alignment = "Left")
    {
        var paramFields = rcd.DataDefController.DataDefinition.ParameterFields;
        CrystalDecisions.ReportAppServer.DataDefModel.ISCRField resultField = null;
        for (int i = 0; i < paramFields.Count; i++)
        {
            if (paramFields[i].Name == paramName)
            {
                resultField = paramFields[i];
                break;
            }
        }

        if (resultField == null)
        {
            var newParam = new CrystalDecisions.ReportAppServer.DataDefModel.ParameterFieldClass();
            newParam.Name = paramName;
            newParam.ParameterType = CrystalDecisions.ReportAppServer.DataDefModel.CrParameterFieldTypeEnum.crParameterFieldTypeReportParameter;
            newParam.Type = CrystalDecisions.ReportAppServer.DataDefModel.CrFieldValueTypeEnum.crFieldValueTypeStringField;

            rcd.DataDefController.ParameterFieldController.Add(newParam);

            paramFields = rcd.DataDefController.DataDefinition.ParameterFields;
            for (int i = 0; i < paramFields.Count; i++)
            {
                if (paramFields[i].Name == paramName)
                {
                    resultField = paramFields[i];
                    break;
                }
            }
        }

        if (resultField == null)
        {
            Console.WriteLine("Warning: Parameter '" + paramName + "' was added but could not be retrieved. Falling back.");
            AddCrystalText(rcd, section, "txt_" + paramName, left, top, width, height, "[?" + paramName + "]", fontName, fontSize, color, bold, italic, alignment);
            return;
        }

        var fieldObj = new CrystalDecisions.ReportAppServer.ReportDefModel.FieldObjectClass();
        fieldObj.Kind = CrystalDecisions.ReportAppServer.ReportDefModel.CrReportObjectKindEnum.crReportObjectKindField;
        fieldObj.DataSourceName = resultField.FormulaForm;
        fieldObj.FieldValueType = resultField.Type;
        fieldObj.Left = left;
        fieldObj.Top = top;
        fieldObj.Width = width;
        fieldObj.Height = height;
        fieldObj.FontColor = NewFontColor(fontName, fontSize, color, bold, italic);

        switch (alignment)
        {
            case "Center":
                fieldObj.Format.HorizontalAlignment = CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum.crAlignmentHorizontalCenter;
                break;
            case "Right":
                fieldObj.Format.HorizontalAlignment = CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum.crAlignmentRight;
                break;
            default:
                fieldObj.Format.HorizontalAlignment = CrystalDecisions.ReportAppServer.ReportDefModel.CrAlignmentEnum.crAlignmentLeft;
                break;
        }

        rcd.ReportDefController.ReportObjectController.Add(fieldObj, (CrystalDecisions.ReportAppServer.ReportDefModel.Section)section, -1);
    }

    static void AddReportTable(ISCDReportClientDocument rcd, string schemaPath, string tableName)
    {
        PropertyBag logonInfo = new PropertyBag();
        logonInfo.Add("XML File Path", schemaPath);

        PropertyBag attributes = new PropertyBag();
        attributes.Add("Database DLL", "crdb_adoplus.dll");
        attributes.Add("QE_DatabaseType", "ADO.NET (XML)");
        attributes.Add("QE_ServerDescription", "NewDataSet");
        attributes.Add("QE_SQLDB", true);
        attributes.Add("QE_LogonProperties", logonInfo);

        ConnectionInfo connectionInfo = new ConnectionInfo();
        connectionInfo.Kind = CrConnectionInfoKindEnum.crConnectionInfoKindCRQE;
        connectionInfo.Attributes = attributes;

        CrystalDecisions.ReportAppServer.DataDefModel.TableClass table = new CrystalDecisions.ReportAppServer.DataDefModel.TableClass();
        table.ConnectionInfo = connectionInfo;
        table.Name = tableName;
        table.Alias = tableName;

        rcd.DatabaseController.AddTable(table, null);
    }

    static void ExportPreviewPdf(ReportDocument doc, string previewPath)
    {
        doc.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, previewPath);
    }
    #endregion

    #region Schema Exporters
    static void WriteLaporanSchema(string path)
    {
        using (System.Data.DataSet ds = new System.Data.DataSet("MiePermanaReportData"))
        {
            System.Data.DataTable table = new System.Data.DataTable("RiwayatTransaksi");
            table.Columns.Add("Id", typeof(string));
            table.Columns.Add("Waktu", typeof(DateTime));
            table.Columns.Add("Kasir", typeof(string));
            table.Columns.Add("JumlahItem", typeof(int));
            table.Columns.Add("Total", typeof(decimal));
            table.Columns.Add("Status", typeof(string));
            ds.Tables.Add(table);
            ds.WriteXmlSchema(path);
        }
    }

    static void WriteStrukSchema(string path)
    {
        using (System.Data.DataSet ds = new System.Data.DataSet("MiePermanaStrukData"))
        {
            System.Data.DataTable header = new System.Data.DataTable("HeaderStruk");
            header.Columns.Add("TransaksiId", typeof(string));
            header.Columns.Add("Waktu", typeof(DateTime));
            header.Columns.Add("Kasir", typeof(string));
            header.Columns.Add("NamaToko", typeof(string));
            header.Columns.Add("Alamat", typeof(string));
            header.Columns.Add("Telepon", typeof(string));
            header.Columns.Add("Total", typeof(decimal));
            header.Columns.Add("Bayar", typeof(decimal));
            header.Columns.Add("Kembalian", typeof(decimal));

            System.Data.DataTable detail = new System.Data.DataTable("DetailStruk");
            detail.Columns.Add("NamaProduk", typeof(string));
            detail.Columns.Add("Jumlah", typeof(int));
            detail.Columns.Add("HargaSatuan", typeof(decimal));
            detail.Columns.Add("Subtotal", typeof(decimal));

            ds.Tables.Add(header);
            ds.Tables.Add(detail);
            ds.WriteXmlSchema(path);
        }
    }

    static void WriteInventoriSchema(string path)
    {
        using (System.Data.DataSet ds = new System.Data.DataSet("MiePermanaInventoriData"))
        {
            System.Data.DataTable table = new System.Data.DataTable("InventoriProduk");
            table.Columns.Add("NamaProduk", typeof(string));
            table.Columns.Add("Kategori", typeof(string));
            table.Columns.Add("Harga", typeof(int));
            table.Columns.Add("Stok", typeof(int));
            table.Columns.Add("Status", typeof(string));
            ds.Tables.Add(table);
            ds.WriteXmlSchema(path);
        }
    }

    static void WritePenjualanKategoriSchema(string path)
    {
        using (System.Data.DataSet ds = new System.Data.DataSet("MiePermanaPenjualanData"))
        {
            System.Data.DataTable table = new System.Data.DataTable("PenjualanKategori");
            table.Columns.Add("Kategori", typeof(string));
            table.Columns.Add("JumlahTransaksi", typeof(int));
            table.Columns.Add("TotalQty", typeof(int));
            table.Columns.Add("TotalPenjualan", typeof(decimal));
            ds.Tables.Add(table);
            ds.WriteXmlSchema(path);
        }
    }
    #endregion

    #region Report Layout Builders
    static void BuildLaporanDesign(string outputPath, string previewPath, string schemaDir)
    {
        uint accent = NewOleColor(232, 71, 10);
        uint ink = NewOleColor(31, 31, 31);
        uint muted = NewOleColor(107, 114, 128);
        uint border = NewOleColor(222, 217, 211);
        uint success = NewOleColor(22, 163, 74);

        using (ReportDocument doc = new ReportDocument())
        {
            doc.Load(outputPath);
            doc.PrintOptions.NoPrinter = true;
            ISCDReportClientDocument rcd = doc.ReportClientDocument;

            string schemaPath = Path.Combine(schemaDir, "LaporanTransaksiSchema.xsd");
            AddReportTable(rcd, schemaPath, "RiwayatTransaksi");

            var def = rcd.ReportDefController.ReportDefinition;
            var reportHeader = def.ReportHeaderArea.Sections[0];
            var pageHeader = def.PageHeaderArea.Sections[0];
            var detail = def.DetailArea.Sections[0];
            var reportFooter = def.ReportFooterArea.Sections[0];
            var pageFooter = def.PageFooterArea.Sections[0];

            reportHeader.Height = 2100;
            pageHeader.Height = 430;
            detail.Height = 340;
            reportFooter.Height = 950;
            pageFooter.Height = 340;

            // -- REPORT HEADER --
            AddCrystalText(rcd, reportHeader, "txtTopAccent", 0, 20, 11280, 120, "======================================================================", "Consolas", 8.5f, accent, true);
            AddCrystalParameter(rcd, reportHeader, "prmNamaToko", 120, 120, 5200, 340, "Segoe UI", 18f, accent, true);
            AddCrystalParameter(rcd, reportHeader, "prmAlamatToko", 120, 470, 6800, 230, "Segoe UI", 9f, muted);
            AddCrystalText(rcd, reportHeader, "txtJudul", 120, 860, 6800, 290, "LAPORAN RIWAYAT TRANSAKSI", "Segoe UI", 13f, ink, true);
            AddCrystalText(rcd, reportHeader, "txtSubjudul", 120, 1150, 5000, 220, "Laporan ini dihasilkan secara otomatis dari data transaksi.", "Segoe UI", 8.5f, muted);
            AddCrystalText(rcd, reportHeader, "txtFilterLabel", 120, 1500, 900, 170, "FILTER", "Segoe UI", 8f, accent, true);
            AddCrystalParameter(rcd, reportHeader, "prmFilter", 120, 1680, 4300, 170, "Segoe UI", 8.5f, muted);

            AddCrystalFormula(rcd, reportHeader, "frmTanggalCetak", "\"Dicetak: \" + ToText(CurrentDate, \"dd/MM/yyyy\") + \" \" + ToText(CurrentTime, \"HH:mm\")", 7300, 220, 3950, 220, "Segoe UI", 8.25f, muted, false, false, "Right");

            // -- PAGE HEADER --
            AddCrystalText(rcd, pageHeader, "txtHeadingLine", 0, 25, 11280, 120, "-----------------------------------------------------------------------", "Consolas", 8f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrId", 120, 165, 1500, 150, "ID Transaksi", "Segoe UI", 8.5f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrWaktu", 1700, 165, 2050, 150, "Waktu", "Segoe UI", 8.5f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrKasir", 3900, 165, 1900, 150, "Kasir", "Segoe UI", 8.5f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrItem", 6000, 165, 900, 150, "Item", "Segoe UI", 8.5f, accent, true, false, "Right");
            AddCrystalText(rcd, pageHeader, "hdrTotal", 7200, 165, 1850, 150, "Total", "Segoe UI", 8.5f, accent, true, false, "Right");
            AddCrystalText(rcd, pageHeader, "hdrStatus", 9300, 165, 1700, 150, "Status", "Segoe UI", 8.5f, accent, true, false, "Right");

            // -- DETAIL --
            AddCrystalFormula(rcd, detail, "frmTrxId", "{RiwayatTransaksi.Id}", 120, 85, 1500, 150, "Segoe UI", 9f, accent, true);
            AddCrystalFormula(rcd, detail, "frmTrxWaktu", "ToText({RiwayatTransaksi.Waktu}, \"dd/MM/yyyy HH:mm\")", 1700, 85, 2050, 150, "Segoe UI", 9f, ink);
            AddCrystalFormula(rcd, detail, "frmTrxKasir", "{RiwayatTransaksi.Kasir}", 3900, 85, 1900, 150, "Segoe UI", 9f, ink);
            AddCrystalFormula(rcd, detail, "frmTrxJumlahItem", "ToText({RiwayatTransaksi.JumlahItem}, 0)", 6000, 85, 900, 150, "Segoe UI", 9f, ink, false, false, "Right");
            AddCrystalFormula(rcd, detail, "frmTrxTotal", "\"Rp \" + ToText({RiwayatTransaksi.Total}, 0, \".\", \".\")", 7200, 85, 1850, 150, "Segoe UI", 9f, ink, true, false, "Right");
            AddCrystalFormula(rcd, detail, "frmTrxStatus", "{RiwayatTransaksi.Status}", 9300, 85, 1700, 150, "Segoe UI", 9f, success, true, false, "Right");

            AddCrystalText(rcd, detail, "txtRowBottom", 0, 220, 11280, 90, "-----------------------------------------------------------------------", "Consolas", 7.75f, border);

            // -- REPORT FOOTER --
            // Register helper formulas for conditional counts
            var formulaBerhasil = new CrystalDecisions.ReportAppServer.DataDefModel.FormulaFieldClass();
            formulaBerhasil.Text = "If {RiwayatTransaksi.Status} = \"Berhasil\" Then 1 Else 0";
            formulaBerhasil.Name = "frmBerhasilVal";
            formulaBerhasil.Syntax = CrystalDecisions.ReportAppServer.DataDefModel.CrFormulaSyntaxEnum.crFormulaSyntaxCrystal;
            rcd.DataDefController.FormulaFieldController.Add(formulaBerhasil);

            var formulaBatal = new CrystalDecisions.ReportAppServer.DataDefModel.FormulaFieldClass();
            formulaBatal.Text = "If {RiwayatTransaksi.Status} <> \"Berhasil\" Then 1 Else 0";
            formulaBatal.Name = "frmBatalVal";
            formulaBatal.Syntax = CrystalDecisions.ReportAppServer.DataDefModel.CrFormulaSyntaxEnum.crFormulaSyntaxCrystal;
            rcd.DataDefController.FormulaFieldController.Add(formulaBatal);

            AddCrystalText(rcd, reportFooter, "txtRingkasanTitle", 120, 130, 3200, 220, "RINGKASAN LAPORAN", "Segoe UI", 11f, ink, true);
            AddCrystalFormula(rcd, reportFooter, "frmTotalTransaksi", "\"Total \" + ToText(Count({RiwayatTransaksi.Id}), 0) + \" transaksi tercatat\"", 120, 390, 3600, 220, "Segoe UI", 8.75f, muted);
            AddCrystalFormula(rcd, reportFooter, "frmStatusCount", "\"Berhasil: \" + ToText(Sum({@frmBerhasilVal}), 0) + \" | Batal: \" + ToText(Sum({@frmBatalVal}), 0)", 7900, 180, 3000, 160, "Segoe UI", 8.5f, muted);
            AddCrystalFormula(rcd, reportFooter, "frmGrandTotal", "\"Grand Total: Rp \" + ToText(Sum({RiwayatTransaksi.Total}), 0, \".\", \".\")", 7900, 390, 3000, 170, "Segoe UI", 9f, accent, true);

            // -- PAGE FOOTER --
            AddCrystalText(rcd, pageFooter, "txtFooterLine", 0, 70, 11280, 90, "-----------------------------------------------------------------------", "Consolas", 7.75f, border);
            AddCrystalText(rcd, pageFooter, "txtFooterLeft", 120, 160, 5000, 150, "Laporan Riwayat Transaksi - Gerobak Mie Permana", "Segoe UI", 8f, muted);
            AddCrystalFormula(rcd, pageFooter, "frmPageNumber", "\"Halaman \" + ToText(PageNumber, 0) + \" / \" + ToText(TotalPageCount, 0)", 7600, 160, 3400, 150, "Segoe UI", 8f, muted, false, false, "Right");

            doc.SetParameterValue("prmNamaToko", "GEROBAK MIE PERMANA");
            doc.SetParameterValue("prmAlamatToko", "Jl. Raya Mie No. 123 | Telp. 0812-3456-7890");
            doc.SetParameterValue("prmFilter", "Periode: 01/05/2026 - 27/05/2026 | Status: Semua");

            doc.SaveAs(outputPath);
            ExportPreviewPdf(doc, previewPath);
        }
    }

    static void BuildStrukDesign(string outputPath, string previewPath, string schemaDir)
    {
        uint accent = NewOleColor(232, 71, 10);
        uint ink = NewOleColor(31, 31, 31);
        uint muted = NewOleColor(107, 114, 128);
        uint border = NewOleColor(222, 217, 211);

        using (ReportDocument doc = new ReportDocument())
        {
            doc.Load(outputPath);
            doc.PrintOptions.NoPrinter = true;
            ISCDReportClientDocument rcd = doc.ReportClientDocument;

            string schemaPath = Path.Combine(schemaDir, "StrukPembayaranSchema.xsd");
            AddReportTable(rcd, schemaPath, "HeaderStruk");
            AddReportTable(rcd, schemaPath, "DetailStruk");

            var def = rcd.ReportDefController.ReportDefinition;
            var reportHeader = def.ReportHeaderArea.Sections[0];
            var pageHeader = def.PageHeaderArea.Sections[0];
            var detail = def.DetailArea.Sections[0];
            var reportFooter = def.ReportFooterArea.Sections[0];
            var pageFooter = def.PageFooterArea.Sections[0];

            reportHeader.Height = 2000;
            pageHeader.Height = 340;
            detail.Height = 300;
            reportFooter.Height = 900;
            pageFooter.Height = 260;

            // -- REPORT HEADER --
            AddCrystalParameter(rcd, reportHeader, "prmNamaToko", 1680, 120, 8160, 260, "Segoe UI", 16f, accent, true, false, "Center");
            AddCrystalParameter(rcd, reportHeader, "prmAlamatToko", 1800, 430, 7920, 180, "Segoe UI", 8.5f, muted, false, false, "Center");
            AddCrystalParameter(rcd, reportHeader, "prmTeleponToko", 1800, 620, 7920, 180, "Segoe UI", 8.5f, muted, false, false, "Center");
            AddCrystalText(rcd, reportHeader, "txtStrukAccent", 2400, 840, 6720, 100, "============================================================", "Consolas", 7.75f, accent, true, false, "Center");
            AddCrystalText(rcd, reportHeader, "txtStrukTitle", 2400, 980, 6720, 220, "STRUK PEMBAYARAN", "Segoe UI", 10.5f, ink, true, false, "Center");

            AddCrystalFormula(rcd, reportHeader, "frmStrukTrxId", "\"No. Transaksi : \" + {HeaderStruk.TransaksiId}", 2880, 1340, 5400, 170, "Segoe UI", 8.5f, ink);
            AddCrystalFormula(rcd, reportHeader, "frmStrukWaktu", "\"Waktu         : \" + ToText({HeaderStruk.Waktu}, \"dd/MM/yyyy HH:mm\")", 2880, 1540, 5400, 170, "Segoe UI", 8.5f, ink);
            AddCrystalFormula(rcd, reportHeader, "frmStrukKasir", "\"Kasir         : \" + {HeaderStruk.Kasir}", 2880, 1740, 5400, 170, "Segoe UI", 8.5f, ink);

            // -- PAGE HEADER --
            AddCrystalText(rcd, pageHeader, "txtStrukHeaderLine", 2580, 35, 7200, 90, "----------------------------------------------------------", "Consolas", 7.5f, accent, false, false, "Center");
            AddCrystalText(rcd, pageHeader, "hdrItemStruk", 2760, 145, 3600, 130, "Item", "Segoe UI", 8.25f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrQtyStruk", 6720, 145, 780, 130, "Qty", "Segoe UI", 8.25f, accent, true, false, "Right");
            AddCrystalText(rcd, pageHeader, "hdrSubtotalStruk", 7620, 145, 1920, 130, "Subtotal", "Segoe UI", 8.25f, accent, true, false, "Right");

            // -- DETAIL --
            AddCrystalFormula(rcd, detail, "frmStrukNamaProduk", "{DetailStruk.NamaProduk}", 2760, 80, 3600, 140, "Segoe UI", 8.5f, ink);
            AddCrystalFormula(rcd, detail, "frmStrukQty", "ToText({DetailStruk.Jumlah}, 0)", 6720, 80, 780, 140, "Segoe UI", 8.5f, ink, false, false, "Right");
            AddCrystalFormula(rcd, detail, "frmStrukSubtotal", "\"Rp \" + ToText({DetailStruk.Subtotal}, 0, \".\", \".\")", 7620, 80, 1920, 140, "Segoe UI", 8.5f, ink, false, false, "Right");

            AddCrystalText(rcd, detail, "txtStrukRowLine", 2580, 225, 7200, 90, "----------------------------------------------------------", "Consolas", 7.5f, border, false, false, "Center");

            // -- REPORT FOOTER --
            AddCrystalText(rcd, reportFooter, "txtTotalStruk", 4380, 120, 3120, 170, "TOTAL", "Segoe UI", 9f, muted, true);
            AddCrystalFormula(rcd, reportFooter, "frmStrukTotal", "\"Rp \" + ToText({HeaderStruk.Total}, 0, \".\", \".\")", 7620, 120, 1920, 170, "Segoe UI", 9f, accent, true, false, "Right");

            AddCrystalText(rcd, reportFooter, "txtBayarStruk", 4380, 330, 3120, 170, "Bayar", "Segoe UI", 8.5f, muted);
            AddCrystalFormula(rcd, reportFooter, "frmStrukBayar", "\"Rp \" + ToText({HeaderStruk.Bayar}, 0, \".\", \".\")", 7620, 330, 1920, 170, "Segoe UI", 8.5f, ink, false, false, "Right");

            AddCrystalText(rcd, reportFooter, "txtKembalianStruk", 4380, 540, 3120, 170, "Kembalian", "Segoe UI", 8.5f, muted, true);
            AddCrystalFormula(rcd, reportFooter, "frmStrukKembalian", "\"Rp \" + ToText({HeaderStruk.Kembalian}, 0, \".\", \".\")", 7620, 540, 1920, 170, "Segoe UI", 8.5f, accent, true, false, "Right");

            // -- PAGE FOOTER --
            AddCrystalText(rcd, pageFooter, "txtThanks", 2400, 70, 7200, 140, "Terima kasih - selamat menikmati.", "Segoe UI", 8f, muted, false, false, "Center");

            doc.SetParameterValue("prmNamaToko", "GEROBAK MIE PERMANA");
            doc.SetParameterValue("prmAlamatToko", "Jl. Raya Mie No. 123");
            doc.SetParameterValue("prmTeleponToko", "Telp. 0812-3456-7890");

            doc.SaveAs(outputPath);
            ExportPreviewPdf(doc, previewPath);
        }
    }

    static void BuildInventoriDesign(string outputPath, string previewPath, string schemaDir)
    {
        uint accent = NewOleColor(232, 71, 10);
        uint ink = NewOleColor(31, 31, 31);
        uint muted = NewOleColor(107, 114, 128);
        uint success = NewOleColor(22, 163, 74);

        using (ReportDocument doc = new ReportDocument())
        {
            doc.Load(outputPath);
            doc.PrintOptions.NoPrinter = true;
            ISCDReportClientDocument rcd = doc.ReportClientDocument;

            string schemaPath = Path.Combine(schemaDir, "LaporanInventoriSchema.xsd");
            AddReportTable(rcd, schemaPath, "InventoriProduk");

            var def = rcd.ReportDefController.ReportDefinition;
            var reportHeader = def.ReportHeaderArea.Sections[0];
            var pageHeader = def.PageHeaderArea.Sections[0];
            var detail = def.DetailArea.Sections[0];
            var reportFooter = def.ReportFooterArea.Sections[0];
            var pageFooter = def.PageFooterArea.Sections[0];

            reportHeader.Height = 2000;
            pageHeader.Height = 430;
            detail.Height = 340;
            reportFooter.Height = 900;
            pageFooter.Height = 340;

            // -- REPORT HEADER --
            AddCrystalText(rcd, reportHeader, "txtInvAccent", 0, 20, 11280, 120, "======================================================================", "Consolas", 8.5f, accent, true);
            AddCrystalParameter(rcd, reportHeader, "prmNamaToko", 120, 120, 5200, 340, "Segoe UI", 18f, accent, true);
            AddCrystalParameter(rcd, reportHeader, "prmAlamatToko", 120, 470, 6800, 230, "Segoe UI", 9f, muted);
            AddCrystalText(rcd, reportHeader, "txtInvJudul", 120, 860, 6800, 290, "LAPORAN INVENTORI STOK", "Segoe UI", 13f, ink, true);
            AddCrystalParameter(rcd, reportHeader, "prmFilter", 120, 1500, 4300, 170, "Segoe UI", 8.5f, muted);

            AddCrystalFormula(rcd, reportHeader, "frmInvTanggalCetak", "\"Dicetak: \" + ToText(CurrentDate, \"dd/MM/yyyy\") + \" \" + ToText(CurrentTime, \"HH:mm\")", 7300, 860, 3950, 220, "Segoe UI", 8.25f, muted, false, false, "Right");

            // -- PAGE HEADER --
            AddCrystalText(rcd, pageHeader, "hdrInvNo", 120, 165, 500, 150, "No", "Segoe UI", 8.5f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrInvNama", 700, 165, 2800, 150, "Nama Produk", "Segoe UI", 8.5f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrInvKat", 3600, 165, 1500, 150, "Kategori", "Segoe UI", 8.5f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrInvHarga", 5300, 165, 1400, 150, "Harga", "Segoe UI", 8.5f, accent, true, false, "Right");
            AddCrystalText(rcd, pageHeader, "hdrInvStok", 6900, 165, 1100, 150, "Stok", "Segoe UI", 8.5f, accent, true, false, "Right");
            AddCrystalText(rcd, pageHeader, "hdrInvStatus", 8300, 165, 2700, 150, "Status", "Segoe UI", 8.5f, accent, true, false, "Right");

            // -- DETAIL --
            AddCrystalFormula(rcd, detail, "frmInvNo", "ToText(RecordNumber, 0)", 120, 85, 500, 150, "Segoe UI", 9f, ink);
            AddCrystalFormula(rcd, detail, "frmInvNama", "{InventoriProduk.NamaProduk}", 700, 85, 2800, 150, "Segoe UI", 9f, ink, true);
            AddCrystalFormula(rcd, detail, "frmInvKategori", "{InventoriProduk.Kategori}", 3600, 85, 1500, 150, "Segoe UI", 9f, ink);
            AddCrystalFormula(rcd, detail, "frmInvHarga", "\"Rp \" + ToText({InventoriProduk.Harga}, 0, \".\", \".\")", 5300, 85, 1400, 150, "Segoe UI", 9f, ink, false, false, "Right");
            AddCrystalFormula(rcd, detail, "frmInvStok", "ToText({InventoriProduk.Stok}, 0) + \" unit\"", 6900, 85, 1100, 150, "Segoe UI", 9f, ink, false, false, "Right");
            AddCrystalFormula(rcd, detail, "frmInvStatus", "If {InventoriProduk.Stok} < 10 Then \"Low Stock\" Else \"In Stock\"", 8300, 85, 2700, 150, "Segoe UI", 9f, success, true, false, "Right");

            // -- REPORT FOOTER --
            // Register helper formulas for conditional counts
            var formulaInStock = new CrystalDecisions.ReportAppServer.DataDefModel.FormulaFieldClass();
            formulaInStock.Text = "If {InventoriProduk.Stok} >= 10 Then 1 Else 0";
            formulaInStock.Name = "frmInStockVal";
            formulaInStock.Syntax = CrystalDecisions.ReportAppServer.DataDefModel.CrFormulaSyntaxEnum.crFormulaSyntaxCrystal;
            rcd.DataDefController.FormulaFieldController.Add(formulaInStock);

            var formulaLowStock = new CrystalDecisions.ReportAppServer.DataDefModel.FormulaFieldClass();
            formulaLowStock.Text = "If {InventoriProduk.Stok} < 10 Then 1 Else 0";
            formulaLowStock.Name = "frmLowStockVal";
            formulaLowStock.Syntax = CrystalDecisions.ReportAppServer.DataDefModel.CrFormulaSyntaxEnum.crFormulaSyntaxCrystal;
            rcd.DataDefController.FormulaFieldController.Add(formulaLowStock);

            AddCrystalText(rcd, reportFooter, "txtInvRingkasan", 120, 130, 3200, 220, "RINGKASAN INVENTORI", "Segoe UI", 11f, ink, true);
            AddCrystalFormula(rcd, reportFooter, "frmInvStokInfo", "\"In Stock: \" + ToText(Sum({@frmInStockVal}), 0) + \" | Low Stock: \" + ToText(Sum({@frmLowStockVal}), 0)", 7900, 180, 3000, 160, "Segoe UI", 8.5f, muted);
            AddCrystalFormula(rcd, reportFooter, "frmInvTotalStok", "\"Total stok: \" + ToText(Sum({InventoriProduk.Stok}), 0) + \" unit\"", 7900, 390, 3000, 170, "Segoe UI", 9f, accent, true);

            // -- PAGE FOOTER --
            AddCrystalText(rcd, pageFooter, "txtInvFooterLabel", 120, 160, 5000, 150, "Laporan Inventori - Gerobak Mie Permana", "Segoe UI", 8f, muted);
            AddCrystalFormula(rcd, pageFooter, "frmInvPageNumber", "\"Halaman \" + ToText(PageNumber, 0) + \" / \" + ToText(TotalPageCount, 0)", 7600, 160, 3400, 150, "Segoe UI", 8f, muted, false, false, "Right");

            doc.SetParameterValue("prmNamaToko", "GEROBAK MIE PERMANA");
            doc.SetParameterValue("prmAlamatToko", "Jl. Raya Mie No. 123 | Telp. 0812-3456-7890");
            doc.SetParameterValue("prmFilter", "Filter kategori: Semua");

            doc.SaveAs(outputPath);
            ExportPreviewPdf(doc, previewPath);
        }
    }

    static void BuildPenjualanKategoriDesign(string outputPath, string previewPath, string schemaDir)
    {
        uint accent = NewOleColor(232, 71, 10);
        uint ink = NewOleColor(31, 31, 31);
        uint muted = NewOleColor(107, 114, 128);

        using (ReportDocument doc = new ReportDocument())
        {
            doc.Load(outputPath);
            doc.PrintOptions.NoPrinter = true;
            ISCDReportClientDocument rcd = doc.ReportClientDocument;

            string schemaPath = Path.Combine(schemaDir, "LaporanPenjualanKategoriSchema.xsd");
            AddReportTable(rcd, schemaPath, "PenjualanKategori");

            var def = rcd.ReportDefController.ReportDefinition;
            var reportHeader = def.ReportHeaderArea.Sections[0];
            var pageHeader = def.PageHeaderArea.Sections[0];
            var detail = def.DetailArea.Sections[0];
            var reportFooter = def.ReportFooterArea.Sections[0];
            var pageFooter = def.PageFooterArea.Sections[0];

            reportHeader.Height = 1900;
            pageHeader.Height = 430;
            detail.Height = 340;
            reportFooter.Height = 900;
            pageFooter.Height = 340;

            // -- REPORT HEADER --
            AddCrystalText(rcd, reportHeader, "txtKatAccent", 0, 20, 11280, 120, "======================================================================", "Consolas", 8.5f, accent, true);
            AddCrystalParameter(rcd, reportHeader, "prmNamaToko", 120, 120, 5200, 340, "Segoe UI", 18f, accent, true);
            AddCrystalText(rcd, reportHeader, "txtKatJudul", 120, 860, 6800, 290, "LAPORAN PENJUALAN PER KATEGORI", "Segoe UI", 13f, ink, true);
            AddCrystalParameter(rcd, reportHeader, "prmFilter", 120, 1400, 5000, 170, "Segoe UI", 8.5f, muted);

            AddCrystalFormula(rcd, reportHeader, "frmKatTanggalCetak", "\"Dicetak: \" + ToText(CurrentDate, \"dd/MM/yyyy\") + \" \" + ToText(CurrentTime, \"HH:mm\")", 7300, 860, 3950, 220, "Segoe UI", 8.25f, muted, false, false, "Right");

            // -- PAGE HEADER --
            AddCrystalText(rcd, pageHeader, "hdrKatNo", 120, 165, 500, 150, "No", "Segoe UI", 8.5f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrKatNama", 700, 165, 2500, 150, "Kategori", "Segoe UI", 8.5f, accent, true);
            AddCrystalText(rcd, pageHeader, "hdrKatTrx", 3400, 165, 1600, 150, "Transaksi", "Segoe UI", 8.5f, accent, true, false, "Right");
            AddCrystalText(rcd, pageHeader, "hdrKatQty", 5200, 165, 1400, 150, "Qty Terjual", "Segoe UI", 8.5f, accent, true, false, "Right");
            AddCrystalText(rcd, pageHeader, "hdrKatTotal", 6900, 165, 4100, 150, "Total (Rp)", "Segoe UI", 8.5f, accent, true, false, "Right");

            // -- DETAIL --
            AddCrystalFormula(rcd, detail, "frmKatNo", "ToText(RecordNumber, 0)", 120, 85, 500, 150, "Segoe UI", 9f, ink);
            AddCrystalFormula(rcd, detail, "frmKatNama", "{PenjualanKategori.Kategori}", 700, 85, 2500, 150, "Segoe UI", 9f, ink, true);
            AddCrystalFormula(rcd, detail, "frmKatTrx", "ToText({PenjualanKategori.JumlahTransaksi}, 0)", 3400, 85, 1600, 150, "Segoe UI", 9f, ink, false, false, "Right");
            AddCrystalFormula(rcd, detail, "frmKatQty", "ToText({PenjualanKategori.TotalQty}, 0)", 5200, 85, 1400, 150, "Segoe UI", 9f, ink, false, false, "Right");
            AddCrystalFormula(rcd, detail, "frmKatTotal", "\"Rp \" + ToText({PenjualanKategori.TotalPenjualan}, 0, \".\", \".\")", 6900, 85, 4100, 150, "Segoe UI", 9f, ink, true, false, "Right");

            // -- REPORT FOOTER --
            AddCrystalText(rcd, reportFooter, "txtKatRingkasan", 120, 130, 3200, 220, "RINGKASAN PENJUALAN", "Segoe UI", 11f, ink, true);
            AddCrystalFormula(rcd, reportFooter, "frmKatSummaryInfo", "\"Transaksi: \" + ToText(Sum({PenjualanKategori.JumlahTransaksi}), 0) + \" | Qty: \" + ToText(Sum({PenjualanKategori.TotalQty}), 0)", 7900, 180, 3000, 160, "Segoe UI", 8.5f, muted);
            AddCrystalFormula(rcd, reportFooter, "frmKatGrandTotal", "\"Grand Total: Rp \" + ToText(Sum({PenjualanKategori.TotalPenjualan}), 0, \".\", \".\")", 7900, 390, 3000, 170, "Segoe UI", 9f, accent, true);
            AddCrystalFormula(rcd, reportFooter, "frmKatRecordCount", "\"Total \" + ToText(Count({PenjualanKategori.Kategori}), 0) + \" kategori\"", 120, 390, 3600, 170, "Segoe UI", 8.75f, muted);

            // -- PAGE FOOTER --
            AddCrystalText(rcd, pageFooter, "txtKatFooterLabel", 120, 160, 5000, 150, "Laporan Penjualan per Kategori - Gerobak Mie Permana", "Segoe UI", 8f, muted);
            AddCrystalFormula(rcd, pageFooter, "frmKatPageNumber", "\"Halaman \" + ToText(PageNumber, 0) + \" / \" + ToText(TotalPageCount, 0)", 7600, 160, 3400, 150, "Segoe UI", 8f, muted, false, false, "Right");

            doc.SetParameterValue("prmNamaToko", "GEROBAK MIE PERMANA");
            doc.SetParameterValue("prmFilter", "Periode: 01/06/2026 - 07/06/2026");

            doc.SaveAs(outputPath);
            ExportPreviewPdf(doc, previewPath);
        }
    }
    #endregion
}
'@

$sourcePath = Join-Path $scriptRoot "BuildCrystalReports.cs"
$exePath = Join-Path $scriptRoot "BuildCrystalReports.exe"

# Save source code
$csharpSource | Out-File -FilePath $sourcePath -Encoding utf8

Write-Host "Compiling report generation engine..." -ForegroundColor Cyan

$crystalBase = "C:\Program Files (x86)\SAP BusinessObjects\Crystal Reports for .NET Framework 4.0\Common\SAP BusinessObjects Enterprise XI 4.0\win64_x64\dotnet"
$refs = @(
    "CrystalDecisions.Shared.dll",
    "CrystalDecisions.CrystalReports.Engine.dll",
    "CrystalDecisions.ReportAppServer.ClientDoc.dll",
    "CrystalDecisions.ReportAppServer.Controllers.dll",
    "CrystalDecisions.ReportAppServer.DataDefModel.dll",
    "CrystalDecisions.ReportAppServer.ReportDefModel.dll"
) | ForEach-Object { "/r:`"$crystalBase\$_`"" }

$compiler = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path -LiteralPath $compiler)) {
    throw "C# Compiler (csc.exe) not found at $compiler"
}

# Compile
& $compiler /target:exe /out:$exePath $refs $sourcePath | Out-Null

if (-not (Test-Path -LiteralPath $exePath)) {
    throw "Compilation failed, BuildCrystalReports.exe was not created."
}

Write-Host "Running report generation engine..." -ForegroundColor Cyan
$workspaceRoot = (Get-Item $scriptRoot).Parent.Parent.FullName
& $exePath $workspaceRoot

# Clean up
Write-Host "Cleaning up build artifacts..." -ForegroundColor Cyan
Remove-Item -LiteralPath $sourcePath -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath $exePath -Force -ErrorAction SilentlyContinue

Write-Host "Crystal Report designs and previews generated successfully!" -ForegroundColor Green
