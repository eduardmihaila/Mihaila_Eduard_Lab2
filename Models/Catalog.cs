using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mihaila_Eduard_Lab2.Models;

public sealed class Author
{
    public int ID { get; set; }
    [Required, StringLength(80)]
    public string FirstName { get; set; } = "";
    [Required, StringLength(80)]
    public string LastName { get; set; } = "";
    public string FullName => $"{LastName} {FirstName}";
    public ICollection<Book> Books { get; } = new List<Book>();
}

public sealed class Publisher
{
    public int ID { get; set; }
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    public ICollection<Book> Books { get; } = new List<Book>();
}

public sealed class Category
{
    public int ID { get; set; }
    [Required, StringLength(100)]
    public string CategoryName { get; set; } = "";
    public ICollection<BookCategory> BookCategories { get; } = new List<BookCategory>();
}

public sealed class Book
{
    public int ID { get; set; }
    [Required, StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = "";
    [Column(TypeName = "decimal(6,2)"), BookPrice]
    public decimal Price { get; set; }
    [DataType(DataType.Date)]
    public DateTime PublishingDate { get; set; }
    public int? AuthorID { get; set; }
    public Author? Author { get; set; }
    public int? PublisherID { get; set; }
    public Publisher? Publisher { get; set; }
    public ICollection<Borrowing> Borrowings { get; } = new List<Borrowing>();
    public ICollection<BookCategory> BookCategories { get; } = new List<BookCategory>();
}

public sealed class BookCategory
{
    public int ID { get; set; }
    public int BookID { get; set; }
    public Book Book { get; set; } = null!;
    public int CategoryID { get; set; }
    public Category Category { get; set; } = null!;
}
