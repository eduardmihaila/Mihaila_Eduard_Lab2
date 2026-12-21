using Microsoft.AspNetCore.Mvc;
using Mihaila_Eduard_Lab2.Data;

namespace Mihaila_Eduard_Lab2.Pages.Borrowings;

public sealed class CreateModel(LibraryContext db) : BorrowingEditor(db)
{
    public Task<IActionResult> OnGetAsync() => LoadAsync(null);
    public Task<IActionResult> OnPostAsync() => SaveAsync(null);
}
