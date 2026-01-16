using Dapper;
using Milan.API.Infrastructure.Database;
using Milan.API.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Milan.API.Repositories
{
    public interface IConsumptionRepository
    {
        Task<IEnumerable<MaterialConsumption>> GetByJobCardAsync(string jobCardNo);
        Task<int> CreateAsync(MaterialConsumption consumption);
        Task AddItemAsync(MaterialConsumptionItem item);
        Task<decimal> GetConsumedQtyAsync(string issueItemId);
        Task<decimal> GetTotalConsumedByBatchAsync(string issueItemId, string batchNo);
    }

    public class ConsumptionRepository : IConsumptionRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ConsumptionRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<MaterialConsumption>> GetByJobCardAsync(string jobCardNo)
        {
            const string sql = @"
                SELECT * FROM MaterialConsumptions WHERE JobCardNo = @JobCardNo;
                SELECT * FROM MaterialConsumptionItems WHERE MaterialConsumptionId IN 
                    (SELECT Id FROM MaterialConsumptions WHERE JobCardNo = @JobCardNo);
            ";

            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var multi = await connection.QueryMultipleAsync(sql, new { JobCardNo = jobCardNo });

            var entries = (await multi.ReadAsync<MaterialConsumption>()).ToList();
            var items = (await multi.ReadAsync<MaterialConsumptionItem>()).ToList();

            foreach (var entry in entries)
            {
                entry.Items = items.Where(i => i.MaterialConsumptionId == entry.Id).ToList();
            }

            return entries;
        }

        public async Task<int> CreateAsync(MaterialConsumption consumption)
        {
            const string sql = @"
                INSERT INTO MaterialConsumptions (Date, JobId, JobCardNo, Department, CreatedAt)
                VALUES (@Date, @JobId, @JobCardNo, @Department, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() as int);
            ";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.ExecuteScalarAsync<int>(sql, consumption);
        }

        public async Task AddItemAsync(MaterialConsumptionItem item)
        {
            const string sql = @"
                INSERT INTO MaterialConsumptionItems (MaterialConsumptionId, IssueItemId, ItemCode, BatchNo, ConsumedQty, UOM, Remarks)
                VALUES (@MaterialConsumptionId, @IssueItemId, @ItemCode, @BatchNo, @ConsumedQty, @UOM, @Remarks);
            ";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.ExecuteAsync(sql, item);
        }

        public async Task<decimal> GetConsumedQtyAsync(string issueItemId)
        {
            const string sql = "SELECT ISNULL(SUM(ConsumedQty), 0) FROM MaterialConsumptionItems WHERE IssueItemId = @IssueItemId";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.ExecuteScalarAsync<decimal>(sql, new { IssueItemId = issueItemId });
        }
        
        public async Task<decimal> GetTotalConsumedByBatchAsync(string itemCode, string batchNo)
        {
             const string sql = "SELECT ISNULL(SUM(ConsumedQty), 0) FROM MaterialConsumptionItems WHERE ItemCode = @ItemCode AND BatchNo = @BatchNo";
             using var connection = await _connectionFactory.CreateConnectionAsync();
             return await connection.ExecuteScalarAsync<decimal>(sql, new { ItemCode = itemCode, BatchNo = batchNo });
        }
    }
}

namespace Milan.API.Models
{
    public partial class MaterialConsumption
    {
        public List<MaterialConsumptionItem> Items { get; set; } = new List<MaterialConsumptionItem>();
    }
}
