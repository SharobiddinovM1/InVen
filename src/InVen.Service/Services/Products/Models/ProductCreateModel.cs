namespace InVen.Service.Services.Products.Models;

public class ProductCreateModel
{
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}