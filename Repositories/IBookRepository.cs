using PracticeProject.Models;

namespace PracticeProject.Repositories;

public interface IBookRepository {
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Book> AddAsync(BookDTO request, CancellationToken cancellationToken = default);

    Task<Book?> UpdateAsync(int id, BookDTO request, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
