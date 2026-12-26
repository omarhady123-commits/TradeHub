using Microsoft.AspNetCore.Identity;
using TradeHub.Enum;
using TradeHub.Models;
using TradeHub.Services.Interfaces;
using TradeHub.ViewModels;

namespace TradeHub.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _UserManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IBusinessRepository _businessRepo;

        public AuthService(UserManager<ApplicationUser> user, SignInManager<ApplicationUser> signInManager, IBusinessRepository businessRepo)
        {
            _UserManager = user;
            _signInManager = signInManager;
            _businessRepo = businessRepo;
        }

        

        public async Task<(IdentityResult result, ApplicationUser? user)> RegisterAsync(RegisterViewModel VM)
        {
            ApplicationUser user = new ApplicationUser()
            {
                UserName = VM.UserName,
                Email = VM.Email,
                PhoneNumber = VM.PhoneNumber,
                Address = VM.Address
            };
            var result = await _UserManager.CreateAsync(user, VM.Password!);
            if(!result.Succeeded)
            {
                return (result, null);
            }
            if(VM.AccountType == AccountType.Business)
            {
                var business = new Business()
                {
                    CompanyName = VM.UserName,
                    UserId = user.Id,
                    Address = VM.Address,
                    CreatedAt = DateTime.UtcNow
                };
                await _businessRepo.AddAsync(business);
            }
            return (result, user);
        }

        public async Task<(SignInResult result,ApplicationUser? user)> LoginAsync(LoginViewModel VM)
        {
            ApplicationUser? user = await _UserManager.FindByNameAsync(VM.UserName!);

            if (user is null || !user.IsActive)
            {
                return (SignInResult.Failed, user);
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user!, VM.Password!, true);

            return (result, result.Succeeded ? user : null);
        }
    }
}
