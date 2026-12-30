using Project_IT_STEP.ENUM;

namespace Project_IT_STEP.Models;

public class UserRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public ServiceCategory Category { get; set; }
    public string Details { get; set; } = "";
    public UserRequestStatus Status { get; set; } = UserRequestStatus.Pending;
    public decimal? Price { get; set; }
    public string? TechnicianNotes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? PricedByAdminId { get; set; }
}