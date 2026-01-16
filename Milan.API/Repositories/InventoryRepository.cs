
using Dapper;
using Milan.API.Infrastructure.Database;
using Milan.API.Models.Domain;
using System.Data;

namespace Milan.API.Repositories
{
    public interface IInventoryRepository
    {
        Task<int> CreateIssueAsync(MaterialIssue issue);
        Task<IEnumerable<MaterialIssue>> GetIssuesAsync();
        Task<MaterialIssue?> GetIssueByIdAsync(int id);
        Task UpdateIssueAsync(MaterialIssue issue);
        Task DeleteIssueAsync(int id);

        Task<int> CreateReturnAsync(MaterialReturn materialReturn);
        Task<IEnumerable<MaterialReturn>> GetReturnsAsync();
        Task<MaterialReturn?> GetReturnByIdAsync(int id);
        Task<decimal> GetReturnedQtyAsync(int issueId, int grnItemId);
        Task DeleteReturnAsync(int id);
    }

    public class InventoryRepository : IInventoryRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public InventoryRepository(IDbConnectionFactory connectionFactory, IHttpContextAccessor httpContextAccessor)
        {
            _connectionFactory = connectionFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        private int GetTenantId()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context?.Items["TenantId"] is int tenantId) return tenantId;
            return 1;
        }

        public async Task<int> CreateIssueAsync(MaterialIssue issue)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();
            if (connection.State != ConnectionState.Open) connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                issue.TenantId = tenantId;
                issue.CreatedAt = DateTime.UtcNow;
                issue.UpdatedAt = DateTime.UtcNow;
                issue.Status = "Issued";

                var sql = @"
                    INSERT INTO MaterialIssues (TenantId, IssueDate, IssueType, JobId, JobCardNo, Department, IssuedBy, Status, CreatedAt, UpdatedAt)
                    VALUES (@TenantId, @IssueDate, @IssueType, @JobId, @JobCardNo, @Department, @IssuedBy, @Status, @CreatedAt, @UpdatedAt);
                    SELECT CAST(SCOPE_IDENTITY() as int);
                ";

                var issueId = await connection.ExecuteScalarAsync<int>(sql, issue, transaction);

                foreach (var item in issue.Items)
                {
                    var itemSql = @"
                        INSERT INTO MaterialIssueItems (MaterialIssueId, GRNItemId, ItemCode, ItemName, BatchNo, IssuedQty, UOM, RollWidth, RollGSM, Remark)
                        VALUES (@MaterialIssueId, @GRNItemId, @ItemCode, @ItemName, @BatchNo, @IssuedQty, @UOM, @RollWidth, @RollGSM, @Remark);
                    ";

                    await connection.ExecuteAsync(itemSql, new
                    {
                        MaterialIssueId = issueId,
                        item.GRNItemId,
                        item.ItemCode,
                        item.ItemName,
                        item.BatchNo,
                        item.IssuedQty,
                        item.UOM,
                        item.RollWidth,
                        item.RollGSM,
                        item.Remark
                    }, transaction);

                    // Update Stock (Deduct)
                    // Logic mirrored from GRNRepository.UpdateStockAsync
                    var stockSql = @"
                        UPDATE GRNItems
                        SET RemainingQty = RemainingQty - @IssuedQty,
                            Status = CASE WHEN (RemainingQty - @IssuedQty) <= 0 THEN 'Consumed' ELSE 'Partially Issued' END
                        WHERE Id = @GRNItemId
                    ";
                    
                    await connection.ExecuteAsync(stockSql, new { item.IssuedQty, item.GRNItemId }, transaction);
                }

                transaction.Commit();
                return issueId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<int> CreateReturnAsync(MaterialReturn ret)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();
            if (connection.State != ConnectionState.Open) connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                ret.TenantId = tenantId;
                ret.CreatedAt = DateTime.UtcNow;

                var sql = @"
                    INSERT INTO MaterialReturns (TenantId, ReturnDate, IssueId, ReturnedBy, Remarks, CreatedAt)
                    VALUES (@TenantId, @ReturnDate, @IssueId, @ReturnedBy, @Remarks, @CreatedAt);
                    SELECT CAST(SCOPE_IDENTITY() as int);
                ";

                var returnId = await connection.ExecuteScalarAsync<int>(sql, ret, transaction);

                foreach (var item in ret.Items)
                {
                    var itemSql = @"
                        INSERT INTO MaterialReturnItems (MaterialReturnId, GRNItemId, ReturnedQty, QualityStatus, ReturnReason, Remark)
                        VALUES (@MaterialReturnId, @GRNItemId, @ReturnedQty, @QualityStatus, @ReturnReason, @Remark);
                    ";

                    await connection.ExecuteAsync(itemSql, new
                    {
                        MaterialReturnId = returnId,
                        item.GRNItemId,
                        item.ReturnedQty,
                        item.QualityStatus,
                        item.ReturnReason,
                        item.Remark
                    }, transaction);

                    // Restore Stock if Status is OK
                    if (item.QualityStatus == "OK")
                    {
                        var stockSql = @"
                            UPDATE GRNItems
                            SET RemainingQty = RemainingQty + @ReturnedQty,
                                Status = CASE WHEN (RemainingQty + @ReturnedQty) >= ReceivedQty THEN 'Available' ELSE 'Partially Issued' END
                            WHERE Id = @GRNItemId
                        ";
                        await connection.ExecuteAsync(stockSql, new { item.ReturnedQty, item.GRNItemId }, transaction);
                    }
                    else
                    {
                        // Handle Damaged Stock? 
                        // For now, we just don't add it back to RemainingQty. 
                        // It stays "Consumed" or "Issued" essentially.
                        // Or we should mark it as Rejected? 
                        // Updating 'RejectedQty' might be misleading (Initial Rejection).
                        // We will leave it. The consumption stands.
                    }
                }

                transaction.Commit();
                return returnId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<MaterialIssue>> GetIssuesAsync()
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = @"
                SELECT * FROM MaterialIssues WHERE TenantId = @TenantId ORDER BY IssueDate DESC;
                SELECT mii.* FROM MaterialIssueItems mii
                INNER JOIN MaterialIssues mi ON mii.MaterialIssueId = mi.Id
                WHERE mi.TenantId = @TenantId;
            ";

            using var multi = await connection.QueryMultipleAsync(sql, new { TenantId = tenantId });
            var issues = (await multi.ReadAsync<MaterialIssue>()).ToList();
            var items = (await multi.ReadAsync<MaterialIssueItem>()).ToList();

            foreach(var issue in issues)
            {
                issue.Items = items.Where(i => i.MaterialIssueId == issue.Id).ToList();
            }

            return issues;
        }

        public async Task<MaterialIssue?> GetIssueByIdAsync(int id)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = @"
                SELECT * FROM MaterialIssues WHERE Id = @Id AND TenantId = @TenantId;
                SELECT * FROM MaterialIssueItems WHERE MaterialIssueId = @Id;
            ";

            using var multi = await connection.QueryMultipleAsync(sql, new { Id = id, TenantId = tenantId });
            var issue = await multi.ReadFirstOrDefaultAsync<MaterialIssue>();
            if (issue != null)
            {
                issue.Items = (await multi.ReadAsync<MaterialIssueItem>()).ToList();
            }

            return issue;
        }

        public async Task UpdateIssueAsync(MaterialIssue issue)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();
            if (connection.State != ConnectionState.Open) connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                issue.TenantId = tenantId;
                issue.UpdatedAt = DateTime.UtcNow;

                var sql = @"
                    UPDATE MaterialIssues SET
                        IssueDate = @IssueDate,
                        IssueType = @IssueType,
                        JobId = @JobId,
                        JobCardNo = @JobCardNo,
                        Department = @Department,
                        IssuedBy = @IssuedBy,
                        Status = @Status,
                        UpdatedAt = @UpdatedAt
                    WHERE Id = @Id AND TenantId = @TenantId
                ";

                await connection.ExecuteAsync(sql, issue, transaction);

                // Delete old items
                await connection.ExecuteAsync("DELETE FROM MaterialIssueItems WHERE MaterialIssueId = @Id", new { issue.Id }, transaction);

                // Insert new items
                foreach (var item in issue.Items)
                {
                    var itemSql = @"
                        INSERT INTO MaterialIssueItems (MaterialIssueId, GRNItemId, ItemCode, ItemName, BatchNo, IssuedQty, UOM, RollWidth, RollGSM, Remark)
                        VALUES (@MaterialIssueId, @GRNItemId, @ItemCode, @ItemName, @BatchNo, @IssuedQty, @UOM, @RollWidth, @RollGSM, @Remark);
                    ";

                    await connection.ExecuteAsync(itemSql, new
                    {
                        MaterialIssueId = issue.Id,
                        item.GRNItemId,
                        item.ItemCode,
                        item.ItemName,
                        item.BatchNo,
                        item.IssuedQty,
                        item.UOM,
                        item.RollWidth,
                        item.RollGSM,
                        item.Remark
                    }, transaction);
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task DeleteIssueAsync(int id)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = "DELETE FROM MaterialIssues WHERE Id = @Id AND TenantId = @TenantId";
            await connection.ExecuteAsync(sql, new { Id = id, TenantId = tenantId });
        }

        public async Task<IEnumerable<MaterialReturn>> GetReturnsAsync()
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = @"
                SELECT mr.*, mi.IssueDate, mi.JobCardNo, mi.Department
                FROM MaterialReturns mr
                INNER JOIN MaterialIssues mi ON mr.IssueId = mi.Id
                WHERE mr.TenantId = @TenantId
                ORDER BY mr.ReturnDate DESC;

                SELECT mri.*, mii.ItemCode, mii.ItemName, mii.BatchNo, mii.IssuedQty, mii.UOM, mii.RollWidth, mii.RollGSM
                FROM MaterialReturnItems mri
                INNER JOIN MaterialReturns mr ON mri.MaterialReturnId = mr.Id
                INNER JOIN MaterialIssueItems mii ON mri.GRNItemId = mii.GRNItemId
                INNER JOIN MaterialIssues mi ON mii.MaterialIssueId = mi.Id AND mi.Id = mr.IssueId
                WHERE mr.TenantId = @TenantId;
            ";

            using var multi = await connection.QueryMultipleAsync(sql, new { TenantId = tenantId });
            var returns = (await multi.ReadAsync<MaterialReturn>()).ToList();
            var items = (await multi.ReadAsync<MaterialReturnItem>()).ToList();

            foreach (var ret in returns)
            {
                ret.Items = items.Where(i => i.MaterialReturnId == ret.Id).ToList();
            }

            return returns;
        }

        public async Task<MaterialReturn?> GetReturnByIdAsync(int id)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = @"
                SELECT mr.*, mi.IssueDate, mi.JobCardNo, mi.Department
                FROM MaterialReturns mr
                INNER JOIN MaterialIssues mi ON mr.IssueId = mi.Id
                WHERE mr.Id = @Id AND mr.TenantId = @TenantId;

                SELECT mri.*, mii.ItemCode, mii.ItemName, mii.BatchNo, mii.IssuedQty, mii.UOM, mii.RollWidth, mii.RollGSM
                FROM MaterialReturnItems mri
                INNER JOIN MaterialIssueItems mii ON mri.GRNItemId = mii.GRNItemId
                LEFT JOIN MaterialIssues mi ON mii.MaterialIssueId = mi.Id
                WHERE mri.MaterialReturnId = @Id;
            ";

            using var multi = await connection.QueryMultipleAsync(sql, new { Id = id, TenantId = tenantId });
            var materialReturn = await multi.ReadFirstOrDefaultAsync<MaterialReturn>();
            if (materialReturn != null)
            {
                materialReturn.Items = (await multi.ReadAsync<MaterialReturnItem>()).ToList();
            }

            return materialReturn;
        }

        public async Task<decimal> GetReturnedQtyAsync(int issueId, int grnItemId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = @"
                SELECT ISNULL(SUM(mri.ReturnedQty), 0)
                FROM MaterialReturnItems mri
                INNER JOIN MaterialReturns mr ON mri.MaterialReturnId = mr.Id
                WHERE mr.IssueId = @IssueId AND mri.GRNItemId = @GRNItemId
            ";

            return await connection.ExecuteScalarAsync<decimal>(sql, new { IssueId = issueId, GRNItemId = grnItemId });
        }

        public async Task DeleteReturnAsync(int id)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();
            if (connection.State != ConnectionState.Open) connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // 1. Get Items to Reverse Stock
                var itemsSql = @"
                    SELECT mri.* 
                    FROM MaterialReturnItems mri
                    INNER JOIN MaterialReturns mr ON mri.MaterialReturnId = mr.Id
                    WHERE mr.Id = @Id AND mr.TenantId = @TenantId
                ";
                var items = (await connection.QueryAsync<MaterialReturnItem>(itemsSql, new { Id = id, TenantId = tenantId }, transaction)).ToList();

                // 2. Reverse Stock for OK items
                foreach (var item in items)
                {
                    if (item.QualityStatus == "OK")
                    {
                        var reverseStockSql = @"
                            UPDATE GRNItems
                            SET RemainingQty = RemainingQty - @ReturnedQty,
                                Status = CASE 
                                    WHEN (RemainingQty - @ReturnedQty) <= 0 THEN 'Consumed' 
                                    WHEN (RemainingQty - @ReturnedQty) < ReceivedQty THEN 'Partially Issued'
                                    ELSE 'Available'
                                END
                            WHERE Id = @GRNItemId
                        ";
                        await connection.ExecuteAsync(reverseStockSql, new { item.ReturnedQty, item.GRNItemId }, transaction);
                    }
                }

                // 3. Delete Return (Cascade deletes items)
                var deleteSql = "DELETE FROM MaterialReturns WHERE Id = @Id AND TenantId = @TenantId";
                await connection.ExecuteAsync(deleteSql, new { Id = id, TenantId = tenantId }, transaction);

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
