using Microsoft.EntityFrameworkCore;
using TradeHub.Data;
using TradeHub.Models;
using TradeHub.Repositories.Interfaces;
using TradeHub.ViewModels;

namespace TradeHub.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _Context;

        public ProductRepository(AppDbContext context)
        {
            _Context = context;
        }

        public async Task AddAsync(Product product)
        {
             await _Context.Products.AddAsync(product);
             await _Context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _Context.Products.FindAsync(id);
            if(product != null)
            {
                _Context.Products.Remove(product);
                await _Context.SaveChangesAsync();
            }
            return;
        }

        public async Task<List<Product>> GetAllAsync(string UserId)
        {
            return await _Context.Products.AsNoTracking().ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _Context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdateAsync(Product product)
        {
            _Context.Products.Update(product); 
            await _Context.SaveChangesAsync();
        }
    }
}
