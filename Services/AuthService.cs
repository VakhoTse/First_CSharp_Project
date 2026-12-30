using Project_IT_STEP.Data;
using Project_IT_STEP.ENUM;
using Project_IT_STEP.Interfaces;
using Project_IT_STEP.Models;

namespace Project_IT_STEP.Services;

internal class AuthService : IAuthService
{

    private readonly EmailRegistry Emails = new();
    public Person? LogIn(string email, string password, RoleSystem role)
    {
        using var db = new DataContext();
        var person = db.People.FirstOrDefault(p => p.Email.ToLower() == email.ToLower());
        if (person is null || person.Role != role) return null;
        if (!PasswordHasher.Verify(password, person.PasswordHash)) return null;

        person.LoginCount++;
        db.SaveChanges();
        return person;
    }

    public bool CreateAccount(CreatingAccountRequest request)
    {
        if (!request.IsValid() || Emails.Exists(request.Email)) return false;

        using var db = new DataContext();
        db.People.Add(new User
        {
            Name = request.Name,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = PasswordHasher.Hash(request.Password)
        });
        db.SaveChanges();
        return true;
    }
}