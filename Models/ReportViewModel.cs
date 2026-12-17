namespace SDAConstructionManagementSystem.Models;

public class ReportViewModel
{
    public IReadOnlyList<ProjectReportRow> Projects { get; set; } = [];
    public decimal TotalBudget { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal RemainingBudget => TotalBudget - TotalExpenses;
}

public class ProjectReportRow
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public decimal Expenses { get; set; }
    public decimal Remaining => Budget - Expenses;
}
