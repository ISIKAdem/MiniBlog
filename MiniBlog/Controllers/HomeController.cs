using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Models;
using MiniBlog.ViewModels;

namespace MiniBlog.Controllers;

// Herkese açık sayfalar: yazı listesi, arama ve yazı detayı
public class HomeController : Controller
{
    private readonly BlogDbContext _context;

    public HomeController(BlogDbContext context)
    {
        _context = context;
    }

    // GET: /  veya  /Home/Index?categoryId=2
    public async Task<IActionResult> Index(int? categoryId)
    {
        ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.SelectedCategoryId = categoryId;

        var posts = await GetPostsAsync(null, categoryId);
        return View(posts);
    }

    // GET: /Home/Search?q=...&categoryId=...
    // AJAX ile çağrılır; sayfanın tamamını değil sadece yazı listesini (partial view) döner.
    [HttpGet]
    public async Task<IActionResult> Search(string? q, int? categoryId)
    {
        var posts = await GetPostsAsync(q, categoryId);
        return PartialView("_PostList", posts);
    }

    // GET: /Home/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var post = await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
            return NotFound();

        var comments = await _context.Comments
            .Include(c => c.User)
            .Where(c => c.PostId == id)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return View(new PostDetailsViewModel { Post = post, Comments = comments });
    }

    // 404 gibi durum kodları için gösterilen sayfa (Program.cs'te tanımlı)
    public IActionResult StatusCodePage(int code)
    {
        ViewBag.Code = code;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Yazıları arama metnine ve kategoriye göre filtreleyip en yeniden eskiye sıralar
    private async Task<List<Post>> GetPostsAsync(string? q, int? categoryId)
    {
        var query = _context.Posts
            .Include(p => p.Category)
            .Include(p => p.User)
            .Include(p => p.Comments)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(q))
        {
            string term = q.Trim();
            query = query.Where(p => p.Title.Contains(term) || p.Content.Contains(term));
        }

        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }
}
