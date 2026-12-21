using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Mihaila_Eduard_Lab2.Services;

public sealed class DevelopmentMailSender(IWebHostEnvironment environment) : IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        if (!environment.IsDevelopment())
            throw new InvalidOperationException("Configure an email provider before enabling registration.");

        var inbox = Path.Combine(environment.ContentRootPath, "DevMail");
        Directory.CreateDirectory(inbox);
        var heading = HtmlEncoder.Default.Encode(subject);
        var recipient = HtmlEncoder.Default.Encode(email);
        var message = $"<!doctype html><meta charset=\"utf-8\"><title>{heading}</title><h1>{heading}</h1><p>{recipient}</p>{htmlMessage}";
        await File.WriteAllTextAsync(Path.Combine(inbox, $"{Guid.NewGuid():N}.html"), message);
    }
}
