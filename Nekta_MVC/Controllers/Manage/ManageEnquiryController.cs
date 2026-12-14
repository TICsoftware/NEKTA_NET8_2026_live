using System.Data;
using System.Net;
using System.Text;
using Core_project_BusinessLogic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Nekta_BusinessLogic.BAL;
using Nekta_MVC;
using Nekta_MVC.Filters;

namespace Nekta_MVC.Controllers
{
    [Authorize]
    [SessionAuthorize]
    public class ManageEnquiryController : Controller
    {
        private readonly IConfiguration _configuration;

        public ManageEnquiryController(IConfiguration configuration)
        {
            _configuration = configuration;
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
            var lookups = LoadLookups();
            var list = GetContactUsEnquiries(fromDate, toDate, lookups);

            var html = BuildContactUsExcel(list, fromDate, toDate);
            var fileName = BuildFileName("ContactUsEnquiry", fromDate, toDate);
            return ExcelFile(html, fileName);
        }

        [HttpGet]
        public IActionResult ExportSalesEnquiry(DateTime? fromDate, DateTime? toDate)
        {
            NormalizeDates(ref fromDate, ref toDate);
            var lookups = LoadLookups();
            var list = GetSalesEnquiries(fromDate, toDate, lookups);

            var html = BuildSalesExcel(list, fromDate, toDate);
            var fileName = BuildFileName("SalesEnquiry", fromDate, toDate);
            return ExcelFile(html, fileName);
        }

        private ManageEnquiryIndexModel BuildIndexModel(DateTime? fromDate, DateTime? toDate, bool loadContactUs = true, bool loadSales = true)
        {
            NormalizeDates(ref fromDate, ref toDate);

            var model = new ManageEnquiryIndexModel
            {
                FromDate = fromDate,
                ToDate = toDate,
                ContactUsList = new List<ContactUsEnquiryListItem>(),
                SalesList = new List<SalesEnquiryListItem>()
            };

            try
            {
                var lookups = LoadLookups();
                if (loadContactUs)
                {
                    model.ContactUsList = GetContactUsEnquiries(fromDate, toDate, lookups);
                }

                if (loadSales)
                {
                    model.SalesList = GetSalesEnquiries(fromDate, toDate, lookups);
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogError("ManageEnquiry/Index", ex);
                model.ErrorMessage = "Unable to load enquiries. Please try again.";
            }

            return model;
        }

        private EnquiryLookups LoadLookups()
        {
            var lookups = new EnquiryLookups();

            try
            {
                using var enquiryBal = new ContactusEnquiry_BAL(_configuration);

                foreach (var city in enquiryBal.GetCityList_BAL())
                {
                    lookups.Cities[city.CityId] = city.CityName ?? city.CityId.ToString();
                }

                foreach (var interest in enquiryBal.GetAreaOfInterestList_BAL())
                {
                    lookups.Interests[interest.InterestId] = interest.InterestName ?? interest.InterestId.ToString();
                }
            }
            catch (Exception ex)
            {
                FileLogger.LogError("ManageEnquiry/LoadLookups", ex);
            }

            return lookups;
        }

        private List<ContactUsEnquiryListItem> GetContactUsEnquiries(DateTime? fromDate, DateTime? toDate, EnquiryLookups lookups)
        {
            const string sql = @"
SELECT
    Id,
    FullName,
    Designation,
    Organisation,
    Email,
    Phone,
    CityId,
    InterestId,
    Query,
    Consent,
    EnquiryDate,
    EnquiryStatus,
    IPAddress
FROM ContactUsEnquiry
WHERE (@FromDate IS NULL OR CAST(EnquiryDate AS DATE) >= @FromDate)
  AND (@ToDate IS NULL OR CAST(EnquiryDate AS DATE) <= @ToDate)
ORDER BY EnquiryDate DESC, Id DESC";

            var list = new List<ContactUsEnquiryListItem>();

            using var connection = new SqlConnection(GetConnectionString());
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@FromDate", SqlDbType.Date).Value = (object?)fromDate?.Date ?? DBNull.Value;
            command.Parameters.Add("@ToDate", SqlDbType.Date).Value = (object?)toDate?.Date ?? DBNull.Value;

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                int cityId = reader["CityId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CityId"]);
                int interestId = reader["InterestId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["InterestId"]);

                list.Add(new ContactUsEnquiryListItem
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    FullName = SafeDecrypt(reader["FullName"]),
                    Designation = SafeDecrypt(reader["Designation"]),
                    Organisation = SafeDecrypt(reader["Organisation"]),
                    Email = SafeDecrypt(reader["Email"]),
                    Phone = SafeDecrypt(reader["Phone"]),
                    CityId = cityId,
                    CityName = lookups.Cities.TryGetValue(cityId, out var cityName) ? cityName : cityId.ToString(),
                    InterestId = interestId,
                    InterestName = lookups.Interests.TryGetValue(interestId, out var interestName) ? interestName : interestId.ToString(),
                    Query = SafeDecrypt(reader["Query"]),
                    Consent = reader["Consent"] != DBNull.Value && Convert.ToBoolean(reader["Consent"]),
                    EnquiryDate = reader["EnquiryDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["EnquiryDate"]),
                    EnquiryStatus = reader["EnquiryStatus"] == DBNull.Value ? string.Empty : reader["EnquiryStatus"].ToString(),
                    IPAddress = reader["IPAddress"] == DBNull.Value ? string.Empty : reader["IPAddress"].ToString()
                });
            }

            return list;
        }

        private List<SalesEnquiryListItem> GetSalesEnquiries(DateTime? fromDate, DateTime? toDate, EnquiryLookups lookups)
        {
            const string sql = @"
SELECT
    Id,
    FullName,
    Organisation,
    Email,
    Phone,
    InterestId,
    Query,
    EnquiryDate,
    EnquiryStatus,
    IPAddress
FROM SalesEnquiry
WHERE (@FromDate IS NULL OR CAST(EnquiryDate AS DATE) >= @FromDate)
  AND (@ToDate IS NULL OR CAST(EnquiryDate AS DATE) <= @ToDate)
ORDER BY EnquiryDate DESC, Id DESC";

            var list = new List<SalesEnquiryListItem>();

            using var connection = new SqlConnection(GetConnectionString());
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@FromDate", SqlDbType.Date).Value = (object?)fromDate?.Date ?? DBNull.Value;
            command.Parameters.Add("@ToDate", SqlDbType.Date).Value = (object?)toDate?.Date ?? DBNull.Value;

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                int interestId = reader["InterestId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["InterestId"]);

                list.Add(new SalesEnquiryListItem
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    FullName = SafeDecrypt(reader["FullName"]),
                    Organisation = SafeDecrypt(reader["Organisation"]),
                    Email = SafeDecrypt(reader["Email"]),
                    Phone = SafeDecrypt(reader["Phone"]),
                    InterestId = interestId,
                    InterestName = lookups.Interests.TryGetValue(interestId, out var interestName) ? interestName : interestId.ToString(),
                    Query = SafeDecrypt(reader["Query"]),
                    EnquiryDate = reader["EnquiryDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["EnquiryDate"]),
                    EnquiryStatus = reader["EnquiryStatus"] == DBNull.Value ? string.Empty : reader["EnquiryStatus"].ToString(),
                    IPAddress = reader["IPAddress"] == DBNull.Value ? string.Empty : reader["IPAddress"].ToString()
                });
            }

            return list;
        }

        private string GetConnectionString()
        {
            var encrypted = _configuration.GetConnectionString("constr");
            if (string.IsNullOrWhiteSpace(encrypted))
            {
                throw new InvalidOperationException("Database connection is not configured.");
            }

            return Nekta_BusinessLogic.CryptoEngine.Decrypt(encrypted);
        }

        private static string SafeDecrypt(object? value)
        {
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }

            var text = value.ToString();
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            try
            {
                return CryptoEngine.Decrypt(text);
            }
            catch
            {
                return text;
            }
        }

        private static void NormalizeDates(ref DateTime? fromDate, ref DateTime? toDate)
        {
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value.Date > toDate.Value.Date)
            {
                (fromDate, toDate) = (toDate, fromDate);
            }
        }

        private FileContentResult ExcelFile(string html, string fileName)
        {
            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(html)).ToArray();
            return File(bytes, "application/vnd.ms-excel", fileName);
        }

        private static string BuildFileName(string prefix, DateTime? fromDate, DateTime? toDate)
        {
            if (fromDate.HasValue || toDate.HasValue)
            {
                var fromText = fromDate?.ToString("yyyyMMdd") ?? "start";
                var toText = toDate?.ToString("yyyyMMdd") ?? "end";
                return $"{prefix}_{fromText}_{toText}.xls";
            }

            return $"{prefix}_{DateTime.Now:yyyyMMddHHmm}.xls";
        }

        private static string BuildContactUsExcel(List<ContactUsEnquiryListItem> list, DateTime? fromDate, DateTime? toDate)
        {
            var sb = new StringBuilder();
            AppendExcelHeader(sb, "Contact Us Enquiries", fromDate, toDate, list.Count);
            sb.Append("<table border='1'>");
            sb.Append("<tr>");
            sb.Append("<th>Id</th><th>Full Name</th><th>Designation</th><th>Organisation</th><th>Email</th><th>Phone</th>");
            sb.Append("<th>City</th><th>Area of Interest</th><th>Query</th><th>Consent</th><th>Enquiry Date</th><th>Status</th><th>IP Address</th>");
            sb.Append("</tr>");

            foreach (var item in list)
            {
                sb.Append("<tr>");
                sb.Append(Td(item.Id.ToString()));
                sb.Append(Td(item.FullName));
                sb.Append(Td(item.Designation));
                sb.Append(Td(item.Organisation));
                sb.Append(Td(item.Email));
                sb.Append(Td(item.Phone));
                sb.Append(Td(item.CityName));
                sb.Append(Td(item.InterestName));
                sb.Append(Td(item.Query));
                sb.Append(Td(item.Consent ? "Yes" : "No"));
                sb.Append(Td(FormatDate(item.EnquiryDate)));
                sb.Append(Td(item.EnquiryStatus));
                sb.Append(Td(item.IPAddress));
                sb.Append("</tr>");
            }

            sb.Append("</table></body></html>");
            return sb.ToString();
        }

        private static string BuildSalesExcel(List<SalesEnquiryListItem> list, DateTime? fromDate, DateTime? toDate)
        {
            var sb = new StringBuilder();
            AppendExcelHeader(sb, "Sales Enquiries", fromDate, toDate, list.Count);
            sb.Append("<table border='1'>");
            sb.Append("<tr>");
            sb.Append("<th>Id</th><th>Full Name</th><th>Organisation</th><th>Email</th><th>Phone</th>");
            sb.Append("<th>Area of Interest</th><th>Query</th><th>Enquiry Date</th><th>Status</th><th>IP Address</th>");
            sb.Append("</tr>");

            foreach (var item in list)
            {
                sb.Append("<tr>");
                sb.Append(Td(item.Id.ToString()));
                sb.Append(Td(item.FullName));
                sb.Append(Td(item.Organisation));
                sb.Append(Td(item.Email));
                sb.Append(Td(item.Phone));
                sb.Append(Td(item.InterestName));
                sb.Append(Td(item.Query));
                sb.Append(Td(FormatDate(item.EnquiryDate)));
                sb.Append(Td(item.EnquiryStatus));
                sb.Append(Td(item.IPAddress));
                sb.Append("</tr>");
            }

            sb.Append("</table></body></html>");
            return sb.ToString();
        }

        private static void AppendExcelHeader(StringBuilder sb, string title, DateTime? fromDate, DateTime? toDate, int count)
        {
            sb.Append("<html><head><meta charset='utf-8' /></head><body>");
            sb.Append("<h3>").Append(WebUtility.HtmlEncode(title)).Append("</h3>");
            sb.Append("<p>Date range: ")
                .Append(WebUtility.HtmlEncode(fromDate?.ToString("dd-MMM-yyyy") ?? "All"))
                .Append(" to ")
                .Append(WebUtility.HtmlEncode(toDate?.ToString("dd-MMM-yyyy") ?? "All"))
                .Append("</p>");
            sb.Append("<p>Total records: ").Append(count).Append("</p>");
        }

        private static string Td(string? value)
        {
            return "<td>" + WebUtility.HtmlEncode(value ?? string.Empty) + "</td>";
        }

        private static string FormatDate(DateTime? value)
        {
            return value?.ToString("dd-MMM-yyyy HH:mm") ?? string.Empty;
        }
    }

    public class ManageEnquiryIndexModel
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? ErrorMessage { get; set; }
        public List<ContactUsEnquiryListItem> ContactUsList { get; set; } = new();
        public List<SalesEnquiryListItem> SalesList { get; set; } = new();
    }

    public class ContactUsEnquiryListItem
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Designation { get; set; }
        public string? Organisation { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int CityId { get; set; }
        public string? CityName { get; set; }
        public int InterestId { get; set; }
        public string? InterestName { get; set; }
        public string? Query { get; set; }
        public bool Consent { get; set; }
        public DateTime? EnquiryDate { get; set; }
        public string? EnquiryStatus { get; set; }
        public string? IPAddress { get; set; }
    }

    public class SalesEnquiryListItem
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Organisation { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int InterestId { get; set; }
        public string? InterestName { get; set; }
        public string? Query { get; set; }
        public DateTime? EnquiryDate { get; set; }
        public string? EnquiryStatus { get; set; }
        public string? IPAddress { get; set; }
    }

    internal class EnquiryLookups
    {
        public Dictionary<int, string> Cities { get; } = new();
        public Dictionary<int, string> Interests { get; } = new();
    }
}
