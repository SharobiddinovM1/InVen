using InVen.Service.Services.Products.Models;

namespace InVen.Service.Services.Products;

public interface IProductService
{
    Task CreateAsync(ProductCreateModel model);
    Task UpdateAsync(ProductUpdateModel model);
    Task DeleteAsync(int id);
    Task<ProductViewModel> GetAsync(int id);
    Task<List<ProductViewModel>> GetAllAsync();
}