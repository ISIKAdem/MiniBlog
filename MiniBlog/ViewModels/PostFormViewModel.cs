using System.ComponentModel.DataAnnotations;

namespace MiniBlog.ViewModels;

// Yazı ekleme / düzenleme formu
public class PostFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    [Display(Name = "Başlık")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "İçerik zorunludur.")]
    [Display(Name = "İçerik")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lütfen bir kategori seçin.")]
    [Display(Name = "Kategori")]
    public int? CategoryId { get; set; }
}
