using MiniBlog.Models;

namespace MiniBlog.ViewModels;

// Yazı detay sayfası: yazının kendisi + yorumları (en yeni en üstte)
public class PostDetailsViewModel
{
    public Post Post { get; set; } = null!;

    public List<Comment> Comments { get; set; } = new();
}
