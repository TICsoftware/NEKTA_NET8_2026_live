using System.IO.Compression;
using System.Text;
using Core_project_BusinessLogic.BAL;
using Core_project_BusinessLogic.Entity.Manage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nekta_MVC;
using Nekta_MVC.Filters;

namespace Nekta_MVC.Controllers
{
    [Authorize]
    [SessionAuthorize]
    public class ManageEnquiryController : Controller
    {
        private readonly Enquiry_BAL _bal;

        public ManageEnquiryController(IConfiguration configuration)
        {
            _bal = new Enquiry_BAL(configuration);
        }

        [HttpGet]
        public IActionResult Index(DateTime? fromDate, DateTime? toDate)
        {
            var model = BuildIndexModel(fromDate, toDate);
            return View(model);
        }

        [HttpGet]
        public IActionResult ContactUsEnquiry(DateTime? fromDate, DateTime? toDate)
        {
            var model = BuildIndexModel(fromDate, toDate, loadContactUs: true, loadSales: false);
            return View(model);
        }

        [HttpGet]
        public IActionResult SalesEnquiry(DateTime? fromDate, DateTime? toDate)
        {
            var model = BuildIndexModel(fromDate, toDate, loadContactUs: false, loadSales: true);
            return View(model);
        }

        [HttpGet]
        public IActionResult ExportContactUsEnquiry(DateTime? fromDate, DateTime? toDate)
        {
            NormalizeDates(ref fromDate, ref toDate);
            var list = _bal.GetContactUsEnquiryList_BAL(fromDate, toDate);

            var bytes = BuildContactUsExcel(list);
            var fileName = BuildFileName("ContactUsEnquiry", fromDate, toDate);
            return ExcelFile(bytes, fileName);
        }

        [HttpGet]
        public IActionResult ExportSalesEnquiry(DateTime? fromDate, DateTime? toDate)
        {
            NormalizeDates(ref fromDate, ref toDate);
            var list = _bal.GetSalesEnquiryList_BAL(fromDate, toDate);

            var bytes = BuildSalesExcel(list);
            var fileName = BuildFileName("SalesEnquiry", fromDate, toDate);
            return ExcelFile(bytes, fileName);
        }

        private ManageEnquiryIndexModel BuildIndexModel(DateTime? fromDate, DateTime? toDate, bool loadContactUs = true, bool loadSales = true)
        {
            NormalizeDates(ref fromDate, ref toDate);

            var model = new ManageEnquiryIndexModel
            {
                FromDate = fromDate,
                ToDate = toDate,
                ContactUsList = new List<ContactUsEnquiryMaster>(),
                SalesList = new List<SalesEnquiryMaster>()
            };

            try
            {
                if (loadContactUs)
                {
                    model.ContactUsList = _bal.GetContactUsEnquiryList_BAL(fromDate, toDate);
                }

                if (loadSales)
                {
                    model.SalesList = _bal.GetSalesEnquiryList_BAL(fromDate, toDate);
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogError("ManageEnquiry/Index", ex);
                model.ErrorMessage = "Unable to load enquiries. Please try again.";
            }

            return model;
        }

        private static void NormalizeDates(ref DateTime? fromDate, ref DateTime? toDate)
        {
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
            {
                (fromDate, toDate) = (toDate, fromDate);
            }
        }

        private FileContentResult ExcelFile(byte[] bytes, string fileName)
        {
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        private static string BuildFileName(string prefix, DateTime? fromDate, DateTime? toDate)
        {
            if (fromDate.HasValue || toDate.HasValue)
            {
                var fromText = fromDate?.ToString("yyyyMMdd") ?? "start";
                var toText = toDate?.ToString("yyyyMMdd") ?? "end";
                return $"{prefix}_{fromText}_{toText}.xlsx";
            }

            return $"{prefix}_{DateTime.Now:yyyyMMddHHmm}.xlsx";
        }

        private static byte[] BuildContactUsExcel(List<ContactUsEnquiryMaster> list)
        {
            var headers = new[]
            {
                "Full Name", "Designation", "Organisation", "Email", "Phone", "Interest", "City", "Query", "Date"
            };

            var rows = list.Select(item => new[]
            {
                item.FullName ?? string.Empty,
                item.Designation ?? string.Empty,
                item.Organisation ?? string.Empty,
                item.Email ?? string.Empty,
                item.Phone ?? string.Empty,
                item.InterestName ?? string.Empty,
                item.CityName ?? string.Empty,
                item.Query ?? string.Empty,
                item.EnquiryDate?.ToString("dd-MMM-yyyy") ?? string.Empty
            });

            return BuildXlsx("ContactUsEnquiry", headers, rows);
        }

        private static byte[] BuildSalesExcel(List<SalesEnquiryMaster> list)
        {
            var headers = new[]
            {
                "Full Name", "Organisation", "Email", "Phone", "Interest", "Query", "Date"
            };

            var rows = list.Select(item => new[]
            {
                item.FullName ?? string.Empty,
                item.Organisation ?? string.Empty,
                item.Email ?? string.Empty,
                item.Phone ?? string.Empty,
                item.InterestName ?? string.Empty,
                item.Query ?? string.Empty,
                item.EnquiryDate?.ToString("dd-MMM-yyyy") ?? string.Empty
            });

            return BuildXlsx("SalesEnquiry", headers, rows);
        }

        private static byte[] BuildXlsx(string sheetName, string[] headers, IEnumerable<string[]> rows)
        {
            using var stream = new MemoryStream();
            using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, true))
            {
                WriteZipEntry(zip, "[Content_Types].xml",
                    """
                    <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                    <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                      <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                      <Default Extension="xml" ContentType="application/xml"/>
                      <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
                      <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
                      <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
                    </Types>
                    """);

                WriteZipEntry(zip, "_rels/.rels",
                    """
                    <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                    <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                      <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
                    </Relationships>
                    """);

                WriteZipEntry(zip, "xl/workbook.xml",
                    $"""
                    <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                    <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
                      <sheets>
                        <sheet name="{XmlEscape(sheetName)}" sheetId="1" r:id="rId1"/>
                      </sheets>
                    </workbook>
                    """);

                WriteZipEntry(zip, "xl/_rels/workbook.xml.rels",
                    """
                    <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                    <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                      <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
                      <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
                    </Relationships>
                    """);

                WriteZipEntry(zip, "xl/styles.xml",
                    """
                    <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                    <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
                      <fonts count="2">
                        <font><sz val="11"/><name val="Calibri"/></font>
                        <font><b/><sz val="11"/><name val="Calibri"/></font>
                      </fonts>
                      <fills count="2">
                        <fill><patternFill patternType="none"/></fill>
                        <fill><patternFill patternType="gray125"/></fill>
                      </fills>
                      <borders count="1">
                        <border><left/><right/><top/><bottom/><diagonal/></border>
                      </borders>
                      <cellStyleXfs count="1">
                        <xf numFmtId="0" fontId="0" fillId="0" borderId="0"/>
                      </cellStyleXfs>
                      <cellXfs count="2">
                        <xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/>
                        <xf numFmtId="0" fontId="1" fillId="0" borderId="0" xfId="0" applyFont="1"/>
                      </cellXfs>
                    </styleSheet>
                    """);

                WriteZipEntry(zip, "xl/worksheets/sheet1.xml", BuildSheetXml(headers, rows));
            }

            return stream.ToArray();
        }

        private static string BuildSheetXml(string[] headers, IEnumerable<string[]> rows)
        {
            var sb = new StringBuilder();
            sb.Append("""
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
                  <sheetData>
                """);

            sb.Append(BuildRowXml(1, headers, isHeader: true));

            var rowIndex = 2;
            foreach (var row in rows)
            {
                sb.Append(BuildRowXml(rowIndex, row, isHeader: false));
                rowIndex++;
            }

            sb.Append("""
                  </sheetData>
                </worksheet>
                """);

            return sb.ToString();
        }

        private static string BuildRowXml(int rowIndex, string[] values, bool isHeader)
        {
            var sb = new StringBuilder();
            sb.Append("<row r=\"").Append(rowIndex).Append("\">");

            for (var i = 0; i < values.Length; i++)
            {
                var cellRef = GetColumnName(i + 1) + rowIndex;
                sb.Append("<c r=\"").Append(cellRef).Append("\" t=\"inlineStr\"");
                if (isHeader)
                {
                    sb.Append(" s=\"1\"");
                }

                sb.Append("><is><t xml:space=\"preserve\">")
                    .Append(XmlEscape(values[i]))
                    .Append("</t></is></c>");
            }

            sb.Append("</row>");
            return sb.ToString();
        }

        private static string GetColumnName(int columnNumber)
        {
            var name = string.Empty;
            while (columnNumber > 0)
            {
                var remainder = (columnNumber - 1) % 26;
                name = (char)('A' + remainder) + name;
                columnNumber = (columnNumber - 1) / 26;
            }

            return name;
        }

        private static string XmlEscape(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var cleaned = new string(value.Where(ch => !char.IsControl(ch) || ch is '\t' or '\n' or '\r').ToArray());
            return System.Security.SecurityElement.Escape(cleaned) ?? string.Empty;
        }

        private static void WriteZipEntry(ZipArchive zip, string entryName, string content)
        {
            var entry = zip.CreateEntry(entryName, CompressionLevel.Fastest);
            using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
            writer.Write(content);
        }
    }

    public class ManageEnquiryIndexModel
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? ErrorMessage { get; set; }
        public List<ContactUsEnquiryMaster> ContactUsList { get; set; } = new();
        public List<SalesEnquiryMaster> SalesList { get; set; } = new();
    }
}
