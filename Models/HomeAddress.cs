namespace ER_core_2.Models;

public class HomeAddress
{
    public int AddressId { get; set; }
    public string Street { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Country { get; set; } = default!;
    public string PostalCode { get; set; } = default!;

    public Attendee attendee { get; set; } = default!;
}
