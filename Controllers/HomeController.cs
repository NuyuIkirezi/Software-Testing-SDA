using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SDAConstructionManagementSystem.Data;
using SDAConstructionManagementSystem.Models;
using System.Diagnostics;

namespace SDAConstructionManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = new DashboardViewModel
            {
                TotalProjects = await _context.Projects.CountAsync(),
                ActiveProjects = await _context.Projects.CountAsync(project => project.Status == ProjectStatuses.Active),
                CompletedProjects = await _context.Projects.CountAsync(project => project.Status == ProjectStatuses.Completed),
                TotalBudget = await _context.Budgets.SumAsync(budget => (decimal?)budget.Amount) ?? 0,
                TotalExpenses = await _context.Expenses.SumAsync(expense => (decimal?)expense.Amount) ?? 0,
                RecentProjects = await _context.Projects
                    .OrderByDescending(project => project.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            return View(dashboard);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
