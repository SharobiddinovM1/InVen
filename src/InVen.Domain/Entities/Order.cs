namespace InVen.Domain.Entities;

public class Order : Auditable
{
    public int ClientId { get; set; }
    public DateTime OrderDate { get; set; }      
    public decimal TotalPrice { get; set; }     

    public ICollection<OrderItem> OrderItems { get; set; }
    public Client Client { get; set; }
}