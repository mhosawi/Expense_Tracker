using System.Security.Claims;
using ExpenseTracker.Data;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private const string LastVisitCookie = "LastVisit";

    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Dashboard
    public async Task<IActionResult> Index()
    {
        string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Only this user's transactions
        var userTransactions = _context.Transactions.Where(t => t.UserId == userId);

        var model = new DashboardViewModel
        {
            // Session values
            UserName = HttpContext.Session.GetString("username") ?? User.Identity?.Name ?? "",
            LoginTime = HttpContext.Session.GetString("loginTime") ?? "-",

            // Retrieve: totals calculated by SQL Server
            TotalIncome = await userTransactions
                .Where(t => t.Type == "income")
                .SumAsync(t => (decimal?)t.Amount) ?? 0,

            TotalExpenses = await userTransactions
                .Where(t => t.Type == "expense")
                .SumAsync(t => (decimal?)t.Amount) ?? 0,

            TransactionCount = await userTransactions.CountAsync(),

            // Retrieve: the latest 5 transactions
            RecentTransactions = await userTransactions
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.Id)
                .Take(5)
                .ToListAsync()
        };

        // Cookie: read the previous visit time, then save the current time
        model.LastVisit = Request.Cookies[LastVisitCookie] ?? "This is your first visit.";

        Response.Cookies.Append(LastVisitCookie, DateTime.Now.ToString("yyyy-MM-dd hh:mm tt"),
            new CookieOptions
            {
                Expires = DateTime.Now.AddDays(30),
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict
            });

        return View(model);
    }
}
