using Milan.API.Models.DTOs;

namespace Milan.API.Services
{
    public interface IGRNService
    {
        Task<IEnumerable<GRNDto>> GetAllAsync();
        Task<GRNDto?> GetByIdAsync(int id);
        Task<GRNDto> CreateAsync(CreateGRNDto dto);
        Task<bool> UpdateAsync(UpdateGRNDto dto);
        Task<bool> DeleteAsync(int id);

        // Helper methods matching frontend service
        Task<IEnumerable<GRNItemWithContextDto>> GetAllItemsAsync();
        Task<GRNItemWithGRNIdDto?> GetItemByBatchAsync(string batchNo);
        Task<bool> UpdateStockAsync(UpdateStockDto dto);
        Task<bool> RestoreStockAsync(RestoreStockDto dto);
    }
}
