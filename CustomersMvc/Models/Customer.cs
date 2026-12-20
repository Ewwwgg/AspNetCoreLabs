using System.ComponentModel.DataAnnotations;

namespace CustomersMvc.Models;

public class CustomerInput
{
    [Display(Name = "Ім’я")]
    [Required(ErrorMessage = "Вкажіть ім’я.")]
    [StringLength(80, ErrorMessage = "Ім’я має містити не більше 80 символів.")]
    public string FirstName { get; set; } = "";

    [Display(Name = "Прізвище")]
    [Required(ErrorMessage = "Вкажіть прізвище.")]
    [StringLength(80, ErrorMessage = "Прізвище має містити не більше 80 символів.")]
    public string LastName { get; set; } = "";

    [Display(Name = "Електронна пошта")]
    [Required(ErrorMessage = "Вкажіть електронну пошту.")]
    [StringLength(254, ErrorMessage = "Електронна адреса задовга.")]
    [EmailAddress(ErrorMessage = "Укажіть коректну електронну адресу.")]
    public string Email { get; set; } = "";
}

public sealed class Customer : CustomerInput
{
    public int Id { get; set; }
}
