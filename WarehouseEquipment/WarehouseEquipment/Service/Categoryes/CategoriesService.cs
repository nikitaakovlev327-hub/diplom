using Domain.Categoryes;
using Domain.Departments;
using Domain.Services.Categoryes;
using Domain.Services.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Service.Categoryes;

public class CategoriesService : ICategoriesService
{
    private readonly ICategoriesRepository _categoriesRepository;
    private readonly IDepartmentsRepository _departmentsRepository;

    public CategoriesService(
        ICategoriesRepository categoriesRepository,
        IDepartmentsRepository departmentsRepository)
    {
        _categoriesRepository = categoriesRepository;
        _departmentsRepository = departmentsRepository;
    }

    public async Task<Result<List<Category>>> GetCategoriesAsync()
    {
        List<Category> categories = await _categoriesRepository.GetCategoriesAsync();
        return Result<List<Category>>.Success(categories);
    }

    public async Task<Result<List<SubCategory>>> GetSubCategoriesAsync()
    {
        List<SubCategory> subCategories = await _categoriesRepository.GetSubCategoriesAsync();
        return Result<List<SubCategory>>.Success(subCategories);
    }

    public async Task<Result<List<Department>>> GetDepartmentsAsync()
    {
        List<Department> departments = await _departmentsRepository.GetAllAsync();
        return Result<List<Department>>.Success(departments);
    }

    public async Task<Result> SaveCategoryAsync(CategoryBlank blank)
    {
        if (string.IsNullOrWhiteSpace(blank.Name))
            return Result.Failure("Введите название категории.");

        if (blank.Id is null || blank.Id == Guid.Empty)
            await _categoriesRepository.CreateCategoryAsync(blank);
        else
            await _categoriesRepository.UpdateCategoryAsync(blank);

        return Result.Success();
    }

    public async Task<Result> DeleteCategoryAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure("Категория не выбрана.");

        await _categoriesRepository.SoftDeleteCategoryAsync(id);

        return Result.Success();
    }

    public async Task<Result> SaveSubCategoryAsync(SubCategoryBlank blank)
    {
        if (blank.CategoryId == Guid.Empty)
            return Result.Failure("Выберите категорию.");

        if (string.IsNullOrWhiteSpace(blank.Name))
            return Result.Failure("Введите название подкатегории.");

        if (blank.Id is null || blank.Id == Guid.Empty)
            await _categoriesRepository.CreateSubCategoryAsync(blank);
        else
            await _categoriesRepository.UpdateSubCategoryAsync(blank);

        return Result.Success();
    }

    public async Task<Result> DeleteSubCategoryAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure("Подкатегория не выбрана.");

        await _categoriesRepository.SoftDeleteSubCategoryAsync(id);

        return Result.Success();
    }
}
