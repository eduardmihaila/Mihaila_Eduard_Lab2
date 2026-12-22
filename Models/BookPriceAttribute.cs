using System.ComponentModel.DataAnnotations;

namespace Mihaila_Eduard_Lab2.Models;

[AttributeUsage(AttributeTargets.Property)]
public sealed class BookPriceAttribute : ValidationAttribute
{
    public BookPriceAttribute() : base("Prețul trebuie să fie între 0,01 și 500, cu cel mult două zecimale.")
    {
    }

    public override bool IsValid(object? value) =>
        value is decimal price && price >= 0.01m && price <= 500m && decimal.Round(price, 2) == price;
}
