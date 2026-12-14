using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Core_project_BusinessLogic.DAL
{
    public class Enquiry_DAL : DBHelper
    {
        public Enquiry_DAL(IConfiguration configuration) : base(configuration)
        {
        }

        public DataTable GetContactUsEnquiryList_DAL(DateTime? fromDate, DateTime? toDate)
        {
            SqlParameter[] parameters =
            {
                CreateDateParameter("@FromDate", fromDate),
                CreateDateParameter("@ToDate", toDate)
            };

            DataSet ds = GetDataSet("sp_GetContactUsEnquiryList", parameters);
            return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
        }

        public DataTable GetSalesEnquiryList_DAL(DateTime? fromDate, DateTime? toDate)
        {
            SqlParameter[] parameters =
            {
                CreateDateParameter("@FromDate", fromDate),
                CreateDateParameter("@ToDate", toDate)
            };

            DataSet ds = GetDataSet("sp_GetSalesEnquiryList", parameters);
            return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
        }

        public DataTable GetCityMaster_DAL()
        {
            DataSet ds = GetDataSet("GetCityMaster");
            return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
        }

        public DataTable GetAreaOfInterestMaster_DAL()
        {
            DataSet ds = GetDataSet("GetAreaOfInterestMaster");
            return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
        }

        private static SqlParameter CreateDateParameter(string name, DateTime? value)
        {
            return new SqlParameter(name, SqlDbType.Date)
            {
                Value = value.HasValue ? value.Value.Date : DBNull.Value
            };
        }
    }
}
