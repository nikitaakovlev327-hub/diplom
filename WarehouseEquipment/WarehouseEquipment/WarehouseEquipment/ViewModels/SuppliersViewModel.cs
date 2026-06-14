using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Services.Suppliers;
using Domain.Suppliers;
using System.Collections.ObjectModel;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class SuppliersViewModel : ObservableObject
{
    private readonly ISuppliersService _suppliersService;

    [ObservableProperty]
    private ObservableCollection<Supplier> suppliers = [];

    [ObservableProperty]
    private Supplier? selectedSupplier;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string? inn;

    [ObservableProperty]
    private string? kpp;

    [ObservableProperty]
    private string? contactPerson;

    [ObservableProperty]
    private string? phone;

    [ObservableProperty]
    private string? email;

    [ObservableProperty]
    private string? address;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public SuppliersViewModel(ISuppliersService suppliersService)
    {
        _suppliersService = suppliersService;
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
            Result<List<Supplier>> result = await _suppliersService.GetAllAsync();

            if (!result.IsSuccess || result.Value is null)
            {
                ErrorMessage = result.Error;
                return;
            }

            Suppliers = new ObservableCollection<Supplier>(result.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectSupplier(Supplier supplier)
    {
        SelectedSupplier = supplier;

        Name = supplier.Name;
        Inn = supplier.Inn;
        Kpp = supplier.Kpp;
        ContactPerson = supplier.ContactPerson;
        Phone = supplier.Phone;
        Email = supplier.Email;
        Address = supplier.Address;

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
            SupplierBlank blank = new()
            {
                Id = SelectedSupplier?.Id,
                Name = Name,
                Inn = Inn,
                Kpp = Kpp,
                ContactPerson = ContactPerson,
                Phone = Phone,
                Email = Email,
                Address = Address
            };

            Result result = await _suppliersService.SaveAsync(blank);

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

        if (SelectedSupplier is null)
        {
            ErrorMessage = "Поставщик не выбран.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        bool deleted = false;

        try
        {
            Result result = await _suppliersService.DeleteAsync(SelectedSupplier.Id);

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
        SelectedSupplier = null;

        Name = string.Empty;
        Inn = null;
        Kpp = null;
        ContactPerson = null;
        Phone = null;
        Email = null;
        Address = null;

        ErrorMessage = null;
    }
}