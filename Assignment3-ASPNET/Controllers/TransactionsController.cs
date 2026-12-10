using System.Security.Claims;
using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers;

// Only logged-in users can manage transactions
[Authorize]
public class TransactionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TransactionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ---------- RETRIEVE + SEARCH ----------

    // GET: Transactions?searchString=Food&type=expense
    public async Task<IActionResult> Index(string? searchString, string? type)
    {
        var transactions = _context.Transactions
            .Where(t => t.UserId == CurrentUserId);

        // Search by category
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            transactions = transactions.Where(t => t.Category.Contains(searchString));
        }

        // Filter by type
        if (type == "income" || type == "expense")
        {
            transactions = transactions.Where(t => t.Type == type);
        }

        ViewData["SearchString"] = searchString;
        ViewData["Type"] = type;
        ViewData["IsSearch"] = !string.IsNullOrWhiteSpace(searchString) || !string.IsNullOrEmpty(type);

        var list = await transactions
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        return View(list);
    }

    // ---------- INSERT ----------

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
        CheckTransaction(transaction);

        if (!ModelState.IsValid)
        {
            return View(transaction);
        }

        transaction.UserId = CurrentUserId;
        transaction.Amount = Math.Round(transaction.Amount, 2);

        _context.Add(transaction);
        await _context.SaveChangesAsync();

        TempData["Message"] = "Transaction added successfully!";
        return RedirectToAction(nameof(Index));
    }

    // ---------- UPDATE ----------

    // GET: Transactions/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await FindUserTransaction(id.Value);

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

        CheckTransaction(transaction);

        if (!ModelState.IsValid)
        {
            return View(transaction);
        }

        // Load the saved record of THIS user, then copy the new values into it
        var existing = await FindUserTransaction(id);

        if (existing == null)
        {
            return NotFound();
        }

        existing.Date = transaction.Date;
        existing.Type = transaction.Type;
        existing.Category = transaction.Category;
        existing.Amount = Math.Round(transaction.Amount, 2);

        await _context.SaveChangesAsync();

        TempData["Message"] = "Transaction updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    // ---------- DELETE ----------

    // GET: Transactions/Delete/5  (confirmation page)
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await FindUserTransaction(id.Value);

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
        var transaction = await FindUserTransaction(id);

        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Transaction deleted successfully!";
        }

        return RedirectToAction(nameof(Index));
    }

    // ---------- Helpers ----------

    // A user can only open their own transactions
    private Task<Transaction?> FindUserTransaction(int id)
    {
        return _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);
    }

    // Extra server-side checks that Data Annotations cannot do
    private void CheckTransaction(Transaction transaction)
    {
        // UserId is set by the server, not by the form
        ModelState.Remove(nameof(Transaction.UserId));

        if (!string.IsNullOrEmpty(transaction.Type) &&
            !string.IsNullOrEmpty(transaction.Category) &&
            !Categories.IsValid(transaction.Type, transaction.Category))
        {
            ModelState.AddModelError(nameof(Transaction.Category),
                "Please choose a category that matches the type.");
        }
    }
}
