using LibraryCatalog.Models;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace LibraryCatalog.Services;

public class LibraryRepository
{
    private List<Book> books = new();
    private List<Author> authors = new();

    private readonly string BooksFile = Path.Combine(FileSystem.AppDataDirectory, "books.json");
    private readonly string AuthorsFile = Path.Combine(FileSystem.AppDataDirectory, "authors.json");

    public async Task LoadAsync()
    {
        if (File.Exists(BooksFile))
        {
            var json = await File.ReadAllTextAsync(BooksFile);
            books = JsonSerializer.Deserialize<List<Book>>(json) ?? new();
        }

        if (File.Exists(AuthorsFile))
        {
            var json = await File.ReadAllTextAsync(AuthorsFile);
            authors = JsonSerializer.Deserialize<List<Author>>(json) ?? new();
        }
    }

    public async Task SaveAsync()
    {
        var booksJson = JsonSerializer.Serialize(books);
        await File.WriteAllTextAsync(BooksFile, booksJson);

        var authorsJson = JsonSerializer.Serialize(authors);
        await File.WriteAllTextAsync(AuthorsFile, authorsJson);
    }

    public async Task<List<Book>> GetBooksAsync() => books;

    public async Task<Book?> GetBookByIdAsync(int id) =>
        books.FirstOrDefault(b => b.Id == id);

    public async Task AddBookAsync(Book book)
    {
        books.Add(book);
        await SaveAsync();
    }

    public async Task EditBookAsync(Book book)
    {
        var existing = books.FirstOrDefault(b => b.Id == book.Id);
        if (existing != null)
        {
            existing.Title = book.Title;
            existing.Genre = book.Genre;
            existing.Year = book.Year;
            existing.IsAvailable = book.IsAvailable;
            existing.AuthorId = book.AuthorId;
        }

        await SaveAsync();
    }

    public async Task DeleteBookAsync(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book != null)
        {
            books.Remove(book);
            await SaveAsync();
        }
    }

    public async Task<List<Author>> GetAuthorsAsync() => authors;

    public async Task<Author?> GetAuthorByIdAsync(int id) =>
        authors.FirstOrDefault(a => a.Id == id);

    public async Task AddAuthorAsync(Author author)
    {
        authors.Add(author);
        await SaveAsync();
    }

    public async Task EditAuthorAsync(Author author)
    {
        var existing = authors.FirstOrDefault(a => a.Id == author.Id);
        if (existing != null)
        {
            existing.Name = author.Name;
            existing.Bio = author.Bio;
        }

        await SaveAsync();
    }

    public async Task<bool> DeleteAuthorAsync(int id)
    {
        if (books.Any(b => b.AuthorId == id))
            return false;

        var author = authors.FirstOrDefault(a => a.Id == id);
        if (author != null)
        {
            authors.Remove(author);
            await SaveAsync();
            return true;
        }

        return false;
    }
}