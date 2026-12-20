using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models;

public sealed class Book
{
    public int Id { get; init; }
    [Required(ErrorMessage = "Вкажіть назву.")]
    [StringLength(120, ErrorMessage = "Назва: не більше 120 символів.")]
    [Display(Name = "Назва")]
    public string Title { get; init; } = "";

    [Required(ErrorMessage = "Вкажіть автора.")]
    [StringLength(120, ErrorMessage = "Автор: не більше 120 символів.")]
    [Display(Name = "Автор")]
    public string Author { get; init; } = "";

    [Range(1, 9999, ErrorMessage = "Вкажіть коректний рік.")]
    [Display(Name = "Рік")]
    public int Year { get; init; }
}
