using Microsoft.AspNetCore.Mvc;
using Mihaila_Eduard_Lab2.Data;

namespace Mihaila_Eduard_Lab2.Pages.Borrowings;

public sealed class EditModel(LibraryContext db) : BorrowingEditor(db)
{
    public Task<IActionResult> OnGetAsync(int id) => LoadAsync(id);
    public Task<IActionResult> OnPostAsync(int id) => SaveAsync(id);
}
