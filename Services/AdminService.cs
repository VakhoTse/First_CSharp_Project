using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.Extensions.Msal;
using Project_IT_STEP.Data;
using Project_IT_STEP.ENUM;
using Project_IT_STEP.Interfaces;
using Project_IT_STEP.Models;

namespace Project_IT_STEP.Services;

internal class AdminService : IAdminService
{
    private readonly IEmailService Email = new EmailService();

    public List<UserRequest> GetPendingRequests()
    {
        using var db = new DataContext();
        return db.UserRequests.AsNoTracking()
            .Where(r => r.Status == UserRequestStatus.Pending)
            .ToList();
    }


    public bool PriceRequest(int requestId, decimal price, string notes)
    {
        if (price <= 0) return false;
        
        UserRequest? request;
        using (var db = new DataContext())
        {
            request = db.UserRequests.FirstOrDefault(r =>
                r.Id == requestId && r.Status == UserRequestStatus.Pending);
            if (request is null) return false;

            request.Price = price;
            request.TechnicianNotes = notes;
            request.Status = UserRequestStatus.Priced;
            db.SaveChanges();
        }

        Email.SendToUser(request.UserId,
            EmailTemplates.QuoteSubject(request.Id),
            EmailTemplates.QuotePriced(request.Id, price, notes));
        return true;
    }
    public bool PriceRequest(int adminId, int requestId, decimal price, string notes)
    {
        if (price <= 0) return false;

        UserRequest? request;
        using (var db = new DataContext())
        {
            request = db.UserRequests.FirstOrDefault(r =>
                r.Id == requestId && r.Status == UserRequestStatus.Pending);
            if (request is null) return false;

            request.Price = price;
            request.TechnicianNotes = notes;
            request.Status = UserRequestStatus.Priced;
            request.PricedByAdminId = adminId;
            db.SaveChanges();
        }

        Email.SendToUser(request.UserId,
            EmailTemplates.QuoteSubject(request.Id),
            EmailTemplates.QuotePriced(request.Id, price, notes));
        return true;
    }
}
