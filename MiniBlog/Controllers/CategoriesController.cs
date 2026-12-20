using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Models;
using MiniBlog.ViewModels;

namespace MiniBlog.Controllers;

// Kategori CRUD işlemleri (sadece Admin)
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly BlogDbContext _context;

    public CategoriesController(BlogDbContext context)
    {
        _context = context;
    }

    // READ - GET: /Categories
    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .Include(c => c.Posts)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    // CREATE - GET: /Categories/Create
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    // CREATE - POST: /Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        string name = model.Name.Trim();

        if (await _context.Categories.AnyAsync(c => c.Name == name))
        {
            ModelState.AddModelError(nameof(model.Name), "Bu isimde bir kategori zaten var.");
            return View(model);
        }

        _context.Categories.Add(new Category { Name = name });
        await _context.SaveChangesAsync();

        TempData["Success"] = "Kategori eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // UPDATE - GET: /Categories/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound();

        return View(new CategoryFormViewModel { Id = category.Id, Name = category.Name });
    }

    // UPDATE - POST: /Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound();

        string name = model.Name.Trim();

        if (await _context.Categories.AnyAsync(c => c.Name == name && c.Id != id))
        {
            ModelState.AddModelError(nameof(model.Name), "Bu isimde bir kategori zaten var.");
            return View(model);
        }

        category.Name = name;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Kategori güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE - GET: /Categories/Delete/5  (onay sayfası)
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Posts)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound();

        return View(category);
    }

    // DELETE - POST: /Categories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound();

        // İçinde yazı olan kategori silinemez (veritabanındaki FK kısıtı da buna izin vermez)
        if (await _context.Posts.AnyAsync(p => p.CategoryId == id))
        {
            TempData["Error"] = "Bu kategoride yazılar var. Önce yazıları silin veya başka kategoriye taşıyın.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Kategori silindi.";
        return RedirectToAction(nameof(Index));
    }
}
