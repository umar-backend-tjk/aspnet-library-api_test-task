using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IBookRepository bookRepository) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateBook(CreateBookDto model, [FromQuery] string? role)
    {
        if (string.IsNullOrEmpty(role)) role = "user";

        if (role != "admin")
            return StatusCode(403, "Access denied");
        
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = model.Title,
            Author = model.Author,
            PublishYear = model.PublishYear,
            IsAvailable = true
        };

        var result = await bookRepository.CreateBookAsync(book);

        return result > 0
            ? Ok(book)
            : BadRequest();
    }

    [HttpPut]
    public async Task<IActionResult> UpdateBook(UpdateBookDto model, [FromQuery] string? role)
    {
        if (string.IsNullOrEmpty(role)) role = "user";

        if (role != "admin")
            return StatusCode(403, "Access denied");
        
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var book = await bookRepository.GetBookByIdAsync(model.Id);
        if (book == null)
            return NotFound();

        book.Title = model.Title;
        book.Author = model.Author;
        book.PublishYear = model.PublishYear;
        book.IsAvailable = model.IsAvailable;
        
        var result = await bookRepository.UpdateBookAsync(book);

        return result > 0
            ? Ok(book)
            : BadRequest();
    }
    
    [HttpDelete]
    public async Task<IActionResult> DeleteBook(Guid bookId, [FromQuery] string? role)
    {
        if (string.IsNullOrEmpty(role)) role = "user";

        if (role != "admin")
            return StatusCode(403, "Access denied");
        
        var book = await bookRepository.GetBookByIdAsync(bookId);
        if (book == null)
            return NotFound();
        
        var result = await bookRepository.DeleteBookAsync(book);

        return result > 0
            ? Ok()
            : BadRequest();
    }
    
    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetBooks()
    {
        var books = await bookRepository.GetBooksAsync();

        return Ok(books);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<List<Book>>> GetBookById(Guid id)
    {
        var book = await bookRepository.GetBookByIdAsync(id);
        if (book == null)
            return NotFound();

        return Ok(book);
    }
}