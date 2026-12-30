using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.Extensions.Msal;
using Project_IT_STEP.ENUM;
using Project_IT_STEP.Interfaces;
using Project_IT_STEP.Models;

using Project_IT_STEP.Data;

namespace Project_IT_STEP.Services;

internal class UserService : IUserService
{
    private readonly IEmailService Email = new EmailService();

    public UserRequest SubmitRequest(int userId, UserRequest request)
    {
        using (var db = new DataContext())
        {
            request.UserId = userId;
            request.Status = UserRequestStatus.Pending;
            db.UserRequests.Add(request);
            db.SaveChanges();
        }

        var html = EmailTemplates.RequestReceived(request.Id, userId, QuestionsService.All[request.Category].Title);
        Email.SendToModerators(EmailTemplates.RequestSubject(request.Id), html);
        Email.SendToAdmins(EmailTemplates.RequestSubject(request.Id), html);
        return request;
    }

    public List<UserRequest> GetMyRequests(int userId)
    {
        using var db = new DataContext();
        return db.UserRequests.AsNoTracking()
            .Where(r => r.UserId == userId)
            .ToList();
    }
    


    public bool AcceptQuote(int requestId, int userId)
    {
        using var db = new DataContext();
        var request = db.UserRequests.FirstOrDefault(r =>
            r.Id == requestId && r.UserId == userId && r.Status == UserRequestStatus.Priced);
        if (request is null) return false;

        request.Status = UserRequestStatus.Accepted;
        db.SaveChanges();
        return true;
    }
    
    public bool AddFeedback(int requestId, int userId, int rating, string comment)
    {
        if (rating is < 1 or > 5) return false;

        using var db = new DataContext();
        var request = db.UserRequests.FirstOrDefault(r =>
            r.Id == requestId && r.UserId == userId && r.Status == UserRequestStatus.Accepted);
        if (request is null) return false;

        db.Feedbacks.Add(new FeedBack
        {
            UserRequestId = requestId,
            UserId = userId,
            Rating = rating,
            Comment = comment.Trim()
        });
        db.SaveChanges();
        return true;
    }
}