using Project_IT_STEP.Data;

namespace Project_IT_STEP.Services;

internal class EmailRegistry
{
    public bool Exists(string email)
    {
        using var db = new DataContext();
        return db.People.Any(p => p.Email.ToLower() == email.ToLower());
    }
}