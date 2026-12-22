using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Books;

public abstract class BookEditor(LibraryContext db) : PageModel
{
    [BindProperty]
    public BookInput Input { get; set; } = new();
    public SelectList Authors { get; private set; } = null!;
    public SelectList Publishers { get; private set; } = null!;
    public IReadOnlyList<Category> Categories { get; private set; } = [];

    public sealed class BookInput
    {
        private string title = "";
        [Required(ErrorMessage = "Titlul este obligatoriu.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Titlul trebuie să aibă între 3 și 150 de caractere.")]
        public string Title { get => title; set => title = value?.Trim() ?? ""; }
        [BookPrice, ModelBinder(BinderType = typeof(BookPriceBinder))]
        public decimal Price { get; set; }
        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; } = DateTime.Today;
        public int? AuthorID { get; set; }
        public int? PublisherID { get; set; }
        public List<int> CategoryIDs { get; set; } = [];
    }

    protected async Task<IActionResult> LoadAsync(int? id)
    {
        if (id is int key)
        {
            var book = await db.Books.AsNoTracking().Include(x => x.BookCategories)
                .SingleOrDefaultAsync(x => x.ID == key);
            if (book is null) return NotFound();
            Input = new BookInput
            {
                Title = book.Title, Price = book.Price, PublishingDate = book.PublishingDate,
                AuthorID = book.AuthorID, PublisherID = book.PublisherID,
                CategoryIDs = book.BookCategories.Select(x => x.CategoryID).ToList()
            };
        }
        await LoadOptionsAsync();
        return Page();
    }

    protected async Task<IActionResult> SaveAsync(int? id)
    {
        var book = id is int key
            ? await db.Books.Include(x => x.BookCategories).SingleOrDefaultAsync(x => x.ID == key)
            : new Book();
        if (book is null) return NotFound();

        await LoadOptionsAsync();
        var selected = Input.CategoryIDs.ToHashSet();
        if (selected.Except(Categories.Select(x => x.ID)).Any())
            ModelState.AddModelError("Input.CategoryIDs", "Alege categorii existente.");
        if (Input.AuthorID is int author && !await db.Authors.AnyAsync(x => x.ID == author))
            ModelState.AddModelError("Input.AuthorID", "Alege un autor existent.");
        if (Input.PublisherID is int publisher && !await db.Publishers.AnyAsync(x => x.ID == publisher))
            ModelState.AddModelError("Input.PublisherID", "Alege o editură existentă.");
        if (!ModelState.IsValid) return Page();

        book.Title = Input.Title.Trim();
        book.Price = Input.Price;
        book.PublishingDate = Input.PublishingDate.Date;
        book.AuthorID = Input.AuthorID;
        book.PublisherID = Input.PublisherID;
        foreach (var link in book.BookCategories.Where(x => !selected.Contains(x.CategoryID)).ToList())
            book.BookCategories.Remove(link);
        foreach (var categoryID in selected.Except(book.BookCategories.Select(x => x.CategoryID)))
            book.BookCategories.Add(new BookCategory { CategoryID = categoryID });
        if (id is null) db.Books.Add(book);

        await db.SaveChangesAsync();
        return RedirectToPage("./Details", new { id = book.ID });
    }

    private async Task LoadOptionsAsync()
    {
        Authors = new SelectList(await db.Authors.AsNoTracking().OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName).ToListAsync(), "ID", "FullName");
        Publishers = new SelectList(await db.Publishers.AsNoTracking().OrderBy(x => x.Name)
            .ToListAsync(), "ID", "Name");
        Categories = await db.Categories.AsNoTracking().OrderBy(x => x.CategoryName).ToListAsync();
    }
}
