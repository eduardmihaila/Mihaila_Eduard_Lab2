using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Data;

public sealed class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BookCategory> BookCategories => Set<BookCategory>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Borrowing> Borrowings => Set<Borrowing>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Member>().Property(member => member.Email).UseCollation("NOCASE");
        model.Entity<Member>().HasIndex(member => member.Email).IsUnique();
        model.Entity<Borrowing>().HasOne(loan => loan.Member).WithMany(member => member.Borrowings)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<Borrowing>().HasOne(loan => loan.Book).WithMany(book => book.Borrowings)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<BookCategory>().HasIndex(link => new { link.BookID, link.CategoryID }).IsUnique();
        model.Entity<Author>().HasData(
            new Author { ID = 1, FirstName = "Mara", LastName = "Ionescu" },
            new Author { ID = 2, FirstName = "Radu", LastName = "Pop" });
        model.Entity<Publisher>().HasData(
            new Publisher { ID = 1, Name = "Editura Nord" },
            new Publisher { ID = 2, Name = "Editura Atelier" },
            new Publisher { ID = 3, Name = "Editura Campus" });
        model.Entity<Category>().HasData(
            new Category { ID = 1, CategoryName = "Programare" },
            new Category { ID = 2, CategoryName = "Baze de date" },
            new Category { ID = 3, CategoryName = "Proiectare web" });
        model.Entity<Book>().HasData(
            new Book { ID = 1, Title = "Introducere în C#", AuthorID = 1, PublisherID = 1,
                Price = 49m, PublishingDate = new DateTime(2025, 6, 1) },
            new Book { ID = 2, Title = "Baze de date aplicate", AuthorID = 2, PublisherID = 2,
                Price = 55m, PublishingDate = new DateTime(2025, 9, 10) });
        model.Entity<Member>().Property(member => member.Email).UseCollation("NOCASE");
        model.Entity<Member>().HasIndex(member => member.Email).IsUnique();
        model.Entity<Borrowing>().HasOne(loan => loan.Member).WithMany(member => member.Borrowings)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<Borrowing>().HasOne(loan => loan.Book).WithMany(book => book.Borrowings)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<BookCategory>().HasData(
            new BookCategory { ID = 1, BookID = 1, CategoryID = 1 },
            new BookCategory { ID = 2, BookID = 1, CategoryID = 3 },
            new BookCategory { ID = 3, BookID = 2, CategoryID = 2 });
    }
}
