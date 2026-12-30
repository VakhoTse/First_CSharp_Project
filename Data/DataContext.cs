using Microsoft.EntityFrameworkCore;
using Project_IT_STEP.Models;

namespace Project_IT_STEP.Data;

public class DataContext : DbContext
{
    public DbSet<Person> People => Set<Person>();
    public DbSet<UserRequest> UserRequests => Set<UserRequest>();
    public DbSet<AdminApplication> AdminApplications => Set<AdminApplication>();
    public DbSet<AiProvider> AiProviders => Set<AiProvider>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Moderator> Moderators => Set<Moderator>();
    public DbSet<FeedBack> Feedbacks => Set<FeedBack>();
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=localhost,1433;Database=MyAspApp1;User Id=sa;Password=6tJtq#5z;Encrypt=True;TrustServerCertificate=True;");
    }
}