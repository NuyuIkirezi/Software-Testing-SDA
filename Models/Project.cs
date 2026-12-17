using System.ComponentModel.DataAnnotations;

namespace SDAConstructionManagementSystem.Models;

public class Project
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Project name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required, StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Start date")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Expected completion")]
    public DateTime ExpectedCompletionDate { get; set; } = DateTime.Today.AddMonths(6);

    [Required, StringLength(30)]
    public string Status { get; set; } = ProjectStatuses.Planned;

    [StringLength(120)]
    [Display(Name = "Project manager")]
    public string? ManagerName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public ICollection<ProjectMaterial> ProjectMaterials { get; set; } = new List<ProjectMaterial>();
}

public static class ProjectStatuses
{
    public const string Planned = "Planned";
    public const string Active = "Active";
    public const string Completed = "Completed";
    public const string OnHold = "On hold";

    public static IReadOnlyList<string> All { get; } = [Planned, Active, Completed, OnHold];
}
