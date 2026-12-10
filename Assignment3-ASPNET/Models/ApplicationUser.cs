using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Models;

// The user account (ASP.NET Identity) with an extra Full Name field
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
