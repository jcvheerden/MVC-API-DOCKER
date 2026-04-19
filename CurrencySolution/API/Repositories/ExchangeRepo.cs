using API.Data;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Repositories
{
    public class ExchangeRepository : IExchangeRepository
    {
        private readonly AppDbContext _context;

        public ExchangeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ExchangeRecord>> GetAllAsync()
        {
            return await _context.ExchangeRecords.ToListAsync();
        }

        public async Task<ExchangeRecord?> GetByIdAsync(int id)
        {
            return await _context.ExchangeRecords.FindAsync(id);
        }

        public async Task AddAsync(ExchangeRecord record)
        {
            await _context.ExchangeRecords.AddAsync(record);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ExchangeRecord record)
        {
            _context.ExchangeRecords.Update(record);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.ExchangeRecords.FindAsync(id);

            if (record != null)
            {
                _context.ExchangeRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
        }
    }
}