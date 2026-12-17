using System.ComponentModel.DataAnnotations;

namespace SDAConstructionManagementSystem.Models;

public class Budget
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Budget amount must be greater than zero.")]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; }

    [Required, StringLength(250)]
    public string Description { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime AllocatedDate { get; set; } = DateTime.Today;
}
