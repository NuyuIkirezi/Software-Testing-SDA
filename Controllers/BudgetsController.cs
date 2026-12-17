using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SDAConstructionManagementSystem.Data;
using SDAConstructionManagementSystem.Models;

namespace SDAConstructionManagementSystem.Controllers;

[Authorize]
public class BudgetsController : Controller
{
    private readonly ApplicationDbContext _context;
    public BudgetsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var budgets = await _context.Budgets.Include(item => item.Project).AsNoTracking().OrderByDescending(item => item.AllocatedDate).ToListAsync();
        ViewBag.Total = budgets.Sum(item => item.Amount);
        ViewBag.Projects = await _context.Projects.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
        return View(budgets);
    }

    public async Task<IActionResult> Create() { await LoadProjects(); return View(new Budget()); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Budget budget)
    {
        if (!await _context.Projects.AnyAsync(project => project.Id == budget.ProjectId)) ModelState.AddModelError(nameof(budget.ProjectId), "Select a valid project.");
        if (!ModelState.IsValid) { await LoadProjects(); return View(budget); }
        _context.Budgets.Add(budget); await _context.SaveChangesAsync(); TempData["Success"] = "Budget allocated successfully."; return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id) { if (id is null) return NotFound(); var budget = await _context.Budgets.FindAsync(id); if (budget is null) return NotFound(); await LoadProjects(); return View(budget); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Budget budget)
    {
        if (id != budget.Id) return NotFound();
        if (!ModelState.IsValid) { await LoadProjects(); return View(budget); }
        _context.Update(budget); await _context.SaveChangesAsync(); TempData["Success"] = "Budget updated successfully."; return RedirectToAction(nameof(Index));
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) { var budget = await _context.Budgets.FindAsync(id); if (budget is not null) { _context.Budgets.Remove(budget); await _context.SaveChangesAsync(); TempData["Success"] = "Budget deleted successfully."; } return RedirectToAction(nameof(Index)); }
    private async Task LoadProjects() => ViewBag.Projects = await _context.Projects.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
}
