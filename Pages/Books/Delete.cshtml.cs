using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;
using Mihaila_Eduard_Lab2.Security;

namespace Mihaila_Eduard_Lab2.Pages.Books;

[Authorize(Roles = LibraryRoles.Admin)]
public sealed class DeleteModel(LibraryContext db) : PageModel
{
    public Book Book { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var book = await db.Books.AsNoTracking().Include(x => x.Author)
            .SingleOrDefaultAsync(x => x.ID == id);
        if (book is null) return NotFound();
        Book = book;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var book = await db.Books.Include(x => x.Author).SingleOrDefaultAsync(x => x.ID == id);
        if (book is null) return NotFound();
        Book = book;

        if (await db.Borrowings.AnyAsync(x => x.BookID == id))
        {
            ModelState.AddModelError(string.Empty, "Cartea are împrumuturi înregistrate și nu poate fi ștearsă.");
            return Page();
        }

        db.Books.Remove(book);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Cartea nu a putut fi ștearsă. Verifică dacă are împrumuturi.");
            return Page();
        }
        return RedirectToPage("./Index");
    }
}
