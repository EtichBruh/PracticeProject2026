using PracticeProject.Models;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PracticeProject.Repositories;

public sealed class JsonBookRepository : IBookRepository {
    private readonly string _filePath;
    private readonly ReaderWriterLockSlim _lock = new();
    private readonly JsonSerializerOptions _jsonOptions = new() {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonBookRepository(IWebHostEnvironment environment, IConfiguration configuration) {
        _filePath = configuration["LibraryStorage:BooksFile"]
            ?? Path.Combine(environment.ContentRootPath, "Data", "books.json");
    }

    public JsonBookRepository(string filePath) {
        _filePath = filePath;
    }

    public Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        _lock.EnterReadLock();

        try {
            return Task.FromResult<IReadOnlyList<Book>>(ReadBooks());
        }
        finally {
            _lock.ExitReadLock();
        }
    }

    public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        _lock.EnterReadLock();

        try {
            var books = ReadBooks();
            return Task.FromResult(books.FirstOrDefault(book => book.Id == id));
        }
        finally {
            _lock.ExitReadLock();
        }
    }

    public Task<Book> AddAsync(BookDTO request, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        _lock.EnterWriteLock();

        try {
            var books = ReadBooks();
            var book = CreateBook(request);
            book.Id = books.Count == 0 ? 1 : books.Max(existingBook => existingBook.Id) + 1;

            books.Add(book);
            WriteBooks(books);

            return Task.FromResult(book);
        }
        finally {
            _lock.ExitWriteLock();
        }
    }

    public Task<Book?> UpdateAsync(int id, BookDTO request, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        _lock.EnterWriteLock();

        try {
            var books = ReadBooks();
            var book = books.FirstOrDefault(existingBook => existingBook.Id == id);

            if (book is null) {
                return Task.FromResult<Book?>(null);
            }

            book.Title = request.Title.Trim();
            book.Author = request.Author.Trim();
            book.Year = request.Year;
            book.Genre = request.Genre.Trim();
            book.Status = request.Status;
            book.Description = request.Description.Trim();

            WriteBooks(books);

            return Task.FromResult<Book?>(book);
        }
        finally {
            _lock.ExitWriteLock();
        }
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        _lock.EnterWriteLock();

        try {
            var books = ReadBooks();
            var book = books.FirstOrDefault(existingBook => existingBook.Id == id);

            if (book is null) {
                return Task.FromResult(false);
            }

            books.Remove(book);
            WriteBooks(books);

            return Task.FromResult(true);
        }
        finally {
            _lock.ExitWriteLock();
        }
    }

    private static Book CreateBook(BookDTO request) {
        return new Book {
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Year = request.Year,
            Genre = request.Genre.Trim(),
            Status = request.Status,
            Description = request.Description.Trim()
        };
    }

    private List<Book> ReadBooks() {
        if (!File.Exists(_filePath)) {
            return [];
        }

        using var stream = File.OpenRead(_filePath);
        var books = JsonSerializer.Deserialize<List<Book>>(stream, _jsonOptions);

        return books ?? [];
    }

    private void WriteBooks(List<Book> books) {
        var directoryPath = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directoryPath)) {
            Directory.CreateDirectory(directoryPath);
        }

        using var stream = File.Create(_filePath);
        JsonSerializer.Serialize(stream, books, _jsonOptions);
    }
}
