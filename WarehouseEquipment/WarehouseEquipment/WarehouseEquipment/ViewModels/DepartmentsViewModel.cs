using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Departments;
using Domain.Services.Departments;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class DepartmentsViewModel : ObservableObject
{
    private readonly IDepartmentsService _departmentsService;

    [ObservableProperty]
    private ObservableCollection<Department> departments = new();

    [ObservableProperty]
    private Department? selectedDepartment;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string code = string.Empty;

    [ObservableProperty]
    private string? description;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public DepartmentsViewModel(IDepartmentsService departmentsService)
    {
        _departmentsService = departmentsService;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy)
            return;

        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Result<List<Department>> result = await _departmentsService.GetAllAsync();

            if (!result.IsSuccess || result.Value is null)
            {
                ErrorMessage = result.Error;
                return;
            }

            Departments = new ObservableCollection<Department>(result.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectDepartment(Department department)
    {
        SelectedDepartment = department;

        Name = department.Name;
        Code = department.Code;
        Description = department.Description;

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
            DepartmentBlank blank = new()
            {
                Id = SelectedDepartment?.Id,
                Name = Name,
                Code = Code,
                Description = Description
            };

            Result result = await _departmentsService.SaveAsync(blank);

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

        if (SelectedDepartment is null)
        {
            ErrorMessage = "Подразделение не выбрано.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        bool deleted = false;

        try
        {
            Result result = await _departmentsService.DeleteAsync(SelectedDepartment.Id);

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
        SelectedDepartment = null;

        Name = string.Empty;
        Code = string.Empty;
        Description = null;

        ErrorMessage = null;
    }
}
