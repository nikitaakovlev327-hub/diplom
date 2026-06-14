using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Departments;
using Domain.Services.Warehouses;
using Domain.Warehouses;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class WarehousesViewModel : ObservableObject
{
    private readonly IWarehousesService _warehousesService;

    [ObservableProperty]
    private ObservableCollection<Warehouse> warehouses = new();

    [ObservableProperty]
    private ObservableCollection<Department> departments = new();

    [ObservableProperty]
    private Warehouse? selectedWarehouse;

    [ObservableProperty]
    private Department? selectedDepartment;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string code = string.Empty;

    [ObservableProperty]
    private string? address;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public WarehousesViewModel(IWarehousesService warehousesService)
    {
        _warehousesService = warehousesService;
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
            Result<List<Department>> departmentsResult = await _warehousesService.GetDepartmentsAsync();

            if (!departmentsResult.IsSuccess || departmentsResult.Value is null)
            {
                ErrorMessage = departmentsResult.Error;
                return;
            }

            Departments = new ObservableCollection<Department>(departmentsResult.Value);

            Result<List<Warehouse>> warehousesResult = await _warehousesService.GetAllAsync();

            if (!warehousesResult.IsSuccess || warehousesResult.Value is null)
            {
                ErrorMessage = warehousesResult.Error;
                return;
            }

            Warehouses = new ObservableCollection<Warehouse>(warehousesResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectWarehouse(Warehouse warehouse)
    {
        SelectedWarehouse = warehouse;

        Name = warehouse.Name;
        Code = warehouse.Code;
        Address = warehouse.Address;
        SelectedDepartment = Departments.FirstOrDefault(x => x.Id == warehouse.DepartmentId);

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
            WarehouseBlank blank = new()
            {
                Id = SelectedWarehouse?.Id,
                DepartmentId = SelectedDepartment?.Id ?? Guid.Empty,
                Name = Name,
                Code = Code,
                Address = Address
            };

            Result result = await _warehousesService.SaveAsync(blank);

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

        if (SelectedWarehouse is null)
        {
            ErrorMessage = "Склад не выбран.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        bool deleted = false;

        try
        {
            Result result = await _warehousesService.DeleteAsync(SelectedWarehouse.Id);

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
        SelectedWarehouse = null;
        SelectedDepartment = null;

        Name = string.Empty;
        Code = string.Empty;
        Address = null;

        ErrorMessage = null;
    }
}
