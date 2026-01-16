using Dapper;
using Milan.API.Infrastructure.Database;
using Milan.API.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Milan.API.Repositories
{
    public interface IDispatchRepository
    {
        Task<IEnumerable<DispatchEntry>> GetAllAsync();
        Task<int> CreateAsync(DispatchEntry entry);
        Task UpdateAsync(DispatchEntry entry);
        Task AddItemAsync(DispatchItem item);
        Task DeleteItemsAsync(int dispatchEntryId);
        Task DeleteAsync(int id);
        Task<int> GetCountAsync();
        Task<decimal> GetJobDispatchTotalAsync(string jobId);
    }

    public class DispatchRepository : IDispatchRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public DispatchRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private System.Data.IDbConnection CreateConnection()
        {
             // Synchronous wrapper or just use async immediately? 
             // The existing methods used `CreateConnection()` synchronously in "using var connection = CreateConnection()".
             // IDbConnectionFactory usually has CreateConnectionAsync.
             // Let's change usages to use _connectionFactory directly or await.
             // But to keep changes minimal to the method bodies, I'll add a helper that does what's expected if possible, 
             // OR update the methods to `await _connectionFactory.CreateConnectionAsync()`.
             // The existing code has `using var connection = CreateConnection();`.
             // I will change the method calls to `using var connection = await _connectionFactory.CreateConnectionAsync();`
             // and remove this helper if I can, but that requires editing every method body.
             // To minimize edits, I'll write helper: (Wait, cannot do async in sync wrapper easily).
             // I will update the methods to use `await _connectionFactory.CreateConnectionAsync()`.
             throw new NotImplementedException("Helper removed. Update methods.");
        }

        // Updating methods to use _connectionFactory directly:

        public async Task<IEnumerable<DispatchEntry>> GetAllAsync()
        {
            const string sql = @"
                SELECT * FROM DispatchEntries ORDER BY Date DESC;
                SELECT * FROM DispatchItems WHERE DispatchEntryId IN (SELECT Id FROM DispatchEntries);
            ";

            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var multi = await connection.QueryMultipleAsync(sql);

            var entries = (await multi.ReadAsync<DispatchEntry>()).ToList();
            var items = (await multi.ReadAsync<DispatchItem>()).ToList();

            foreach (var entry in entries)
            {
                entry.Items = items.Where(i => i.DispatchEntryId == entry.Id).ToList();
            }

            return entries;
        }

        public async Task<int> CreateAsync(DispatchEntry entry)
        {
            const string sql = @"
                INSERT INTO DispatchEntries (ChallanNo, Date, VehicleNo, DriverName, Remarks, Status, CreatedAt)
                VALUES (@ChallanNo, @Date, @VehicleNo, @DriverName, @Remarks, @Status, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() as int);
            ";

            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.ExecuteScalarAsync<int>(sql, entry);
        }

        public async Task UpdateAsync(DispatchEntry entry)
        {
            const string sql = @"
                UPDATE DispatchEntries
                SET ChallanNo = @ChallanNo, Date = @Date, VehicleNo = @VehicleNo,
                    DriverName = @DriverName, Remarks = @Remarks, Status = @Status
                WHERE Id = @Id;
            ";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.ExecuteAsync(sql, entry);
        }

        public async Task AddItemAsync(DispatchItem item)
        {
            const string sql = @"
                INSERT INTO DispatchItems (DispatchEntryId, JobId, JobCardNo, JobName, ClientName, OrderQty, DispatchQty)
                VALUES (@DispatchEntryId, @JobId, @JobCardNo, @JobName, @ClientName, @OrderQty, @DispatchQty);
            ";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.ExecuteAsync(sql, item);
        }

        public async Task DeleteItemsAsync(int dispatchEntryId)
        {
            const string sql = "DELETE FROM DispatchItems WHERE DispatchEntryId = @DispatchEntryId";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.ExecuteAsync(sql, new { DispatchEntryId = dispatchEntryId });
        }

        public async Task DeleteAsync(int id)
        {
            const string sql = "DELETE FROM DispatchEntries WHERE Id = @Id";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<int> GetCountAsync()
        {
            const string sql = "SELECT COUNT(*) FROM DispatchEntries";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.ExecuteScalarAsync<int>(sql);
        }

        public async Task<decimal> GetJobDispatchTotalAsync(string jobId)
        {
            const string sql = @"
                SELECT ISNULL(SUM(DispatchQty), 0)
                FROM DispatchItems
                WHERE JobId = @JobId";
            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.ExecuteScalarAsync<decimal>(sql, new { JobId = jobId });
        }
    }
}

namespace Milan.API.Models
{
    public partial class DispatchEntry
    {
        public List<DispatchItem> Items { get; set; } = new List<DispatchItem>();
    }
}
