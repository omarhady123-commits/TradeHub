using Microsoft.AspNetCore.Identity;
using TradeHub.Models;
using TradeHub.ViewModels;

namespace TradeHub.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(IdentityResult result, ApplicationUser? user)> RegisterAsync(RegisterViewModel VM);
        Task<(SignInResult result, ApplicationUser? user)> LoginAsync(LoginViewModel VM);
    }
}
