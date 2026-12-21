using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Mihaila_Eduard_Lab2.Data;

public sealed class LibraryIdentityContext(DbContextOptions<LibraryIdentityContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
}
