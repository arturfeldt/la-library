using la_library.Models;
using Microsoft.EntityFrameworkCore;

namespace la_library.DB;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    { }

    public DbSet<Book> Books { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .HasKey(book => book.Id);
        
        modelBuilder.Entity<Book>()
            .Property(book => book.Id)
            .ValueGeneratedOnAdd();
        
        modelBuilder.Entity<Book>()
            .Property(book => book.CreatedDateUtc)
            .HasDefaultValueSql("datetime('now')");
    }
}