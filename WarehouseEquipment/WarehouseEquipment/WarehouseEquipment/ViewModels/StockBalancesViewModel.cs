using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Equipment;
using Domain.Services.Stock;
using Domain.Stock;
using Domain.Warehouses;
using System.Collections.ObjectModel;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class StockBalancesViewModel : ObservableObject
{
    private readonly IStockBalancesService _stockBalancesService;

    [ObservableProperty]
    private ObservableCollection<StockBalance> stockBalances = new();

    [ObservableProperty]
    private ObservableCollection<Warehouse> warehouses = new();

    [ObservableProperty]
    private ObservableCollection<EquipmentItem> equipmentItems = new();

    [ObservableProperty]
    private StockBalance? selectedStockBalance;

    [ObservableProperty]
    private Warehouse? selectedWarehouse;

    [ObservableProperty]
    private EquipmentItem? selectedEquipmentItem;

    [ObservableProperty]
    private decimal quantity;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public StockBalancesViewModel(IStockBalancesService stockBalancesService)
    {
        _stockBalancesService = stockBalancesService;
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
            Result<List<Warehouse>> warehousesResult = await _stockBalancesService.GetWarehousesAsync();

            if (!warehousesResult.IsSuccess || warehousesResult.Value is null)
            {
                ErrorMessage = warehousesResult.Error;
                return;
            }

            Warehouses = new ObservableCollection<Warehouse>(warehousesResult.Value);

            Result<List<EquipmentItem>> equipmentResult = await _stockBalancesService.GetEquipmentItemsAsync();

            if (!equipmentResult.IsSuccess || equipmentResult.Value is null)
            {
                ErrorMessage = equipmentResult.Error;
                return;
            }

            EquipmentItems = new ObservableCollection<EquipmentItem>(equipmentResult.Value);

            Result<List<StockBalance>> balancesResult = await _stockBalancesService.GetAllAsync();

            if (!balancesResult.IsSuccess || balancesResult.Value is null)
            {
                ErrorMessage = balancesResult.Error;
                return;
            }

            StockBalances = new ObservableCollection<StockBalance>(balancesResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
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
            Result<List<Warehouse>> warehousesResult = await _stockBalancesService.GetWarehousesAsync();

            if (!warehousesResult.IsSuccess || warehousesResult.Value is null)
            {
                ErrorMessage = warehousesResult.Error;
                return;
            }

            Warehouses = new ObservableCollection<Warehouse>(warehousesResult.Value);

            Result<List<EquipmentItem>> equipmentResult = await _stockBalancesService.GetEquipmentItemsAsync();

            if (!equipmentResult.IsSuccess || equipmentResult.Value is null)
            {
                ErrorMessage = equipmentResult.Error;
                return;
            }

            EquipmentItems = new ObservableCollection<EquipmentItem>(equipmentResult.Value);

            Result<List<StockBalance>> balancesResult = await _stockBalancesService.GetAllAsync();

            if (!balancesResult.IsSuccess || balancesResult.Value is null)
            {
                ErrorMessage = balancesResult.Error;
                return;
            }

            StockBalances = new ObservableCollection<StockBalance>(balancesResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectStockBalance(StockBalance balance)
    {
        SelectedStockBalance = balance;

        SelectedWarehouse = Warehouses.FirstOrDefault(x => x.Id == balance.WarehouseId);
        SelectedEquipmentItem = EquipmentItems.FirstOrDefault(x => x.Id == balance.EquipmentItemId);
        Quantity = balance.Quantity;

        ErrorMessage = null;
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        bool saved = false;

        try
        {
            StockBalanceBlank blank = new()
            {
                Id = SelectedStockBalance?.Id,
                WarehouseId = SelectedWarehouse?.Id ?? Guid.Empty,
                StorageLocationId = null,
                EquipmentItemId = SelectedEquipmentItem?.Id ?? Guid.Empty,
                Quantity = Quantity
            };

            Result result = await _stockBalancesService.SaveAsync(blank);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearForm();
            saved = true;
        }
        finally
        {
            IsBusy = false;
        }

        if (saved)
            await ReloadAsync();
    }

    [RelayCommand]
    public async Task DeleteAsync()
    {
        if (IsBusy)
            return;

        if (SelectedStockBalance is null)
        {
            ErrorMessage = "Остаток не выбран.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        bool deleted = false;

        try
        {
            Result result = await _stockBalancesService.DeleteAsync(SelectedStockBalance.Id);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearForm();
            deleted = true;
        }
        finally
        {
            IsBusy = false;
        }

        if (deleted)
            await ReloadAsync();
    }

    [RelayCommand]
    public void ClearForm()
    {
        SelectedStockBalance = null;
        SelectedWarehouse = null;
        SelectedEquipmentItem = null;
        Quantity = 0;

        ErrorMessage = null;
    }
}
