namespace MiniHelpdesk.Web.Models;

public enum TicketStatus { Open, Closed }

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<TicketComment> Comments { get; set; } = new();
}
