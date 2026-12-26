using TradeHub.Models;

public interface IBusinessRepository
{
    Task AddAsync(Business business);
    Task UpdateAsync(Business business);
    Task DeleteAsync(int id);
    Task<Business?> GetByIdAsync(int id);
    Task<Business?> GetByUserIdAsync(string userId);
    Task<List<Business>> GetAllAsync();
    Task<List<Business>> GetPendingAsync();
}