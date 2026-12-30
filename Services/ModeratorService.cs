using Microsoft.EntityFrameworkCore;
using Project_IT_STEP.Data;
using Project_IT_STEP.ENUM;
using Project_IT_STEP.Interfaces;
using Project_IT_STEP.Models;

namespace Project_IT_STEP.Services;

internal class ModeratorService : IModeratorService
{
    private readonly EmailRegistry Emails = new();
    private readonly IEmailService Email = new EmailService();

    public bool HireAdmin(CreatingAccountRequest request)
    {
        if (!request.IsValid() || Emails.Exists(request.Email))
            return false;

        using var db = new DataContext();
        db.People.Add(new Admin
        {
            Name = request.Name,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = PasswordHasher.Hash(request.Password),
            WorksAt = "",
            Certificate = "",
            Experience = ""
        });
        db.SaveChanges();
        return true;
    }

    public List<Admin> GetAdmins()
    {
        using var db = new DataContext();
        return db.Admins.AsNoTracking().ToList();
    }

    public bool RemoveAdmin(int adminId)
    {
        using var db = new DataContext();
        var admin = db.Admins.Find(adminId);
        if (admin is null) return false;

        db.Admins.Remove(admin);
        db.SaveChanges();
        return true;
    }

    public bool SubmitApplication(CreatingAccountRequest request, string worksAt, string certificate, string experience)
    {
        if (!request.IsValid() || Emails.Exists(request.Email))
            return false;

        using (var db = new DataContext())
        {
            if (db.AdminApplications.Any(a => a.Status == ApplicationStatus.Pending
                                              && a.Email.ToLower() == request.Email.ToLower()))
                return false;

            db.AdminApplications.Add(new AdminApplication
            {
                Name = request.Name,
                LastName = request.LastName,
                Email = request.Email,
                PasswordHash = PasswordHasher.Hash(request.Password),
                WorksAt = worksAt,
                Certificate = certificate,
                Experience = experience
            });
            db.SaveChanges();
        }

        Email.SendToModerators(EmailTemplates.ApplicationSubject,
            EmailTemplates.ApplicationReceived(request.Name, request.LastName, request.Email,
                worksAt, certificate, experience));
        return true;
    }

    public List<AdminApplication> GetPendingApplications()
    {
        using var db = new DataContext();
        return db.AdminApplications.AsNoTracking()
            .Where(a => a.Status == ApplicationStatus.Pending)
            .ToList();
    }

    public bool ReviewApplication(int applicationId, bool approve)
    {
        AdminApplication? application;

        using (var db = new DataContext())
        {
            application = db.AdminApplications.FirstOrDefault(a =>
                a.Id == applicationId && a.Status == ApplicationStatus.Pending);
            if (application is null)
                return false;

            if (approve)
            {
                if (Emails.Exists(application.Email))
                    return false;

                db.People.Add(new Admin
                {
                    Name = application.Name,
                    LastName = application.LastName,
                    Email = application.Email,
                    PasswordHash = application.PasswordHash,
                    WorksAt = application.WorksAt,
                    Certificate = application.Certificate,
                    Experience = application.Experience
                });
                db.AdminApplications.Remove(application);
            }
            else
            {
                application.Status = ApplicationStatus.Rejected;
            }

            db.SaveChanges();
        }

        if (approve)
            Email.Send(application.Email, EmailTemplates.AdminApprovedSubject,
                EmailTemplates.AdminApproved(application.Name));
        return true;
    }

    private void AddAdmin(string name, string lastName, string email, string passwordHash,
        string worksAt, string certificate, string experience)
    {
        using var db = new DataContext();
        db.Admins.Add(new Admin
        {
            Name = name,
            LastName = lastName,
            Email = email,
            PasswordHash = passwordHash,
            WorksAt = worksAt,
            Certificate = certificate,
            Experience = experience
        });
        db.SaveChanges();
    }
}