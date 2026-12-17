using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SDAConstructionManagementSystem.Data;
using SDAConstructionManagementSystem.Models;

namespace SDAConstructionManagementSystem.Controllers;

[Authorize]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;
    public ReportsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var projects = await _context.Projects.Include(item => item.Budgets).Include(item => item.Expenses).AsNoTracking().ToListAsync();
        var report = new ReportViewModel
        {
            TotalBudget = projects.SelectMany(item => item.Budgets).Sum(item => item.Amount),
            TotalExpenses = projects.SelectMany(item => item.Expenses).Sum(item => item.Amount),
            Projects = projects.Select(item => new ProjectReportRow { Name = item.Name, Location = item.Location, Status = item.Status, Budget = item.Budgets.Sum(budget => budget.Amount), Expenses = item.Expenses.Sum(expense => expense.Amount) }).ToList()
        };
        return View(report);
    }
}
