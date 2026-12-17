using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SDAConstructionManagementSystem.Data;
using SDAConstructionManagementSystem.Models;

namespace SDAConstructionManagementSystem.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProjectsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? search, string? status)
    {
        var query = _context.Projects.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(project => project.Name.Contains(search) || project.Location.Contains(search));
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(project => project.Status == status);

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Statuses = ProjectStatuses.All;
        return View(await query.OrderByDescending(project => project.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var project = await _context.Projects
            .Include(item => item.Budgets)
            .Include(item => item.Expenses)
            .Include(item => item.ProjectMaterials).ThenInclude(item => item.Material)
            .AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return project is null ? NotFound() : View(project);
    }

    public IActionResult Create() => View(new Project());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project project)
    {
        if (project.ExpectedCompletionDate < project.StartDate)
            ModelState.AddModelError(nameof(project.ExpectedCompletionDate), "Expected completion must be on or after the start date.");
        if (await _context.Projects.AnyAsync(item => item.Name == project.Name))
            ModelState.AddModelError(nameof(project.Name), "A project with this name already exists.");
        if (!ModelState.IsValid) return View(project);

        project.CreatedAt = DateTime.UtcNow;
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Project created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var project = await _context.Projects.FindAsync(id);
        return project is null ? NotFound() : View(project);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Project project)
    {
        if (id != project.Id) return NotFound();
        if (project.ExpectedCompletionDate < project.StartDate)
            ModelState.AddModelError(nameof(project.ExpectedCompletionDate), "Expected completion must be on or after the start date.");
        if (await _context.Projects.AnyAsync(item => item.Name == project.Name && item.Id != id))
            ModelState.AddModelError(nameof(project.Name), "A project with this name already exists.");
        if (!ModelState.IsValid) return View(project);

        try
        {
            _context.Update(project);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Project updated successfully.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Projects.AnyAsync(item => item.Id == id))
                return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var project = await _context.Projects.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return project is null ? NotFound() : View(project);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project is not null)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Project deleted successfully.";
        }
        return RedirectToAction(nameof(Index));
    }
}
