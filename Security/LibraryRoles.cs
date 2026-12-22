using Microsoft.AspNetCore.Identity;

namespace Mihaila_Eduard_Lab2.Security;

public static class LibraryRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
    public const string AdminPolicy = "AdminPolicy";

    public static async Task EnsureAsync(RoleManager<IdentityRole> roles)
    {
        foreach (var name in new[] { Admin, User })
        {
            if (await roles.RoleExistsAsync(name)) continue;
            var result = await roles.CreateAsync(new IdentityRole(name));
            if (!result.Succeeded && !await roles.RoleExistsAsync(name))
                throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }
    }

    public static async Task GrantAdminAsync(UserManager<IdentityUser> users, string email)
    {
        var user = await users.FindByEmailAsync(email.Trim());
        if (user is null || !await users.IsEmailConfirmedAsync(user))
            throw new InvalidOperationException("Înregistrează și confirmă mai întâi contul ales.");

        if (await users.IsInRoleAsync(user, Admin)) return;
        var result = await users.AddToRoleAsync(user, Admin);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
    }
}
