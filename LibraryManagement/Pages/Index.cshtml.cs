using System.ComponentModel.DataAnnotations;
using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryManagement.Pages;

public sealed class IndexModel(IBookService books, IServiceScopeFactory scopes) : PageModel
{
    public IReadOnlyList<Book> Books { get; private set; } = [];
    public LifetimeResult[] Lifetimes { get; private set; } = [];

    [BindProperty]
    public Book Input { get; set; } = new() { Year = DateTime.UtcNow.Year };

    [BindProperty(SupportsGet = true)]
    public string? Author { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Year { get; set; }

    public IActionResult OnGet(int? id)
    {
        if (id is int selected)
        {
            if (books.GetBookById(selected) is not { } found) return NotFound();
            Input = found;
        }

        Load();
        return Page();
    }

    public IActionResult OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            Load();
            return Page();
        }

        try
        {
            if (Input.Id == 0)
            {
                books.AddBook(Input);
                TempData["Message"] = "Книгу додано.";
            }
            else
            {
                if (!books.UpdateBook(Input)) return NotFound();
                TempData["Message"] = "Зміни збережено.";
            }

            return RedirectToPage();
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            Load();
            return Page();
        }
    }

    public IActionResult OnPostDelete(int id)
    {
        if (!books.DeleteBook(id)) return NotFound();
        TempData["Message"] = "Книгу видалено.";
        return RedirectToPage();
    }

    private void Load()
    {
        Books = books.Search(Author, Year);
        Lifetimes = LifetimeDemo.Compare(scopes);
    }
}
