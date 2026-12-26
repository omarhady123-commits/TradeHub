using Microsoft.EntityFrameworkCore;
using TradeHub.Data;
using TradeHub.Models;
using TradeHub.Models.Enums;

namespace TradeHub.Repositories.Implementations
{
    public class BusinessRepository : IBusinessRepository
    {
        private readonly AppDbContext _context;

        public BusinessRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Business business)
        {
            await _context.Businesses.AddAsync(business);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var business = await _context.Businesses.FindAsync(id);
            if (business != null)
            {
                _context.Businesses.Remove(business);
                await _context.SaveChangesAsync();
            }
            return;
        }

        public Task<List<Business>> GetAllAsync()
        {
            return _context.Businesses.AsNoTracking().ToListAsync();
        }

        public Task<Business?> GetByIdAsync(int id)
        {
            return _context.Businesses.FirstOrDefaultAsync(b=>b.Id == id);
        }

        public Task<Business?> GetByUserIdAsync(string userId)
        {
            return _context.Businesses.FirstOrDefaultAsync(b => b.UserId == userId);
        }

        public Task<List<Business>> GetPendingAsync()
        {
            return _context.Businesses.AsNoTracking().Where(b=>b.VerificationStatus == VerificationStatus.Pending).ToListAsync();
        }

        public async Task UpdateAsync(Business business)
        {
            _context.Businesses.Update(business);
            await _context.SaveChangesAsync();
        }
    }
}
