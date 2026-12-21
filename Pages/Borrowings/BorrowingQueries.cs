using Microsoft.EntityFrameworkCore;
using Mihaila_Eduard_Lab2.Data;
using Mihaila_Eduard_Lab2.Models;

namespace Mihaila_Eduard_Lab2.Pages.Borrowings;

internal static class BorrowingQueries
{
    internal static IQueryable<Borrowing> IncludeDetails(this LibraryContext db) =>
        db.Borrowings.AsNoTracking().Include(loan => loan.Member)
            .Include(loan => loan.Book).ThenInclude(book => book.Author);

    internal static string BookLabel(Book book) =>
        book.Author is null ? book.Title : $"{book.Title} — {book.Author.FullName}";
}
