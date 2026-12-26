using TradeHub.Models;
using TradeHub.ViewModels;

namespace TradeHub.Services.Interfaces
{
    public interface IProductService
    {
        Task<int> AddAsync(string UserId, AddProductViewModel VM);
        Task DeleteAsync(int Id);
        Task<List<Product>> GetAllProducts(string UserId);
        Task Edit(int Id, EditProductViewModel VM);
        Task<Product> GetProductByIdAsync(int id);

    }
}
