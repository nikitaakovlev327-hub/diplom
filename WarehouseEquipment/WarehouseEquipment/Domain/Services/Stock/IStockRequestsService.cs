using Domain.Departments;
using Domain.Equipment;
using Domain.Stock;
using Domain.Warehouses;
using Tools;

namespace Domain.Services.Stock;

public interface IStockRequestsService
{
    Task<Result<List<StockRequest>>> GetAllAsync();

    Task<Result<List<Department>>> GetDepartmentsAsync();

    Task<Result<List<Warehouse>>> GetWarehousesAsync();

    Task<Result<List<EquipmentItem>>> GetEquipmentItemsAsync();

    Task<Result> CreateAsync(StockRequestBlank blank);

    Task<Result> ApproveAsync(Guid requestId);

    Task<Result> RejectAsync(Guid requestId, string? rejectReason);

    Task<Result> CancelAsync(Guid requestId);

    Task<Result> CompleteAsync(Guid requestId);
}
