using System.Data;
using Core_project_BusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Nekta_BusinessLogic.BAL;
using Nekta_BusinessLogic.Entity;
using Nekta_MVC.Classes;
using Nekta_MVC.Models;
using Newtonsoft.Json;

namespace Nekta_MVC.Controllers;

public class ContactusController : Controller
{
    private readonly ILogger<ContactusController> _logger;
    private readonly IConfiguration _configuration;
    private readonly Contactus_BAL _bal;


    public ContactusController(ILogger<ContactusController> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        _bal = new Contactus_BAL(configuration);

    }

    [HttpGet]
    public IActionResult Index(string title)
    {
        ViewBag.captchapublickey = _configuration["CaptchaKeys:PublicKey"];

        try
        {
            var data = _bal.GetContactUs_BAL(title, 1, 1);
            using var enquiryBal = new ContactusEnquiry_BAL(_configuration);
            ViewBag.CityList = enquiryBal.GetCityList_BAL();
            ViewBag.AreaOfInterestList = enquiryBal.GetAreaOfInterestList_BAL();

            return View(data);
        }
        catch (Exception ex)
        {
            FileLogger.LogError("/Contactus/Index :", ex);
            return View(new ContactUsModel());
        }
        finally
        {
            _bal.Dispose();
        }
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitEnquiry(ContactUsEnquiryModel model)
    {
        NormalizeContactEnquiry(model);

        if (!ModelState.IsValid)
        {
            return InvalidEnquiryResponse();
        }

        if (!await IsCaptchaValidAsync())
        {
            return Json(new
            {
                status = false,
                message = "Please complete the captcha and try again."
            });
        }

        try
        {
            var entity = new ContactUsEnquiry
            {
                FullName = CryptoEngine.Encrypt(model.FullName),
                Designation = CryptoEngine.Encrypt(model.Designation),
                Organisation = CryptoEngine.Encrypt(model.Organisation),
                Email = CryptoEngine.Encrypt(model.Email),
                Phone = CryptoEngine.Encrypt(string.IsNullOrWhiteSpace(model.Phone) ? string.Empty : model.Phone),
                CityId = Convert.ToInt32(model.City),
                City = model.CityName ?? "",
                InterestId = Convert.ToInt32(model.Interest),
                Interest = model.InterestName ?? "",
                Query = CryptoEngine.Encrypt(string.IsNullOrWhiteSpace(model.Message) ? string.Empty : model.Message),
                Consent = model.Consent,
                IPAddress = GetClientIpAddress(),
                FullName_Mail = model.FullName
            };

            // var entity = new ContactUsEnquiry
            // {
            //     FullName = model.FullName,
            //     Designation = model.Designation,
            //     Organisation = model.Organisation,
            //     Email = model.Email,
            //     Phone = model.Phone,
            //     CityId = Convert.ToInt32(model.City),
            //     City = model.CityName ?? "",
            //     InterestId = Convert.ToInt32(model.Interest),
            //     Interest = model.InterestName ?? "",
            //     Query = model.Message,
            //     Consent = model.Consent,
            //     IPAddress = GetClientIpAddress()
            // };

            using var enquiryBal = new ContactusEnquiry_BAL(_configuration);

            DataTable dt = enquiryBal.SubmitEnquiry_BAL(entity);

            string result = dt.Rows[0][0].ToString();

            switch (result)
            {
                case "updated":
                    return Json(new
                    {
                        status = true,
                        message = "Thank you for reaching out. Our team will get back to you within one business day."
                    });

                case "exceeds":
                    return Json(new
                    {
                        status = false,
                        message = "You have exceeded the maximum number of enquiries allowed today."
                    });

                default:
                    return Json(new
                    {
                        status = false,
                        message = "Unable to submit your enquiry. Please try again."
                    });
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError($"{nameof(ContactusController)}/{nameof(SubmitEnquiry)}", ex);

            return Json(new
            {
                status = false,
                message = "Something went wrong while submitting your enquiry."
            });
        }
    }


    // Handles the site-wide "assistant" contact modal rendered from
    // _Layout_home_page.cshtml (Views/CommonComponent/_home_contact_modal_form.cshtml).
    // Kept as a separate action from SubmitEnquiry so the two entry points
    // (dedicated Contact Us page vs. floating modal available on every page)
    // can be tracked/monitored independently, even though they share the
    // same model, BAL and DAL.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitSalesEnquiry(SalesEnquiryModel model)
    {
        NormalizeSalesEnquiry(model);

        if (!ModelState.IsValid)
        {
            return InvalidEnquiryResponse();
        }

        if (!await IsCaptchaValidAsync())
        {
            return Json(new
            {
                status = false,
                message = "Please complete the captcha and try again."
            });
        }

        try
        {
            var entity = new SalesEnquiry
            {
                FullName = CryptoEngine.Encrypt(model.FullName),
                Organisation = CryptoEngine.Encrypt(model.Organisation),
                Email = CryptoEngine.Encrypt(model.Email),
                Phone = CryptoEngine.Encrypt(string.IsNullOrWhiteSpace(model.Phone) ? string.Empty : model.Phone),
                InterestId = Convert.ToInt32(model.Interest),
                Query = CryptoEngine.Encrypt(string.IsNullOrWhiteSpace(model.Message) ? string.Empty : model.Message),
                IPAddress = GetClientIpAddress(),
                FullName_Mail = model.FullName
            };

            using var enquiryBal = new ContactusEnquiry_BAL(_configuration);

            DataTable dt = enquiryBal.SalesEnquiry_BAL(entity);

            string result = dt.Rows[0][0].ToString();

            switch (result)
            {
                case "updated":
                    return Json(new
                    {
                        status = true,
                        message = "Thank you for reaching out. Our team will get back to you within one business day."
                    });

                case "exceeds":
                    return Json(new
                    {
                        status = false,
                        message = "You have exceeded the maximum number of enquiries allowed today."
                    });

                default:
                    return Json(new
                    {
                        status = false,
                        message = "Unable to submit your enquiry. Please try again."
                    });
            }
        }
        catch (Exception ex)
        {
            FileLogger.LogError($"{nameof(ContactusController)}/{nameof(SubmitSalesEnquiry)}", ex);

            return Json(new
            {
                status = false,
                message = "Something went wrong while submitting your enquiry."
            });
        }
    }

    private void NormalizeContactEnquiry(ContactUsEnquiryModel model)
    {
        model.FullName = TrimOrNull(model.FullName);
        model.Designation = TrimOrNull(model.Designation);
        model.Organisation = TrimOrNull(model.Organisation);
        model.Email = TrimOrNull(model.Email)?.ToLowerInvariant();
        model.Phone = TrimOrNull(model.Phone);
        model.City = TrimOrNull(model.City);
        model.CityName = TrimOrNull(model.CityName);
        model.Interest = TrimOrNull(model.Interest);
        model.InterestName = TrimOrNull(model.InterestName);
        model.Message = TrimOrNull(model.Message);

        ModelState.Clear();
        TryValidateModel(model);
    }

    private void NormalizeSalesEnquiry(SalesEnquiryModel model)
    {
        model.FullName = TrimOrNull(model.FullName);
        model.Organisation = TrimOrNull(model.Organisation);
        model.Email = TrimOrNull(model.Email)?.ToLowerInvariant();
        model.Phone = TrimOrNull(model.Phone);
        model.Interest = TrimOrNull(model.Interest);
        model.Message = TrimOrNull(model.Message);

        ModelState.Clear();
        TryValidateModel(model);
    }

    private static string? TrimOrNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private JsonResult InvalidEnquiryResponse()
    {
        var errors = ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                x => x.Key,
                x => x.Value!.Errors.Select(e => e.ErrorMessage).FirstOrDefault() ?? "Invalid input.");

        return Json(new
        {
            status = false,
            message = "Please correct the highlighted fields and try again.",
            errors
        });
    }

    private string GetClientIpAddress()
    {
        var forwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();

        if (!string.IsNullOrWhiteSpace(forwardedFor))
            return forwardedFor.Split(',')[0].Trim();

        return HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
    }

    private async Task<bool> IsCaptchaValidAsync()
    {
        var captchaResponse = Request.Form["g-recaptcha-response"].ToString();
        if (string.IsNullOrWhiteSpace(captchaResponse))
            return false;

        var secret = _configuration["CaptchaKeys:PrivateKey"];
        if (string.IsNullOrWhiteSpace(secret))
            return false;

        try
        {
            using var client = new HttpClient();
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["secret"] = secret,
                ["response"] = captchaResponse
            });

            var response = await client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<CaptchaResponse>(json);

            return result?.Success == true;
        }
        catch (Exception ex)
        {
            FileLogger.LogError($"{nameof(ContactusController)}/{nameof(IsCaptchaValidAsync)}", ex);
            return false;
        }
    }

    // [HttpPost]
    // [ValidateAntiForgeryToken]
    // public IActionResult SubmitEnquiry(ContactUsEnquiryModel model, string title)
    // {
    //     if (!ModelState.IsValid)
    //     {
    //         TempData["ContactUsError"] = "Please correct the highlighted fields and try again.";
    //         return RedirectToAction("Index", new { title = string.IsNullOrWhiteSpace(title) ? "contact" : title });
    //     }

    //     var enquiryBal = new ContactusEnquiry_BAL(_configuration);
    //     try
    //     {
    //         enquiryBal.SubmitEnquiry_BAL(
    //             model.FullName,
    //             model.Designation,
    //             model.Organisation,
    //             model.Email,
    //             model.Phone,
    //             model.City,
    //             model.Interest,
    //             model.Message,
    //             model.Consent);

    //         TempData["ContactUsSuccess"] = "Thank you for reaching out. A member of our team will get back to you within one business day.";
    //     }
    //     catch (Exception ex)
    //     {
    //         FileLogger.LogError("/Contactus/SubmitEnquiry :", ex);
    //         TempData["ContactUsError"] = "Something went wrong while submitting your enquiry. Please try again.";
    //     }
    //     finally
    //     {
    //         enquiryBal.Dispose();
    //     }

    //     return RedirectToAction("Index", new { title = string.IsNullOrWhiteSpace(title) ? "contact" : title });
    // }
}
