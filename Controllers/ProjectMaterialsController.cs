using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SDAConstructionManagementSystem.Data;
using SDAConstructionManagementSystem.Models;

namespace SDAConstructionManagementSystem.Controllers;

[Authorize]
public class ProjectMaterialsController : Controller
{
    private readonly ApplicationDbContext _context;
    public ProjectMaterialsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Assign(int? materialId)
    {
        ViewBag.Projects = await _context.Projects.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
        ViewBag.Materials = await _context.Materials.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
        return View(new ProjectMaterial { MaterialId = materialId ?? 0 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(ProjectMaterial assignment)
    {
        if (await _context.ProjectMaterials.AnyAsync(item => item.ProjectId == assignment.ProjectId && item.MaterialId == assignment.MaterialId))
            ModelState.AddModelError(string.Empty, "This material is already assigned to the project.");
        if (!ModelState.IsValid)
        {
            ViewBag.Projects = await _context.Projects.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
            ViewBag.Materials = await _context.Materials.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
            return View(assignment);
        }
        _context.ProjectMaterials.Add(assignment);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Material assigned to project successfully.";
        return RedirectToAction("Index", "Materials");
    }
}
