namespace ExpenseTracker.Models;

// Allowed categories for each transaction type (same lists as script.js)
public static class Categories
{
    public static readonly string[] Income = { "Salary", "Other" };
    public static readonly string[] Expense = { "Food", "Shopping", "Bills", "Transportation", "Other" };

    public static bool IsValid(string type, string category)
    {
        if (type == "income")
        {
            return Income.Contains(category);
        }

        if (type == "expense")
        {
            return Expense.Contains(category);
        }

        return false;
    }
}
