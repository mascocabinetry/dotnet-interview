using Library.Services.Books;
using Microsoft.AspNetCore.Mvc;

namespace Library.APIs;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IBookService bookService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetBooks()
    {
        var books = await bookService.GetBooks();
        return Ok(books);
    }
}
