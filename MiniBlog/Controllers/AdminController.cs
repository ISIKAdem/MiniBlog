using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Models;
using MiniBlog.ViewModels;

namespace MiniBlog.Controllers;

// Bu controller'daki tüm sayfalara sadece "Admin" rolü girebilir.
// Giriş yapmamış kullanıcı Login'e, Üye ise AccessDenied sayfasına yönlenir.
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly BlogDbContext _context;

    public AdminController(BlogDbContext context)
    {
        _context = context;
    }

    // GET: /Admin
    public async Task<IActionResult> Index()
    {
        var model = new AdminDashboardViewModel
        {
            PostCount = await _context.Posts.CountAsync(),
            CategoryCount = await _context.Categories.CountAsync(),
            CommentCount = await _context.Comments.CountAsync(),
            UserCount = await _context.Users.CountAsync(),
            LatestComments = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Post)
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }
}
