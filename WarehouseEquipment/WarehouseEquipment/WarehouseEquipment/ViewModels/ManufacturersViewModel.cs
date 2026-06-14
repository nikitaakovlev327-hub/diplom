using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Manufacturers;
using Domain.Services.Manufacturers;
using System.Collections.ObjectModel;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class ManufacturersViewModel : ObservableObject
{
    private readonly IManufacturersService _manufacturersService;

    [ObservableProperty]
    private ObservableCollection<Manufacturer> manufacturers = new();

    [ObservableProperty]
    private Manufacturer? selectedManufacturer;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string? country;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public ManufacturersViewModel(IManufacturersService manufacturersService)
    {
        _manufacturersService = manufacturersService;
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
            Result<List<Manufacturer>> result = await _manufacturersService.GetAllAsync();

            if (!result.IsSuccess || result.Value is null)
            {
                ErrorMessage = result.Error;
                return;
            }

            Manufacturers = new ObservableCollection<Manufacturer>(result.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectManufacturer(Manufacturer manufacturer)
    {
        SelectedManufacturer = manufacturer;

        Name = manufacturer.Name;
        Country = manufacturer.Country;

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
            ManufacturerBlank blank = new()
            {
                Id = SelectedManufacturer?.Id,
                Name = Name,
                Country = Country
            };

            Result result = await _manufacturersService.SaveAsync(blank);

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

        if (SelectedManufacturer is null)
        {
            ErrorMessage = "Производитель не выбран.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        bool deleted = false;

        try
        {
            Result result = await _manufacturersService.DeleteAsync(SelectedManufacturer.Id);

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
        SelectedManufacturer = null;

        Name = string.Empty;
        Country = null;

        ErrorMessage = null;
    }
}