using System.ComponentModel.DataAnnotations;
using LibraryManagement.Models;

namespace LibraryManagement.Services;

public interface IBookService
{
    IReadOnlyList<Book> GetAllBooks();
    Book? GetBookById(int id);
    Book AddBook(Book book);
    bool UpdateBook(Book book);
    bool DeleteBook(int id);
    IReadOnlyList<Book> Search(string? author, int? year);
}

// The singleton owns the in-memory catalog; the lock protects concurrent requests.
public sealed class BookService(ILogger<BookService> logger) : IBookService
{
    private readonly List<Book> _books = [];
    private readonly object _sync = new();
    private int _nextId;

    public IReadOnlyList<Book> GetAllBooks() => Search(null, null);

    public IReadOnlyList<Book> Search(string? author, int? year)
    {
        lock (_sync)
        {
            return _books
                .Where(b => (string.IsNullOrWhiteSpace(author)
                    || b.Author.Contains(author.Trim(), StringComparison.OrdinalIgnoreCase))
                    && (!year.HasValue || b.Year == year))
                .ToArray();
        }
    }

    public Book? GetBookById(int id)
    {
        lock (_sync) return _books.Find(b => b.Id == id);
    }

    public Book AddBook(Book book)
    {
        lock (_sync)
        {
            var added = Normalize(book, _nextId + 1);
            _books.Add(added);
            _nextId = added.Id;
            logger.LogInformation("Додано книгу №{BookId}", added.Id);
            return added;
        }
    }

    public bool UpdateBook(Book book)
    {
        lock (_sync)
        {
            var index = _books.FindIndex(b => b.Id == book.Id);
            if (index < 0) return false;
            _books[index] = Normalize(book, book.Id);
            logger.LogInformation("Оновлено книгу №{BookId}", book.Id);
            return true;
        }
    }

    public bool DeleteBook(int id)
    {
        lock (_sync)
        {
            var removed = _books.RemoveAll(b => b.Id == id) > 0;
            if (removed) logger.LogInformation("Видалено книгу №{BookId}", id);
            return removed;
        }
    }

    private static Book Normalize(Book book, int id)
    {
        ArgumentNullException.ThrowIfNull(book);
        Validator.ValidateObject(book, new ValidationContext(book), validateAllProperties: true);
        if (book.Year > DateTime.UtcNow.Year)
            throw new ValidationException("Рік видання не може бути в майбутньому.");
        return new Book { Id = id, Title = book.Title.Trim(), Author = book.Author.Trim(), Year = book.Year };
    }
}
