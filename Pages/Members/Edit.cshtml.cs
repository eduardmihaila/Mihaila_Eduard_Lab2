using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Members;

public sealed class EditModel(LibraryContext db) : PageModel
{
    public string Email { get; private set; } = "";
    [BindProperty]
    public Contact Input { get; set; } = new();

    public sealed class Contact
    {
        [StringLength(30, MinimumLength = 3), RegularExpression(Member.NamePattern, ErrorMessage = Member.NameError)] public string? FirstName { get; set; }
        [StringLength(30, MinimumLength = 3), RegularExpression(Member.NamePattern, ErrorMessage = Member.NameError)] public string? LastName { get; set; }
        [StringLength(70)] public string? Address { get; set; }
        [StringLength(30), RegularExpression(Member.PhonePattern, ErrorMessage = Member.PhoneError)] public string? Phone { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var member = await db.Members.AsNoTracking().SingleOrDefaultAsync(x => x.ID == id);
        if (member is null) return NotFound();

        Email = member.Email;
        Input = new Contact
        {
            FirstName = member.FirstName, LastName = member.LastName,
            Address = member.Address, Phone = member.Phone
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var member = await db.Members.FindAsync(id);
        if (member is null) return NotFound();

        Email = member.Email;
        if (!ModelState.IsValid) return Page();

        member.FirstName = Input.FirstName?.Trim();
        member.LastName = Input.LastName?.Trim();
        member.Address = Input.Address?.Trim();
        member.Phone = Input.Phone?.Trim();
        await db.SaveChangesAsync();
        return RedirectToPage("./Details", new { id });
    }
}
