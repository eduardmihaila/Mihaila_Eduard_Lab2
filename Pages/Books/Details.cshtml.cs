using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Books;

public sealed class DetailsModel(LibraryContext db) : PageModel
{
    public Book Book { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var book = await db.Books.AsNoTracking().Include(x => x.Author).Include(x => x.Publisher)
            .Include(x => x.BookCategories).ThenInclude(x => x.Category)
            .SingleOrDefaultAsync(x => x.ID == id);
        if (book is null) return NotFound();
        Book = book;
        return Page();
    }
}
