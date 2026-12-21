using System;
using System.Data;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Nekta_BusinessLogic.Common;
using Nekta_BusinessLogic.DAL;
using Nekta_BusinessLogic.Entity;



namespace Nekta_BusinessLogic.BAL
{
    // Dedicated BAL for the Contact Us enquiry form submission, kept
    // separate from Contactus_BAL (which only reads page content).
    public class ContactusEnquiry_BAL : IDisposable
    {
        private readonly ContactusEnquiry_DAL _dal;
        private readonly IConfiguration _configuration;


        public ContactusEnquiry_BAL(IConfiguration configuration)
        {
            _dal = new ContactusEnquiry_DAL(configuration);
            _configuration = configuration;
        }

        // public int SubmitEnquiry_BAL(ContactUsEnquiry model)
        // {
        //     return _dal.AddContactUsEnquiry_DAL(model);
        // }

        public DataTable SubmitEnquiry_BAL(ContactUsEnquiry model)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _dal.AddContactUsEnquiry_DAL(model);
                if (dt.Rows[0][0].ToString() == "updated")
                {
                    SendMail(MailEnquiryContent(model), "New Requirement Enquiry from " + model.FullName_Mail);
                }
            }
            catch (Exception ex)
            {
                dt.Rows[0][0] = ex.Message.ToString();
            }
            finally
            {

            }

            return dt;
        }


        public DataTable SalesEnquiry_BAL(SalesEnquiry model)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = _dal.AddSalesEnquiry_DAL(model);
                if (dt.Rows[0][0].ToString() == "updated")
                {
                    SendMail(MailSalesEnquiryContent(model), "New Requirement Enquiry from " + model.FullName_Mail);
                }
            }
            catch (Exception ex)
            {
                dt.Rows[0][0] = ex.Message.ToString();
            }
            finally
            {

            }

            return dt;
        }


        public void SendMail(string emailContent, string subject)
        {
            try
            {
                var settings = _configuration.GetSection("MailSetting");

                string host = settings["hostname"] ?? string.Empty;
                string username = settings["mailusername"] ?? string.Empty;
                string password = settings["mailpassword"] ?? string.Empty;
                string from = settings["From"] ?? string.Empty;
                string to = settings["To"] ?? string.Empty;
                string displayName = settings["DisplayName"] ?? string.Empty;


                int.TryParse(settings["Port"], out int port);

                if (string.IsNullOrWhiteSpace(host) ||
                    string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(from) ||
                    string.IsNullOrWhiteSpace(to))
                {
                    throw new Exception("Mail settings are missing or invalid.");
                }

                using var message = new MailMessage();

                message.From = new MailAddress(from, displayName);

                // Multiple email addresses separated by comma
                foreach (var email in to.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    message.To.Add(email.Trim());
                }

                message.Subject = subject ?? string.Empty;
                message.Body = emailContent ?? string.Empty;
                message.IsBodyHtml = true;

                using var smtp = new SmtpClient(host)
                {
                    Port = port > 0 ? port : 587,
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(username, password)
                };

                smtp.Send(message);
            }
            catch (Exception ex)
            {
                NektaFileLogger.LogError("EmailService/SendMail", ex);
                throw new Exception("Email sending failed: " + ex.Message, ex);
            }
        }


        // public void SendMail(string emailContent, string subject)
        // {
        //     try
        //     {
        //         var settings = _configuration.GetSection("EmailSettings");

        //         using var message = new MailMessage();

        //         string displayName = settings["DisplayName"];

        //         message.To.Add(new MailAddress(settings["To"]!, settings["DisplayName"]));



        //         message.From = new MailAddress(settings["From"]!, displayName);
        //         message.Subject = subject;
        //         message.Body = emailContent;
        //         message.IsBodyHtml = true;

        //         using var smtp = new SmtpClient(settings["Host"])
        //         {
        //             Port = Convert.ToInt32(settings["Port"]),
        //             EnableSsl = true,
        //             UseDefaultCredentials = false,
        //             Credentials = new NetworkCredential(
        //                 settings["Username"],
        //                 settings["Password"])
        //         };

        //         smtp.Send(message);
        //     }
        //     catch (Exception ex)
        //     {
        //         NektaFileLogger.LogError("EmailService/SendMail", ex);
        //     }
        // }


        public string MailEnquiryContent(ContactUsEnquiry obj)
        {
            string bodyhtmlcontent =
                "<h4>Dear Team,</h4>" +
                "<p>Please find below the Enquiry details submitted through the website.</p>" +

                "<table border='1' cellpadding='6' cellspacing='0' style='border-collapse:collapse;'>"
                + "<tbody>"

                + "<tr>"
                + "<td><strong>Full Name</strong></td>"
                + "<td>" + Encode(CryptoEngine.Decrypt(obj.FullName)) + "</td>"
                + "</tr>"

                + (!string.IsNullOrWhiteSpace(obj.Designation)
                    ? "<tr><td><strong>Designation</strong></td><td>" + Encode(CryptoEngine.Decrypt(obj.Designation)) + "</td></tr>"
                    : "")

                + "<tr>"
                + "<td><strong>Organisation</strong></td>"
                + "<td>" + Encode(CryptoEngine.Decrypt(obj.Organisation)) + "</td>"
                + "</tr>"

                + "<tr>"
                + "<td><strong>Email</strong></td>"
                + "<td>" + Encode(CryptoEngine.Decrypt(obj.Email)) + "</td>"
                + "</tr>"

                + "<tr>"
                + "<td><strong>Phone</strong></td>"
                + "<td>" + Encode(CryptoEngine.Decrypt(obj.Phone)) + "</td>"
                + "</tr>"

                + "<tr>"
                + "<td><strong>City</strong></td>"
                + "<td>" + Encode(obj.City) + "</td>"
                + "</tr>"

                + "<tr>"
                + "<td><strong>Area of Interest</strong></td>"
                + "<td>" + Encode(obj.Interest) + "</td>"
                + "</tr>"

                + (!string.IsNullOrWhiteSpace(obj.Query)
                    ? "<tr><td><strong>Message</strong></td><td>" + Encode(CryptoEngine.Decrypt(obj.Query)) + "</td></tr>"
                    : "")


                + "</tbody>"
                + "</table>"

                + "<br/>"
                + "<p><strong>Regards,</strong><br/>"
                + "<strong>Nekta Foods</strong></p>";

            return bodyhtmlcontent;
        }


        public string MailSalesEnquiryContent(SalesEnquiry obj)
        {
            string bodyhtmlcontent =
                "<h4>Dear Team,</h4>" +
                "<p>Please find below the Sales Enquiry details submitted through the website.</p>" +

                "<table border='1' cellpadding='6' cellspacing='0' style='border-collapse:collapse; width:100%;'>" +
                "<tbody>" +

                "<tr>" +
                "<td><strong>Full Name</strong></td>" +
                "<td>" + Encode(CryptoEngine.Decrypt(obj.FullName)) + "</td>" +
                "</tr>" +

                "<tr>" +
                "<td><strong>Organisation</strong></td>" +
                "<td>" + Encode(CryptoEngine.Decrypt(obj.Organisation)) + "</td>" +
                "</tr>" +

                "<tr>" +
                "<td><strong>Email</strong></td>" +
                "<td>" + Encode(CryptoEngine.Decrypt(obj.Email)) + "</td>" +
                "</tr>" +

                "<tr>" +
                "<td><strong>Phone</strong></td>" +
                "<td>" + Encode(CryptoEngine.Decrypt(obj.Phone)) + "</td>" +
                "</tr>" +

                "<tr>" +
                "<td><strong>Area of Interest</strong></td>" +
                "<td>" + Encode(obj.Interest) + "</td>" +
                "</tr>" +

                (!string.IsNullOrWhiteSpace(obj.Query)
                    ? "<tr><td><strong>Message</strong></td><td>" + Encode(CryptoEngine.Decrypt(obj.Query)) + "</td></tr>"
                    : "") +

                "</tbody>" +
                "</table>" +

                "<br/>" +
                "<p><strong>Regards,</strong><br/>" +
                "<strong>Nekta Foods Website</strong></p>";

            return bodyhtmlcontent;
        }

        private static string Encode(string? value)
            => WebUtility.HtmlEncode(value ?? string.Empty);


        public List<CityMaster> GetCityList_BAL()
        {
            DataSet ds = _dal.GetCityList_DAL();

            List<CityMaster> list = new List<CityMaster>();

            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    list.Add(new CityMaster
                    {
                        CityId = Convert.ToInt32(row["CityId"]),
                        CityName = row["CityName"].ToString()
                    });
                }
            }

            return list;
        }

        public List<AreaOfInterestMaster> GetAreaOfInterestList_BAL()
        {
            DataSet ds = _dal.GetAreaOfInterestList_DAL();

            List<AreaOfInterestMaster> list = new List<AreaOfInterestMaster>();

            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    list.Add(new AreaOfInterestMaster
                    {
                        InterestId = Convert.ToInt32(row["InterestId"]),
                        InterestName = row["InterestName"].ToString()
                    });
                }
            }

            return list;
        }

        public void Dispose()
        {
            _dal.Dispose();
        }
    }
}
