using Domain.Equipment;
using Domain.Services.Equipment;
using Domain.Services.Stock;
using Domain.Services.Suppliers;
using Domain.Services.Users;
using Domain.Services.Warehouses;
using Domain.Stock;
using Domain.Suppliers;
using Domain.Warehouses;
using Tools;

namespace Service.Stock;

public class StockOperationsService : IStockOperationsService
{
    private readonly IStockOperationsRepository _stockOperationsRepository;
    private readonly IWarehousesRepository _warehousesRepository;
    private readonly IEquipmentItemsRepository _equipmentItemsRepository;
    private readonly ISuppliersRepository _suppliersRepository;
    private readonly ICurrentUserService _currentUserService;

    public StockOperationsService(
        IStockOperationsRepository stockOperationsRepository,
        IWarehousesRepository warehousesRepository,
        IEquipmentItemsRepository equipmentItemsRepository,
        ISuppliersRepository suppliersRepository,
        ICurrentUserService currentUserService)
    {
        _stockOperationsRepository = stockOperationsRepository;
        _warehousesRepository = warehousesRepository;
        _equipmentItemsRepository = equipmentItemsRepository;
        _suppliersRepository = suppliersRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<StockOperation>>> GetAllAsync()
    {
        List<StockOperation> operations = await _stockOperationsRepository.GetAllAsync();
        return Result<List<StockOperation>>.Success(operations);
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

    public async Task<Result<List<Supplier>>> GetSuppliersAsync()
    {
        List<Supplier> suppliers = await _suppliersRepository.GetAllAsync();
        return Result<List<Supplier>>.Success(suppliers);
    }

    public async Task<Result> CreateAsync(StockOperationBlank blank)
    {
        if (_currentUserService.User is null)
            return Result.Failure("Пользователь не авторизован.");

        if (blank.EquipmentItemId == Guid.Empty)
            return Result.Failure("Выберите оборудование.");

        if (blank.Quantity <= 0)
            return Result.Failure("Количество должно быть больше нуля.");

        if (blank.Price < 0)
            return Result.Failure("Цена не может быть меньше нуля.");

        Result validationResult = await ValidateByOperationTypeAsync(blank);

        if (!validationResult.IsSuccess)
            return validationResult;

        string operationNumber = CreateOperationNumber(blank.OperationType);

        await _stockOperationsRepository.CreateAsync(
            blank,
            _currentUserService.User.Id,
            operationNumber);

        return Result.Success();
    }

    private async Task<Result> ValidateByOperationTypeAsync(StockOperationBlank blank)
    {
        switch (blank.OperationType)
        {
            case StockOperationType.Income:
                if (blank.ToWarehouseId is null || blank.ToWarehouseId == Guid.Empty)
                    return Result.Failure("Для прихода выберите склад получатель.");

                if (blank.SupplierId is null || blank.SupplierId == Guid.Empty)
                    return Result.Failure("Для прихода выберите поставщика.");

                return Result.Success();

            case StockOperationType.Outcome:
            case StockOperationType.WriteOff:
            case StockOperationType.Sale:
                if (blank.FromWarehouseId is null || blank.FromWarehouseId == Guid.Empty)
                    return Result.Failure("Выберите склад списания.");

                return await ValidateEnoughBalanceAsync(
                    blank.FromWarehouseId.Value,
                    blank.EquipmentItemId,
                    blank.Quantity);

            case StockOperationType.Transfer:
                if (blank.FromWarehouseId is null || blank.FromWarehouseId == Guid.Empty)
                    return Result.Failure("Выберите склад отправитель.");

                if (blank.ToWarehouseId is null || blank.ToWarehouseId == Guid.Empty)
                    return Result.Failure("Выберите склад получатель.");

                if (blank.FromWarehouseId == blank.ToWarehouseId)
                    return Result.Failure("Склад отправитель и склад получатель не должны совпадать.");

                return await ValidateEnoughBalanceAsync(
                    blank.FromWarehouseId.Value,
                    blank.EquipmentItemId,
                    blank.Quantity);

            case StockOperationType.Inventory:
                if (blank.ToWarehouseId is null || blank.ToWarehouseId == Guid.Empty)
                    return Result.Failure("Для инвентаризации выберите склад.");

                return Result.Success();

            default:
                return Result.Failure("Неизвестный тип операции.");
        }
    }

    private async Task<Result> ValidateEnoughBalanceAsync(
        Guid warehouseId,
        Guid equipmentItemId,
        decimal quantity)
    {
        decimal currentQuantity = await _stockOperationsRepository.GetBalanceQuantityAsync(
            warehouseId,
            equipmentItemId);

        if (currentQuantity < quantity)
            return Result.Failure($"Недостаточно товара на складе. Доступно: {currentQuantity}");

        return Result.Success();
    }

    private static string CreateOperationNumber(StockOperationType operationType)
    {
        string prefix = operationType switch
        {
            StockOperationType.Income => "IN",
            StockOperationType.Outcome => "OUT",
            StockOperationType.Transfer => "TR",
            StockOperationType.WriteOff => "WO",
            StockOperationType.Inventory => "INV",
            StockOperationType.Sale => "SALE",
            _ => "OP"
        };

        return $"{prefix}-{DateTime.Now:yyyyMMdd-HHmmssfff}";
    }
}
