using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Models;

namespace MiniBlog.Controllers;

// Yorum ekleme ve silme. Bu işlemler sayfa yenilenmeden AJAX ile çağrılır.
// [Authorize]: sadece giriş yapmış kullanıcılar (Admin veya Uye) kullanabilir.
[Authorize]
public class CommentsController : Controller
{
    private readonly BlogDbContext _context;

    public CommentsController(BlogDbContext context)
    {
        _context = context;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // POST: /Comments/Add   (AJAX)
    // Başarılı olursa yeni yorumun HTML'ini (partial view) döner; JavaScript bunu listeye ekler.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int postId, string? content)
    {
        content = content?.Trim() ?? string.Empty;

        if (content.Length == 0)
            return BadRequest("Yorum boş olamaz.");
        if (content.Length > 1000)
            return BadRequest("Yorum en fazla 1000 karakter olabilir.");
        if (!await _context.Posts.AnyAsync(p => p.Id == postId))
            return NotFound();

        var comment = new Comment
        {
            PostId = postId,
            UserId = CurrentUserId,
            Content = content,
            CreatedAt = DateTime.Now
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        // Yazar adını göstermek için kullanıcı bilgisiyle birlikte tekrar oku
        var saved = await _context.Comments
            .Include(c => c.User)
            .FirstAsync(c => c.Id == comment.Id);

        return PartialView("_Comment", saved);
    }

    // POST: /Comments/Delete/5   (AJAX)
    // Yorumu sadece yazan kişi veya Admin silebilir.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
            return NotFound();

        bool isOwner = comment.UserId == CurrentUserId;
        if (!isOwner && !User.IsInRole("Admin"))
            return Forbid();   // AJAX isteğinde 403 döner

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();

        return Json(new { success = true });
    }
}
