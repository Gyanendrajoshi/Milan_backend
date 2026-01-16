using Milan.API.Models;
using Milan.API.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Milan.API.Services
{
    public interface IDispatchService
    {
        Task<IEnumerable<DispatchEntry>> GetAllAsync();
        Task<int> CreateAsync(DispatchEntry entry);
        Task UpdateAsync(DispatchEntry entry);
        Task DeleteAsync(int id);
        Task<string> GenerateChallanNoAsync();
        Task<object> GetJobDispatchSummaryAsync(string jobId);
    }

    public class DispatchService : IDispatchService
    {
        private readonly IDispatchRepository _repository;
        private readonly IEstimationService _estimationService;
        private readonly IProductionRepository _productionRepository;

        public DispatchService(IDispatchRepository repository, IEstimationService estimationService, IProductionRepository productionRepository)
        {
            _repository = repository;
            _estimationService = estimationService;
            _productionRepository = productionRepository;
        }

        public async Task<IEnumerable<DispatchEntry>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<int> CreateAsync(DispatchEntry entry)
        {
            // 1. Validate Stock & Calculate New Statuses
            foreach (var item in entry.Items)
            {
                var prodEntry = await _productionRepository.GetByJobIdAsync(item.JobId.ToString());
                if (prodEntry == null) continue; // Or throw? Skip for robustness if mismatch

                var alreadyDispatched = await _repository.GetJobDispatchTotalAsync(item.JobId.ToString());
                var available = prodEntry.TotalProduced - alreadyDispatched;

                if (item.DispatchQty > available)
                {
                    throw new System.Exception($"Validation Failed: Dispatch Qty ({item.DispatchQty}) exceeds Available Qty ({available}) for Job {item.JobCardNo}");
                }
            }

            // 2. Create Dispatch
            var id = await _repository.CreateAsync(entry);
            foreach (var item in entry.Items)
            {
                item.DispatchEntryId = id;
                await _repository.AddItemAsync(item);
                
                // 3. Update Status (Deduction Logic)
                var prodEntry = await _productionRepository.GetByJobIdAsync(item.JobId.ToString());
                if (prodEntry != null)
                {
                    var totalDispatched = await _repository.GetJobDispatchTotalAsync(item.JobId.ToString());
                    
                    // Determine Status
                    string newStatus = (totalDispatched >= prodEntry.TotalProduced) ? "Dispatched" : "Part Dispatch";
                    
                    prodEntry.Status = newStatus;
                    await _productionRepository.UpdateEntryAsync(prodEntry);
                }
            }
            return id;
        }

        public async Task UpdateAsync(DispatchEntry entry)
        {
            await _repository.UpdateAsync(entry);
            // Delete existing items and re-add
            await _repository.DeleteItemsAsync(entry.Id);
            foreach (var item in entry.Items)
            {
                item.DispatchEntryId = entry.Id;
                await _repository.AddItemAsync(item);
            }
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<string> GenerateChallanNoAsync()
        {
            var count = await _repository.GetCountAsync();
            var fiscalYear = GetFiscalYear();
            return $"DCH{(count + 1).ToString().PadLeft(5, '0')}/{fiscalYear}";
        }

        public async Task<object> GetJobDispatchSummaryAsync(string jobId)
        {
            var totalDispatched = await _repository.GetJobDispatchTotalAsync(jobId);
            return new { totalDispatched };
        }

        private string GetFiscalYear()
        {
            var now = DateTime.Now;
            var startYear = now.Month >= 4 ? now.Year : now.Year - 1;
            var endYear = startYear + 1;
            return $"{startYear.ToString().Substring(2)}-{endYear.ToString().Substring(2)}";
        }
    }
}

