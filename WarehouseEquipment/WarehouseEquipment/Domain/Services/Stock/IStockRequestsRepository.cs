using Domain.Stock;

namespace Domain.Services.Stock;

public interface IStockRequestsRepository
{
    Task<List<StockRequest>> GetAllAsync();

    Task<StockRequest?> GetByIdAsync(Guid id);

    Task<List<StockRequestItem>> GetItemsAsync(Guid requestId);

    Task<Guid> CreateAsync(
        StockRequestBlank blank,
        Guid userId,
        string requestNumber);

    Task UpdateStatusAsync(
        Guid requestId,
        StockRequestStatusType statusType,
        string? rejectReason = null);
}
