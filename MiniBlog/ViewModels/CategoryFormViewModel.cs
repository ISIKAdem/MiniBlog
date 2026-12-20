using System.ComponentModel.DataAnnotations;

namespace MiniBlog.ViewModels;

// Kategori ekleme / düzenleme formu
public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
    [Display(Name = "Kategori Adı")]
    public string Name { get; set; } = string.Empty;
}
