using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorContacts.Pages;

public sealed class ContactModel(ContactStore store) : PageModel
{
    [BindProperty] public ContactInput Input { get; set; } = new();
    [TempData] public string? Notice { get; set; }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        store.Add(Input);
        Notice = "Контакт успішно додано.";
        return RedirectToPage("/Contacts");
    }
}
