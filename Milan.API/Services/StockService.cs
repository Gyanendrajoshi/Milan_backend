
using Milan.API.Models.DTOs;
using Milan.API.Repositories;

namespace Milan.API.Services
{
    public interface IStockService
    {
        Task<object> GetStockAsync();
        Task<object?> GetStockByBatchAsync(string batchNo);
        Task<IEnumerable<object>> GetFIFOBatchesAsync(string itemCode);
        Task<IEnumerable<object>> GetLowStockAsync(decimal threshold);
        Task<IEnumerable<object>> GetExpiringSoonAsync(int days);
        Task<IEnumerable<object>> GetStockSummaryAsync();
        Task UpdateStockForSlittingAsync(SlittingStockUpdateRequest request);
    }

    public class StockService : IStockService
    {
        private readonly IGRNRepository _repository;

        public StockService(IGRNRepository repository)
        {
            _repository = repository;
        }

        public async Task<object> GetStockAsync()
        {
            var items = await _repository.GetAllItemsAsync();

            // Return items with RemainingQty > 0
            return items
                .Where(i => i.RemainingQty > 0)
                .Select(i => new
                {
                    id = i.Id.ToString(),
                    grnId = i.GRNId.ToString(),
                    poId = i.POId?.ToString(),
                    poItemId = i.POItemId?.ToString(),
                    itemCode = i.ItemCode,
                    itemName = i.ItemName,
                    poNumber = i.PONumber,
                    poDate = i.PODate,
                    orderedQty = i.OrderedQty,
                    uom = i.UOM,
                    receivedQty = i.ReceivedQty,
                    receivedRM = i.ReceivedRM,
                    receivedSqMtr = i.ReceivedSqMtr,
                    receivedKg = i.ReceivedKg,
                    rollWidth = i.RollWidth,
                    rollGSM = i.RollGSM,
                    batchNo = i.BatchNo,
                    supplierBatchNo = i.SupplierBatchNo,
                    expiryDate = i.ExpiryDate,
                    noOfRolls = i.NoOfRolls,
                    rejectedQty = i.RejectedQty,
                    acceptedQty = i.AcceptedQty,
                    remarks = i.Remarks,
                    remainingQty = i.RemainingQty,
                    status = i.Status,
                    category = (i.RollWidth != null && i.RollWidth > 0) ? "Roll" : "Other",
                    mill = i.Mill,
                    faceGSM = i.FaceGSM,
                    releaseGSM = i.ReleaseGSM,
                    adhesiveGSM = i.AdhesiveGSM
                });
        }

        public async Task<object?> GetStockByBatchAsync(string batchNo)
        {
            var item = await _repository.GetItemByBatchAsync(batchNo);
            if (item == null) return null;

            return new
            {
                Id = item.Id.ToString(),
                GRNId = item.GRNId.ToString(),
                POId = item.POId?.ToString(),
                POItemId = item.POItemId?.ToString(),
                ItemCode = item.ItemCode,
                ItemName = item.ItemName,
                PONumber = item.PONumber,
                PODate = item.PODate,
                OrderedQty = item.OrderedQty,
                UOM = item.UOM,
                ReceivedQty = item.ReceivedQty,
                ReceivedRM = item.ReceivedRM,
                ReceivedSqMtr = item.ReceivedSqMtr,
                ReceivedKg = item.ReceivedKg,
                RollWidth = item.RollWidth,
                RollGSM = item.RollGSM,
                BatchNo = item.BatchNo,
                SupplierBatchNo = item.SupplierBatchNo,
                ExpiryDate = item.ExpiryDate,
                NoOfRolls = item.NoOfRolls,
                RejectedQty = item.RejectedQty,
                AcceptedQty = item.AcceptedQty,
                Remarks = item.Remarks,
                RemainingQty = item.RemainingQty,
                Status = item.Status
            };
        }

        public async Task<IEnumerable<object>> GetFIFOBatchesAsync(string itemCode)
        {
            var items = await _repository.GetAllItemsAsync();

            // Get items with same item code, remaining qty > 0, ordered by GRN date (FIFO)
            return items
                .Where(i => i.ItemCode == itemCode && i.RemainingQty > 0 && i.Status != "Consumed")
                .OrderBy(i => i.GRNDate)  // FIFO - oldest first
                .ThenBy(i => i.Id)
                .Select(i => new
                {
                    Id = i.Id.ToString(),
                    GRNId = i.GRNId.ToString(),
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    BatchNo = i.BatchNo,
                    RemainingQty = i.RemainingQty,
                    UOM = i.UOM,
                    RollWidth = i.RollWidth,
                    RollGSM = i.RollGSM,
                    GRNDate = i.GRNDate,
                    ExpiryDate = i.ExpiryDate,
                    Status = i.Status
                });
        }

        public async Task<IEnumerable<object>> GetLowStockAsync(decimal threshold)
        {
            var items = await _repository.GetAllItemsAsync();

            // Items with remaining qty < threshold and not consumed
            return items
                .Where(i => i.RemainingQty > 0 && i.RemainingQty < threshold && i.Status != "Consumed")
                .Select(i => new
                {
                    Id = i.Id.ToString(),
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    BatchNo = i.BatchNo,
                    ReceivedQty = i.ReceivedQty,
                    RemainingQty = i.RemainingQty,
                    UOM = i.UOM,
                    StockPercentage = i.ReceivedQty > 0 && i.RemainingQty.HasValue ? Math.Round(((decimal)i.RemainingQty / i.ReceivedQty) * 100, 2) : 0,
                    Status = i.Status
                });
        }

        public async Task<IEnumerable<object>> GetExpiringSoonAsync(int days)
        {
            var items = await _repository.GetAllItemsAsync();
            var today = DateTime.Today;
            var futureDate = today.AddDays(days);

            // Items expiring within specified days and still in stock
            return items
                .Where(i => i.ExpiryDate.HasValue
                    && i.ExpiryDate.Value.Date >= today
                    && i.ExpiryDate.Value.Date <= futureDate
                    && i.RemainingQty > 0
                    && i.Status != "Consumed")
                .OrderBy(i => i.ExpiryDate)
                .Select(i => new
                {
                    Id = i.Id.ToString(),
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    BatchNo = i.BatchNo,
                    RemainingQty = i.RemainingQty,
                    UOM = i.UOM,
                    ExpiryDate = i.ExpiryDate,
                    DaysToExpiry = (i.ExpiryDate.Value.Date - today).Days,
                    Status = i.Status
                });
        }

        public async Task<IEnumerable<object>> GetStockSummaryAsync()
        {
            var items = await _repository.GetAllItemsAsync();

            // Group by item code and summarize
            return items
                .Where(i => i.Status != "Consumed")
                .GroupBy(i => new { i.ItemCode, i.ItemName, i.UOM })
                .Select(g => new
                {
                    ItemCode = g.Key.ItemCode,
                    ItemName = g.Key.ItemName,
                    UOM = g.Key.UOM,
                    TotalBatches = g.Count(),
                    TotalReceived = g.Sum(i => i.ReceivedQty),
                    TotalRemaining = g.Sum(i => i.RemainingQty),
                    TotalConsumed = g.Sum(i => i.ReceivedQty - (i.RemainingQty ?? 0)),
                    AvailableBatches = g.Count(i => i.Status == "Available"),
                    PartiallyIssuedBatches = g.Count(i => i.Status == "Partially Issued")
                })
                .OrderBy(s => s.ItemCode);
        }

        public async Task UpdateStockForSlittingAsync(SlittingStockUpdateRequest request)
        {
            var parentStockId = request.ParentStockId;
            var consumedKg = request.ConsumedKg;
            var consumedMtr = request.ConsumedMtr;
            
            // 1. Reduce parent roll stock
            var parentItem = await _repository.GetItemByIdAsync(int.Parse(parentStockId ?? "0"));
            if (parentItem == null)
                throw new Exception($"Parent stock item {parentStockId} not found");
            
            if (parentItem.RemainingQty < consumedKg)
                throw new Exception($"Insufficient stock. Available: {parentItem.RemainingQty}, Required: {consumedKg}");
            
            parentItem.RemainingQty -= consumedKg;
            if (parentItem.ReceivedRM.HasValue)
                parentItem.ReceivedRM -= consumedMtr;
            
            if (parentItem.RemainingQty <= 0)
                parentItem.Status = "Consumed";
            else
                parentItem.Status = "Partially Issued";
            
            await _repository.UpdateItemAsync(parentItem);
            
            // 2. Add child rolls to stock as new GRN items
            foreach (var child in request.ChildRolls)
            {
                var childRoll = new Milan.API.Models.Domain.GRNItem
                {
                    GRNId = parentItem.GRNId, // Link to parent GRN
                    POId = parentItem.POId,
                    POItemId = parentItem.POItemId,
                    ItemCode = child.ItemCode ?? "",
                    ItemName = child.ItemName ?? "",
                    PONumber = parentItem.PONumber,
                    PODate = parentItem.PODate,
                    GRNDate = DateTime.Now,
                    OrderedQty = 0,
                    UOM = child.Uom ?? "Kg",
                    ReceivedQty = child.WeightKg,
                    ReceivedRM = child.LengthMtr,
                    ReceivedSqMtr = (child.LengthMtr * child.Width) / 1000,
                    ReceivedKg = child.WeightKg,
                    RollWidth = child.Width,
                    RollGSM = child.Gsm,
                    BatchNo = child.BatchNo ?? "",
                    SupplierBatchNo = parentItem.SupplierBatchNo,
                    ExpiryDate = parentItem.ExpiryDate,
                    NoOfRolls = 1,
                    RejectedQty = 0,
                    AcceptedQty = child.WeightKg,
                    Remarks = $"Generated from slitting of {parentItem.BatchNo}",
                    RemainingQty = child.WeightKg,
                    Status = "Available"
                };
                
                await _repository.AddItemAsync(childRoll);
            }
        }
    }
}
