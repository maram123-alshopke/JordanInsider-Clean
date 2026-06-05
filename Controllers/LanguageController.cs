using Microsoft.AspNetCore.Mvc;

namespace JordanInsider.Controllers;

public class LanguageController : Controller
{
    public IActionResult Set(string culture, string? returnUrl)
    {
        culture = culture == "ar" ? "ar" : "en";

        Response.Cookies.Append("SiteLanguage", culture, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true,
            SameSite = SameSiteMode.Lax
        });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }
}