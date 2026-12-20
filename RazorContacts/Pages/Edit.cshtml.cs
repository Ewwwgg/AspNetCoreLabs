using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorContacts.Pages;

public sealed class EditModel(ContactStore store) : PageModel
{
    [BindProperty] public ContactInput Input { get; set; } = new();
    [TempData] public string? Notice { get; set; }

    public IActionResult OnGet(int id)
    {
        if (store.Get(id) is not { } row) return NotFound();
        Input = new() { Name = row.Name, Email = row.Email };
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        if (!ModelState.IsValid) return Page();
        if (!store.Update(id, Input)) return NotFound();
        Notice = "Зміни збережено.";
        return RedirectToPage("/Contacts");
    }
}
