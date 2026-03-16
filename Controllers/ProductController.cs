using ClosedXML.Excel;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.IO;
using System.Linq;
using TableAPI.BAL;
using TableAPI.Common;

namespace TableAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductBAL _bal;

        public ProductController(ProductBAL bal)
        {
            _bal = bal;
        }

        // 🔹 Normal API (Grid)
        [HttpGet("all")]
        public IActionResult GetAllProducts()
        {
            var data = _bal.GetProducts();

            return Ok(new ApiResponse<object>(
                true,
                "Data fetched successfully",
                data
            ));
        }

        [HttpGet("paged")]
        public IActionResult GetPagedProducts( int page = 1, int pageSize = 20, string search = null, string sortColumn = "id", string sortDirection = "asc"
        )
        {
            try
            {
                var result = _bal.GetPagedProducts(page, pageSize, search, sortColumn, sortDirection);

                return Ok(new
                {
                    success = true,
                    data = result.Data,
                    totalCount = result.TotalCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // 🔹 Export Excel
        //[HttpGet("export-excel")]
        //public IActionResult ExportExcel()
        //{
        //    var data = _bal.GetProductsForExport();

        //    using (var workbook = new XLWorkbook())
        //    {
        //        var worksheet = workbook.Worksheets.Add("Products");

        //        // Headers
        //        for (int i = 0; i < data.Columns.Count; i++)
        //        {
        //            worksheet.Cell(1, i + 1).Value =
        //                FormatHeader(data.Columns[i].ColumnName);
        //        }

        //        // Rows
        //        for (int i = 0; i < data.Rows.Count; i++)
        //        {
        //            for (int j = 0; j < data.Columns.Count; j++)
        //            {
        //                worksheet.Cell(i + 2, j + 1)
        //                         .Value = data.Rows[i][j]?.ToString();
        //            }
        //        }

        //        using (var stream = new MemoryStream())
        //        {
        //            workbook.SaveAs(stream);
        //            var content = stream.ToArray();

        //            return File(
        //                content,
        //                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //                "Products.xlsx"
        //            );
        //        }
        //    }
        //}

        //// 🔹 Export PDF
        //[HttpGet("export-pdf")]
        //public IActionResult ExportPdf()
        //{
        //    var data = _bal.GetProductsForExport();

        //    using (var stream = new MemoryStream())
        //    {
        //        var writer = new PdfWriter(stream);
        //        var pdf = new PdfDocument(writer);

        //        var document = new Document(pdf, PageSize.A4.Rotate());
        //        document.SetMargins(20, 10, 20, 10);

        //        // 🔹 Load bold font
        //        PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
        //        PdfFont normalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

        //        // Title
        //        document.Add(
        //            new Paragraph("Product List")
        //                .SetFont(boldFont)
        //                .SetFontSize(7)
        //        );

        //        Table table = new Table(data.Columns.Count);
        //        table.SetWidth(UnitValue.CreatePercentValue(100));
        //        table.SetFont(normalFont);
        //        table.SetFontSize(8);

        //        // Headers
        //        foreach (DataColumn column in data.Columns)
        //        {
        //            table.AddHeaderCell(
        //                new Cell().Add(
        //                    new Paragraph(FormatHeader(column.ColumnName))
        //                        .SetFont(boldFont)
        //                )
        //            );
        //        }

        //        // Rows
        //        foreach (DataRow row in data.Rows)
        //        {
        //            foreach (var cell in row.ItemArray)
        //            {
        //                string value = cell?.ToString();

        //                if (decimal.TryParse(value, out decimal dec))
        //                    value = dec.ToString("0.##");

        //                table.AddCell(new Cell().Add(
        //                    new Paragraph(value).SetFont(normalFont)
        //                ));
        //            }
        //        }

        //        document.Add(table);
        //        document.Close();

        //        return File(
        //            stream.ToArray(),
        //            "application/pdf",
        //            "Products.pdf"
        //        );
        //    }
        //}

        // 🔹 Format Header (product_name → Product Name)

        // =====================================================
        // EXPORT EXCEL
        // =====================================================
        [HttpGet("export-excel")]
        public IActionResult ExportExcel(string search = null)
        {
            var data = GetExportData(search);
            return GenerateExcel(data);
        }

        // =====================================================
        // EXPORT PDF
        // =====================================================
        [HttpGet("export-pdf")]
        public IActionResult ExportPdf(string search = null)
        {
            var data = GetExportData(search);
            return GeneratePdf(data);
        }

        // =====================================================
        // COMMON DATA METHOD
        // =====================================================
        private DataTable GetExportData(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return _bal.GetProductsForExport();   // ALL DATA

            return _bal.GetFilteredProducts(search); // FILTERED DATA
        }

        // =====================================================
        // EXCEL GENERATOR
        // =====================================================
        private IActionResult GenerateExcel(DataTable data)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Products");

            // 🔹 Headers
            for (int i = 0; i < data.Columns.Count; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = FormatHeader(data.Columns[i].ColumnName);
                cell.Style.Font.Bold = true;
            }

            // 🔹 Rows (FIXED ClosedXML Issue)
            for (int i = 0; i < data.Rows.Count; i++)
            {
                for (int j = 0; j < data.Columns.Count; j++)
                {
                    var value = data.Rows[i][j];

                    var cell = worksheet.Cell(i + 2, j + 1);

                    if (value == DBNull.Value)
                        cell.Value = "";
                    else if (decimal.TryParse(value.ToString(), out var dec))
                        cell.Value = dec;
                    else if (DateTime.TryParse(value.ToString(), out var dt))
                        cell.Value = dt;
                    else
                        cell.Value = value.ToString();
                }
            }

            worksheet.Columns().AdjustToContents();
            worksheet.SheetView.FreezeRows(1);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Products.xlsx"
            );
        }

        // =====================================================
        // PDF GENERATOR
        // =====================================================
        private IActionResult GeneratePdf(DataTable data)
        {
            using var stream = new MemoryStream();

            var writer = new PdfWriter(stream);
            var pdf = new PdfDocument(writer);

            var document = new Document(pdf, PageSize.A4.Rotate());
            document.SetMargins(20, 10, 20, 10);

            PdfFont boldFont =
                PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

            PdfFont normalFont =
                PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // Title
            document.Add(
                new Paragraph("Product List")
                    .SetFont(boldFont)
                    .SetFontSize(8)
            );

            Table table = new Table(data.Columns.Count);
            table.SetWidth(UnitValue.CreatePercentValue(100));
            table.SetFontSize(8);

            // 🔹 Headers
            foreach (DataColumn column in data.Columns)
            {
                table.AddHeaderCell(
                    new Cell().Add(
                        new Paragraph(
                            FormatHeader(column.ColumnName)
                        ).SetFont(boldFont)
                    )
                );
            }

            // 🔹 Rows
            foreach (DataRow row in data.Rows)
            {
                foreach (var cellValue in row.ItemArray)
                {
                    table.AddCell(
                        new Cell().Add(
                            new Paragraph(cellValue?.ToString() ?? "")
                                .SetFont(normalFont)
                        )
                    );
                }
            }

            document.Add(table);
            document.Close();

            return File(
                stream.ToArray(),
                "application/pdf",
                "Products.pdf"
            );
        }
        private string FormatHeader(string header)
        {
            return string.Join(" ",
                header.Split('_')
                      .Select(word =>
                          char.ToUpper(word[0]) +
                          word.Substring(1).ToLower()));
        }
    }
}