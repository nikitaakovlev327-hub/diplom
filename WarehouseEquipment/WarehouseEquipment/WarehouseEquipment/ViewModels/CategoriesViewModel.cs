using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Categoryes;
using Domain.Departments;
using Domain.Services.Categoryes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace WarehouseEquipment.ViewModels;

public partial class CategoriesViewModel : ObservableObject
{
    private readonly ICategoriesService _categoriesService;

    [ObservableProperty]
    private ObservableCollection<Category> categories = new();

    [ObservableProperty]
    private ObservableCollection<SubCategory> subCategories = new();

    [ObservableProperty]
    private ObservableCollection<Department> departments = new();

    [ObservableProperty]
    private Category? selectedCategory;

    [ObservableProperty]
    private SubCategory? selectedSubCategory;

    [ObservableProperty]
    private Department? selectedDepartment;

    [ObservableProperty]
    private string categoryName = string.Empty;

    [ObservableProperty]
    private string? categoryDescription;

    [ObservableProperty]
    private string subCategoryName = string.Empty;

    [ObservableProperty]
    private string? subCategoryDescription;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    public CategoriesViewModel(ICategoriesService categoriesService)
    {
        _categoriesService = categoriesService;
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
            Result<List<Department>> departmentsResult = await _categoriesService.GetDepartmentsAsync();

            if (!departmentsResult.IsSuccess || departmentsResult.Value is null)
            {
                ErrorMessage = departmentsResult.Error;
                return;
            }

            Departments = new ObservableCollection<Department>(departmentsResult.Value);

            Result<List<Category>> categoriesResult = await _categoriesService.GetCategoriesAsync();

            if (!categoriesResult.IsSuccess || categoriesResult.Value is null)
            {
                ErrorMessage = categoriesResult.Error;
                return;
            }

            Categories = new ObservableCollection<Category>(categoriesResult.Value);

            Result<List<SubCategory>> subCategoriesResult = await _categoriesService.GetSubCategoriesAsync();

            if (!subCategoriesResult.IsSuccess || subCategoriesResult.Value is null)
            {
                ErrorMessage = subCategoriesResult.Error;
                return;
            }

            SubCategories = new ObservableCollection<SubCategory>(subCategoriesResult.Value);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void SelectCategory(Category category)
    {
        SelectedCategory = category;

        CategoryName = category.Name;
        CategoryDescription = category.Description;
        SelectedDepartment = Departments.FirstOrDefault(x => x.Id == category.DepartmentId);

        SelectedSubCategory = null;
        SubCategoryName = string.Empty;
        SubCategoryDescription = null;

        ErrorMessage = null;
    }

    [RelayCommand]
    public void SelectSubCategory(SubCategory subCategory)
    {
        SelectedSubCategory = subCategory;

        SubCategoryName = subCategory.Name;
        SubCategoryDescription = subCategory.Description;
        SelectedCategory = Categories.FirstOrDefault(x => x.Id == subCategory.CategoryId) ?? SelectedCategory;

        ErrorMessage = null;
    }

    [RelayCommand]
    public async Task SaveCategoryAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        bool saved = false;

        try
        {
            CategoryBlank blank = new()
            {
                Id = SelectedCategory?.Id,
                DepartmentId = SelectedDepartment?.Id,
                Name = CategoryName,
                Description = CategoryDescription
            };

            Result result = await _categoriesService.SaveCategoryAsync(blank);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearCategoryForm();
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
    public async Task DeleteCategoryAsync()
    {
        if (IsBusy)
            return;

        if (SelectedCategory is null)
        {
            ErrorMessage = "Категория не выбрана.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        bool deleted = false;

        try
        {
            Result result = await _categoriesService.DeleteCategoryAsync(SelectedCategory.Id);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearCategoryForm();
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
    public async Task SaveSubCategoryAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        bool saved = false;

        try
        {
            SubCategoryBlank blank = new()
            {
                Id = SelectedSubCategory?.Id,
                CategoryId = SelectedCategory?.Id ?? Guid.Empty,
                Name = SubCategoryName,
                Description = SubCategoryDescription
            };

            Result result = await _categoriesService.SaveSubCategoryAsync(blank);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearSubCategoryForm();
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
    public async Task DeleteSubCategoryAsync()
    {
        if (IsBusy)
            return;

        if (SelectedSubCategory is null)
        {
            ErrorMessage = "Подкатегория не выбрана.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        bool deleted = false;

        try
        {
            Result result = await _categoriesService.DeleteSubCategoryAsync(SelectedSubCategory.Id);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error;
                return;
            }

            ClearSubCategoryForm();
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
    public void ClearCategoryForm()
    {
        SelectedCategory = null;
        SelectedDepartment = null;

        CategoryName = string.Empty;
        CategoryDescription = null;

        ErrorMessage = null;
    }

    [RelayCommand]
    public void ClearSubCategoryForm()
    {
        SelectedSubCategory = null;

        SubCategoryName = string.Empty;
        SubCategoryDescription = null;

        ErrorMessage = null;
    }
}
