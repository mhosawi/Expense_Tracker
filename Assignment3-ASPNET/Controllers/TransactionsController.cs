using System.Security.Claims;
using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TransactionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Transactions (list + search)
    public async Task<IActionResult> Index(string searchString, string type)
    {
        string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var transactions = _context.Transactions.Where(t => t.UserId == userId);

        if (!String.IsNullOrEmpty(searchString))
        {
            transactions = transactions.Where(t => t.Category.Contains(searchString));
        }

        if (!String.IsNullOrEmpty(type))
        {
            transactions = transactions.Where(t => t.Type == type);
        }

        ViewData["searchString"] = searchString;
        ViewData["type"] = type;

        return View(await transactions.OrderByDescending(t => t.Date).ToListAsync());
    }

    // GET: Transactions/Create
    public IActionResult Create()
    {
        return View(new Transaction());
    }

    // POST: Transactions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Date,Type,Category,Amount")] Transaction transaction)
    {
        transaction.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        ModelState.Remove("UserId");

        if (ModelState.IsValid)
        {
            _context.Add(transaction);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Transaction added successfully!";
            return RedirectToAction(nameof(Index));
        }

        return View(transaction);
    }

    // GET: Transactions/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await FindTransaction(id.Value);
        if (transaction == null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    // POST: Transactions/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Date,Type,Category,Amount")] Transaction transaction)
    {
        if (id != transaction.Id)
        {
            return NotFound();
        }

        ModelState.Remove("UserId");

        if (ModelState.IsValid)
        {
            var oldTransaction = await FindTransaction(id);
            if (oldTransaction == null)
            {
                return NotFound();
            }

            oldTransaction.Date = transaction.Date;
            oldTransaction.Type = transaction.Type;
            oldTransaction.Category = transaction.Category;
            oldTransaction.Amount = transaction.Amount;

            await _context.SaveChangesAsync();
            TempData["Message"] = "Transaction updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        return View(transaction);
    }

    // GET: Transactions/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await FindTransaction(id.Value);
        if (transaction == null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    // POST: Transactions/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var transaction = await FindTransaction(id);
        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Transaction deleted successfully!";
        }

        return RedirectToAction(nameof(Index));
    }

    // find a transaction that belongs to the logged in user
    private async Task<Transaction?> FindTransaction(int id)
    {
        string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }
}
