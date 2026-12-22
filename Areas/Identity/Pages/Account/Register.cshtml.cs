using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;
using Mihaila_Eduard_Lab2.Security;

namespace Mihaila_Eduard_Lab2.Areas.Identity.Pages.Account;

public sealed class RegisterModel(
    UserManager<IdentityUser> userManager,
    LibraryContext library,
    LibraryIdentityContext identity,
    IEmailSender sender,
    IWebHostEnvironment environment) : PageModel
{
    [BindProperty]
    public Registration Input { get; set; } = new();
    public bool ConfirmationRequired { get; private set; }

    public sealed class Registration
    {
        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = "";
        [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)]
        public string Password { get; set; } = "";
        [Required, DataType(DataType.Password), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = "";
    }

    public IActionResult OnGet() => environment.IsDevelopment() ? Page() : StatusCode(503);

    public async Task<IActionResult> OnPostAsync()
    {
        if (!environment.IsDevelopment()) return StatusCode(503);
        if (!ModelState.IsValid) return Page();

        var email = Input.Email.Trim();
        var user = new IdentityUser { UserName = email, Email = email };
        await using var transaction = await library.Database.BeginTransactionAsync();
        await identity.Database.UseTransactionAsync(transaction.GetDbTransaction());

        var created = await userManager.CreateAsync(user, Input.Password);
        if (!created.Succeeded)
        {
            foreach (var error in created.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        var role = await userManager.AddToRoleAsync(user, LibraryRoles.User);
        if (!role.Succeeded)
        {
            foreach (var error in role.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        library.Members.Add(new Member { Email = email });
        await library.SaveChangesAsync();

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var encoded = WebEncoders.Base64UrlEncode(System.Text.Encoding.UTF8.GetBytes(token));
        var confirmation = Url.Page("/Account/ConfirmEmail", null,
            new { area = "Identity", userId = user.Id, code = encoded }, Request.Scheme)
            ?? throw new InvalidOperationException("The confirmation page is unavailable.");
        await sender.SendEmailAsync(email, "Confirmă contul la bibliotecă",
            $"<p><a href=\"{HtmlEncoder.Default.Encode(confirmation)}\">Confirmă adresa de e-mail</a></p>");
        await transaction.CommitAsync();
        ConfirmationRequired = true;
        return Page();
    }
}
