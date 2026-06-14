using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Categoryes;
using Domain.Departments;
using Domain.Equipment;
using Domain.Manufacturers;
using Domain.Services.Equipment;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Xml.Linq;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class EquipmentItemsViewModel : ObservableObject
{
    private readonly IEquipmentItemsService _equipmentItemsService;

    [ObservableProperty]
    private ObservableCollection<EquipmentItem> equipmentItems = new();

    [ObservableProperty]
    private ObservableCollection<Department> departments = new();

    [ObservableProperty]
    private ObservableCollection<Category> categories = new();

    [ObservableProperty]
    private ObservableCollection<Category> filteredCategories = new();

    [ObservableProperty]
    private ObservableCollection<SubCategory> subCategories = new();

    [ObservableProperty]
    private ObservableCollection<SubCategory> filteredSubCategories = new();

    [ObservableProperty]
    private ObservableCollection<Manufacturer> manufacturers = new();

    [ObservableProperty]
    private EquipmentItem? selectedEquipmentItem;

    [ObservableProperty]
    private Department? selectedDepartment;

    [ObservableProperty]
    private Category? selectedCategory;

    [ObservableProperty]
    private SubCategory? selectedSubCategory;

    [ObservableProperty]
    private Manufacturer? selectedManufacturer;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string? description;

    [ObservableProperty]
    private string? model;

    [ObservableProperty]
    private string? article;

    [ObservableProperty]
    private string? serialNumber;

    [ObservableProperty]
    private string? inventoryNumber;

    [ObservableProperty]
    private string unit = "шт";

    [ObservableProperty]
    private decimal price;

    [ObservableProperty]
    private decimal minQuantity;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public EquipmentItemsViewModel(IEquipmentItemsService equipmentItemsService)
    {
        _equipmentItemsService = equipmentItemsService;
    }

    partial void OnSelectedDepartmentChanged(Department? value)
    {
        RefreshFilteredCategories();

        if (SelectedCategory is not null && value is not null && SelectedCategory.DepartmentId != value.Id)
            SelectedCategory = null;
    }

    partial void OnSelectedCategoryChanged(Category? value)
    {
        RefreshFilteredSubCategories();

        if (SelectedSubCategory is not null && value is not null && SelectedSubCategory.CategoryId != value.Id)
            SelectedSubCategory = null;
    }

    private void RefreshFilteredCategories()
    {
        if (SelectedDepartment is null)
        {
            FilteredCategories = new ObservableCollection<Category>(Categories);
            return;
        }

        List<Category> filtered = Categories
            .Where(x => x.DepartmentId is null || x.DepartmentId == SelectedDepartment.Id)
            .OrderBy(x => x.Name)
            .ToList();

        FilteredCategories = new ObservableCollection<Category>(filtered);
    }

    private void RefreshFilteredSubCategories()
    {
        if (SelectedCategory is null)
        {
            FilteredSubCategories = new ObservableCollection<SubCategory>();
            return;
        }

        List<SubCategory> filtered = SubCategories
            .Where(x => x.CategoryId == SelectedCategory.Id)
            .OrderBy(x => x.Name)
            .ToList();

        FilteredSubCategories = new ObservableCollection<SubCategory>(filtered);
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
            Result<List<Department>> departmentsResult = await _equipmentItemsService.GetDepartmentsAsync();

            if (!departmentsResult.IsSuccess || departmentsResult.Value is null)
            {
                ErrorMessage = departmentsResult.Error;
                return;
            }

            Departments = new ObservableCollection<Department>(departmentsResult.Value);

            Result<List<Category>> categoriesResult = await _equipmentItemsService.GetCategoriesAsync();

            if (!categoriesResult.IsSuccess || categoriesResult.Value is null)
            {
                ErrorMessage = categoriesResult.Error;
                return;
            }

            Categories = new ObservableCollection<Category>(categoriesResult.Value);
            FilteredCategories = new ObservableCollection<Category>(categoriesResult.Value);

            Result<List<SubCategory>> subCategoriesResult = await _equipmentItemsService.GetSubCategoriesAsync();

            if (!subCategoriesResult.IsSuccess || subCategoriesResult.Value is null)
            {
                ErrorMessage = subCategoriesResult.Error;
                return;
            }

            SubCategories = new ObservableCollection<SubCategory>(subCategoriesResult.Value);

            Result<List<Manufacturer>> manufacturersResult = await _equipmentItemsService.GetManufacturersAsync();

            if (!manufacturersResult.IsSuccess || manufacturersResult.Value is null)
            {
                ErrorMessage = manufacturersResult.Error;
                return;
            }

            Manufacturers = new ObservableCollection<Manufacturer>(manufacturersResult.Value);

            Result<List<EquipmentItem>> equipmentResult = await _equipmentItemsService.GetAllAsync();

            if (!equipmentResult.IsSuccess || equipmentResult.Value is null)
            {
                ErrorMessage = equipmentResult.Error;
                return;
            }

            EquipmentItems = new ObservableCollection<EquipmentItem>(equipmentResult.Value);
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
            Result<List<Department>> departmentsResult = await _equipmentItemsService.GetDepartmentsAsync();

            if (!departmentsResult.IsSuccess || departmentsResult.Value is null)
            {
                ErrorMessage = departmentsResult.Error;
                return;
            }

            Departments = new ObservableCollection<Department>(departmentsResult.Value);

            Result<List<Category>> categoriesResult = await _equipmentItemsService.GetCategoriesAsync();

            if (!categoriesResult.IsSuccess || categoriesResult.Value is null)
            {
                ErrorMessage = categoriesResult.Error;
                return;
            }

            Categories = new ObservableCollection<Category>(categoriesResult.Value);
            FilteredCategories = new ObservableCollection<Category>(categoriesResult.Value);

            Result<List<SubCategory>> subCategoriesResult = await _equipmentItemsService.GetSubCategoriesAsync();

            if (!subCategoriesResult.IsSuccess || subCategoriesResult.Value is null)
            {
                ErrorMessage = subCategoriesResult.Error;
                return;
            }

            SubCategories = new ObservableCollection<SubCategory>(subCategoriesResult.Value);

            Result<List<Manufacturer>> manufacturersResult = await _equipmentItemsService.GetManufacturersAsync();

            if (!manufacturersResult.IsSuccess || manufacturersResult.Value is null)
            {
                ErrorMessage = manufacturersResult.Error;
                return;
            }

            Manufacturers = new ObservableCollection<Manufacturer>(manufacturersResult.Value);

            Result<List<EquipmentItem>> equipmentResult = await _equipmentItemsService.GetAllAsync();

            if (!equipmentResult.IsSuccess || equipmentResult.Value is null)
            {
                ErrorMessage = equipmentResult.Error;
                return;
            }

            EquipmentItems = new ObservableCollection<EquipmentItem>(equipmentResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }


    [RelayCommand]
    public void SelectEquipmentItem(EquipmentItem item)
    {
        SelectedEquipmentItem = item;

        Name = item.Name;
        Description = item.Description;
        Model = item.Model;
        Article = item.Article;
        SerialNumber = item.SerialNumber;
        InventoryNumber = item.InventoryNumber;
        Unit = item.Unit;
        Price = item.Price;
        MinQuantity = item.MinQuantity;

        SelectedDepartment = Departments.FirstOrDefault(x => x.Id == item.DepartmentId);
        SelectedCategory = Categories.FirstOrDefault(x => x.Id == item.CategoryId);
        SelectedSubCategory = SubCategories.FirstOrDefault(x => x.Id == item.SubCategoryId);
        SelectedManufacturer = Manufacturers.FirstOrDefault(x => x.Id == item.ManufacturerId);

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
            EquipmentItemBlank blank = new()
            {
                Id = SelectedEquipmentItem?.Id,
                DepartmentId = SelectedDepartment?.Id ?? Guid.Empty,
                CategoryId = SelectedCategory?.Id ?? Guid.Empty,
                SubCategoryId = SelectedSubCategory?.Id,
                ManufacturerId = SelectedManufacturer?.Id,
                Name = Name,
                Description = Description,
                Model = Model,
                Article = Article,
                SerialNumber = SerialNumber,
                InventoryNumber = InventoryNumber,
                Unit = Unit,
                Price = Price,
                MinQuantity = MinQuantity
            };

            Result result = await _equipmentItemsService.SaveAsync(blank);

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

        if (SelectedEquipmentItem is null)
        {
            ErrorMessage = "Оборудование не выбрано.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        bool deleted = false;

        try
        {
            Result result = await _equipmentItemsService.DeleteAsync(SelectedEquipmentItem.Id);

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
        SelectedEquipmentItem = null;
        SelectedDepartment = null;
        SelectedCategory = null;
        SelectedSubCategory = null;
        SelectedManufacturer = null;

        Name = string.Empty;
        Description = null;
        Model = null;
        Article = null;
        SerialNumber = null;
        InventoryNumber = null;
        Unit = "шт";
        Price = 0;
        MinQuantity = 0;

        FilteredCategories = new ObservableCollection<Category>(Categories);
        FilteredSubCategories = new ObservableCollection<SubCategory>();

        ErrorMessage = null;
    }
}
