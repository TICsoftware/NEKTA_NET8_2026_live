using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Nekta_MVC.Classes;

/// <summary>
/// Rejects HTML tags, script payloads and common XSS markers in free-text input.
/// Used for VAPT hardening of enquiry forms (server-side).
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class NoHtmlAttribute : ValidationAttribute
{
    private static readonly Regex DangerousPattern = new(
        @"<[^>]*>|</?\s*\w+|javascript\s*:|vbscript\s*:|data\s*:|on\w+\s*=|&#x?[0-9a-f]+;?",
        RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public NoHtmlAttribute()
        : base("HTML, scripts or markup characters are not allowed.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        var input = Convert.ToString(value);
        if (string.IsNullOrWhiteSpace(input))
            return true;

        if (input.IndexOf('<') >= 0 || input.IndexOf('>') >= 0)
            return false;

        return !DangerousPattern.IsMatch(input);
    }
}
