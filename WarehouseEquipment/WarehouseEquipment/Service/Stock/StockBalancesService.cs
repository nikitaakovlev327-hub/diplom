using Domain.Equipment;
using Domain.Services.Equipment;
using Domain.Services.Stock;
using Domain.Services.Warehouses;
using Domain.Stock;
using Domain.Warehouses;
using Tools;

namespace Service.Stock;

public class StockBalancesService : IStockBalancesService
{
    private readonly IStockBalancesRepository _stockBalancesRepository;
    private readonly IWarehousesRepository _warehousesRepository;
    private readonly IEquipmentItemsRepository _equipmentItemsRepository;

    public StockBalancesService(
        IStockBalancesRepository stockBalancesRepository,
        IWarehousesRepository warehousesRepository,
        IEquipmentItemsRepository equipmentItemsRepository)
    {
        _stockBalancesRepository = stockBalancesRepository;
        _warehousesRepository = warehousesRepository;
        _equipmentItemsRepository = equipmentItemsRepository;
    }

    public async Task<Result<List<StockBalance>>> GetAllAsync()
    {
        List<StockBalance> balances = await _stockBalancesRepository.GetAllAsync();
        return Result<List<StockBalance>>.Success(balances);
    }

    public async Task<Result<List<Warehouse>>> GetWarehousesAsync()
    {
        List<Warehouse> warehouses = await _warehousesRepository.GetAllAsync();
        return Result<List<Warehouse>>.Success(warehouses);
    }

    public async Task<Result<List<EquipmentItem>>> GetEquipmentItemsAsync()
    {
        List<EquipmentItem> items = await _equipmentItemsRepository.GetAllAsync();
        return Result<List<EquipmentItem>>.Success(items);
    }

    public async Task<Result> SaveAsync(StockBalanceBlank blank)
    {
        if (blank.WarehouseId == Guid.Empty)
            return Result.Failure("Выберите склад.");

        if (blank.EquipmentItemId == Guid.Empty)
            return Result.Failure("Выберите оборудование.");

        if (blank.Quantity < 0)
            return Result.Failure("Количество не может быть меньше нуля.");

        await _stockBalancesRepository.CreateOrUpdateAsync(blank);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure("Остаток не выбран.");

        await _stockBalancesRepository.SoftDeleteAsync(id);

        return Result.Success();
    }
}
