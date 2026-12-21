using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Categories;

public sealed class IndexModel(LibraryContext db) : PageModel
{
    public IReadOnlyList<Category> Items { get; private set; } = [];
    public Category? Selected { get; private set; }
    public IReadOnlyList<Book> RelatedBooks { get; private set; } = [];
    [BindProperty, Required, StringLength(100)]
    public string Name { get; set; } = "";

    public async Task OnGetAsync(int? id)
    {
        Items = await db.Categories.AsNoTracking().OrderBy(x => x.CategoryName).ToListAsync();
        if (id is int key)
        {
            Selected = Items.FirstOrDefault(x => x.ID == key);
            RelatedBooks = await db.Books.AsNoTracking().Include(book => book.Author)
                .Where(book => book.BookCategories.Any(link => link.CategoryID == key)).OrderBy(book => book.Title).ToListAsync();
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync(null);
            return Page();
        }
        db.Add(new Category { CategoryName = Name.Trim() });
        await db.SaveChangesAsync();
        return RedirectToPage();
    }
}
