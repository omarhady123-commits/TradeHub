namespace TradeHub.Repositories.Interfaces
{
    public interface IProductImageRepository
    {
        Task AddAsync(string Url);
        Task DeleteAsync(string Url);
        Task UpdateAsync(string Url);
    }
}
