using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Security;

namespace Mihaila_Eduard_Lab2.Pages.Books;

[Authorize(Roles = LibraryRoles.Admin)]
public sealed class EditModel(LibraryContext db) : BookEditor(db)
{
    public Task<IActionResult> OnGetAsync(int? id) => id is null ? Task.FromResult<IActionResult>(RedirectToPage("./Create")) : LoadAsync(id);
    public Task<IActionResult> OnPostAsync(int? id) => SaveAsync(id);
}
