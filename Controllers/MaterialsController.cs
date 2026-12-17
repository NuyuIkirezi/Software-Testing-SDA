using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SDAConstructionManagementSystem.Data;
using SDAConstructionManagementSystem.Models;

namespace SDAConstructionManagementSystem.Controllers;

[Authorize]
public class MaterialsController : Controller
{
    private readonly ApplicationDbContext _context;
    public MaterialsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var materials = await _context.Materials.AsNoTracking().OrderBy(item => item.Name).ToListAsync();
        return View(materials);
    }

    public IActionResult Create() => View(new Material());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Material material)
    {
        if (await _context.Materials.AnyAsync(item => item.Name == material.Name)) ModelState.AddModelError(nameof(material.Name), "A material with this name already exists.");
        if (!ModelState.IsValid) return View(material);
        _context.Materials.Add(material); await _context.SaveChangesAsync(); TempData["Success"] = "Material registered successfully."; return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id) { if (id is null) return NotFound(); var material = await _context.Materials.FindAsync(id); return material is null ? NotFound() : View(material); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Material material)
    {
        if (id != material.Id) return NotFound();
        if (await _context.Materials.AnyAsync(item => item.Name == material.Name && item.Id != id)) ModelState.AddModelError(nameof(material.Name), "A material with this name already exists.");
        if (!ModelState.IsValid) return View(material);
        _context.Update(material); await _context.SaveChangesAsync(); TempData["Success"] = "Material updated successfully."; return RedirectToAction(nameof(Index));
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var material = await _context.Materials.FindAsync(id);
        if (material is not null) { _context.Materials.Remove(material); await _context.SaveChangesAsync(); TempData["Success"] = "Material deleted successfully."; }
        return RedirectToAction(nameof(Index));
    }
}
