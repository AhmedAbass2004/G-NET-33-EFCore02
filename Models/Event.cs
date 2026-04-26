using System.ComponentModel.DataAnnotations.Schema;

namespace ER_core_2.Models;

public class Event
{
    public int Id { get; set; }

    [Column(TypeName = "nvarchar(50)")]
    public string Title { get; set; } = default!;

    [Column(TypeName = "nvarchar(500)")]
    public string? Description { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int MaxAttendees { get; set; }

    // FK by convention
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = default!;

    // FK by data annotation
    [ForeignKey("MainEvent")]
    public int? MainId { get; set; }
    public Event? MainEvent { get; set; }
    public ICollection<Event> SubEvents { get; set; } = new HashSet<Event>();

    public ICollection<Register> Registers { get; set; } = new HashSet<Register>();
}
