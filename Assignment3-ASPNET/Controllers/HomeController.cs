using System.Diagnostics;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

public class HomeController : Controller
{
    // Create a cookie (as in the lecture slides)
    private void SetCookies(string cookieName, string cookieValue)
    {
        CookieOptions options = new CookieOptions
        {
            Expires = DateTime.Now.AddDays(15),   // Cookie expires in 15 days
            HttpOnly = true,                      // JavaScript cannot read it
            Secure = Request.IsHttps,             // Only over HTTPS when available
            SameSite = SameSiteMode.Strict        // Helps prevent CSRF attacks
        };

        Response.Cookies.Append(cookieName, cookieValue, options);
    }

    // Create a session value (as in the lecture slides)
    private void SetSession(string key, string value)
    {
        HttpContext.Session.SetString(key, value);
    }

    public IActionResult Index()
    {
        // Session id for this visit (created once)
        if (HttpContext.Session.GetString("id") == null)
        {
            SetSession("id", Guid.NewGuid().ToString());
        }

        // Cookies: who is visiting and which browser they use
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            SetCookies("userName", User.Identity.Name ?? "user");
        }
        else
        {
            SetCookies("userName", "guest");
        }

        SetCookies("browserName", Request.Headers["User-Agent"].ToString());

        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
