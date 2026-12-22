using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using System.Security.Cryptography;

public class CspMiddleware
{
    private readonly RequestDelegate _next;

    public CspMiddleware(RequestDelegate next)
    {
        _next = next;
    }


    public async Task InvokeAsync(HttpContext context)
    {
        var nonceBytes = RandomNumberGenerator.GetBytes(32);
        var nonce = Convert.ToBase64String(nonceBytes);

        context.Items["CSPNonce"] = nonce;

        var csp =
            "default-src 'self'; " +

            "script-src 'self' " +
            "https://www.google.com " +
            "https://www.gstatic.com " +
            "https://www.googletagmanager.com " +
            "https://www.google-analytics.com " +
            "https://analytics.google.com " +
            "https://www.google.co.in " +
            "https://googleads.g.doubleclick.net " +
            "https://www.googleadservices.com " +
            "https://cdn.jsdelivr.net " +
            "https://code.jquery.com " +
            "https://cdnjs.cloudflare.com " +
            $"'nonce-{nonce}'; " +

            "style-src 'self' " +
            "https://fonts.googleapis.com " +
            "https://cdn.jsdelivr.net " +
            "https://cdnjs.cloudflare.com " +
            "'unsafe-inline'; " +

            "style-src-elem 'self' " +
            "https://fonts.googleapis.com " +
            "https://cdn.jsdelivr.net " +
            "https://cdnjs.cloudflare.com " +
            "'unsafe-inline'; " +

            "style-src-attr 'unsafe-inline'; " +

            "font-src 'self' " +
            "https://fonts.gstatic.com " +
            "https://cdnjs.cloudflare.com " +
            "data:; " +

            "img-src 'self' " +
            "https://i.ytimg.com " +
            "https://www.googletagmanager.com " +
            "https://www.google.com " +
            "https://www.gstatic.com " +
            "https://www.google.co.in " +
            "https://www.google-analytics.com " +
            "https://www.googleadservices.com " +
            "https://googleads.g.doubleclick.net " +
            "https://*.doubleclick.net " +
            "https://cdnjs.cloudflare.com " +
            "data: blob:; " +

            "media-src 'self'; " +

            "connect-src 'self' " +
            "https://www.google.com " +
            "https://www.gstatic.com " +
            "https://www.googletagmanager.com " +
            "https://www.google-analytics.com " +
            "https://analytics.google.com " +
            "https://www.google.co.in " +
            "https://stats.g.doubleclick.net " +
            "https://ad.doubleclick.net " +
            "https://www.googleadservices.com " +
            "https://cdn.jsdelivr.net " +
            "https://cdnjs.cloudflare.com; " +

            "frame-ancestors 'self'; " +

            "frame-src 'self' " +
            "https://www.google.com " +
            "https://recaptcha.google.com " +
            "https://www.youtube.com " +
            "https://www.googletagmanager.com " +
            "https://td.doubleclick.net; " +

            "object-src 'none'; " +
            "base-uri 'self'; " +
            "form-action 'self';";

        context.Response.Headers["Content-Security-Policy"] = csp;

        await _next(context);
    }


    // public async Task InvokeAsync(HttpContext context)
    // {
    //     var nonceBytes = RandomNumberGenerator.GetBytes(32);
    //     var nonce = Convert.ToBase64String(nonceBytes);

    //     context.Items["CSPNonce"] = nonce;



    //     var csp =
    //         "default-src 'self'; " +

    //         "script-src 'self' " +
    //         "https://www.google.com " +
    //         "https://www.gstatic.com " +
    //         "https://www.googletagmanager.com " +
    //         "https://cdn.jsdelivr.net " +
    //         "https://analytics.google.com " +
    //         "https://www.google.co.in " +
    //         "https://code.jquery.com " +
    //         "https://cdnjs.cloudflare.com " +
    //         $"'nonce-{nonce}'; " +

    //         "style-src 'self' " +
    //         "https://fonts.googleapis.com " +
    //         "https://cdn.jsdelivr.net " +
    //         "https://cdnjs.cloudflare.com " +
    //         "'unsafe-inline'; " +
    //         "style-src-elem 'self' " +
    //         "https://fonts.googleapis.com " +
    //         "https://cdn.jsdelivr.net " +
    //         "https://cdnjs.cloudflare.com " +
    //         "'unsafe-inline'; " +
    //         "style-src-attr 'unsafe-inline'; " +

    //         "font-src 'self' " +
    //         "https://fonts.gstatic.com " +
    //         "https://cdnjs.cloudflare.com " +
    //         "data:; " +

    //         "img-src 'self' " +
    //         "https://i.ytimg.com " +
    //         "https://www.googletagmanager.com " +
    //         "https://www.google.com " +
    //         "https://www.gstatic.com " +
    //         "https://cdnjs.cloudflare.com " +
    //         "data: blob:; " +

    //         "media-src 'self'; " +

    //         "connect-src 'self' " +
    //         "https://www.google.com " +
    //         "https://www.gstatic.com " +
    //         "https://www.google-analytics.com " +
    //         "https://analytics.google.com " +
    //         "https://www.google.co.in " +
    //         "https://cdn.jsdelivr.net " +
    //         "https://cdnjs.cloudflare.com; " +

    //         "frame-ancestors 'self'; " +

    //         "frame-src 'self' " +
    //         "https://www.google.com " +
    //         "https://recaptcha.google.com " +
    //         "https://www.youtube.com; " +

    //         "object-src 'none'; " +
    //         "base-uri 'self'; " +
    //         "form-action 'self';";

    //     context.Response.Headers["Content-Security-Policy"] = csp;



    //     await _next(context);
    // }
}