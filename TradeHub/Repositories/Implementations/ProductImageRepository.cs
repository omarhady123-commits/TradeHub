using TradeHub.Data;
using TradeHub.Repositories.Interfaces;

namespace TradeHub.Repositories.Implementations
{
    public class ProductImageRepository : IProductImageRepository
    {
        private readonly AppDbContext _Context;

        public ProductImageRepository(AppDbContext context)
        {
            _Context = context;
        }
        public async Task AddAsync(string Url,int ProductId)
        {
            await _Context.productImages.AddAsync(Url);
        }

        public async Task DeleteAsync(string Url)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(string Url)
        {
            throw new NotImplementedException();
        }
    }
}
