using Domain.Departments;
using Domain.Services.Departments;
using Domain.Services.Warehouses;
using Domain.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Service.Warehouses;

public class WarehousesService : IWarehousesService
{
    private readonly IWarehousesRepository _warehousesRepository;
    private readonly IDepartmentsRepository _departmentsRepository;

    public WarehousesService(
        IWarehousesRepository warehousesRepository,
        IDepartmentsRepository departmentsRepository)
    {
        _warehousesRepository = warehousesRepository;
        _departmentsRepository = departmentsRepository;
    }

    public async Task<Result<List<Warehouse>>> GetAllAsync()
    {
        List<Warehouse> warehouses = await _warehousesRepository.GetAllAsync();
        return Result<List<Warehouse>>.Success(warehouses);
    }

    public async Task<Result<List<Department>>> GetDepartmentsAsync()
    {
        List<Department> departments = await _departmentsRepository.GetAllAsync();
        return Result<List<Department>>.Success(departments);
    }

    public async Task<Result> SaveAsync(WarehouseBlank blank)
    {
        if (blank.DepartmentId == Guid.Empty)
            return Result.Failure("Выберите подразделение.");

        if (string.IsNullOrWhiteSpace(blank.Name))
            return Result.Failure("Введите название склада.");

        if (string.IsNullOrWhiteSpace(blank.Code))
            return Result.Failure("Введите код склада.");

        if (blank.Id is null || blank.Id == Guid.Empty)
            await _warehousesRepository.CreateAsync(blank);
        else
            await _warehousesRepository.UpdateAsync(blank);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure("Склад не выбран.");

        await _warehousesRepository.SoftDeleteAsync(id);

        return Result.Success();
    }
}
