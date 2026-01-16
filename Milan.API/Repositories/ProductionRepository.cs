using Dapper;
using Milan.API.Infrastructure.Database;
using Milan.API.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Milan.API.Repositories
{
    public interface IProductionRepository
    {
        Task<IEnumerable<ProductionEntry>> GetAllAsync();
        Task<ProductionEntry> GetByIdAsync(int id);
        Task<ProductionEntry> GetByJobIdAsync(string jobId);
        Task<int> CreateEntryAsync(ProductionEntry entry);
        Task UpdateEntryAsync(ProductionEntry entry);
        Task<int> AddLogAsync(ProductionLog log);
        Task UpdateLogAsync(ProductionLog log);
        Task DeleteLogAsync(int id);
        Task<ProductionLog> GetLogByIdAsync(int id);
        Task UpdateLinkedEstimationStatusAsync(string jobId, string status);
    }

    public class ProductionRepository : IProductionRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ProductionRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<ProductionEntry> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT * FROM ProductionEntries WHERE Id = @Id;
                SELECT * FROM ProductionLogs WHERE ProductionEntryId = @Id;
            ";

            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var multi = await connection.QueryMultipleAsync(sql, new { Id = id });

            var entry = await multi.ReadFirstOrDefaultAsync<ProductionEntry>();
            if (entry != null)
            {
                entry.Logs = (await multi.ReadAsync<ProductionLog>()).ToList();
            }

            return entry;
        }

        public async Task<ProductionEntry> GetByJobIdAsync(string jobId)
        {
            const string sql = @"
                SELECT * FROM ProductionEntries WHERE JobId = @JobId;
                SELECT * FROM ProductionLogs WHERE ProductionEntryId IN (SELECT Id FROM ProductionEntries WHERE JobId = @JobId);
            ";

            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var multi = await connection.QueryMultipleAsync(sql, new { JobId = jobId });

            var entry = await multi.ReadFirstOrDefaultAsync<ProductionEntry>();
            if (entry != null)
            {
                entry.Logs = (await multi.ReadAsync<ProductionLog>()).ToList();
            }

            return entry;
        }

        public async Task<IEnumerable<ProductionEntry>> GetAllAsync()
        {
            const string sql = @"
                SELECT * FROM ProductionEntries;
                SELECT * FROM ProductionLogs;
            ";

            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var multi = await connection.QueryMultipleAsync(sql);

            var entries = (await multi.ReadAsync<ProductionEntry>()).ToList();
            var logs = (await multi.ReadAsync<ProductionLog>()).ToList();

            foreach (var entry in entries)
            {
                entry.Logs = logs.Where(l => l.ProductionEntryId == entry.Id).ToList();
            }

            return entries;
        }

        public async Task<int> CreateEntryAsync(ProductionEntry entry)
        {
            const string sql = @"
                INSERT INTO ProductionEntries (JobId, JobCardNo, JobName, ClientName, OrderQty, DeliveryDate, Status, TotalProduced, TotalWastage, CreatedAt, UpdatedAt)
                VALUES (@JobId, @JobCardNo, @JobName, @ClientName, @OrderQty, @DeliveryDate, @Status, @TotalProduced, @TotalWastage, GETDATE(), GETDATE());
                SELECT CAST(SCOPE_IDENTITY() as int);
            ";
            
            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.ExecuteScalarAsync<int>(sql, entry);
        }

        public async Task UpdateEntryAsync(ProductionEntry entry)
        {
            const string sql = @"
                UPDATE ProductionEntries
                SET JobId = @JobId,
                    JobCardNo = @JobCardNo,
                    JobName = @JobName,
                    ClientName = @ClientName,
                    OrderQty = @OrderQty,
                    DeliveryDate = @DeliveryDate,
                    Status = @Status,
                    TotalProduced = @TotalProduced,
                    TotalWastage = @TotalWastage,
                    UpdatedAt = GETDATE()
                WHERE Id = @Id;
            ";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.ExecuteAsync(sql, entry);
        }

        public async Task<int> AddLogAsync(ProductionLog log)
        {
            const string sql = @"
                INSERT INTO ProductionLogs (ProductionEntryId, Date, OperationName, MachineId, MachineName, OperatorName, QtyProduced, WastageQty, Unit, StartTime, EndTime, ProcessId, ContentId, Remarks, Status, CreatedAt)
                VALUES (@ProductionEntryId, @Date, @OperationName, @MachineId, @MachineName, @OperatorName, @QtyProduced, @WastageQty, @Unit, @StartTime, @EndTime, @ProcessId, @ContentId, @Remarks, @Status, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() as int);
            ";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.ExecuteScalarAsync<int>(sql, log);
        }

        public async Task UpdateLogAsync(ProductionLog log)
        {
            const string sql = @"
                UPDATE ProductionLogs 
                SET MachineName = @MachineName, OperatorName = @OperatorName, QtyProduced = @QtyProduced, WastageQty = @WastageQty, Unit = @Unit, Remarks = @Remarks, StartTime = @StartTime, EndTime = @EndTime, Status = @Status
                WHERE Id = @Id;
            ";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.ExecuteAsync(sql, log);
        }

        public async Task DeleteLogAsync(int id)
        {
            const string sql = "DELETE FROM ProductionLogs WHERE Id = @Id";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<ProductionLog> GetLogByIdAsync(int id)
        {
            const string sql = "SELECT * FROM ProductionLogs WHERE Id = @Id";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<ProductionLog>(sql, new { Id = id });
        }

        public async Task UpdateLinkedEstimationStatusAsync(string jobId, string status)
        {
            // Assuming jobId is the Estimation ID stringified
            const string sql = "UPDATE Estimations SET Status = @Status WHERE Id = @Id";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            if (int.TryParse(jobId, out int id))
            {
                await connection.ExecuteAsync(sql, new { Status = status, Id = id });
            }
        }
    }
}

// Extension to support Logs property which isn't in DB table directly but used in DTO
namespace Milan.API.Models
{
    public partial class ProductionEntry
    {
        public List<ProductionLog> Logs { get; set; } = new List<ProductionLog>();
    }
}
