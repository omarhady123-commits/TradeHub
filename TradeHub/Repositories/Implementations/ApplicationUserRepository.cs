using Microsoft.EntityFrameworkCore;
using TradeHub.Data;
using TradeHub.Models;
using TradeHub.Repositories.Interfaces;

namespace TradeHub.Repositories.Implementations
{
    public class ApplicationUserRepository : IApplicationUserRepository
    {
        private readonly AppDbContext _context;

        public ApplicationUserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ApplicationUser?> GetByIdAsync(string UserId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);
        }

        public async Task UpdateAsync(ApplicationUser user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
