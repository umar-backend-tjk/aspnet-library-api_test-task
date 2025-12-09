using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IBookRepository
{
    Task<int> CreateBookAsync(Book book);
    Task<int> UpdateBookAsync(Book book);
    Task<int> DeleteBookAsync(Book book);
    Task<List<Book>> GetBooksAsync();
    Task<Book?> GetBookByIdAsync(Guid bookId);
}