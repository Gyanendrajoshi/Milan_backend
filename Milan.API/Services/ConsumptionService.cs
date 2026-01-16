using Milan.API.Models;
using Milan.API.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Milan.API.Services
{
    public interface IConsumptionService
    {
        Task<IEnumerable<MaterialConsumption>> GetByJobCardAsync(string jobCardNo);
        Task<int> CreateAsync(MaterialConsumption consumption);
        Task<decimal> GetConsumedQtyAsync(string issueItemId);
        Task<decimal> GetTotalConsumedByBatchAsync(string itemCode, string batchNo);
    }

    public class ConsumptionService : IConsumptionService
    {
        private readonly IConsumptionRepository _repository;

        public ConsumptionService(IConsumptionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<MaterialConsumption>> GetByJobCardAsync(string jobCardNo)
        {
            return await _repository.GetByJobCardAsync(jobCardNo);
        }

        public async Task<int> CreateAsync(MaterialConsumption consumption)
        {
            var id = await _repository.CreateAsync(consumption);
            foreach (var item in consumption.Items)
            {
                item.MaterialConsumptionId = id;
                await _repository.AddItemAsync(item);
            }
            return id;
        }

        public async Task<decimal> GetConsumedQtyAsync(string issueItemId)
        {
             return await _repository.GetConsumedQtyAsync(issueItemId);
        }
        
        public async Task<decimal> GetTotalConsumedByBatchAsync(string itemCode, string batchNo)
        {
            return await _repository.GetTotalConsumedByBatchAsync(itemCode, batchNo);
        }
    }
}
