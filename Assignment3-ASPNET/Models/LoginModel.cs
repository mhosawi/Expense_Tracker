using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models;

public class LoginModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember my email")]
    public bool RememberMe { get; set; }
}
