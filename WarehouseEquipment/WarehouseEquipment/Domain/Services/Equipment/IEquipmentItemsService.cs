using Domain.Categoryes;
using Domain.Departments;
using Domain.Equipment;
using Domain.Manufacturers;
using Tools;

namespace Domain.Services.Equipment;

public interface IEquipmentItemsService
{
    Task<Result<List<EquipmentItem>>> GetAllAsync();

    Task<Result<List<Department>>> GetDepartmentsAsync();

    Task<Result<List<Category>>> GetCategoriesAsync();

    Task<Result<List<SubCategory>>> GetSubCategoriesAsync();

    Task<Result<List<Manufacturer>>> GetManufacturersAsync();

    Task<Result> SaveAsync(EquipmentItemBlank blank);

    Task<Result> DeleteAsync(Guid id);
}
