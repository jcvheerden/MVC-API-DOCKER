using API.Models;

namespace API.Repositories
{
    public interface IExchangeRepository
    {
        Task<IEnumerable<ExchangeRecord>> GetAllAsync();
        Task<ExchangeRecord?> GetByIdAsync(int id);
        Task AddAsync(ExchangeRecord record);
        Task UpdateAsync(ExchangeRecord record);
        Task DeleteAsync(int id);
    }
}