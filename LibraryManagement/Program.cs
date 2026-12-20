using System.ComponentModel.DataAnnotations;
using LibraryManagement.Models;
using LibraryManagement.Services;

var demo = args.Contains("--demo");
var builder = WebApplication.CreateBuilder(args.Where(a => a != "--demo").ToArray());
builder.Services.AddRazorPages();
builder.Services.AddSingleton<IBookService, BookService>();
builder.Services.AddSingleton<SingletonInstance>();
builder.Services.AddScoped<ScopedInstance>();
builder.Services.AddTransient<TransientInstance>();

var app = builder.Build();
var books = app.Services.GetRequiredService<IBookService>();
var first = books.AddBook(new Book { Title = "Лісова пісня", Author = "Леся Українка", Year = 1911 });
var second = books.AddBook(new Book { Title = "Місто", Author = "Валер’ян Підмогильний", Year = 1928 });
books.AddBook(new Book { Title = "Тіні забутих предків", Author = "Михайло Коцюбинський", Year = 1911 });

if (demo)
{
    Console.WriteLine("\n1–2. Три книги додано. Початковий список:");
    PrintBooks(books.GetAllBooks());
    Console.WriteLine($"\n3. Пошук №{first.Id}: {books.GetBookById(first.Id)?.Title}");
    Console.WriteLine("\n4. Редагування:");
    var updated = books.UpdateBook(new Book { Id = first.Id, Title = "Лісова пісня (драма-феєрія)",
        Author = first.Author, Year = first.Year });
    Console.WriteLine(books.GetBookById(first.Id)?.Title);
    Console.WriteLine($"\n5. Видалення №{second.Id}: {books.DeleteBook(second.Id)}");
    Console.WriteLine("\n6. Підсумковий список:");
    PrintBooks(books.GetAllBooks());
    Console.WriteLine("\nФільтр: автор «Леся», рік 1911:");
    PrintBooks(books.Search("Леся", 1911));
    var rejected = false;
    try { books.AddBook(new Book { Title = " ", Author = "Автор", Year = 0 }); }
    catch (ValidationException ex)
    {
        rejected = true;
        Console.WriteLine($"\nНекоректні дані відхилено: {ex.Message}");
    }
    var lifetimes = LifetimeDemo.Compare(app.Services.GetRequiredService<IServiceScopeFactory>());
    Console.WriteLine("\nDI             В одному scope     Між scope");
    foreach (var lifetime in lifetimes)
        Console.WriteLine($"{lifetime.Name,-15}{YesNo(lifetime.SameInScope),-19}{YesNo(lifetime.SameAcrossScopes)}");
    if (!updated || !rejected || books.GetAllBooks().Count != 2 || books.GetBookById(second.Id) is not null
        || books.Search("Леся", 1911).Single().Title != "Лісова пісня (драма-феєрія)"
        || lifetimes[0] is not { SameInScope: true, SameAcrossScopes: true }
        || lifetimes[1] is not { SameInScope: true, SameAcrossScopes: false }
        || lifetimes[2] is not { SameInScope: false, SameAcrossScopes: false })
        throw new InvalidOperationException("Демонстраційна перевірка не пройдена.");
    return;
}

app.UseStaticFiles();
app.MapRazorPages();
app.Run();

static string YesNo(bool same) => same ? "так" : "ні";
static void PrintBooks(IEnumerable<Book> list)
{
    foreach (var book in list)
        Console.WriteLine($"#{book.Id} {book.Title} — {book.Author}, {book.Year}");
}
