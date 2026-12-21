using System.ComponentModel.DataAnnotations;

namespace Mihaila_Eduard_Lab2.Models;

public sealed class Member
{
    public int ID { get; set; }
    [StringLength(80)]
    public string? FirstName { get; set; }
    [StringLength(80)]
    public string? LastName { get; set; }
    [StringLength(180)]
    public string? Address { get; set; }
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";
    [Phone, StringLength(30)]
    public string? Phone { get; set; }
    public string FullName
    {
        get
        {
            var name = $"{FirstName} {LastName}".Trim();
            return name.Length == 0 ? Email : name;
        }
    }
    public ICollection<Borrowing> Borrowings { get; } = new List<Borrowing>();
}

public sealed class Borrowing
{
    public int ID { get; set; }
    public int MemberID { get; set; }
    public Member Member { get; set; } = null!;
    public int BookID { get; set; }
    public Book Book { get; set; } = null!;
    [DataType(DataType.Date)]
    public DateTime ReturnDate { get; set; }
}
