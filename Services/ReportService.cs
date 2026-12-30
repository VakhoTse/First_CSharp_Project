using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Project_IT_STEP.Data;
using Project_IT_STEP.ENUM;
using Project_IT_STEP.Interfaces;

namespace Project_IT_STEP.Services;

internal class ReportService(IAiService ai)
{
    public string? UserReport()
    {
        using var db = new DataContext();

        var admins = db.Admins.AsNoTracking().ToList()
            .Select(p => new { p.Id, p.Name, p.LastName, p.LoginCount });
        var users = db.Users.AsNoTracking().ToList()
            .Select(p => new { p.Id, p.Name, p.LastName, p.LoginCount });
        var requests = db.UserRequests.AsNoTracking().ToList()
            .Select(r => new
            {
                r.Id, r.UserId, r.PricedByAdminId,
                Category = r.Category.ToString(),
                Status = r.Status.ToString(),
                r.Price, r.CreatedAt
            });
        var feedbacks = db.Feedbacks.AsNoTracking().ToList()
            .Select(f => new { f.UserRequestId, f.UserId, f.Rating, f.Comment, f.CreatedAt });
        var applications = db.AdminApplications.AsNoTracking().ToList()
            .Select(a => new { a.Id, a.Name, a.LastName, Status = a.Status.ToString() });

        var data = new { administrators = admins, users, requests, feedbacks, applications };

        var skillPath = Path.Combine(AppContext.BaseDirectory, "Skills", "Summarize_Skill.md");
        if (!File.Exists(skillPath)) return null;

        var skill = File.ReadAllText(skillPath);
        var language = UI.CurrentLanguage == Language.Georgian ? "Georgian" : "English";
        return ai.Ask($"{skill}\n\nReply in {language}.\n\nDATA:\n{JsonSerializer.Serialize(data)}");
    }

    public string? AdminBriefing()
    {
        using var db = new DataContext();
        var now = DateTime.UtcNow;

        var pending = db.UserRequests.AsNoTracking()
            .Where(r => r.Status == UserRequestStatus.Pending)
            .OrderBy(r => r.CreatedAt)
            .Take(30)
            .ToList()
            .Select(r => new
            {
                r.Id,
                Category = r.Category.ToString(),
                r.Details,
                r.CreatedAt,
                DaysWaiting = (int)(now - r.CreatedAt).TotalDays
            })
            .ToList();

        if (pending.Count == 0) return "No pending requests.";

        var language = UI.CurrentLanguage == Language.Georgian ? "Georgian" : "English";
        var prompt =
            "You are an assistant for an IT support admin. Rank these pending requests by which " +
            "should be priced first, explain why in one line each, and suggest a price in GEL. " +
            $"Use only the data given. Reply in {language}.\n" + JsonSerializer.Serialize(pending);
        return ai.Ask(prompt);
    }
}