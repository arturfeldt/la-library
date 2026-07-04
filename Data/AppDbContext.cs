using la_library.Models;
using Microsoft.EntityFrameworkCore;

namespace la_library.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .HasKey(book => book.Id);
        
        modelBuilder.Entity<Book>()
            .Property(book => book.Id)
            .HasDefaultValue(Guid.NewGuid());
        
        modelBuilder.Entity<Book>()
            .Property(book => book.CreatedDateUtc)
            .HasDefaultValueSql("datetime('now')");
    }
}