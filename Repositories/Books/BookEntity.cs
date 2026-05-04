namespace Library.Repositories.Books;

public class BookEntity
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string AuthorFirst { get; set; }
    public string AuthorLast { get; set; }
    public int Year { get; set; }
    public string Genre { get; set; }
    public string ISBN { get; set; }
    public int Pages { get; set; }
}
