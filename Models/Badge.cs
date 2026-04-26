namespace ER_core_2.Models;

public class Badge
{
    public int Id { get; set; }
    public DateTime IssuedAt { get; set; }
    public string? Description { get; set; }
    public string Tier { get; set; } = default!;

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = default!;
}
