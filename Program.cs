using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;

var builder = WebApplication.CreateBuilder(args);
var database = builder.Configuration.GetConnectionString("Library")
    ?? "Data Source=library.db";
builder.Services.AddDbContext<LibraryContext>(options => options.UseSqlite(database));
builder.Services.AddRazorPages();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
await using (var scope = app.Services.CreateAsyncScope())
{
    var library = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    await library.Database.MigrateAsync();
}
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
