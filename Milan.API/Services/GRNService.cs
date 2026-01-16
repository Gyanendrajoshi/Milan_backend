using Milan.API.Models.Domain;
using Milan.API.Models.DTOs;
using Milan.API.Repositories;

namespace Milan.API.Services
{
    public class GRNService : IGRNService
    {
        private readonly IGRNRepository _repository;

        public GRNService(IGRNRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<GRNDto>> GetAllAsync()
        {
            var grns = await _repository.GetAllAsync();
            return grns.Select(MapToDto);
        }

        public async Task<GRNDto?> GetByIdAsync(int id)
        {
            var grn = await _repository.GetByIdAsync(id);
            return grn != null ? MapToDto(grn) : null;
        }

        public async Task<GRNDto> CreateAsync(CreateGRNDto dto)
        {
            var grn = new GRN
            {
                GRNNumber = dto.GRNNumber ?? string.Empty, // Will be auto-generated if empty
                GRNDate = dto.GRNDate,
                SupplierId = dto.SupplierId,
                SupplierName = dto.SupplierName,
                SupplierChallanNo = dto.SupplierChallanNo,
                ChallanDate = dto.ChallanDate,
                VehicleNo = dto.VehicleNo,
                QCReferenceNo = dto.QCReferenceNo,
                ReceivedBy = dto.ReceivedBy,
                Remarks = dto.Remarks,
                Status = dto.Status,
                Items = dto.Items.Select(i => new GRNItem
                {
                    POId = i.POId,
                    POItemId = i.POItemId,
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    PONumber = i.PONumber,
                    PODate = i.PODate,
                    OrderedQty = i.OrderedQty,
                    UOM = i.UOM,
                    ReceivedQty = i.ReceivedQty,
                    ReceivedRM = i.ReceivedRM,
                    ReceivedSqMtr = i.ReceivedSqMtr,
                    ReceivedKg = i.ReceivedKg,
                    RollWidth = i.RollWidth,
                    RollGSM = i.RollGSM,
                    BatchNo = i.BatchNo,
                    SupplierBatchNo = i.SupplierBatchNo,
                    ExpiryDate = i.ExpiryDate,
                    NoOfRolls = i.NoOfRolls,
                    RejectedQty = i.RejectedQty,
                    AcceptedQty = i.AcceptedQty,
                    Remarks = i.Remarks
                }).ToList()
            };

            var id = await _repository.CreateAsync(grn);
            var created = await _repository.GetByIdAsync(id);

            return created != null ? MapToDto(created) : throw new Exception("Failed to create GRN");
        }

        public async Task<bool> UpdateAsync(UpdateGRNDto dto)
        {
            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing == null) return false;

            existing.GRNDate = dto.GRNDate;
            existing.SupplierId = dto.SupplierId;
            existing.SupplierName = dto.SupplierName;
            existing.SupplierChallanNo = dto.SupplierChallanNo;
            existing.ChallanDate = dto.ChallanDate;
            existing.VehicleNo = dto.VehicleNo;
            existing.QCReferenceNo = dto.QCReferenceNo;
            existing.ReceivedBy = dto.ReceivedBy;
            existing.Remarks = dto.Remarks;
            existing.Status = dto.Status;
            existing.Items = dto.Items.Select(i => new GRNItem
            {
                Id = i.Id,
                POId = i.POId,
                POItemId = i.POItemId,
                ItemCode = i.ItemCode,
                ItemName = i.ItemName,
                PONumber = i.PONumber,
                PODate = i.PODate,
                OrderedQty = i.OrderedQty,
                UOM = i.UOM,
                ReceivedQty = i.ReceivedQty,
                ReceivedRM = i.ReceivedRM,
                ReceivedSqMtr = i.ReceivedSqMtr,
                ReceivedKg = i.ReceivedKg,
                RollWidth = i.RollWidth,
                RollGSM = i.RollGSM,
                BatchNo = i.BatchNo,
                SupplierBatchNo = i.SupplierBatchNo,
                ExpiryDate = i.ExpiryDate,
                NoOfRolls = i.NoOfRolls,
                RejectedQty = i.RejectedQty,
                AcceptedQty = i.AcceptedQty,
                Remarks = i.Remarks,
                RemainingQty = i.RemainingQty,
                Status = i.Status
            }).ToList();

            return await _repository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<GRNItemWithContextDto>> GetAllItemsAsync()
        {
            var items = await _repository.GetAllItemsAsync();
            var grns = await _repository.GetAllAsync();

            var result = new List<GRNItemWithContextDto>();

            foreach (var item in items)
            {
                var grn = grns.FirstOrDefault(g => g.Id == item.GRNId);
                if (grn != null)
                {
                    result.Add(new GRNItemWithContextDto
                    {
                        Id = item.Id,
                        POId = item.POId,
                        POItemId = item.POItemId,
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
                        Status = item.Status,
                        GRNDate = grn.GRNDate,
                        SupplierName = grn.SupplierName
                    });
                }
            }

            return result;
        }

        public async Task<GRNItemWithGRNIdDto?> GetItemByBatchAsync(string batchNo)
        {
            var item = await _repository.GetItemByBatchAsync(batchNo);
            if (item == null) return null;

            return new GRNItemWithGRNIdDto
            {
                Id = item.Id,
                GRNId = item.GRNId,
                POId = item.POId,
                POItemId = item.POItemId,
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

        public async Task<bool> UpdateStockAsync(UpdateStockDto dto)
        {
            return await _repository.UpdateStockAsync(dto.GRNId, dto.ItemId, dto.QtyDeducted);
        }

        public async Task<bool> RestoreStockAsync(RestoreStockDto dto)
        {
            return await _repository.RestoreStockAsync(dto.ItemId, dto.QtyRestored);
        }

        private static GRNDto MapToDto(GRN grn)
        {
            return new GRNDto
            {
                Id = grn.Id,
                GRNNumber = grn.GRNNumber,
                GRNDate = grn.GRNDate,
                SupplierId = grn.SupplierId,
                SupplierName = grn.SupplierName,
                SupplierChallanNo = grn.SupplierChallanNo,
                ChallanDate = grn.ChallanDate,
                VehicleNo = grn.VehicleNo,
                QCReferenceNo = grn.QCReferenceNo,
                ReceivedBy = grn.ReceivedBy,
                Remarks = grn.Remarks,
                Status = grn.Status,
                CreatedAt = grn.CreatedAt,
                UpdatedAt = grn.UpdatedAt,
                Items = grn.Items.Select(i => new GRNItemDto
                {
                    Id = i.Id,
                    POId = i.POId,
                    POItemId = i.POItemId,
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    PONumber = i.PONumber,
                    PODate = i.PODate,
                    OrderedQty = i.OrderedQty,
                    UOM = i.UOM,
                    ReceivedQty = i.ReceivedQty,
                    ReceivedRM = i.ReceivedRM,
                    ReceivedSqMtr = i.ReceivedSqMtr,
                    ReceivedKg = i.ReceivedKg,
                    RollWidth = i.RollWidth,
                    RollGSM = i.RollGSM,
                    BatchNo = i.BatchNo,
                    SupplierBatchNo = i.SupplierBatchNo,
                    ExpiryDate = i.ExpiryDate,
                    NoOfRolls = i.NoOfRolls,
                    RejectedQty = i.RejectedQty,
                    AcceptedQty = i.AcceptedQty,
                    Remarks = i.Remarks,
                    RemainingQty = i.RemainingQty,
                    Status = i.Status
                }).ToList()
            };
        }
    }
}
