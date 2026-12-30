using System.Net;
using System.Net.Mail;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Project_IT_STEP.Data;
using Project_IT_STEP.Interfaces;
using Project_IT_STEP.Models;

namespace Project_IT_STEP.Services;

internal class EmailService : IEmailService
{
    private readonly EmailSettings Settings = LoadSettings();

    public bool Send(string toEmail, string subject, string htmlBody)
    {
        try
        {
            using var message = new MailMessage(Settings.SenderEmail, toEmail, subject, htmlBody)
            {
                IsBodyHtml = true,
                SubjectEncoding = System.Text.Encoding.UTF8,
                BodyEncoding = System.Text.Encoding.UTF8
            };
            using var client = new SmtpClient(Settings.Host, Settings.Port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 20000,
                Credentials = new NetworkCredential(Settings.SenderEmail,
                    Settings.AppPassword.Replace(" ", ""))
            };
            client.Send(message);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Email failed: {ex}");
            return false;
        }
    }

    public bool SendToAdmins(string subject, string htmlBody)
    {
        using var db = new DataContext();
        return SendToAll(db.Admins.AsNoTracking().Select(a => a.Email), subject, htmlBody);
    }


    public bool SendToModerators(string subject, string htmlBody)
    {
        using var db = new DataContext();
        return SendToAll(db.Moderators.AsNoTracking().Select(m => m.Email), subject, htmlBody);
    }

    public bool SendToUser(int userId, string subject, string htmlBody)
    {
        using var db = new DataContext();
        var email = db.Users.AsNoTracking().Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefault();
        return email is not null && Send(email, subject, htmlBody);
    }

    private bool SendToAll(IEnumerable<string> emails, string subject, string htmlBody)
    {
        var allSent = true;
        foreach (var email in emails)
            allSent &= Send(email, subject, htmlBody);
        return allSent;
    }

    private static EmailSettings LoadSettings()
    {
        var path = System.IO.Path.Combine(AppContext.BaseDirectory, "Data", "emailsettings.json");
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
        return JsonSerializer.Deserialize<EmailSettings>(stream) ?? new EmailSettings();
    }
}