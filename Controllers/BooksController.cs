using Microsoft.AspNetCore.Mvc;
using BooksApi.Models;
using BooksApi.Services;

namespace BooksApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly ILogger<BooksController> _logger;

    // Dependency Injection (Module 2)
    public BooksController(IBookService bookService, ILogger<BooksController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    // GET: api/books
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetAll()
    {
        _logger.LogInformation("Getting all books");
        var books = await _bookService.GetAllAsync();
        return Ok(books);
    }

    // GET: api/books/5
    [HttpGet("{id:int}")]  // Attribute routing with constraint (Module 2)
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book == null)
        {
            _logger.LogWarning("Book with ID {Id} not found", id);
            return NotFound(new { message = $"Book with ID {id} not found" });
        }
        return Ok(book);
    }

    // POST: api/books
    [HttpPost]
    public async Task<ActionResult<Book>> Create([FromBody] Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            return BadRequest(new { message = "Title is required" });

        var created = await _bookService.CreateAsync(book);
        _logger.LogInformation("Created book with ID {Id}", created.Id);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/books/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Book book)
    {
        var success = await _bookService.UpdateAsync(id, book);
        if (!success)
            return NotFound(new { message = $"Book with ID {id} not found" });

        return NoContent();
    }

    // DELETE: api/books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _bookService.DeleteAsync(id);
        if (!success)
            return NotFound(new { message = $"Book with ID {id} not found" });

        _logger.LogInformation("Deleted book with ID {Id}", id);
        return NoContent();
    }
}
