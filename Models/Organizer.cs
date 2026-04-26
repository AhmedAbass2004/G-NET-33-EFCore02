namespace ER_core_2.Models;

public class Organizer
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Company { get; set; }
    public bool IsVerified { get; set; }

    public Profile Profile { get; set; } = default!;

    public ICollection<Event> Events { get; set; } = new HashSet<Event>();
}
