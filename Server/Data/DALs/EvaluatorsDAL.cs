using Common.Interaces;
using Common.Models;
using Microsoft.EntityFrameworkCore;


namespace Server.Data.DALs
{
    public class EvaluatorsDAL : IEvaluatorsDAL
    {
        private readonly ApplicationDbContext context;

        public EvaluatorsDAL(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Evaluator>?> GetAllAsync()
        {
            return await this.context.Evaluators.ToListAsync();
        }

        public async Task<Evaluator?> GetByIdAsync(Guid id)
        {
            return await this.context.Evaluators.Where(e => e.Id == id).FirstOrDefaultAsync();
        }

        public async Task AddAsync(Evaluator evaluator)
        {
            evaluator.Id = Guid.NewGuid();
            this.context.Evaluators.Add(evaluator);
            await this.context.SaveChangesAsync();
        }

         public async Task UpdateAsync(Evaluator evaluator)
        {
            var existingEvaluator = this.context.Evaluators.Where(e => e.Id == evaluator.Id).FirstOrDefault();
            if (existingEvaluator != null)
            {
                existingEvaluator.Name = evaluator.Name;
                existingEvaluator.Email = evaluator.Email;
                existingEvaluator.Background = evaluator.Background;
                await this.context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var existingEvaluator = this.context.Evaluators.Where(e => e.Id == id).FirstOrDefault();
            if (existingEvaluator != null)
            {
                this.context.Evaluators.Remove(existingEvaluator);
                await this.context.SaveChangesAsync();
            }
        }
    }
}