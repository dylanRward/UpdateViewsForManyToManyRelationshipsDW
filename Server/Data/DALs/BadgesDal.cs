using Common.Interaces;
using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Server.Data.DALs
{
    public class BadgesDAL : IBadgesDAL
    {
        private readonly ApplicationDbContext context;

        public BadgesDAL(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Badge>?> GetAllAsync()
        {
            return await this.context.Badges.ToListAsync();
        }

        public async Task<Badge?> GetByIdAsync(Guid id)
        {
            return await this.context.Badges.Where(b => b.Id == id).FirstOrDefaultAsync();
        }

        public async Task AddAsync(Badge badge)
        {
            this.context.Badges.Add(badge);
            await this.context.SaveChangesAsync();
        }

         public async Task UpdateAsync(Badge badge)
        {
            var existingBadge = this.context.Badges.Where(b => b.Id == badge.Id).FirstOrDefault();
            if (existingBadge != null)
            {
                existingBadge.Title = badge.Title;
                existingBadge.Description = badge.Description;
                existingBadge.TurnInInstructions = badge.TurnInInstructions;
                existingBadge.IsVisible = badge.IsVisible;
            }
            await this.context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var existingBadge = this.context.Badges.Where(b => b.Id == id).FirstOrDefault();
            if (existingBadge != null)
            {
                this.context.Badges.Remove(existingBadge);
            }
            await this.context.SaveChangesAsync();
        }
    }
}