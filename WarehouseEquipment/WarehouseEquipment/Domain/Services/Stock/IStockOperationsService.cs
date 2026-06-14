using Domain.Equipment;
using Domain.Stock;
using Domain.Suppliers;
using Domain.Warehouses;
using Tools;

namespace Domain.Services.Stock;

public interface IStockOperationsService
{
    Task<Result<List<StockOperation>>> GetAllAsync();

    Task<Result<List<Warehouse>>> GetWarehousesAsync();

    Task<Result<List<EquipmentItem>>> GetEquipmentItemsAsync();

    Task<Result<List<Supplier>>> GetSuppliersAsync();

    Task<Result> CreateAsync(StockOperationBlank blank);
}
