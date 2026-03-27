using Common.Models;
 
namespace Common.Interaces
{
    public interface IBadgesDAL
    {
        public Task<List<Badge>?> GetAllAsync();
        public Task<Badge?> GetByIdAsync(Guid id);
        public Task AddAsync(Badge badge);
        public Task UpdateAsync(Badge badge);
        public Task DeleteAsync(Guid Id);
    }
}