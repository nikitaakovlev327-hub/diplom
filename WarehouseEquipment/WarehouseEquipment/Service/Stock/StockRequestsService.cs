using Domain.Departments;
using Domain.Equipment;
using Domain.Services.Departments;
using Domain.Services.Equipment;
using Domain.Services.Stock;
using Domain.Services.Users;
using Domain.Services.Warehouses;
using Domain.Stock;
using Domain.Warehouses;
using Tools;

namespace Service.Stock;

public class StockRequestsService : IStockRequestsService
{
    private readonly IStockRequestsRepository _stockRequestsRepository;
    private readonly IDepartmentsRepository _departmentsRepository;
    private readonly IWarehousesRepository _warehousesRepository;
    private readonly IEquipmentItemsRepository _equipmentItemsRepository;
    private readonly IStockOperationsRepository _stockOperationsRepository;
    private readonly ICurrentUserService _currentUserService;

    public StockRequestsService(
        IStockRequestsRepository stockRequestsRepository,
        IDepartmentsRepository departmentsRepository,
        IWarehousesRepository warehousesRepository,
        IEquipmentItemsRepository equipmentItemsRepository,
        IStockOperationsRepository stockOperationsRepository,
        ICurrentUserService currentUserService)
    {
        _stockRequestsRepository = stockRequestsRepository;
        _departmentsRepository = departmentsRepository;
        _warehousesRepository = warehousesRepository;
        _equipmentItemsRepository = equipmentItemsRepository;
        _stockOperationsRepository = stockOperationsRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<StockRequest>>> GetAllAsync()
    {
        List<StockRequest> requests = await _stockRequestsRepository.GetAllAsync();
        return Result<List<StockRequest>>.Success(requests);
    }

    public async Task<Result<List<Department>>> GetDepartmentsAsync()
    {
        List<Department> departments = await _departmentsRepository.GetAllAsync();
        return Result<List<Department>>.Success(departments);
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

    public async Task<Result> CreateAsync(StockRequestBlank blank)
    {
        if (_currentUserService.User is null)
            return Result.Failure("Пользователь не авторизован.");

        if (blank.DepartmentId == Guid.Empty)
            return Result.Failure("Выберите подразделение.");

        if (blank.WarehouseId == Guid.Empty)
            return Result.Failure("Выберите склад.");

        if (blank.EquipmentItemId == Guid.Empty)
            return Result.Failure("Выберите оборудование.");

        if (blank.Quantity <= 0)
            return Result.Failure("Количество должно быть больше нуля.");

        string requestNumber = $"REQ-{DateTime.Now:yyyyMMdd-HHmmssfff}";

        await _stockRequestsRepository.CreateAsync(
            blank,
            _currentUserService.User.Id,
            requestNumber);

        return Result.Success();
    }

    public async Task<Result> ApproveAsync(Guid requestId)
    {
        StockRequest? request = await _stockRequestsRepository.GetByIdAsync(requestId);

        if (request is null)
            return Result.Failure("Заявка не найдена.");

        if (request.StatusType != StockRequestStatusType.Sent)
            return Result.Failure("Одобрить можно только отправленную заявку.");

        await _stockRequestsRepository.UpdateStatusAsync(
            requestId,
            StockRequestStatusType.Approved);

        return Result.Success();
    }

    public async Task<Result> RejectAsync(Guid requestId, string? rejectReason)
    {
        StockRequest? request = await _stockRequestsRepository.GetByIdAsync(requestId);

        if (request is null)
            return Result.Failure("Заявка не найдена.");

        if (request.StatusType is StockRequestStatusType.Completed or StockRequestStatusType.Cancelled)
            return Result.Failure("Эту заявку уже нельзя отклонить.");

        if (string.IsNullOrWhiteSpace(rejectReason))
            return Result.Failure("Укажите причину отклонения.");

        await _stockRequestsRepository.UpdateStatusAsync(
            requestId,
            StockRequestStatusType.Rejected,
            rejectReason);

        return Result.Success();
    }

    public async Task<Result> CancelAsync(Guid requestId)
    {
        StockRequest? request = await _stockRequestsRepository.GetByIdAsync(requestId);

        if (request is null)
            return Result.Failure("Заявка не найдена.");

        if (request.StatusType == StockRequestStatusType.Completed)
            return Result.Failure("Выполненную заявку нельзя отменить.");

        await _stockRequestsRepository.UpdateStatusAsync(
            requestId,
            StockRequestStatusType.Cancelled);

        return Result.Success();
    }

    public async Task<Result> CompleteAsync(Guid requestId)
    {
        if (_currentUserService.User is null)
            return Result.Failure("Пользователь не авторизован.");

        StockRequest? request = await _stockRequestsRepository.GetByIdAsync(requestId);

        if (request is null)
            return Result.Failure("Заявка не найдена.");

        if (request.StatusType != StockRequestStatusType.Approved)
            return Result.Failure("Выполнить можно только одобренную заявку.");

        if (request.WarehouseId is null || request.WarehouseId == Guid.Empty)
            return Result.Failure("У заявки не указан склад.");

        List<StockRequestItem> items = await _stockRequestsRepository.GetItemsAsync(requestId);

        if (items.Count == 0)
            return Result.Failure("В заявке нет позиций.");

        foreach (StockRequestItem item in items)
        {
            decimal currentQuantity = await _stockOperationsRepository.GetBalanceQuantityAsync(
                request.WarehouseId.Value,
                item.EquipmentItemId);

            if (currentQuantity < item.Quantity)
                return Result.Failure($"Недостаточно товара \"{item.EquipmentItemName}\". Доступно: {currentQuantity}");
        }

        foreach (StockRequestItem item in items)
        {
            StockOperationBlank operationBlank = new()
            {
                OperationType = StockOperationType.Outcome,
                FromWarehouseId = request.WarehouseId,
                ToWarehouseId = null,
                SupplierId = null,
                StockRequestId = request.Id,
                EquipmentItemId = item.EquipmentItemId,
                Quantity = item.Quantity,
                Price = 0,
                Comment = $"Выполнение заявки {request.RequestNumber}",
                OperationDate = DateTime.Now
            };

            string operationNumber = $"REQ-OUT-{DateTime.Now:yyyyMMdd-HHmmssfff}";

            await _stockOperationsRepository.CreateAsync(
                operationBlank,
                _currentUserService.User.Id,
                operationNumber);
        }

        await _stockRequestsRepository.UpdateStatusAsync(
            requestId,
            StockRequestStatusType.Completed);

        return Result.Success();
    }
}
