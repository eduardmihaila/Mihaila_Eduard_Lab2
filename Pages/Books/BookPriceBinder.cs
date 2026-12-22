using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Mihaila_Eduard_Lab2.Pages.Books;

public sealed class BookPriceBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var input = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (input == ValueProviderResult.None) return Task.CompletedTask;

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, input);
        var text = input.FirstValue?.Trim().Replace(',', '.');
        if (decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out var price))
        {
            bindingContext.Result = ModelBindingResult.Success(price);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Introdu un preț numeric.");
        }
        return Task.CompletedTask;
    }
}
