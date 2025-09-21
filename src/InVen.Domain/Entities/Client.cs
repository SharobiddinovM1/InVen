using InVen.Domain.Enums;

namespace InVen.Domain.Entities;

public class Client : Auditable
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public UserRole Role { get; set; }

    public ICollection<Order> Orders { get; set; }
}