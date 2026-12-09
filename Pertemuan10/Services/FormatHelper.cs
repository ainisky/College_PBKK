using System.Globalization;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace ShopEase.Services;

public static partial class FormatHelper
{
    private static readonly CultureInfo IdCulture = new("id-ID");

    public static string Rupiah(decimal amount)
    {
        return "Rp" + amount.ToString("N0", IdCulture);
    }

    public static string DateTimeWib(DateTime utc)
    {
        var wib = utc.AddHours(7);
        return wib.ToString("dd MMM yyyy HH:mm", IdCulture) + " WIB";
    }

    public static string Slugify(string text)
    {
        var slug = text.Trim().ToLowerInvariant();
        slug = NonAlnumRegex().Replace(slug, "-");
        slug = MultiDashRegex().Replace(slug, "-").Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? Guid.NewGuid().ToString("N")[..8] : slug;
    }

    public static int? GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(raw, out var id) ? id : null;
    }

    [GeneratedRegex(@"[^a-z0-9\s-]")]
    private static partial Regex NonAlnumRegex();

    [GeneratedRegex(@"[\s-]+")]
    private static partial Regex MultiDashRegex();
}
