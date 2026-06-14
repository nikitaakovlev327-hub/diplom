using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Equipment;
using Domain.Services.Stock;
using Domain.Stock;
using Domain.Suppliers;
using Domain.Warehouses;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Xml.Linq;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class StockOperationsViewModel : ObservableObject
{
    private readonly IStockOperationsService _stockOperationsService;

    [ObservableProperty]
    private ObservableCollection<StockOperation> stockOperations = new();

    [ObservableProperty]
    private ObservableCollection<Warehouse> warehouses = new();

    [ObservableProperty]
    private ObservableCollection<EquipmentItem> equipmentItems = new();

    [ObservableProperty]
    private ObservableCollection<Supplier> suppliers = new();

    [ObservableProperty]
    private ObservableCollection<StockOperationTypeOption> operationTypes = new();

    [ObservableProperty]
    private StockOperation? selectedStockOperation;

    [ObservableProperty]
    private StockOperationTypeOption? selectedOperationType;

    [ObservableProperty]
    private Warehouse? selectedFromWarehouse;

    [ObservableProperty]
    private Warehouse? selectedToWarehouse;

    [ObservableProperty]
    private Supplier? selectedSupplier;

    [ObservableProperty]
    private EquipmentItem? selectedEquipmentItem;

    [ObservableProperty]
    private decimal quantity = 1;

    [ObservableProperty]
    private decimal price;

    [ObservableProperty]
    private string? comment;

    [ObservableProperty]
    private DateTime operationDate = DateTime.Now;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public StockOperationsViewModel(IStockOperationsService stockOperationsService)
    {
        _stockOperationsService = stockOperationsService;

        OperationTypes =
        [
            new StockOperationTypeOption { Value = StockOperationType.Income, Name = "Приход" },
            new StockOperationTypeOption { Value = StockOperationType.Outcome, Name = "Расход / выдача" },
            new StockOperationTypeOption { Value = StockOperationType.Transfer, Name = "Перемещение" },
            new StockOperationTypeOption { Value = StockOperationType.WriteOff, Name = "Списание" },
            new StockOperationTypeOption { Value = StockOperationType.Inventory, Name = "Инвентаризация" },
            new StockOperationTypeOption { Value = StockOperationType.Sale, Name = "Продажа" }
        ];

        SelectedOperationType = OperationTypes.FirstOrDefault(x => x.Value == StockOperationType.Income);
    }

    partial void OnSelectedEquipmentItemChanged(EquipmentItem? value)
    {
        if (value is not null && Price <= 0)
            Price = value.Price;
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
            Result<List<Warehouse>> warehousesResult = await _stockOperationsService.GetWarehousesAsync();

            if (!warehousesResult.IsSuccess || warehousesResult.Value is null)
            {
                ErrorMessage = warehousesResult.Error;
                return;
            }

            Warehouses = new ObservableCollection<Warehouse>(warehousesResult.Value);

            Result<List<EquipmentItem>> equipmentResult = await _stockOperationsService.GetEquipmentItemsAsync();

            if (!equipmentResult.IsSuccess || equipmentResult.Value is null)
            {
                ErrorMessage = equipmentResult.Error;
                return;
            }

            EquipmentItems = new ObservableCollection<EquipmentItem>(equipmentResult.Value);

            Result<List<Supplier>> suppliersResult = await _stockOperationsService.GetSuppliersAsync();

            if (!suppliersResult.IsSuccess || suppliersResult.Value is null)
            {
                ErrorMessage = suppliersResult.Error;
                return;
            }

            Suppliers = new ObservableCollection<Supplier>(suppliersResult.Value);

            Result<List<StockOperation>> operationsResult = await _stockOperationsService.GetAllAsync();

            if (!operationsResult.IsSuccess || operationsResult.Value is null)
            {
                ErrorMessage = operationsResult.Error;
                return;
            }

            StockOperations = new ObservableCollection<StockOperation>(operationsResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task ReloadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Result<List<Warehouse>> warehousesResult = await _stockOperationsService.GetWarehousesAsync();

            if (!warehousesResult.IsSuccess || warehousesResult.Value is null)
            {
                ErrorMessage = warehousesResult.Error;
                return;
            }

            Warehouses = new ObservableCollection<Warehouse>(warehousesResult.Value);

            Result<List<EquipmentItem>> equipmentResult = await _stockOperationsService.GetEquipmentItemsAsync();

            if (!equipmentResult.IsSuccess || equipmentResult.Value is null)
            {
                ErrorMessage = equipmentResult.Error;
                return;
            }

            EquipmentItems = new ObservableCollection<EquipmentItem>(equipmentResult.Value);

            Result<List<Supplier>> suppliersResult = await _stockOperationsService.GetSuppliersAsync();

            if (!suppliersResult.IsSuccess || suppliersResult.Value is null)
            {
                ErrorMessage = suppliersResult.Error;
                return;
            }

            Suppliers = new ObservableCollection<Supplier>(suppliersResult.Value);

            Result<List<StockOperation>> operationsResult = await _stockOperationsService.GetAllAsync();

            if (!operationsResult.IsSuccess || operationsResult.Value is null)
            {
                ErrorMessage = operationsResult.Error;
                return;
            }

            StockOperations = new ObservableCollection<StockOperation>(operationsResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectStockOperation(StockOperation operation)
    {
        SelectedStockOperation = operation;
        ErrorMessage = null;
    }

    [RelayCommand]
    public async Task CreateAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        bool created = false;

        try
        {
            StockOperationBlank blank = new()
            {
                OperationType = SelectedOperationType?.Value ?? StockOperationType.Income,
                FromWarehouseId = SelectedFromWarehouse?.Id,
                ToWarehouseId = SelectedToWarehouse?.Id,
                SupplierId = SelectedSupplier?.Id,
                EquipmentItemId = SelectedEquipmentItem?.Id ?? Guid.Empty,
                Quantity = Quantity,
                Price = Price,
                Comment = Comment,
                OperationDate = OperationDate
            };

            Result result = await _stockOperationsService.CreateAsync(blank);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearForm();
            created = true;
        }
        finally
        {
            IsBusy = false;
        }

        if (created)
            await ReloadAsync();
    }

    [RelayCommand]
    public void ClearForm()
    {
        SelectedStockOperation = null;
        SelectedOperationType = OperationTypes.FirstOrDefault(x => x.Value == StockOperationType.Income);

        SelectedFromWarehouse = null;
        SelectedToWarehouse = null;
        SelectedSupplier = null;
        SelectedEquipmentItem = null;

        Quantity = 1;
        Price = 0;
        Comment = null;
        OperationDate = DateTime.Now;

        ErrorMessage = null;
    }
}
