using TradeHub.Enum;
using TradeHub.Models;
using TradeHub.Repositories.Interfaces;
using TradeHub.Services.Interfaces;
using TradeHub.ViewModels;

namespace TradeHub.Services.Implementations
{
    public class ProfileService : IProfileService
    {
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly IBusinessRepository _businessRepository;

        public ProfileService(IApplicationUserRepository applicationUserRepository, IBusinessRepository businessRepository)
        {
            _applicationUserRepository = applicationUserRepository;
            _businessRepository = businessRepository;
        }

        public Task<ApplicationUser?> GetProfileAsync(string UserId)
        {
            var user = _applicationUserRepository.GetByIdAsync(UserId);
            if(user == null)
            {
                throw new NotFoundException("User not found");
            }
            return user;
        }

        public async Task UpdateProfileAsync(string UserId, EditProfileViewModel VM)
        {
            var user = await _applicationUserRepository.GetByIdAsync(UserId);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            if(user.AccountType == AccountType.User)
            {
                user.FullName = VM.FullName;
                user.PhoneNumber = VM.PhoneNumber;
                user.Email = VM.Email;
                user.Address = VM.Address;
                await _applicationUserRepository.UpdateAsync(user);
            }
            

            if (user.AccountType == AccountType.Business)
            {
                var business = await _businessRepository.GetByUserIdAsync(UserId);
                if (business == null)
                {
                    throw new NotFoundException("Business not found");
                }
                business.CompanyName = VM.CompanyName;
                business.Address = VM.Address;
                business.Email = VM.Email;

                user.FullName = VM.FullName;
                user.PhoneNumber = VM.PhoneNumber;
                user.Email = VM.Email;
                user.Address = VM.Address;

                await _businessRepository.UpdateAsync(business);
                await _applicationUserRepository.UpdateAsync(user);
            }
        }
           
    }
}
