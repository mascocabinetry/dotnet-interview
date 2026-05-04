using Library.Repositories.Infrastructure.Sql;
using Library.Services.Books;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories.Books;

public interface IBookRepository
{
    Task<IList<BookDto>> GetBooks();
}

public class BookRepository(LibraryDbContext dbContext) : IBookRepository
{
    public async Task<IList<BookDto>> GetBooks()
    {
        return await dbContext.Books
            .Select(b => new BookDto
            {
                Title = b.Title,
                Year = b.Year,
                Genre = b.Genre,
                ISBN = b.ISBN,
                Pages = b.Pages
            })
            .ToListAsync();
    }
}
