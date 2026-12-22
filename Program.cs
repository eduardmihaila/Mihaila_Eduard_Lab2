using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Security;
using Mihaila_Eduard_Lab2.Services;

var adminEmail = args is ["grant-admin", var email] ? email : null;
var builder = WebApplication.CreateBuilder(adminEmail is null ? args : []);
if (adminEmail is not null && !builder.Environment.IsDevelopment())
    throw new InvalidOperationException("Comanda grant-admin este disponibilă în Development.");
var database = builder.Configuration.GetConnectionString("Library")
    ?? "Data Source=library.db";
builder.Services.AddScoped(_ => new SqliteConnection(database));
builder.Services.AddDbContext<LibraryContext>((services, options) =>
    options.UseSqlite(services.GetRequiredService<SqliteConnection>()));
builder.Services.AddDbContext<LibraryIdentityContext>((services, options) =>
    options.UseSqlite(services.GetRequiredService<SqliteConnection>(), sqlite =>
        sqlite.MigrationsHistoryTable("__IdentityMigrationsHistory")));
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<LibraryIdentityContext>();
builder.Services.AddScoped<IEmailSender, DevelopmentMailSender>();
builder.Services.AddAuthorization(options =>
    options.AddPolicy(LibraryRoles.AdminPolicy, policy => policy.RequireRole(LibraryRoles.Admin)));
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Books");
    options.Conventions.AllowAnonymousToPage("/Books/Index");
    options.Conventions.AllowAnonymousToPage("/Books/Details");
    options.Conventions.AuthorizeFolder("/Members", LibraryRoles.AdminPolicy);
    options.Conventions.AuthorizeFolder("/PublisherPages", LibraryRoles.AdminPolicy);
    options.Conventions.AuthorizeFolder("/Categories", LibraryRoles.AdminPolicy);
    options.Conventions.AuthorizeFolder("/Borrowings");
});

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
await using (var scope = app.Services.CreateAsyncScope())
{
    var library = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    var identity = scope.ServiceProvider.GetRequiredService<LibraryIdentityContext>();
    await library.Database.MigrateAsync();
    await identity.Database.MigrateAsync();
    await LibraryRoles.EnsureAsync(scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>());
    if (adminEmail is not null)
    {
        await LibraryRoles.GrantAdminAsync(scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>(), adminEmail);
        Console.WriteLine("Rolul Admin a fost acordat contului confirmat.");
        return;
    }
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
