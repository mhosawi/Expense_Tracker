using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // GET: Account/Register
    public IActionResult Register()
    {
        return View();
    }

    // POST: Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);

                // save user info in the session
                HttpContext.Session.SetString("username", user.FullName);
                HttpContext.Session.SetString("loginTime", DateTime.Now.ToString("yyyy-MM-dd hh:mm tt"));

                return RedirectToAction("Index", "Dashboard");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }

        return View(model);
    }

    // GET: Account/Login
    public IActionResult Login()
    {
        var model = new LoginModel();

        // read the email from the cookie
        if (Request.Cookies["RememberEmail"] != null)
        {
            model.Email = Request.Cookies["RememberEmail"];
            model.RememberMe = true;
        }

        return View(model);
    }

    // POST: Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                // save user info in the session
                HttpContext.Session.SetString("username", user.FullName);
                HttpContext.Session.SetString("loginTime", DateTime.Now.ToString("yyyy-MM-dd hh:mm tt"));

                // remember email cookie
                if (model.RememberMe)
                {
                    CookieOptions options = new CookieOptions();
                    options.Expires = DateTime.Now.AddDays(30);
                    Response.Cookies.Append("RememberEmail", model.Email, options);
                }
                else
                {
                    Response.Cookies.Delete("RememberEmail");
                }

                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Wrong email or password");
        }

        return View(model);
    }

    // POST: Account/Logout
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    // GET: Account/Index (shows cookies and session values)
    [Authorize]
    public IActionResult Index()
    {
        ViewBag.sessionId = HttpContext.Session.GetString("id");
        ViewBag.sessionUserName = HttpContext.Session.GetString("username");
        ViewBag.sessionLoginTime = HttpContext.Session.GetString("loginTime");

        return View();
    }
}
