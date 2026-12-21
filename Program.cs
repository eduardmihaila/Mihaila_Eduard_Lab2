using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Services;

var builder = WebApplication.CreateBuilder(args);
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
    .AddEntityFrameworkStores<LibraryIdentityContext>();
builder.Services.AddScoped<IEmailSender, DevelopmentMailSender>();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Members");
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
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
