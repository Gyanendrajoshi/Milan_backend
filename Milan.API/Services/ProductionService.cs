using Milan.API.Models;
using Milan.API.Repositories;
using System.Threading.Tasks;

namespace Milan.API.Services
{
    public interface IProductionService
    {
        Task<IEnumerable<ProductionEntry>> GetAllAsync();
        Task<ProductionEntry> GetByJobIdAsync(string jobId);
        Task<int> CreateEntryAsync(ProductionEntry entry);
        Task UpdateEntryAsync(ProductionEntry entry);
        Task<int> AddLogAsync(ProductionLog log);
        Task UpdateLogAsync(ProductionLog log);
        Task DeleteLogAsync(int id);
    }

    public class ProductionService : IProductionService
    {
        private readonly IProductionRepository _repository;

        public ProductionService(IProductionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProductionEntry>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<ProductionEntry> GetByJobIdAsync(string jobId)
        {
            return await _repository.GetByJobIdAsync(jobId);
        }

        public async Task<int> CreateEntryAsync(ProductionEntry entry)
        {
            return await _repository.CreateEntryAsync(entry);
        }

        public async Task UpdateEntryAsync(ProductionEntry entry)
        {
            await _repository.UpdateEntryAsync(entry);
        }

        public async Task<int> AddLogAsync(ProductionLog log)
        {
            var logId = await _repository.AddLogAsync(log);

            // Recalculate totals for the production entry
            await RecalculateTotalsAsync(log.ProductionEntryId);

            return logId;
        }

        public async Task UpdateLogAsync(ProductionLog log)
        {
            await _repository.UpdateLogAsync(log);

            // Recalculate totals for the production entry
            await RecalculateTotalsAsync(log.ProductionEntryId);
        }

        public async Task DeleteLogAsync(int id)
        {
            // Get log first to know which production entry to update
            var log = await _repository.GetLogByIdAsync(id);
            if (log == null) return;

            var productionEntryId = log.ProductionEntryId;
            await _repository.DeleteLogAsync(id);

            // Recalculate totals for the production entry
            await RecalculateTotalsAsync(productionEntryId);
        }

        private async Task RecalculateTotalsAsync(int productionEntryId)
        {
            var entry = await _repository.GetByIdAsync(productionEntryId);
            if (entry == null) return;

            decimal totalProduced = 0;
            decimal totalWastage = 0;

            foreach (var log in entry.Logs)
            {
                totalProduced += log.QtyProduced;
                totalWastage += log.WastageQty;
            }

            entry.TotalProduced = totalProduced;
            entry.TotalWastage = totalWastage;

            // Update status based on production
            if (totalProduced > 0 && totalProduced >= entry.OrderQty)
            {
                entry.Status = "Completed";
            }
            else if (totalProduced > 0)
            {
                entry.Status = "Production Running";
            }

            await _repository.UpdateEntryAsync(entry);
            
            // Sync status to Estimation
            if (!string.IsNullOrEmpty(entry.Status))
            {
                await _repository.UpdateLinkedEstimationStatusAsync(entry.JobId, entry.Status);
            }
        }
    }
}
