using Library.Repositories.Books;

namespace Library.Services.Books;

public interface IBookService
{
    Task<IList<BookDto>> GetBooks();
}

public class BookService(IBookRepository bookRepository) : IBookService
{
    public async Task<IList<BookDto>> GetBooks()
    {
        return await bookRepository.GetBooks();
    }
}
