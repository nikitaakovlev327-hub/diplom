using Domain.Departments;

namespace Domain.Services.Departments;

public interface IDepartmentsRepository
{
    Task<List<Department>> GetAllAsync();

    Task<Guid> CreateAsync(DepartmentBlank blank);

    Task UpdateAsync(DepartmentBlank blank);

    Task SoftDeleteAsync(Guid id);
}
