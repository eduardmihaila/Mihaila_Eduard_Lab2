using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Authors;

public sealed class IndexModel(LibraryContext db) : PageModel
{
    public IReadOnlyList<Author> Items { get; private set; } = [];
    [BindProperty, Required, StringLength(80)]
    public string FirstName { get; set; } = "";
    [BindProperty, Required, StringLength(80)]
    public string LastName { get; set; } = "";

    public async Task OnGetAsync()
    {
        Items = await db.Authors.AsNoTracking().OrderBy(x => x.LastName).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }
        db.Add(new Author { FirstName = FirstName.Trim(), LastName = LastName.Trim() });
        await db.SaveChangesAsync();
        return RedirectToPage();
    }
}
