namespace SDAConstructionManagementSystem.Models;

public class DashboardViewModel
{
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int CompletedProjects { get; set; }
    public decimal TotalBudget { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal RemainingBudget => TotalBudget - TotalExpenses;
    public IReadOnlyList<Project> RecentProjects { get; set; } = [];
}
