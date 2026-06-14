using Domain.Departments;
using Domain.Services.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Service.Departments;

public class DepartmentsService : IDepartmentsService
{
    private readonly IDepartmentsRepository _repository;

    public DepartmentsService(IDepartmentsRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<Department>>> GetAllAsync()
    {
        List<Department> departments = await _repository.GetAllAsync();
        return Result<List<Department>>.Success(departments);
    }

    public async Task<Result> SaveAsync(DepartmentBlank blank)
    {
        if (string.IsNullOrWhiteSpace(blank.Name))
            return Result.Failure("Введите название подразделения.");

        if (string.IsNullOrWhiteSpace(blank.Code))
            return Result.Failure("Введите код подразделения.");

        if (blank.Id is null || blank.Id == Guid.Empty)
            await _repository.CreateAsync(blank);
        else
            await _repository.UpdateAsync(blank);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result.Failure("Подразделение не выбрано.");

        await _repository.SoftDeleteAsync(id);

        return Result.Success();
    }
}
