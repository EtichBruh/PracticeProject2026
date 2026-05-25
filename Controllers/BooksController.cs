using Microsoft.AspNetCore.Mvc;
using PracticeProject.Models;
using PracticeProject.Repositories;

namespace PracticeProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BooksController : ControllerBase {
    private readonly IBookRepository _repository;

    public BooksController(IBookRepository repository) {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Book>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] BookStatus? status,
        CancellationToken cancellationToken) {
        var books = await _repository.GetAllAsync(cancellationToken);
        var result = books.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search)) {
            result = result.Where(book =>
                book.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                || book.Author.Contains(search, StringComparison.OrdinalIgnoreCase)
                || book.Id.ToString().Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (status is not null) {
            result = result.Where(book => book.Status == status);
        }

        return Ok(result.OrderBy(book => book.Title).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetById(int id, CancellationToken cancellationToken) {
        var book = await _repository.GetByIdAsync(id, cancellationToken);

        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<Book>> Create(BookDTO request, CancellationToken cancellationToken) {
        var book = await _repository.AddAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Book>> Update(int id, BookDTO request, CancellationToken cancellationToken) {
        var book = await _repository.UpdateAsync(id, request, cancellationToken);

        return book is null ? NotFound() : Ok(book);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
