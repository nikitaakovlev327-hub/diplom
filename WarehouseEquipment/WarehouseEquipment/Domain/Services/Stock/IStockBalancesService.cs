using Domain.Equipment;
using Domain.Stock;
using Domain.Warehouses;
using Tools;

namespace Domain.Services.Stock;

public interface IStockBalancesService
{
    Task<Result<List<StockBalance>>> GetAllAsync();

    Task<Result<List<Warehouse>>> GetWarehousesAsync();

    Task<Result<List<EquipmentItem>>> GetEquipmentItemsAsync();

    Task<Result> SaveAsync(StockBalanceBlank blank);

    Task<Result> DeleteAsync(Guid id);
}
