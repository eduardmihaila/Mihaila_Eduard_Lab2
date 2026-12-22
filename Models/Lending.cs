using System.ComponentModel.DataAnnotations;

namespace Mihaila_Eduard_Lab2.Models;

public sealed class Member
{
    public const string NamePattern = @"\A\p{Lu}\p{L}*(?:[ -]\p{L}+)*\z";
    public const string NameError = "Numele trebuie să înceapă cu majusculă și să conțină doar litere, spații sau cratimă.";
    public const string PhonePattern = @"\A(?:0[0-9]{3}|\(0[0-9]{3}\))[-. ]?[0-9]{3}[-. ]?[0-9]{3}\z";
    public const string PhoneError = "Telefonul trebuie să înceapă cu 0. Exemple: 0722-123-123, 0722.123.123 sau 0722 123 123.";

    public int ID { get; set; }
    [StringLength(30, MinimumLength = 3), RegularExpression(NamePattern, ErrorMessage = NameError)]
    public string? FirstName { get; set; }
    [StringLength(30, MinimumLength = 3), RegularExpression(NamePattern, ErrorMessage = NameError)]
    public string? LastName { get; set; }
    [StringLength(70)]
    public string? Address { get; set; }
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";
    [StringLength(30), RegularExpression(PhonePattern, ErrorMessage = PhoneError)]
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
