using Library.Repositories.Books;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Repositories.Infrastructure.Sql.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<BookEntity>
{
    public void Configure(EntityTypeBuilder<BookEntity> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.AuthorFirst)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.AuthorLast)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.Genre)
            .HasMaxLength(100);

        builder.Property(b => b.ISBN)
            .HasMaxLength(20);

        builder.Property(b => b.Year);
        builder.Property(b => b.Pages);
    }
}
