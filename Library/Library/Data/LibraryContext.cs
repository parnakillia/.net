using Microsoft.EntityFrameworkCore;
using Library.Models;

namespace Library.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Book>().Property(x => x.Price).HasConversion<double>();
    }
}
