using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorContacts.Pages;

public sealed class ContactsModel(ContactStore store) : PageModel
{
    public IReadOnlyList<ContactRow> Rows { get; private set; } = [];
    [TempData] public string? Notice { get; set; }
    public void OnGet() => Rows = store.List();
}
