using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorContacts.Pages;

public sealed class DeleteModel(ContactStore store) : PageModel
{
    public ContactRow? Row { get; private set; }
    [TempData] public string? Notice { get; set; }

    public IActionResult OnGet(int id)
    {
        Row = store.Get(id);
        return Row is null ? NotFound() : Page();
    }

    public IActionResult OnPost(int id)
    {
        if (!store.Delete(id)) return NotFound();
        Notice = "Контакт видалено.";
        return RedirectToPage("/Contacts");
    }
}
