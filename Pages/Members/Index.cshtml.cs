using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Members;

public sealed class IndexModel(LibraryContext db) : PageModel
{
    public IReadOnlyList<Member> Members { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Members = await db.Members.AsNoTracking().OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName).ThenBy(x => x.Email).ToListAsync();
    }
}
