using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SDAConstructionManagementSystem.Data;
using SDAConstructionManagementSystem.Models;

namespace SDAConstructionManagementSystem.Controllers;

[Authorize]
public class ExpensesController : Controller
{
    private readonly ApplicationDbContext _context;
    public ExpensesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var expenses = await _context.Expenses.Include(item => item.Project).AsNoTracking().OrderByDescending(item => item.ExpenseDate).ToListAsync();
        ViewBag.Total = expenses.Sum(item => item.Amount);
        return View(expenses);
    }

    public async Task<IActionResult> Create() { await LoadProjects(); return View(new Expense()); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Expense expense)
    {
        if (!await _context.Projects.AnyAsync(project => project.Id == expense.ProjectId)) ModelState.AddModelError(nameof(expense.ProjectId), "Select a valid project.");
        await ValidateBudgetAsync(expense.ProjectId, expense.Amount);
        if (!ModelState.IsValid) { await LoadProjects(); return View(expense); }
        _context.Expenses.Add(expense); await _context.SaveChangesAsync(); TempData["Success"] = "Expense recorded successfully."; return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id) { if (id is null) return NotFound(); var expense = await _context.Expenses.FindAsync(id); if (expense is null) return NotFound(); await LoadProjects(); return View(expense); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Expense expense)
    {
        if (id != expense.Id) return NotFound();
        await ValidateBudgetAsync(expense.ProjectId, expense.Amount, expense.Id);
        if (!ModelState.IsValid) { await LoadProjects(); return View(expense); }
        _context.Update(expense); await _context.SaveChangesAsync(); TempData["Success"] = "Expense updated successfully."; return RedirectToAction(nameof(Index));
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) { var expense = await _context.Expenses.FindAsync(id); if (expense is not null) { _context.Expenses.Remove(expense); await _context.SaveChangesAsync(); TempData["Success"] = "Expense deleted successfully."; } return RedirectToAction(nameof(Index)); }
    private async Task LoadProjects() => ViewBag.Projects = await _context.Projects.AsNoTracking().OrderBy(item => item.Name).ToListAsync();

    private async Task ValidateBudgetAsync(int projectId, decimal amount, int? excludedExpenseId = null)
    {
        var budget = await _context.Budgets.Where(item => item.ProjectId == projectId).SumAsync(item => (decimal?)item.Amount) ?? 0;
        var expenses = _context.Expenses.Where(item => item.ProjectId == projectId);
        if (excludedExpenseId.HasValue) expenses = expenses.Where(item => item.Id != excludedExpenseId.Value);
        var committed = await expenses.SumAsync(item => (decimal?)item.Amount) ?? 0;
        if (budget > 0 && committed + amount > budget)
            ModelState.AddModelError(nameof(Expense.Amount), $"This expense exceeds the remaining project budget of {(budget - committed):C}.");
    }
}
