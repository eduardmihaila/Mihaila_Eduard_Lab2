using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Security;

namespace Mihaila_Eduard_Lab2.Pages.Books;

[Authorize(Roles = LibraryRoles.Admin)]
public sealed class CreateModel(LibraryContext db) : BookEditor(db)
{
    public Task<IActionResult> OnGetAsync() => LoadAsync(null);
    public Task<IActionResult> OnPostAsync() => SaveAsync(null);
}
