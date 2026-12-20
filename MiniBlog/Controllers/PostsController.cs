using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Models;
using MiniBlog.ViewModels;

namespace MiniBlog.Controllers;

// Yazı (Post) CRUD işlemleri (sadece Admin)
[Authorize(Roles = "Admin")]
public class PostsController : Controller
{
    private readonly BlogDbContext _context;

    public PostsController(BlogDbContext context)
    {
        _context = context;
    }

    // READ - GET: /Posts
    public async Task<IActionResult> Index()
    {
        var posts = await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.Comments)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(posts);
    }

    // CREATE - GET: /Posts/Create
    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync(null);
        return View(new PostFormViewModel());
    }

    // CREATE - POST: /Posts/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PostFormViewModel model)
    {
        await ValidateCategoryAsync(model.CategoryId);

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var post = new Post
        {
            Title = model.Title.Trim(),
            Content = model.Content.Trim(),
            CategoryId = model.CategoryId!.Value,
            UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), // yazar = giriş yapan admin
            CreatedAt = DateTime.Now
        };

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yazı yayınlandı.";
        return RedirectToAction(nameof(Index));
    }

    // UPDATE - GET: /Posts/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null)
            return NotFound();

        await LoadCategoriesAsync(post.CategoryId);
        return View(new PostFormViewModel
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            CategoryId = post.CategoryId
        });
    }

    // UPDATE - POST: /Posts/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PostFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        await ValidateCategoryAsync(model.CategoryId);

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var post = await _context.Posts.FindAsync(id);
        if (post == null)
            return NotFound();

        post.Title = model.Title.Trim();
        post.Content = model.Content.Trim();
        post.CategoryId = model.CategoryId!.Value;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yazı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE - GET: /Posts/Delete/5  (onay sayfası)
    public async Task<IActionResult> Delete(int id)
    {
        var post = await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
            return NotFound();

        return View(post);
    }

    // DELETE - POST: /Posts/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null)
            return NotFound();

        // Yazının yorumları veritabanındaki ON DELETE CASCADE kuralıyla otomatik silinir
        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yazı silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Formdaki kategori açılır listesi için veriyi hazırlar
    private async Task LoadCategoriesAsync(int? selectedId)
    {
        var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.CategoryList = new SelectList(categories, "Id", "Name", selectedId);
    }

    // Formdan gelen kategori gerçekten var mı? (sahte bir id gönderilmesine karşı)
    private async Task ValidateCategoryAsync(int? categoryId)
    {
        if (categoryId.HasValue && !await _context.Categories.AnyAsync(c => c.Id == categoryId.Value))
            ModelState.AddModelError(nameof(PostFormViewModel.CategoryId), "Geçersiz kategori.");
    }
}
