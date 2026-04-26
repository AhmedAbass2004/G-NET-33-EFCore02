namespace ER_core_2.Models;

public class Register
{
    public int AttendeeId { get; set; }
    public int EventId { get; set; }
    public DateTime CompletedAt { get; set; }
    public string? Notes { get; set; }

    public Attendee Attendee { get; set; } = default!;
    public Event Event { get; set; } = default!;
}
