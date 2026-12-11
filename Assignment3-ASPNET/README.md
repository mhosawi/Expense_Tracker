# Personal Expense Tracker – ASP.NET Core MVC (CPIS-358 Assignment 3)

ASP.NET Core MVC website (C#) with Entity Framework Core, ASP.NET Identity and SQL Server.

## First run (once)

1. Copy your two banner images into `wwwroot/images/`:
   `personal-expense-tracker-about-banner.png` and `personal-expense-tracker-info-banner.png`
2. Open `ExpenseTracker.sln` in Visual Studio.
3. **Tools → NuGet Package Manager → Package Manager Console**, then run:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
   This creates the database `ExpenseTrackerDB` on SQL Server LocalDB.
4. Press **Ctrl+F5** to run the website.

## Moving the database to the cloud (Azure SQL) later

Keep the password out of GitHub with User Secrets
(right-click the project → **Manage User Secrets**) and add:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "<your Azure SQL connection string>"
  }
}
```

Then run `Update-Database` again. To go back to LocalDB, delete that line from User Secrets.

## Structure

| Folder | Content |  
|---|---|
| Controllers | HomeController, AccountController (Sign Up, Login, Logout, cookies & session page), DashboardController, TransactionsController (CRUD + search) |
| Models | Transaction, ApplicationUser, Categories |
| ViewModels | LoginViewModel, SignUpViewModel, DashboardViewModel |
| Views | Razor pages for every controller + shared layout (master page) |
| Data | ApplicationDbContext (Entity Framework) |  
| wwwroot | style.css, script.js, images |
