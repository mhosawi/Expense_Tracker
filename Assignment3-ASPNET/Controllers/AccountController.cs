using ExpenseTracker.Models;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

public class AccountController : Controller
{
    private const string RememberEmailCookie = "RememberEmail";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(UserManager<ApplicationUser> userManager,
                             SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // ---------- Sign Up ----------

    // GET: Account/SignUp
    public IActionResult SignUp()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        return View();
    }

    // POST: Account/SignUp
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignUp(SignUpViewModel model)
    {
        // 1. Server-side validation (Data Annotations in SignUpViewModel)
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // 2. Search: is this email already registered?
        if (await _userManager.FindByEmailAsync(model.Email.Trim()) != null)
        {
            ModelState.AddModelError(nameof(model.Email), "This email is already registered. Please log in.");
            return View(model);
        }

        // 3. Insert the new user into the database (AspNetUsers table)
        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            FullName = model.FullName.Trim()
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // 4. Log the new user in and start the session
        await _signInManager.SignInAsync(user, isPersistent: false);
        StartSession(user);

        return RedirectToAction("Index", "Dashboard");
    }

    // ---------- Login ----------

    // GET: Account/Login
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        var model = new LoginViewModel();

        // Cookie: fill in the remembered email
        string? savedEmail = Request.Cookies[RememberEmailCookie];

        if (!string.IsNullOrEmpty(savedEmail))
        {
            model.Email = savedEmail;
            model.RememberMe = true;
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(model);
    }

    // POST: Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check the email and password in the database
        var result = await _signInManager.PasswordSignInAsync(
            model.Email.Trim(), model.Password, isPersistent: false, lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Incorrect email or password.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());

        if (user != null)
        {
            StartSession(user);
        }

        // Cookie: remember the email for 30 days, or delete it
        if (model.RememberMe)
        {
            Response.Cookies.Append(RememberEmailCookie, model.Email.Trim(), new CookieOptions
            {
                Expires = DateTime.Now.AddDays(30),
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict
            });
        }
        else
        {
            Response.Cookies.Delete(RememberEmailCookie);
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    // ---------- Logout ----------

    // POST: Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        // Session: remove all session values
        HttpContext.Session.Clear();

        TempData["Message"] = "You have logged out successfully.";
        return RedirectToAction("Login");
    }

    // ---------- Account information (cookies and session) ----------

    // GET: Account/Index
    [Authorize]
    public IActionResult Index()
    {
        ViewBag.sessionId = HttpContext.Session.GetString("id");
        ViewBag.sessionUserName = HttpContext.Session.GetString("username");
        ViewBag.sessionLoginTime = HttpContext.Session.GetString("loginTime");

        return View();
    }

    // Session: save the logged-in user's information on the server
    private void StartSession(ApplicationUser user)
    {
        if (HttpContext.Session.GetString("id") == null)
        {
            HttpContext.Session.SetString("id", Guid.NewGuid().ToString());
        }

        HttpContext.Session.SetString("username", user.FullName);
        HttpContext.Session.SetString("loginTime", DateTime.Now.ToString("yyyy-MM-dd hh:mm tt"));
    }
}
