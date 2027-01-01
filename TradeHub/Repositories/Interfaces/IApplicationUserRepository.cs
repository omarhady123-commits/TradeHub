using TradeHub.Models;

namespace TradeHub.Repositories.Interfaces
{
    public interface IApplicationUserRepository
    {
        Task<ApplicationUser?> GetByIdAsync(string UserId);
        Task UpdateAsync(ApplicationUser user);
    }
}
