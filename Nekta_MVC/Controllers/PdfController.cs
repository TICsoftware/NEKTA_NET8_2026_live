using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nekta_MVC.Models;
using Nekta_MVC.Classes;
using Core_project_BusinessLogic;
using Nekta_BusinessLogic.BAL;
using Nekta_BusinessLogic.Entity;
using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nekta_MVC;


namespace Nekta_MVC.Controllers;

public class PdfController : Controller
{
    private readonly ILogger<PdfController> _logger;
    private readonly IWebHostEnvironment _environment;


    public PdfController(ILogger<PdfController> logger, IConfiguration configuration, IWebHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public IActionResult Index()
    {
        return View();
    }

   [HttpGet]
    public IActionResult ViewPolicyPdf(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return BadRequest();

        // Only allow files from uploads/pdf
        var normalizedPath = CryptoEngine.Decrypt(filePath).ToString().Replace('\\', '/').TrimStart('/');

        if (!normalizedPath.StartsWith(
            "uploads/pdf/",
            StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest();
        }

        var relativePath = normalizedPath.Replace(
            '/',
            Path.DirectorySeparatorChar);

        var allowedRoot = Path.GetFullPath(
            Path.Combine(_environment.WebRootPath, "uploads", "pdf"));

        var fullPath = Path.GetFullPath(
            Path.Combine(_environment.WebRootPath, relativePath));

        // Prevent directory traversal
        if (!fullPath.StartsWith(
            allowedRoot + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest();
        }

        // Validate extension
        if (!string.Equals(
            Path.GetExtension(fullPath),
            ".pdf",
            StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest();
        }

        if (!System.IO.File.Exists(fullPath))
            return NotFound();

        Response.Headers["Cache-Control"] = "private, no-store";
        Response.Headers["X-Content-Type-Options"] = "nosniff";

        return View(
            "~/Views/Pdf/SecurePdfViewer.cshtml",
            "/" + normalizedPath
        );
    }





}
