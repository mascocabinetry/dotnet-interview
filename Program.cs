using Library.Repositories.Books;
using Library.Repositories.Infrastructure.Sql;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseInMemoryDatabase("LibraryDb"));

builder.Services.AddScoped<IBookRepository, BookRepository>();

var app = builder.Build();

// Seed in-memory database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    db.Books.AddRange(
        new BookEntity { Id = 1, Title = "The Hobbit", AuthorFirst = "J.R.R.", AuthorLast = "Tolkien", Year = 1937, Genre = "Fantasy", ISBN = "978-0-261-10221-7", Pages = 310 },
        new BookEntity { Id = 2, Title = "1984", AuthorFirst = "George", AuthorLast = "Orwell", Year = 1949, Genre = "Dystopian", ISBN = "978-0-452-28423-4", Pages = 328 },
        new BookEntity { Id = 3, Title = "To Kill a Mockingbird", AuthorFirst = "Harper", AuthorLast = "Lee", Year = 1960, Genre = "Fiction", ISBN = "978-0-06-112008-4", Pages = 281 },
        new BookEntity { Id = 4, Title = "The Great Gatsby", AuthorFirst = "F. Scott", AuthorLast = "Fitzgerald", Year = 1925, Genre = "Fiction", ISBN = "978-0-7432-7356-5", Pages = 180 },
        new BookEntity { Id = 5, Title = "Brave New World", AuthorFirst = "Aldous", AuthorLast = "Huxley", Year = 1932, Genre = "Dystopian", ISBN = "978-0-06-085052-4", Pages = 311 },
        new BookEntity { Id = 6, Title = "The Catcher in the Rye", AuthorFirst = "J.D.", AuthorLast = "Salinger", Year = 1951, Genre = "Fiction", ISBN = "978-0-316-76948-0", Pages = 277 },
        new BookEntity { Id = 7, Title = "Dune", AuthorFirst = "Frank", AuthorLast = "Herbert", Year = 1965, Genre = "Sci-Fi", ISBN = "978-0-441-17271-9", Pages = 412 },
        new BookEntity { Id = 8, Title = "The Alchemist", AuthorFirst = "Paulo", AuthorLast = "Coelho", Year = 1988, Genre = "Fiction", ISBN = "978-0-06-231500-7", Pages = 197 }
    );
    db.SaveChanges();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();