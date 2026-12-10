using System.Security.Claims;
using ExpenseTracker.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var transactions = await _context.Transactions
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ToListAsync();

        decimal income = transactions.Where(t => t.Type == "income").Sum(t => t.Amount);
        decimal expenses = transactions.Where(t => t.Type == "expense").Sum(t => t.Amount);

        ViewBag.Income = income;
        ViewBag.Expenses = expenses;
        ViewBag.Balance = income - expenses;
        ViewBag.Count = transactions.Count;

        // session values
        ViewBag.UserName = HttpContext.Session.GetString("username");
        ViewBag.LoginTime = HttpContext.Session.GetString("loginTime");

        // last visit cookie
        ViewBag.LastVisit = Request.Cookies["LastVisit"] ?? "This is your first visit";

        CookieOptions options = new CookieOptions();
        options.Expires = DateTime.Now.AddDays(30);
        Response.Cookies.Append("LastVisit", DateTime.Now.ToString("yyyy-MM-dd hh:mm tt"), options);

        // last 5 transactions
        return View(transactions.Take(5).ToList());
    }
}
