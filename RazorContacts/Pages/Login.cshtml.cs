using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorContacts.Pages;

public sealed class LoginModel(IConfiguration config) : PageModel
{
    [BindProperty]
    [Display(Name = "Пароль адміністратора")]
    [Required(ErrorMessage = "Введіть пароль.")]
    [StringLength(256, ErrorMessage = "Пароль не може перевищувати 256 символів.")]
    public string Password { get; set; } = "";

    public async Task<IActionResult> OnPostAsync(string? returnUrl)
    {
        if (!ModelState.IsValid) return Page();
        var expected = config["Contacts:AdminPassword"];
        if (string.IsNullOrWhiteSpace(expected) || expected.Length < 12 || expected.Length > 256)
        {
            ModelState.AddModelError("", "Вхід не налаштовано. Зверніться до адміністратора.");
            return Page();
        }
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(Password), Encoding.UTF8.GetBytes(expected)))
        {
            ModelState.AddModelError("", "Неправильний пароль.");
            return Page();
        }
        const string scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, "Адміністратор")], scheme);
        await HttpContext.SignInAsync(scheme, new ClaimsPrincipal(identity));
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToPage("/Contacts");
    }
}
