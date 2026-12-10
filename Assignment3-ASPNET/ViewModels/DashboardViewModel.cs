using ExpenseTracker.Models;

namespace ExpenseTracker.ViewModels;

public class DashboardViewModel
{
    public string UserName { get; set; } = string.Empty;
    public string LoginTime { get; set; } = string.Empty;
    public string LastVisit { get; set; } = string.Empty;

    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal Balance => TotalIncome - TotalExpenses;
    public int TransactionCount { get; set; }

    public List<Transaction> RecentTransactions { get; set; } = new();
}
