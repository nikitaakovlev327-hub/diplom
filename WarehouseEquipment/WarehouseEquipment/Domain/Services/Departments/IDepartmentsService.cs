using Domain.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Domain.Services.Departments;

public interface IDepartmentsService
{
    Task<Result<List<Department>>> GetAllAsync();

    Task<Result> SaveAsync(DepartmentBlank blank);

    Task<Result> DeleteAsync(Guid id);
}
