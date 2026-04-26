namespace ER_core_2.Models;

public class Profile
{
    public int Id { get; set; }
    public string? Biography { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? LogoUrl { get; set; }

    // FK by convention
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = default!;
}
