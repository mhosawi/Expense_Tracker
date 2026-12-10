using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Models;

// One income or expense record (Transactions table)
public class Transaction
{
    public int Id { get; set; }

    // Owner of the transaction (set by the controller, not by the form)
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required(ErrorMessage = "Please choose a date.")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Please choose a type.")]
    [StringLength(10)]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please choose a category.")]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter an amount.")]
    [Range(0.01, 1000000000, ErrorMessage = "Amount must be at least 0.01.")]
    [Column(TypeName = "decimal(12,2)")]
    [Display(Name = "Amount (SAR)")]
    public decimal Amount { get; set; }
}
