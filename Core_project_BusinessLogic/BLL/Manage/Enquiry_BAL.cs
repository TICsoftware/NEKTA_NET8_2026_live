using System.Data;
using Core_project_BusinessLogic.DAL;
using Core_project_BusinessLogic.Entity.Manage;
using Microsoft.Extensions.Configuration;

namespace Core_project_BusinessLogic.BAL
{
    public class Enquiry_BAL : IDisposable
    {
        private readonly Enquiry_DAL _dal;

        public Enquiry_BAL(IConfiguration configuration)
        {
            _dal = new Enquiry_DAL(configuration);
        }

        public List<ContactUsEnquiryMaster> GetContactUsEnquiryList_BAL(DateTime? fromDate, DateTime? toDate)
        {
            var lookups = LoadLookups();
            DataTable dt = _dal.GetContactUsEnquiryList_DAL(fromDate, toDate);
            var list = new List<ContactUsEnquiryMaster>();

            foreach (DataRow row in dt.Rows)
            {
                int cityId = GetInt(row, "CityId");
                int interestId = GetInt(row, "InterestId");

                list.Add(new ContactUsEnquiryMaster
                {
                    Id = GetInt(row, "Id"),
                    FullName = DecryptValue(row, "FullName"),
                    Designation = DecryptValue(row, "Designation"),
                    Organisation = DecryptValue(row, "Organisation"),
                    Email = DecryptValue(row, "Email"),
                    Phone = DecryptValue(row, "Phone"),
                    CityId = cityId,
                    CityName = lookups.Cities.TryGetValue(cityId, out var cityName) ? cityName : cityId.ToString(),
                    InterestId = interestId,
                    InterestName = lookups.Interests.TryGetValue(interestId, out var interestName) ? interestName : interestId.ToString(),
                    Query = DecryptValue(row, "Query"),
                    Consent = row.Table.Columns.Contains("Consent") && row["Consent"] != DBNull.Value && Convert.ToBoolean(row["Consent"]),
                    EnquiryDate = GetDate(row, "EnquiryDate"),
                    EnquiryStatus = GetString(row, "EnquiryStatus"),
                    IPAddress = GetString(row, "IPAddress")
                });
            }

            return list;
        }

        public List<SalesEnquiryMaster> GetSalesEnquiryList_BAL(DateTime? fromDate, DateTime? toDate)
        {
            var lookups = LoadLookups();
            DataTable dt = _dal.GetSalesEnquiryList_DAL(fromDate, toDate);
            var list = new List<SalesEnquiryMaster>();

            foreach (DataRow row in dt.Rows)
            {
                int interestId = GetInt(row, "InterestId");

                list.Add(new SalesEnquiryMaster
                {
                    Id = GetInt(row, "Id"),
                    FullName = DecryptValue(row, "FullName"),
                    Organisation = DecryptValue(row, "Organisation"),
                    Email = DecryptValue(row, "Email"),
                    Phone = DecryptValue(row, "Phone"),
                    InterestId = interestId,
                    InterestName = lookups.Interests.TryGetValue(interestId, out var interestName) ? interestName : interestId.ToString(),
                    Query = DecryptValue(row, "Query"),
                    EnquiryDate = GetDate(row, "EnquiryDate"),
                    EnquiryStatus = GetString(row, "EnquiryStatus"),
                    IPAddress = GetString(row, "IPAddress")
                });
            }

            return list;
        }

        private EnquiryLookupMaps LoadLookups()
        {
            var lookups = new EnquiryLookupMaps();

            foreach (DataRow row in _dal.GetCityMaster_DAL().Rows)
            {
                int cityId = GetInt(row, "CityId");
                lookups.Cities[cityId] = GetString(row, "CityName");
            }

            foreach (DataRow row in _dal.GetAreaOfInterestMaster_DAL().Rows)
            {
                int interestId = GetInt(row, "InterestId");
                lookups.Interests[interestId] = GetString(row, "InterestName");
            }

            return lookups;
        }

        private static string DecryptValue(DataRow row, string columnName)
        {
            var text = GetString(row, columnName);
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
                return string.Empty;
            }
        }

        private static int GetInt(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return 0;
            }

            return Convert.ToInt32(row[columnName]);
        }

        private static DateTime? GetDate(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return null;
            }

            return Convert.ToDateTime(row[columnName]);
        }

        private static string GetString(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return string.Empty;
            }

            return row[columnName]?.ToString() ?? string.Empty;
        }

        public void Dispose()
        {
            _dal.Dispose();
        }

        private class EnquiryLookupMaps
        {
            public Dictionary<int, string> Cities { get; } = new();
            public Dictionary<int, string> Interests { get; } = new();
        }
    }
}
