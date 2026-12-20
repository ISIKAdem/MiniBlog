using MiniBlog.Models;

namespace MiniBlog.ViewModels;

// Admin paneli ana sayfası: sayılar + son yorumlar
public class AdminDashboardViewModel
{
    public int PostCount { get; set; }
    public int CategoryCount { get; set; }
    public int CommentCount { get; set; }
    public int UserCount { get; set; }

    public List<Comment> LatestComments { get; set; } = new();
}
