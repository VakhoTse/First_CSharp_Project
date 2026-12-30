namespace Project_IT_STEP.Models;

public class FeedBack
{
    public int Id { get; set; }
    public int UserRequestId { get; set; }
    public int UserId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}