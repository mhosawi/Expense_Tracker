using System.Diagnostics;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

public class HomeController : Controller
{
    // create a cookie
    private void SetCookies(string cookieName, string cookieValue)
    {
        CookieOptions options = new CookieOptions
        {
            Expires = DateTime.Now.AddDays(15),
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict
        };

        Response.Cookies.Append(cookieName, cookieValue, options);
    }

    // create a session
    private void SetSession(string key, string value)
    {
        HttpContext.Session.SetString(key, value);
    }

    public IActionResult Index()
    {
        if (User.Identity.IsAuthenticated)
        {
            SetCookies("userName", User.Identity.Name);
        }
        else
        {
            SetCookies("userName", "guest");
        }

        SetCookies("browserName", Request.Headers["User-Agent"].ToString());

        if (HttpContext.Session.GetString("id") == null)
        {
            SetSession("id", Guid.NewGuid().ToString());
        }

        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
