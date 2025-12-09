using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookRepository(DataContext context) : IBookRepository
{
    public async Task<int> CreateBookAsync(Book book)
    {
        await context.Books.AddAsync(book);
        return await context.SaveChangesAsync();
    }

    public async Task<int> UpdateBookAsync(Book book)
    {
        context.Books.Update(book);
        return await context.SaveChangesAsync();
    }

    public async Task<int> DeleteBookAsync(Book book)
    {
        context.Books.Remove(book);
        return await context.SaveChangesAsync();
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        return await context.Books
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(Guid bookId)
    {
        return await context.Books
            .FirstOrDefaultAsync(b => b.Id == bookId);
    }
}