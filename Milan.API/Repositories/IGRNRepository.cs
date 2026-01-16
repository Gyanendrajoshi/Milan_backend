using Milan.API.Models.Domain;

namespace Milan.API.Repositories
{
    public interface IGRNRepository
    {
        Task<IEnumerable<GRN>> GetAllAsync();
        Task<GRN?> GetByIdAsync(int id);
        Task<int> CreateAsync(GRN grn);
        Task<bool> UpdateAsync(GRN grn);
        Task<bool> DeleteAsync(int id);

        // Helper methods matching frontend storage
        Task<IEnumerable<GRNItem>> GetAllItemsAsync();
        Task<GRNItem?> GetItemByBatchAsync(string batchNo);
        Task<bool> UpdateStockAsync(int grnId, int itemId, decimal qtyDeducted);
        Task<bool> RestoreStockAsync(int itemId, decimal qtyRestored);
        Task<string> GenerateGRNNumberAsync();
        Task<bool> AddItemAsync(GRNItem item);
        Task<GRNItem?> GetItemByIdAsync(int id);
        Task<bool> UpdateItemAsync(GRNItem item);
    }
}
