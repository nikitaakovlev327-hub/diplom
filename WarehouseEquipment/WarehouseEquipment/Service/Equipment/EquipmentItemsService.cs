using Domain.Categoryes;
using Domain.Departments;
using Domain.Equipment;
using Domain.Manufacturers;
using Domain.Services.Categoryes;
using Domain.Services.Departments;
using Domain.Services.Equipment;
using Domain.Services.Manufacturers;
using Tools;

namespace Service.Equipment;

public class EquipmentItemsService : IEquipmentItemsService
{
    private readonly IEquipmentItemsRepository _equipmentItemsRepository;
    private readonly IDepartmentsRepository _departmentsRepository;
    private readonly ICategoriesRepository _categoriesRepository;
    private readonly IManufacturersRepository _manufacturersRepository;

    public EquipmentItemsService(
        IEquipmentItemsRepository equipmentItemsRepository,
        IDepartmentsRepository departmentsRepository,
        ICategoriesRepository categoriesRepository,
        IManufacturersRepository manufacturersRepository)
    {
        _equipmentItemsRepository = equipmentItemsRepository;
        _departmentsRepository = departmentsRepository;
        _categoriesRepository = categoriesRepository;
        _manufacturersRepository = manufacturersRepository;
    }

    public async Task<Result<List<EquipmentItem>>> GetAllAsync()
    {
        List<EquipmentItem> items = await _equipmentItemsRepository.GetAllAsync();
        return Result<List<EquipmentItem>>.Success(items);
    }

    public async Task<Result<List<Department>>> GetDepartmentsAsync()
    {
        List<Department> departments = await _departmentsRepository.GetAllAsync();
        return Result<List<Department>>.Success(departments);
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

    public async Task<Result<List<Manufacturer>>> GetManufacturersAsync()
    {
        List<Manufacturer> manufacturers = await _manufacturersRepository.GetAllAsync();
        return Result<List<Manufacturer>>.Success(manufacturers);
    }

    public async Task<Result> SaveAsync(EquipmentItemBlank blank)
    {
        if (blank.DepartmentId == Guid.Empty)
            return Result.Failure("Выберите подразделение.");

        if (blank.CategoryId == Guid.Empty)
            return Result.Failure("Выберите категорию.");

        if (string.IsNullOrWhiteSpace(blank.Name))
            return Result.Failure("Введите название оборудования.");

        if (string.IsNullOrWhiteSpace(blank.Unit))
            return Result.Failure("Введите единицу измерения.");

        if (blank.Price < 0)
            return Result.Failure("Цена не может быть меньше нуля.");

        if (blank.MinQuantity < 0)
            return Result.Failure("Минимальный остаток не может быть меньше нуля.");

        if (blank.Id is null || blank.Id == Guid.Empty)
            await _equipmentItemsRepository.CreateAsync(blank);
        else
            await _equipmentItemsRepository.UpdateAsync(blank);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure("Оборудование не выбрано.");

        await _equipmentItemsRepository.SoftDeleteAsync(id);

        return Result.Success();
    }
}
