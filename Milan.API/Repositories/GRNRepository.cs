using Dapper;
using Milan.API.Infrastructure.Database;
using Milan.API.Models.Domain;
using System.Data;

namespace Milan.API.Repositories
{
    public class GRNRepository : IGRNRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GRNRepository(
            IDbConnectionFactory connectionFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _connectionFactory = connectionFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        private int GetTenantId()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context?.Items["TenantId"] is int tenantId)
            {
                return tenantId;
            }
            return 1; // Default for development
        }

        public async Task<IEnumerable<GRN>> GetAllAsync()
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = @"
                SELECT * FROM GRNs WHERE TenantId = @TenantId ORDER BY GRNDate DESC;
                SELECT * FROM GRNItems WHERE GRNId IN (SELECT Id FROM GRNs WHERE TenantId = @TenantId);
            ";

            using var multi = await connection.QueryMultipleAsync(sql, new { TenantId = tenantId });

            var grns = (await multi.ReadAsync<GRN>()).ToList();
            var items = (await multi.ReadAsync<GRNItem>()).ToList();

            foreach (var grn in grns)
            {
                grn.Items = items.Where(i => i.GRNId == grn.Id).ToList();
            }

            return grns;
        }

        public async Task<GRN?> GetByIdAsync(int id)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = @"
                SELECT * FROM GRNs WHERE Id = @Id AND TenantId = @TenantId;
                SELECT * FROM GRNItems WHERE GRNId = @Id;
            ";

            using var multi = await connection.QueryMultipleAsync(sql, new { Id = id, TenantId = tenantId });

            var grn = await multi.ReadFirstOrDefaultAsync<GRN>();
            if (grn != null)
            {
                grn.Items = (await multi.ReadAsync<GRNItem>()).ToList();
            }

            return grn;
        }

        public async Task<string> GenerateGRNNumberAsync()
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            // Generate GRN Number: GRN{SEQ}/{YY}-{YY+1} (Financial Year)
            // Example: GRN00001/25-26
            var date = DateTime.Now;
            var year = date.Year;
            var month = date.Month;
            string fy;

            if (month >= 4) // April onwards
            {
                fy = $"{year.ToString().Substring(2)}-{(year + 1).ToString().Substring(2)}";
            }
            else // Jan-March
            {
                fy = $"{(year - 1).ToString().Substring(2)}-{year.ToString().Substring(2)}";
            }

            var countSql = "SELECT COUNT(*) FROM GRNs WHERE TenantId = @TenantId";
            var count = await connection.ExecuteScalarAsync<int>(countSql, new { TenantId = tenantId });

            var seq = (count + 1).ToString().PadLeft(5, '0');
            return $"GRN{seq}/{fy}";
        }

        public async Task<int> CreateAsync(GRN grn)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();
            if (connection.State != ConnectionState.Open) connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Generate GRN Number if not provided
                if (string.IsNullOrEmpty(grn.GRNNumber))
                {
                    grn.GRNNumber = await GenerateGRNNumberAsync();
                }

                grn.TenantId = tenantId;
                grn.CreatedAt = DateTime.UtcNow;
                grn.UpdatedAt = DateTime.UtcNow;
                grn.Status = "Submitted";

                var grnSql = @"
                    INSERT INTO GRNs (TenantId, GRNNumber, GRNDate, SupplierId, SupplierName,
                        SupplierChallanNo, ChallanDate, VehicleNo, QCReferenceNo, ReceivedBy,
                        Remarks, Status, CreatedAt, UpdatedAt)
                    VALUES (@TenantId, @GRNNumber, @GRNDate, @SupplierId, @SupplierName,
                        @SupplierChallanNo, @ChallanDate, @VehicleNo, @QCReferenceNo, @ReceivedBy,
                        @Remarks, @Status, @CreatedAt, @UpdatedAt);
                    SELECT CAST(SCOPE_IDENTITY() as int);
                ";

                var grnId = await connection.ExecuteScalarAsync<int>(grnSql, grn, transaction);

                // Insert Items
                foreach (var item in grn.Items)
                {
                    // Fix Batch Numbers: Replace placeholder with actual GRN Number
                    if (!string.IsNullOrEmpty(item.BatchNo) && item.BatchNo.Contains("GRNXXXXX"))
                    {
                        item.BatchNo = item.BatchNo.Replace("GRNXXXXX", grn.GRNNumber);
                    }

                    // Initialize stock tracking
                    item.RemainingQty = item.ReceivedQty;
                    item.Status = "Available";

                    var itemSql = @"
                        INSERT INTO GRNItems (GRNId, POId, POItemId, ItemCode, ItemName, PONumber, PODate,
                            OrderedQty, UOM, ReceivedQty, ReceivedRM, ReceivedSqMtr, ReceivedKg,
                            RollWidth, RollGSM, BatchNo, SupplierBatchNo, ExpiryDate, NoOfRolls,
                            RejectedQty, AcceptedQty, Remarks, RemainingQty, Status)
                        VALUES (@GRNId, @POId, @POItemId, @ItemCode, @ItemName, @PONumber, @PODate,
                            @OrderedQty, @UOM, @ReceivedQty, @ReceivedRM, @ReceivedSqMtr, @ReceivedKg,
                            @RollWidth, @RollGSM, @BatchNo, @SupplierBatchNo, @ExpiryDate, @NoOfRolls,
                            @RejectedQty, @AcceptedQty, @Remarks, @RemainingQty, @Status);
                    ";

                    await connection.ExecuteAsync(itemSql, new
                    {
                        GRNId = grnId,
                        item.POId,
                        item.POItemId,
                        item.ItemCode,
                        item.ItemName,
                        item.PONumber,
                        item.PODate,
                        item.OrderedQty,
                        item.UOM,
                        item.ReceivedQty,
                        item.ReceivedRM,
                        item.ReceivedSqMtr,
                        item.ReceivedKg,
                        item.RollWidth,
                        item.RollGSM,
                        item.BatchNo,
                        item.SupplierBatchNo,
                        item.ExpiryDate,
                        item.NoOfRolls,
                        item.RejectedQty,
                        item.AcceptedQty,
                        item.Remarks,
                        item.RemainingQty,
                        item.Status
                    }, transaction);
                }

                transaction.Commit();
                return grnId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(GRN grn)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();
            if (connection.State != ConnectionState.Open) connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                grn.UpdatedAt = DateTime.UtcNow;

                var grnSql = @"
                    UPDATE GRNs SET
                        GRNDate = @GRNDate,
                        SupplierId = @SupplierId,
                        SupplierName = @SupplierName,
                        SupplierChallanNo = @SupplierChallanNo,
                        ChallanDate = @ChallanDate,
                        VehicleNo = @VehicleNo,
                        QCReferenceNo = @QCReferenceNo,
                        ReceivedBy = @ReceivedBy,
                        Remarks = @Remarks,
                        Status = @Status,
                        UpdatedAt = @UpdatedAt
                    WHERE Id = @Id AND TenantId = @TenantId
                ";

                await connection.ExecuteAsync(grnSql, new
                {
                    grn.Id,
                    grn.GRNDate,
                    grn.SupplierId,
                    grn.SupplierName,
                    grn.SupplierChallanNo,
                    grn.ChallanDate,
                    grn.VehicleNo,
                    grn.QCReferenceNo,
                    grn.ReceivedBy,
                    grn.Remarks,
                    grn.Status,
                    grn.UpdatedAt,
                    TenantId = tenantId
                }, transaction);

                // Delete existing items
                await connection.ExecuteAsync("DELETE FROM GRNItems WHERE GRNId = @GRNId", new { GRNId = grn.Id }, transaction);

                // Insert updated items
                foreach (var item in grn.Items)
                {
                    var itemSql = @"
                        INSERT INTO GRNItems (GRNId, POId, POItemId, ItemCode, ItemName, PONumber, PODate,
                            OrderedQty, UOM, ReceivedQty, ReceivedRM, ReceivedSqMtr, ReceivedKg,
                            RollWidth, RollGSM, BatchNo, SupplierBatchNo, ExpiryDate, NoOfRolls,
                            RejectedQty, AcceptedQty, Remarks, RemainingQty, Status)
                        VALUES (@GRNId, @POId, @POItemId, @ItemCode, @ItemName, @PONumber, @PODate,
                            @OrderedQty, @UOM, @ReceivedQty, @ReceivedRM, @ReceivedSqMtr, @ReceivedKg,
                            @RollWidth, @RollGSM, @BatchNo, @SupplierBatchNo, @ExpiryDate, @NoOfRolls,
                            @RejectedQty, @AcceptedQty, @Remarks, @RemainingQty, @Status);
                    ";

                    await connection.ExecuteAsync(itemSql, new
                    {
                        GRNId = grn.Id,
                        item.POId,
                        item.POItemId,
                        item.ItemCode,
                        item.ItemName,
                        item.PONumber,
                        item.PODate,
                        item.OrderedQty,
                        item.UOM,
                        item.ReceivedQty,
                        item.ReceivedRM,
                        item.ReceivedSqMtr,
                        item.ReceivedKg,
                        item.RollWidth,
                        item.RollGSM,
                        item.BatchNo,
                        item.SupplierBatchNo,
                        item.ExpiryDate,
                        item.NoOfRolls,
                        item.RejectedQty,
                        item.AcceptedQty,
                        item.Remarks,
                        item.RemainingQty,
                        item.Status
                    }, transaction);
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();
            if (connection.State != ConnectionState.Open) connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync("DELETE FROM GRNItems WHERE GRNId = @Id", new { Id = id }, transaction);
                var result = await connection.ExecuteAsync("DELETE FROM GRNs WHERE Id = @Id AND TenantId = @TenantId",
                    new { Id = id, TenantId = tenantId }, transaction);

                transaction.Commit();
                return result > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<GRNItem>> GetAllItemsAsync()
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = @"
                SELECT gi.*, g.GRNDate, g.SupplierName,
                       rm.Mill, rm.FaceGSM, rm.ReleaseGSM, rm.AdhesiveGSM
                FROM GRNItems gi
                INNER JOIN GRNs g ON gi.GRNId = g.Id
                LEFT JOIN RollMasters rm ON gi.ItemCode = rm.ItemCode
                WHERE g.TenantId = @TenantId
                ORDER BY g.GRNDate DESC
            ";

            return await connection.QueryAsync<GRNItem>(sql, new { TenantId = tenantId });
        }

        public async Task<GRNItem?> GetItemByBatchAsync(string batchNo)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            var sql = @"
                SELECT gi.*, gi.GRNId
                FROM GRNItems gi
                INNER JOIN GRNs g ON gi.GRNId = g.Id
                WHERE gi.BatchNo = @BatchNo AND g.TenantId = @TenantId
            ";

            return await connection.QueryFirstOrDefaultAsync<GRNItem>(sql, new { BatchNo = batchNo, TenantId = tenantId });
        }

        public async Task<bool> UpdateStockAsync(int grnId, int itemId, decimal qtyDeducted)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            // Get current item
            var item = await connection.QueryFirstOrDefaultAsync<GRNItem>(
                "SELECT * FROM GRNItems WHERE Id = @ItemId AND GRNId = @GRNId",
                new { ItemId = itemId, GRNId = grnId });

            if (item == null) return false;

            var currentStock = item.RemainingQty ?? item.ReceivedQty;
            var newStock = currentStock - qtyDeducted;
            if (newStock < 0) newStock = 0;

            var newStatus = newStock <= 0 ? "Consumed" : "Partially Issued";

            var sql = @"
                UPDATE GRNItems
                SET RemainingQty = @RemainingQty, Status = @Status
                WHERE Id = @Id AND GRNId IN (SELECT Id FROM GRNs WHERE TenantId = @TenantId)
            ";

            var result = await connection.ExecuteAsync(sql, new
            {
                Id = itemId,
                RemainingQty = newStock,
                Status = newStatus,
                TenantId = tenantId
            });

            return result > 0;
        }

        public async Task<bool> RestoreStockAsync(int itemId, decimal qtyRestored)
        {
            var tenantId = GetTenantId();
            using var connection = await _connectionFactory.CreateConnectionAsync();

            // Get current item
            var item = await connection.QueryFirstOrDefaultAsync<GRNItem>(
                @"SELECT gi.* FROM GRNItems gi
                  INNER JOIN GRNs g ON gi.GRNId = g.Id
                  WHERE gi.Id = @ItemId AND g.TenantId = @TenantId",
                new { ItemId = itemId, TenantId = tenantId });

            if (item == null) return false;

            var currentStock = item.RemainingQty ?? 0;
            var newStock = currentStock + qtyRestored;
            var maxStock = item.ReceivedQty;

            if (newStock > maxStock) newStock = maxStock;

            var newStatus = newStock >= maxStock ? "Available" : "Partially Issued";

            var sql = @"
                UPDATE GRNItems
                SET RemainingQty = @RemainingQty, Status = @Status
                WHERE Id = @Id
            ";

            var result = await connection.ExecuteAsync(sql, new
            {
                Id = itemId,
                RemainingQty = newStock,
                Status = newStatus
            });

            return result > 0;
        }

        public async Task<bool> AddItemAsync(GRNItem item)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var itemSql = @"
                INSERT INTO GRNItems (GRNId, POId, POItemId, ItemCode, ItemName, PONumber, PODate,
                    OrderedQty, UOM, ReceivedQty, ReceivedRM, ReceivedSqMtr, ReceivedKg,
                    RollWidth, RollGSM, BatchNo, SupplierBatchNo, ExpiryDate, NoOfRolls,
                    RejectedQty, AcceptedQty, Remarks, RemainingQty, Status)
                VALUES (@GRNId, @POId, @POItemId, @ItemCode, @ItemName, @PONumber, @PODate,
                    @OrderedQty, @UOM, @ReceivedQty, @ReceivedRM, @ReceivedSqMtr, @ReceivedKg,
                    @RollWidth, @RollGSM, @BatchNo, @SupplierBatchNo, @ExpiryDate, @NoOfRolls,
                    @RejectedQty, @AcceptedQty, @Remarks, @RemainingQty, @Status);
            ";

            var result = await connection.ExecuteAsync(itemSql, item);
            return result > 0;
        }

        public async Task<GRNItem?> GetItemByIdAsync(int id)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = "SELECT * FROM GRNItems WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<GRNItem>(sql, new { Id = id });
        }

        public async Task<bool> UpdateItemAsync(GRNItem item)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE GRNItems
                SET RemainingQty = @RemainingQty,
                    ReceivedRM = @ReceivedRM,
                    Status = @Status
                WHERE Id = @Id
            ";
            
            var result = await connection.ExecuteAsync(sql, new
            {
                item.Id,
                item.RemainingQty,
                item.ReceivedRM,
                item.Status
            });
            
            return result > 0;
        }
    }
}
