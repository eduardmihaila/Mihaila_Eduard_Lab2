using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Borrowings;

public abstract class BorrowingEditor(LibraryContext db) : PageModel
{
    [BindProperty]
    public BorrowingInput Input { get; set; } = new();
    public SelectList Members { get; private set; } = null!;
    public SelectList Books { get; private set; } = null!;

    public sealed class BorrowingInput
    {
        [Required(ErrorMessage = "Alege membrul.")]
        public int? MemberID { get; set; }
        [Required(ErrorMessage = "Alege cartea.")]
        public int? BookID { get; set; }
        [Required(ErrorMessage = "Alege data returnării."), DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; } = DateTime.Today.AddDays(14);
    }

    protected async Task<IActionResult> LoadAsync(int? id)
    {
        if (id is int key)
        {
            var loan = await db.Borrowings.AsNoTracking().SingleOrDefaultAsync(x => x.ID == key);
            if (loan is null) return NotFound();
            Input = new BorrowingInput
            {
                MemberID = loan.MemberID, BookID = loan.BookID, ReturnDate = loan.ReturnDate
            };
        }
        await LoadOptionsAsync();
        return Page();
    }

    protected async Task<IActionResult> SaveAsync(int? id)
    {
        var loan = id is int key ? await db.Borrowings.FindAsync(key) : new Borrowing();
        if (loan is null) return NotFound();

        if (Input.MemberID is int member && !await db.Members.AnyAsync(x => x.ID == member))
            ModelState.AddModelError("Input.MemberID", "Membrul selectat nu există.");
        if (Input.BookID is int book && !await db.Books.AnyAsync(x => x.ID == book))
            ModelState.AddModelError("Input.BookID", "Cartea selectată nu există.");
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        loan.MemberID = Input.MemberID!.Value;
        loan.BookID = Input.BookID!.Value;
        loan.ReturnDate = Input.ReturnDate!.Value.Date;
        if (id is null) db.Borrowings.Add(loan);
        await db.SaveChangesAsync();
        return RedirectToPage("./Details", new { id = loan.ID });
    }

    private async Task LoadOptionsAsync()
    {
        var members = await db.Members.AsNoTracking().OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName).ThenBy(x => x.Email).ToListAsync();
        var books = await db.Books.AsNoTracking().Include(x => x.Author).OrderBy(x => x.Title)
            .ToListAsync();
        Members = new SelectList(members.Select(x => new { x.ID, Text = x.FullName }), "ID", "Text");
        Books = new SelectList(books.Select(x => new { x.ID, Text = BorrowingQueries.BookLabel(x) }), "ID", "Text");
    }
}
