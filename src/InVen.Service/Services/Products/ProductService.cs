using InVen.DataAccess.Repositories;
using InVen.Domain.Entities;
using InVen.Service.Exceptions;
using InVen.Service.Services.Products.Models;

namespace InVen.Service.Services.Products;

public class ProductService : IProductService
{
    private readonly IRepository<Product> productRepository;
    private readonly IRepository<Category> categoryRepository;
    public ProductService()
    {
        categoryRepository = new Repository<Category>();
        productRepository = new Repository<Product>();
    }

    public async Task CreateAsync(ProductCreateModel model)
    {
        var existCategory = await categoryRepository.SelectAsync(model.CategoryId)
            ?? throw new NotFoundException("Bu category yo'q");

        var existProduct = productRepository.SelectAsQuaryable();
    }

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<ProductViewModel>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<ProductViewModel> GetAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(ProductUpdateModel model)
    {
        throw new NotImplementedException();
    }
}
