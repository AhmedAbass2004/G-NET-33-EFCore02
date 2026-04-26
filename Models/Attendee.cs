namespace ER_core_2.Models;

public class Attendee
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;

    public int AddressId { get; set; }
    public HomeAddress HomeAddress { get; set; } = default!;

    public ICollection<Register> Registers { get; set; } = new HashSet<Register>();

    public Badge? Badge { get; set; }
}
