using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Books;

public sealed class IndexModel(LibraryContext db) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int? AuthorID { get; set; }
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }
    [BindProperty(SupportsGet = true)]
    public string? Sort { get; set; }
    public string TitleSort => Sort == "title_desc" ? "" : "title_desc";
    public string AuthorSort => Sort == "author" ? "author_desc" : "author";

    public IReadOnlyList<Book> Books { get; private set; } = [];
    public SelectList Authors { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        Authors = new SelectList(await db.Authors.AsNoTracking().OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName).ToListAsync(), "ID", "FullName");
        var query = db.Books.AsNoTracking().Include(x => x.Author).Include(x => x.Publisher).AsQueryable();
        if (AuthorID is int id)
        {
            query = query.Where(book => book.AuthorID == id);
        }
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(book => book.Title.Contains(term) ||
                (book.Author != null && (book.Author.FirstName.Contains(term) || book.Author.LastName.Contains(term))));
        }
        var sorted = Sort switch
        {
            "title_desc" => query.OrderByDescending(x => x.Title),
            "author" => query.OrderBy(x => x.Author!.LastName).ThenBy(x => x.Author!.FirstName).ThenBy(x => x.Title),
            "author_desc" => query.OrderByDescending(x => x.Author!.LastName)
                .ThenByDescending(x => x.Author!.FirstName).ThenBy(x => x.Title),
            _ => query.OrderBy(x => x.Title)
        };
        Books = await sorted.ToListAsync();
    }
}
