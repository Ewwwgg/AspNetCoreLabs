using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorContacts.Pages;

public sealed class ContactsModel(ContactStore store) : PageModel
{
    public IReadOnlyList<ContactRow> Rows { get; private set; } = [];
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [TempData] public string? Notice { get; set; }

    public void OnGet()
    {
        var search = Search?.Trim();
        Rows = store.List().Where(x => string.IsNullOrEmpty(search)
            || x.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase)
            || x.Email.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
