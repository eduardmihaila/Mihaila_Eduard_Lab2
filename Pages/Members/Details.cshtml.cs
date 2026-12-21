using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Members;

public sealed class DetailsModel(LibraryContext db) : PageModel
{
    public Member Member { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var member = await db.Members.AsNoTracking().SingleOrDefaultAsync(x => x.ID == id);
        if (member is null) return NotFound();
        Member = member;
        return Page();
    }
}
