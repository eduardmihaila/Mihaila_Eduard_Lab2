using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Borrowings;

public sealed class IndexModel(LibraryContext db) : PageModel
{
    public IReadOnlyList<Borrowing> Borrowings { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Borrowings = await db.IncludeDetails().OrderBy(x => x.ReturnDate)
            .ThenBy(x => x.ID).ToListAsync();
    }
}
