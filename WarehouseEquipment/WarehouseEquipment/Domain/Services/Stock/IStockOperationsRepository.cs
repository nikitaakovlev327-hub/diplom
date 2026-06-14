using Domain.Stock;

namespace Domain.Services.Stock;

public interface IStockOperationsRepository
{
    Task<List<StockOperation>> GetAllAsync();

    Task<decimal> GetBalanceQuantityAsync(Guid warehouseId, Guid equipmentItemId);

    Task<Guid> CreateAsync(
        StockOperationBlank blank,
        Guid userId,
        string operationNumber);
}
