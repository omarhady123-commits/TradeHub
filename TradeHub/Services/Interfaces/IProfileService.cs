using TradeHub.Models;
using TradeHub.ViewModels;

namespace TradeHub.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ApplicationUser?> GetProfileAsync(string UserId);
        Task UpdateProfileAsync(string UserId,EditProfileViewModel VM);
    }
}
