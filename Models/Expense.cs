using System.ComponentModel.DataAnnotations;

namespace SDAConstructionManagementSystem.Models;

public class Expense
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    [Required, StringLength(250)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Expense amount must be greater than zero.")]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; }

    [DataType(DataType.Date)]
    public DateTime ExpenseDate { get; set; } = DateTime.Today;
}
