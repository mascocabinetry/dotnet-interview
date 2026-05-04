using Library.Repositories.Books;
using Library.Repositories.Infrastructure.Sql.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories.Infrastructure.Sql;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<BookEntity> Books => Set<BookEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new BookConfiguration());
    }
}
