using InVen.Domain.Enums;

namespace InVen.Service.Services.Clients.Models;

public class ClientCreateModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public UserRole Role { get; set; }
}