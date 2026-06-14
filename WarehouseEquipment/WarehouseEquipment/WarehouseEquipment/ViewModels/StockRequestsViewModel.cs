using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Departments;
using Domain.Equipment;
using Domain.Services.Stock;
using Domain.Services.Users;
using Domain.Stock;
using Domain.Users;
using Domain.Warehouses;
using System.Collections.ObjectModel;
using System.Xml.Linq;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class StockRequestsViewModel : ObservableObject
{
    private readonly IStockRequestsService _stockRequestsService;
    private readonly ICurrentUserService _currentUserService;

    [ObservableProperty]
    private bool canApproveRequests;

    [ObservableProperty]
    private bool canRejectRequests;

    [ObservableProperty]
    private bool canCompleteRequests;

    [ObservableProperty]
    private bool canCancelRequests;

    [ObservableProperty]
    private bool canCreateRequests;

    [ObservableProperty]
    private ObservableCollection<StockRequest> stockRequests = new();

    [ObservableProperty]
    private ObservableCollection<Department> departments = new();

    [ObservableProperty]
    private ObservableCollection<Warehouse> warehouses = new();

    [ObservableProperty]
    private ObservableCollection<EquipmentItem> equipmentItems = new();

    [ObservableProperty]
    private StockRequest? selectedStockRequest;

    [ObservableProperty]
    private Department? selectedDepartment;

    [ObservableProperty]
    private Warehouse? selectedWarehouse;

    [ObservableProperty]
    private EquipmentItem? selectedEquipmentItem;

    [ObservableProperty]
    private decimal quantity = 1;

    [ObservableProperty]
    private string? comment;

    [ObservableProperty]
    private string? itemComment;

    [ObservableProperty]
    private string? rejectReason;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public StockRequestsViewModel(
        IStockRequestsService stockRequestsService,
        ICurrentUserService currentUserService)
    {
        _stockRequestsService = stockRequestsService;
        _currentUserService = currentUserService;

        ApplyPermissions();
    }

    private void ApplyPermissions()
    {
        UserRoleType? role = _currentUserService.User?.RoleType;

        CanCreateRequests = true;

        CanApproveRequests = role is UserRoleType.Administrator
            or UserRoleType.Director
            or UserRoleType.DeputyDirector;

        CanRejectRequests = role is UserRoleType.Administrator
            or UserRoleType.Director
            or UserRoleType.DeputyDirector;

        CanCompleteRequests = role is UserRoleType.Administrator
            or UserRoleType.Director
            or UserRoleType.WarehouseWorker;

        CanCancelRequests = role is UserRoleType.Administrator
            or UserRoleType.Director
            or UserRoleType.DeputyDirector
            or UserRoleType.WarehouseWorker;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Result<List<Department>> departmentsResult = await _stockRequestsService.GetDepartmentsAsync();

            if (!departmentsResult.IsSuccess || departmentsResult.Value is null)
            {
                ErrorMessage = departmentsResult.Error;
                return;
            }

            Departments = new ObservableCollection<Department>(departmentsResult.Value);

            Result<List<Warehouse>> warehousesResult = await _stockRequestsService.GetWarehousesAsync();

            if (!warehousesResult.IsSuccess || warehousesResult.Value is null)
            {
                ErrorMessage = warehousesResult.Error;
                return;
            }

            Warehouses = new ObservableCollection<Warehouse>(warehousesResult.Value);

            Result<List<EquipmentItem>> equipmentResult = await _stockRequestsService.GetEquipmentItemsAsync();

            if (!equipmentResult.IsSuccess || equipmentResult.Value is null)
            {
                ErrorMessage = equipmentResult.Error;
                return;
            }

            EquipmentItems = new ObservableCollection<EquipmentItem>(equipmentResult.Value);

            Result<List<StockRequest>> requestsResult = await _stockRequestsService.GetAllAsync();

            if (!requestsResult.IsSuccess || requestsResult.Value is null)
            {
                ErrorMessage = requestsResult.Error;
                return;
            }

            StockRequests = new ObservableCollection<StockRequest>(requestsResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectStockRequest(StockRequest request)
    {
        SelectedStockRequest = request;

        SelectedDepartment = Departments.FirstOrDefault(x => x.Id == request.DepartmentId);
        SelectedWarehouse = Warehouses.FirstOrDefault(x => x.Id == request.WarehouseId);

        Comment = request.Comment;
        RejectReason = request.RejectReason;

        ErrorMessage = null;
    }

    [RelayCommand]
    public async Task CreateAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            StockRequestBlank blank = new()
            {
                DepartmentId = SelectedDepartment?.Id ?? Guid.Empty,
                WarehouseId = SelectedWarehouse?.Id ?? Guid.Empty,
                EquipmentItemId = SelectedEquipmentItem?.Id ?? Guid.Empty,
                Quantity = Quantity,
                Comment = Comment,
                ItemComment = ItemComment
            };

            Result result = await _stockRequestsService.CreateAsync(blank);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearForm();
            await LoadAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task ApproveAsync()
    {
        if (SelectedStockRequest is null)
        {
            ErrorMessage = "Заявка не выбрана.";
            return;
        }

        Result result = await _stockRequestsService.ApproveAsync(SelectedStockRequest.Id);

        if (!result.IsSuccess)
        {
            ErrorMessage = result.Error;
            return;
        }

        await LoadAsync();
    }

    [RelayCommand]
    public async Task RejectAsync()
    {
        if (SelectedStockRequest is null)
        {
            ErrorMessage = "Заявка не выбрана.";
            return;
        }

        Result result = await _stockRequestsService.RejectAsync(
            SelectedStockRequest.Id,
            RejectReason);

        if (!result.IsSuccess)
        {
            ErrorMessage = result.Error;
            return;
        }

        ClearForm();
        await LoadAsync();
    }

    [RelayCommand]
    public async Task CancelAsync()
    {
        if (SelectedStockRequest is null)
        {
            ErrorMessage = "Заявка не выбрана.";
            return;
        }

        Result result = await _stockRequestsService.CancelAsync(SelectedStockRequest.Id);

        if (!result.IsSuccess)
        {
            ErrorMessage = result.Error;
            return;
        }

        ClearForm();
        await LoadAsync();
    }

    [RelayCommand]
    public async Task CompleteAsync()
    {
        if (SelectedStockRequest is null)
        {
            ErrorMessage = "Заявка не выбрана.";
            return;
        }

        Result result = await _stockRequestsService.CompleteAsync(SelectedStockRequest.Id);

        if (!result.IsSuccess)
        {
            ErrorMessage = result.Error;
            return;
        }

        ClearForm();
        await LoadAsync();
    }

    [RelayCommand]
    public void ClearForm()
    {
        SelectedStockRequest = null;

        SelectedDepartment = null;
        SelectedWarehouse = null;
        SelectedEquipmentItem = null;

        Quantity = 1;
        Comment = null;
        ItemComment = null;
        RejectReason = null;

        ErrorMessage = null;
    }
}
