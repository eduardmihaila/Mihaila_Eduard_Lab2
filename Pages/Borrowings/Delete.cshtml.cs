using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Borrowings;

public sealed class DeleteModel(LibraryContext db) : PageModel
{
    public Borrowing Loan { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var loan = await db.IncludeDetails().SingleOrDefaultAsync(x => x.ID == id);
        if (loan is null) return NotFound();
        Loan = loan;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var loan = await db.Borrowings.FindAsync(id);
        if (loan is null) return NotFound();
        db.Borrowings.Remove(loan);
        await db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
